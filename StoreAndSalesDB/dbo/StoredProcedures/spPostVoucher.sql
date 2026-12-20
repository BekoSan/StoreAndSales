CREATE PROCEDURE dbo.spPostVoucher
    @VoucherType NVARCHAR(1), @Amount MONEY,
    @CustomerId INT = NULL, @SupplierId INT = NULL, @InvoiceId INT = NULL,
    @Notes NVARCHAR(2000) = NULL,
    @VoucherId INT OUTPUT, @NewBalance MONEY OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF @Amount IS NULL OR @Amount <= 0 THROW 50002, N'المبلغ يجب أن يكون أكبر من صفر', 1;
    IF @VoucherType NOT IN (N'R', N'P', N'C') THROW 50003, N'نوع سند غير معروف', 1;
    IF (@CustomerId IS NULL AND @SupplierId IS NULL) OR (@CustomerId IS NOT NULL AND @SupplierId IS NOT NULL)
        THROW 50004, N'حدد عميلاً أو مورداً', 1;

    BEGIN TRAN;
    IF @InvoiceId IS NOT NULL
    BEGIN
        IF @CustomerId IS NOT NULL
            UPDATE dbo.Sale
            SET Disscount = Disscount - @Amount,
                [Status] = CASE WHEN Disscount - @Amount = 0 THEN 1 ELSE 0 END
            WHERE Id = @InvoiceId AND CustomerId = @CustomerId AND IsDisscount = 0 AND Disscount >= @Amount;
        ELSE
            UPDATE dbo.Purchase
            SET Disscount = Disscount - @Amount,
                [Status] = CASE WHEN Disscount - @Amount = 0 THEN 1 ELSE 0 END
            WHERE Id = @InvoiceId AND SupplierId = @SupplierId AND IsDisscount = 0 AND Disscount >= @Amount;

        IF @@ROWCOUNT <> 1 THROW 50005, N'المبلغ أكبر من المتبقي أو الفاتورة غير صحيحة', 1;
    END

    INSERT dbo.Voucher (VoucherType, Amount, SaleId, PurchaseId, CustomerId, SupplierId, Notes)
    VALUES (@VoucherType, @Amount,
            CASE WHEN @CustomerId IS NOT NULL THEN @InvoiceId END,
            CASE WHEN @SupplierId IS NOT NULL THEN @InvoiceId END,
            @CustomerId, @SupplierId, @Notes);
    SET @VoucherId = SCOPE_IDENTITY();

    /* نفس إشارات VouchersForm الحالية */
    IF @CustomerId IS NOT NULL
        UPDATE dbo.Customer
        SET @NewBalance = Balance = Balance + CASE WHEN @VoucherType = N'P' THEN @Amount ELSE -@Amount END
        WHERE Id = @CustomerId;
    ELSE
        UPDATE dbo.Supplier
        SET @NewBalance = Balance = Balance + CASE WHEN @VoucherType = N'R' THEN @Amount ELSE -@Amount END
        WHERE Id = @SupplierId;
    COMMIT;
END