CREATE PROCEDURE [dbo].[spFilterQuantitiesAfterDateByStore]
    @ItemId INT, @UnitId INT, @FilterDate DATETIME2, @StoreId INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ResolvedStoreId INT = ISNULL(NULLIF(@StoreId, 0), (SELECT TOP (1) Id FROM dbo.Store WHERE Status = 1 ORDER BY IsDefault DESC, Id));

    SELECT ISNULL((SELECT CASE WHEN Quantity < 0 THEN 0 ELSE Quantity END
                   FROM dbo.fnItemUnitStock(@ResolvedStoreId, @FilterDate, 1, @ItemId)
                   WHERE UnitId = @UnitId), 0) AS ItemQuantity;
END
