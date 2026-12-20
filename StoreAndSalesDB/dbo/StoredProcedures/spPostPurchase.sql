CREATE PROCEDURE dbo.spPostPurchase
    @SupplierId INT, @StoreId INT, @Total MONEY, @Disscount MONEY,
    @Notes NVARCHAR(2000), @PaymentType BIT, @IsDisscount BIT, @Status BIT, @UserId INT,
    @Details dbo.PurchaseDetailType READONLY,
    @PurchaseId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM @Details) OR EXISTS (SELECT 1 FROM @Details WHERE Quantity <= 0 OR Price < 0)
        THROW 50001, N'بنود الفاتورة غير صحيحة', 1;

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
    COMMIT;
END