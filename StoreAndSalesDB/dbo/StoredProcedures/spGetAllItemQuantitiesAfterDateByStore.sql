CREATE PROCEDURE [dbo].[spGetAllItemQuantitiesAfterDateByStore]
    @FilterDate DATETIME2,
    @StoreId INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ResolvedStoreId INT = ISNULL(NULLIF(@StoreId, 0), (SELECT TOP (1) Id FROM dbo.Store WHERE Status = 1 ORDER BY IsDefault DESC, Id));

    SELECT ItemId, UnitId, CASE WHEN Quantity < 0 THEN 0 ELSE Quantity END AS ItemQuantity, CAST(0 AS MONEY) AS ItemPrice
    FROM dbo.fnItemUnitStock(@ResolvedStoreId, @FilterDate, 1, NULL);
END
