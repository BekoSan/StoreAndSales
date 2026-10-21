CREATE PROCEDURE [dbo].[spGetItemQuantityByStore]
    @ItemId INT, @UnitId INT, @StoreId INT = 0
AS
BEGIN
    DECLARE @ResolvedStoreId INT = ISNULL(NULLIF(@StoreId, 0), (SELECT TOP (1) Id FROM dbo.Store WHERE Status = 1 ORDER BY IsDefault DESC, Id));
    DECLARE @Purchases INT = (SELECT ISNULL(SUM(pd.Quantity), 0) FROM dbo.PurchaseDetail pd INNER JOIN dbo.Purchase p ON p.Id = pd.PurchaseId WHERE pd.ItemId = @ItemId AND pd.UnitId = @UnitId AND p.StoreId = @ResolvedStoreId);
    DECLARE @Sales INT = (SELECT ISNULL(SUM(sd.Quantity), 0) FROM dbo.SaleDetail sd INNER JOIN dbo.Sale s ON s.Id = sd.SaleId WHERE sd.ItemId = @ItemId AND sd.UnitId = @UnitId AND s.StoreId = @ResolvedStoreId);
    DECLARE @IncomingTransfers INT = (SELECT ISNULL(SUM(td.Quantity), 0) FROM dbo.StoreTransferDetail td INNER JOIN dbo.StoreTransfer t ON t.Id = td.TransferId WHERE td.ItemId = @ItemId AND td.UnitId = @UnitId AND t.ToStoreId = @ResolvedStoreId);
    DECLARE @OutgoingTransfers INT = (SELECT ISNULL(SUM(td.Quantity), 0) FROM dbo.StoreTransferDetail td INNER JOIN dbo.StoreTransfer t ON t.Id = td.TransferId WHERE td.ItemId = @ItemId AND td.UnitId = @UnitId AND t.FromStoreId = @ResolvedStoreId);
    SELECT CASE WHEN @Purchases + @IncomingTransfers - @Sales - @OutgoingTransfers < 0 THEN 0 ELSE @Purchases + @IncomingTransfers - @Sales - @OutgoingTransfers END AS ItemQuantity;
END
