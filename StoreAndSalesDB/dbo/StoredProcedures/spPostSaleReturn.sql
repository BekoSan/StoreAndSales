CREATE PROCEDURE dbo.spPostSaleReturn
    @OriginalSaleId INT, @UserId INT,
    @Details dbo.SaleDetailType READONLY,   -- كميات موجبة، والسعر يُتجاهل
    @Bank MONEY = 0,                        -- الجزء الذي يُرد عبر البنك من الرد النقدي (يُقتطع إن زاد)
    @ReturnId INT OUTPUT,
    @CashRefund MONEY OUTPUT                -- المبلغ المردود فعلاً (بعد خصم جزء الدين)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF dbo.fnUserHasPermission(@UserId, N'SaleReturns') = 0
        THROW 52001, N'ليس لديك صلاحية تنفيذ هذه العملية.', 1;
    DECLARE @CustomerId INT, @StoreId INT, @Remaining MONEY, @Ratio DECIMAL(19,10),
            @Raw DECIMAL(19,4), @Value MONEY, @Credit MONEY, @BankUsed MONEY;

    IF @Bank < 0 THROW 50008, N'مبلغ البنك غير صحيح', 1;

    BEGIN TRAN;
    /* القفل يمنع مرتجعين متزامنين لنفس الفاتورة */
    SELECT @CustomerId = CustomerId, @StoreId = StoreId,
           @Remaining = CASE WHEN IsDisscount = 0 THEN Disscount ELSE 0 END,
           /* Total هو صافي ما بعد الخصم الحقيقي؛ النسبة = ما دفعه العميل فعلاً من سعر الصنف */
           @Ratio = CASE WHEN IsDisscount = 1 AND Disscount > 0 AND Total + Disscount > 0
                         THEN CAST(Total AS DECIMAL(19,10)) / CAST(Total + Disscount AS DECIMAL(19,10))
                         ELSE 1 END
    FROM dbo.Sale WITH (UPDLOCK, HOLDLOCK)
    WHERE Id = @OriginalSaleId AND IsReturn = 0;

    IF @CustomerId IS NULL THROW 50006, N'الفاتورة الأصلية غير موجودة', 1;
    IF NOT EXISTS (SELECT 1 FROM @Details) OR EXISTS (SELECT 1 FROM @Details WHERE Quantity <= 0)
        THROW 50001, N'بنود المرتجع غير صحيحة', 1;

    IF EXISTS (
        SELECT 1
        FROM (SELECT ItemId, UnitId, SUM(Quantity) AS Qty FROM @Details GROUP BY ItemId, UnitId) d
        WHERE d.Qty >
              ISNULL((SELECT SUM(Quantity) FROM dbo.SaleDetail
                      WHERE SaleId = @OriginalSaleId AND ItemId = d.ItemId AND UnitId = d.UnitId), 0)
            + ISNULL((SELECT SUM(rd.Quantity) FROM dbo.SaleDetail rd JOIN dbo.Sale r ON r.Id = rd.SaleId
                      WHERE r.OriginalSaleId = @OriginalSaleId AND r.IsReturn = 1
                        AND rd.ItemId = d.ItemId AND rd.UnitId = d.UnitId), 0))  -- المرتجعات سالبة
        THROW 50007, N'الكمية أكبر من المتبقي القابل للإرجاع', 1;

    /* السعر من الفاتورة الأصلية لا من الشاشة */
    DECLARE @Lines TABLE (ItemId INT, UnitId INT, Quantity INT, Price MONEY);
    INSERT @Lines
    SELECT d.ItemId, d.UnitId, SUM(d.Quantity), p.Price
    FROM @Details d
    CROSS APPLY (SELECT TOP (1) Price FROM dbo.SaleDetail
                 WHERE SaleId = @OriginalSaleId AND ItemId = d.ItemId AND UnitId = d.UnitId) p
    GROUP BY d.ItemId, d.UnitId, p.Price;

    SELECT @Raw = SUM(CAST(Quantity AS DECIMAL(19,4)) * CAST(Price AS DECIMAL(19,4))) FROM @Lines;
    SET @Value  = CAST(ROUND(@Raw * @Ratio, 2) AS MONEY);          -- القيمة بعد نسبة الخصم
    SET @Credit = CASE WHEN @Value < @Remaining THEN @Value ELSE @Remaining END;
    SET @CashRefund = @Value - @Credit;                             -- ما يخرج فعلاً من الخزينة
    SET @BankUsed = CASE WHEN @Bank > @CashRefund THEN @CashRefund ELSE @Bank END;

    INSERT dbo.Sale (CustomerId, StoreId, Total, Disscount, Notes, PaymentType, IsDisscount, [Status], UserId, OriginalSaleId, IsReturn)
    VALUES (@CustomerId, @StoreId, -@Value, 0, CONCAT(N'مرتجع للفاتورة رقم ', @OriginalSaleId), 0, 0, 1, @UserId, @OriginalSaleId, 1);
    SET @ReturnId = SCOPE_IDENTITY();

    INSERT dbo.SaleDetail (SaleId, ItemId, UnitId, Quantity, Price)
    SELECT @ReturnId, ItemId, UnitId, -Quantity, Price FROM @Lines;

    IF @Credit > 0   -- خصم من دين هذه الفاتورة (لا نقد)
    BEGIN
        UPDATE dbo.Sale SET Disscount = Disscount - @Credit,
               [Status] = CASE WHEN Disscount - @Credit = 0 THEN 1 ELSE 0 END
        WHERE Id = @OriginalSaleId;
        UPDATE dbo.Customer SET Balance = Balance - @Credit WHERE Id = @CustomerId;
        INSERT dbo.Voucher (VoucherType, Amount, SaleId, CustomerId, Notes)
        VALUES (N'C', @Credit, @ReturnId, @CustomerId, N'خصم مرتجع من الدين');
    END

    IF @CashRefund > 0   -- رد نقدي: سند + حركة خزينة خارجة، لا يغير رصيد العميل
    BEGIN
        INSERT dbo.Voucher (VoucherType, Amount, SaleId, CustomerId, Notes)
        VALUES (N'P', @CashRefund, @ReturnId, @CustomerId, N'رد نقدي لمرتجع');

        IF @CashRefund - @BankUsed > 0
            INSERT dbo.CashMove (Account, Amount, Kind, RefId, Notes, UserId)
            VALUES (1, -(@CashRefund - @BankUsed), N'مرتجع', @ReturnId, N'', @UserId);
        IF @BankUsed > 0
            INSERT dbo.CashMove (Account, Amount, Kind, RefId, Notes, UserId)
            VALUES (2, -@BankUsed, N'مرتجع', @ReturnId, N'', @UserId);
    END
    COMMIT;
END
