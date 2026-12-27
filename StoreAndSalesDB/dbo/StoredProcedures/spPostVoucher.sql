CREATE PROCEDURE dbo.spPostVoucher
    @VoucherType NVARCHAR(1), @Amount MONEY,
    @CustomerId INT = NULL, @SupplierId INT = NULL, @InvoiceId INT = NULL,
    @Notes NVARCHAR(2000) = NULL,
    @UserId INT,
    @Bank MONEY = 0,              -- الجزء الذي مرّ عبر البنك من @Amount، والباقي نقد
    @VoucherId INT OUTPUT, @NewBalance MONEY OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    IF dbo.fnUserHasPermission(@UserId, N'Vouchers') = 0
        THROW 52001, N'ليس لديك صلاحية تنفيذ هذه العملية.', 1;
    IF @Amount IS NULL OR @Amount <= 0 THROW 50002, N'المبلغ يجب أن يكون أكبر من صفر', 1;
    IF @VoucherType NOT IN (N'R', N'P', N'C') THROW 50003, N'نوع سند غير معروف', 1;
    IF (@CustomerId IS NULL AND @SupplierId IS NULL) OR (@CustomerId IS NOT NULL AND @SupplierId IS NOT NULL)
        THROW 50004, N'حدد عميلاً أو مورداً', 1;
    IF @Bank < 0 OR @Bank > @Amount THROW 50008, N'مبلغ البنك غير صحيح', 1;

    /* اتجاه الخزينة: +1 داخل، -1 خارج (نفس منطق الشاشة السابق) */
    DECLARE @Direction INT =
        CASE WHEN @CustomerId IS NOT NULL
             THEN CASE WHEN @VoucherType IN (N'R', N'C') THEN 1 ELSE -1 END
             ELSE CASE WHEN @VoucherType = N'R' THEN 1 ELSE -1 END
        END;
    DECLARE @Kind NVARCHAR(50) =
        CASE @VoucherType WHEN N'R' THEN N'سند استلام' WHEN N'P' THEN N'سند دفع' ELSE N'دفعة على الحساب' END;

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

    IF @Amount - @Bank > 0
        INSERT dbo.CashMove (Account, Amount, Kind, RefId, Notes, UserId)
        VALUES (1, @Direction * (@Amount - @Bank), @Kind, @VoucherId, ISNULL(@Notes, N''), @UserId);
    IF @Bank > 0
        INSERT dbo.CashMove (Account, Amount, Kind, RefId, Notes, UserId)
        VALUES (2, @Direction * @Bank, @Kind, @VoucherId, ISNULL(@Notes, N''), @UserId);
    COMMIT;
END
