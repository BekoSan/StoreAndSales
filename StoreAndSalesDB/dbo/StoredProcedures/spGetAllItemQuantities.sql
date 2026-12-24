CREATE PROCEDURE [dbo].[spGetAllItemQuantities]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ItemId, UnitId, CASE WHEN Quantity < 0 THEN 0 ELSE Quantity END AS ItemQuantity, CAST(0 AS money) AS ItemPrice
    FROM dbo.fnItemUnitStock(NULL, NULL, 0, NULL);
END
