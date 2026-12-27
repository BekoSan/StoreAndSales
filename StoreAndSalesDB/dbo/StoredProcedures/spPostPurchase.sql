CREATE PROCEDURE dbo.spPostPurchase
    @SupplierId INT, @StoreId INT, @Total MONEY, @Disscount MONEY,
    @Notes NVARCHAR(2000), @PaymentType BIT, @IsDisscount BIT, @Status BIT, @UserId INT,
    @Details dbo.PurchaseDetailType READONLY,
    @Bank MONEY = 0,              -- الجزء المدفوع عبر البنك من المدفوع الآن (@Total)، والباقي نقد
    @PurchaseId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF dbo.fnUserHasPermission(@UserId, N'Purchases') = 0
        THROW 52001, N'ليس لديك صلاحية تنفيذ هذه العملية.', 1;
    IF NOT EXISTS (SELECT 1 FROM @Details) OR EXISTS (SELECT 1 FROM @Details WHERE Quantity <= 0 OR Price < 0)
        THROW 50001, N'بنود الفاتورة غير صحيحة', 1;
    IF @Total < 0 OR @Bank < 0 OR @Bank > @Total
        THROW 50008, N'مبلغ البنك غير صحيح', 1;

    BEGIN TRAN;
    INSERT dbo.Purchase (SupplierId, StoreId, Total, Disscount, Notes, PaymentType, IsDisscount, [Status], UserId)
    VALUES (@SupplierId, @StoreId, @Total, @Disscount, @Notes, @PaymentType, @IsDisscount, @Status, @UserId);
    SET @PurchaseId = SCOPE_IDENTITY();

    INSERT dbo.PurchaseDetail (PurchaseId, ItemId, UnitId, Quantity, Price)
    SELECT @PurchaseId, ItemId, UnitId, Quantity, Price FROM @Details;

    IF @IsDisscount = 0 AND @Disscount > 0
    BEGIN
        INSERT dbo.Voucher (VoucherType, Amount, PurchaseId, SupplierId, Notes)
        VALUES (N'R', @Disscount, @PurchaseId, @SupplierId, CONCAT(N'المتبقي من الفاتورة رقم ', @PurchaseId));
        UPDATE dbo.Supplier SET Balance = Balance + @Disscount WHERE Id = @SupplierId;
    END

    /* الخزينة: خارج منها (سالب) */
    IF @Total - @Bank > 0
        INSERT dbo.CashMove (Account, Amount, Kind, RefId, Notes, UserId)
        VALUES (1, -(@Total - @Bank), N'مشتريات', @PurchaseId, N'', @UserId);
    IF @Bank > 0
        INSERT dbo.CashMove (Account, Amount, Kind, RefId, Notes, UserId)
        VALUES (2, -@Bank, N'مشتريات', @PurchaseId, N'', @UserId);
    COMMIT;
END
