CREATE PROCEDURE dbo.spPostSale
    @CustomerId INT, @StoreId INT, @Total MONEY, @Disscount MONEY,
    @Notes NVARCHAR(2000), @PaymentType BIT, @IsDisscount BIT, @Status BIT, @UserId INT,
    @Details dbo.SaleDetailType READONLY,
    @Bank MONEY = 0,              -- الجزء المدفوع عبر البنك من المدفوع الآن (@Total)، والباقي نقد
    @SaleId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF dbo.fnUserHasPermission(@UserId, N'Sales') = 0
        THROW 52001, N'ليس لديك صلاحية تنفيذ هذه العملية.', 1;
    IF NOT EXISTS (SELECT 1 FROM @Details) OR EXISTS (SELECT 1 FROM @Details WHERE Quantity <= 0 OR Price < 0)
        THROW 50001, N'بنود الفاتورة غير صحيحة', 1;
    IF @Total < 0 OR @Bank < 0 OR @Bank > @Total
        THROW 50008, N'مبلغ البنك غير صحيح', 1;

    BEGIN TRAN;
    INSERT dbo.Sale (CustomerId, StoreId, Total, Disscount, Notes, PaymentType, IsDisscount, [Status], UserId, OriginalSaleId, IsReturn)
    VALUES (@CustomerId, @StoreId, @Total, @Disscount, @Notes, @PaymentType, @IsDisscount, @Status, @UserId, 0, 0);
    SET @SaleId = SCOPE_IDENTITY();

    INSERT dbo.SaleDetail (SaleId, ItemId, UnitId, Quantity, Price)
    SELECT @SaleId, ItemId, UnitId, Quantity, Price FROM @Details;

    IF @IsDisscount = 0 AND @Disscount > 0
    BEGIN
        INSERT dbo.Voucher (VoucherType, Amount, SaleId, CustomerId, Notes)
        VALUES (N'R', @Disscount, @SaleId, @CustomerId, CONCAT(N'المتبقي من الفاتورة رقم ', @SaleId));
        UPDATE dbo.Customer SET Balance = Balance + @Disscount WHERE Id = @CustomerId;
    END

    /* الخزينة: Total هو صافي المدفوع الآن في الحالتين (خصم أو متبقٍّ) */
    IF @Total - @Bank > 0
        INSERT dbo.CashMove (Account, Amount, Kind, RefId, Notes, UserId)
        VALUES (1, @Total - @Bank, N'بيع', @SaleId, N'', @UserId);
    IF @Bank > 0
        INSERT dbo.CashMove (Account, Amount, Kind, RefId, Notes, UserId)
        VALUES (2, @Bank, N'بيع', @SaleId, N'', @UserId);
    COMMIT;
END
