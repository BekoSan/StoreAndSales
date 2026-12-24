CREATE PROCEDURE [dbo].[spGetAllItemQuantitiesAfterDate]
    @FilterDate datetime2(7)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ItemId, UnitId, CASE WHEN Quantity < 0 THEN 0 ELSE Quantity END AS ItemQuantity, CAST(0 AS money) AS ItemPrice
    FROM dbo.fnItemUnitStock(NULL, @FilterDate, 0, NULL);
END
