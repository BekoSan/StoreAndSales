CREATE PROCEDURE [dbo].[spCreateStoreTransfer]
    @Id INT = 0 OUTPUT,
    @FromStoreId INT,
    @ToStoreId INT,
    @TransferDate DATETIME2,
    @Notes NVARCHAR(2000) = NULL,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF dbo.fnUserHasPermission(@UserId, N'StoreTransfer') = 0
        THROW 52001, N'ليس لديك صلاحية تنفيذ هذه العملية.', 1;

    IF @FromStoreId = @ToStoreId
        THROW 51000, N'لا يمكن ترحيل الأصناف إلى نفس المخزن.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Store WHERE Id = @FromStoreId AND Status = 1)
        THROW 51001, N'المخزن المصدر غير موجود أو متوقف.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Store WHERE Id = @ToStoreId AND Status = 1)
        THROW 51002, N'المخزن المستلم غير موجود أو متوقف.', 1;

    INSERT INTO dbo.StoreTransfer (FromStoreId, ToStoreId, TransferDate, Notes, UserId)
    VALUES (@FromStoreId, @ToStoreId, ISNULL(@TransferDate, SYSDATETIME()), @Notes, @UserId);

    SET @Id = CONVERT(INT, SCOPE_IDENTITY());
END
