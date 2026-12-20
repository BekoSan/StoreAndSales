CREATE PROCEDURE dbo.spPostSaleReturn
    @OriginalSaleId INT, @UserId INT,
    @Details dbo.SaleDetailType READONLY,   -- كميات موجبة، والسعر يُتجاهل
    @ReturnId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @CustomerId INT, @StoreId INT, @Remaining MONEY, @Value MONEY, @Credit MONEY, @Cash MONEY;

    BEGIN TRAN;
    /* القفل يمنع مرتجعين متزامنين لنفس الفاتورة */
    SELECT @CustomerId = CustomerId, @StoreId = StoreId,
           @Remaining = CASE WHEN IsDisscount = 0 THEN Disscount ELSE 0 END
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

    SELECT @Value = SUM(Quantity * Price) FROM @Lines;
    SET @Credit = CASE WHEN @Value < @Remaining THEN @Value ELSE @Remaining END;
    SET @Cash = @Value - @Credit;

    INSERT dbo.Sale (CustomerId, StoreId, Total, Disscount, Notes, PaymentType, IsDisscount, [Status], UserId, OriginalSaleId, IsReturn)
    VALUES (@CustomerId, @StoreId, -@Value, 0, CONCAT(N'مرتجع للفاتورة رقم ', @OriginalSaleId), 0, 0, 1, @UserId, @OriginalSaleId, 1);
    SET @ReturnId = SCOPE_IDENTITY();

    INSERT dbo.SaleDetail (SaleId, ItemId, UnitId, Quantity, Price)
    SELECT @ReturnId, ItemId, UnitId, -Quantity, Price FROM @Lines;

    IF @Credit > 0   -- خصم من دين هذه الفاتورة
    BEGIN
        UPDATE dbo.Sale SET Disscount = Disscount - @Credit,
               [Status] = CASE WHEN Disscount - @Credit = 0 THEN 1 ELSE 0 END
        WHERE Id = @OriginalSaleId;
        UPDATE dbo.Customer SET Balance = Balance - @Credit WHERE Id = @CustomerId;
        INSERT dbo.Voucher (VoucherType, Amount, SaleId, CustomerId, Notes)
        VALUES (N'C', @Credit, @ReturnId, @CustomerId, N'خصم مرتجع من الدين');
    END

    IF @Cash > 0     -- رد نقدي، لا يغير رصيد العميل
        INSERT dbo.Voucher (VoucherType, Amount, SaleId, CustomerId, Notes)
        VALUES (N'P', @Cash, @ReturnId, @CustomerId, N'رد نقدي لمرتجع');
    COMMIT;
END