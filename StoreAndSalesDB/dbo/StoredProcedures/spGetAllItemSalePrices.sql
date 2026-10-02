CREATE PROCEDURE [dbo].[spGetAllItemSalePrices]
AS
BEGIN
    SELECT
        iu.ItemId,
        iu.UnitId,
        CAST(0 AS INT) AS ItemQuantity,
        iu.UnitPrice AS ItemPrice
    FROM dbo.ItemUnit iu
    INNER JOIN dbo.Item i ON i.Id = iu.ItemId
    WHERE i.Status = 1
END
