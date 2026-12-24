CREATE PROCEDURE [dbo].[spCreateStoreTransferDetail]
    @Id INT = 0 OUTPUT,
    @TransferId INT,
    @ItemId INT,
    @UnitId INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Quantity <= 0
        THROW 51003, N'كمية الترحيل يجب أن تكون أكبر من صفر.', 1;

    DECLARE @FromStoreId INT;
    SELECT @FromStoreId = FromStoreId FROM dbo.StoreTransfer WHERE Id = @TransferId;

    IF @FromStoreId IS NULL
        THROW 51004, N'عملية الترحيل غير موجودة.', 1;

    -- يقفل صف المخزن المصدر حتى نهاية المعاملة، فلا يخرج ترحيلان متزامنان من نفس الرصيد
    SELECT @FromStoreId = Id FROM dbo.Store WITH (UPDLOCK, HOLDLOCK) WHERE Id = @FromStoreId;

    -- الرصيد يُحسب بالوحدة الأساسية ثم يُحوَّل لوحدة هذا الترحيل
    DECLARE @Available INT = ISNULL(
        (SELECT Quantity FROM dbo.fnItemUnitStock(@FromStoreId, NULL, 0, @ItemId) WHERE UnitId = @UnitId), 0);

    IF @Available < @Quantity
        THROW 51005, N'الكمية المطلوبة أكبر من الرصيد المتاح في المخزن المصدر.', 1;

    INSERT INTO dbo.StoreTransferDetail (TransferId, ItemId, UnitId, Quantity)
    VALUES (@TransferId, @ItemId, @UnitId, @Quantity);

    SET @Id = CONVERT(INT, SCOPE_IDENTITY());
END
