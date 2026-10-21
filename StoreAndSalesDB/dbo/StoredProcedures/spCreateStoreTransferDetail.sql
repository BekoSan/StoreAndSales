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

    ;WITH Purchases AS
    (
        SELECT SUM(pd.Quantity) AS Quantity
        FROM dbo.PurchaseDetail pd
        INNER JOIN dbo.Purchase p ON p.Id = pd.PurchaseId
        WHERE p.StoreId = @FromStoreId AND pd.ItemId = @ItemId AND pd.UnitId = @UnitId
    ),
    Sales AS
    (
        SELECT SUM(sd.Quantity) AS Quantity
        FROM dbo.SaleDetail sd
        INNER JOIN dbo.Sale s ON s.Id = sd.SaleId
        WHERE s.StoreId = @FromStoreId AND sd.ItemId = @ItemId AND sd.UnitId = @UnitId
    ),
    OutgoingTransfers AS
    (
        SELECT SUM(td.Quantity) AS Quantity
        FROM dbo.StoreTransferDetail td
        INNER JOIN dbo.StoreTransfer t ON t.Id = td.TransferId
        WHERE t.FromStoreId = @FromStoreId AND td.ItemId = @ItemId AND td.UnitId = @UnitId
    ),
    IncomingTransfers AS
    (
        SELECT SUM(td.Quantity) AS Quantity
        FROM dbo.StoreTransferDetail td
        INNER JOIN dbo.StoreTransfer t ON t.Id = td.TransferId
        WHERE t.ToStoreId = @FromStoreId AND td.ItemId = @ItemId AND td.UnitId = @UnitId
    )
    SELECT @Quantity = @Quantity
    WHERE ISNULL((SELECT Quantity FROM Purchases), 0)
        - ISNULL((SELECT Quantity FROM Sales), 0)
        - ISNULL((SELECT Quantity FROM OutgoingTransfers), 0)
        + ISNULL((SELECT Quantity FROM IncomingTransfers), 0) >= @Quantity;

    IF @@ROWCOUNT = 0
        THROW 51005, N'الكمية المطلوبة أكبر من الرصيد المتاح في المخزن المصدر.', 1;

    INSERT INTO dbo.StoreTransferDetail (TransferId, ItemId, UnitId, Quantity)
    VALUES (@TransferId, @ItemId, @UnitId, @Quantity);

    SET @Id = CONVERT(INT, SCOPE_IDENTITY());
END
