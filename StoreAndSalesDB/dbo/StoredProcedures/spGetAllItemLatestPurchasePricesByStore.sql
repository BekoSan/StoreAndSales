CREATE PROCEDURE [dbo].[spGetAllItemLatestPurchasePricesByStore]
    @StoreId INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ResolvedStoreId INT = ISNULL(NULLIF(@StoreId, 0),
        (SELECT TOP (1) Id FROM dbo.Store WHERE Status = 1 ORDER BY IsDefault DESC, Id));

    ;WITH Lines AS
    (
        SELECT pd.ItemId, pd.UnitId, pd.Price, f.Factor, f.Converted,
               p.PurchaseDate, p.Id AS PurchaseId, pd.Id AS DetailId
        FROM dbo.PurchaseDetail pd
        INNER JOIN dbo.Purchase p ON p.Id = pd.PurchaseId
        INNER JOIN dbo.vItemUnitFactor f ON f.ItemId = pd.ItemId AND f.UnitId = pd.UnitId
        WHERE p.StoreId = @ResolvedStoreId
    ),
    -- صنف محوَّل: آخر شراء بأي وحدة يحدد السعر الأساسي
    LatestPerItem AS
    (
        SELECT ItemId, CAST(Price / Factor AS DECIMAL(19,6)) AS BasePrice,
               ROW_NUMBER() OVER (PARTITION BY ItemId ORDER BY PurchaseDate DESC, PurchaseId DESC, DetailId DESC) AS RowNumber
        FROM Lines
        WHERE Converted = 1
    ),
    -- صنف غير محوَّل: آخر شراء بنفس الوحدة كما كان
    LatestPerUnit AS
    (
        SELECT ItemId, UnitId, Price,
               ROW_NUMBER() OVER (PARTITION BY ItemId, UnitId ORDER BY PurchaseDate DESC, PurchaseId DESC, DetailId DESC) AS RowNumber
        FROM Lines
        WHERE Converted = 0
    )
    SELECT f.ItemId, f.UnitId, CAST(0 AS INT) AS ItemQuantity,
           CAST(CASE WHEN f.Converted = 1 THEN li.BasePrice * f.Factor ELSE lu.Price END AS MONEY) AS ItemPrice
    FROM dbo.vItemUnitFactor f
    LEFT JOIN LatestPerItem li ON f.Converted = 1 AND li.ItemId = f.ItemId AND li.RowNumber = 1
    LEFT JOIN LatestPerUnit lu ON f.Converted = 0 AND lu.ItemId = f.ItemId AND lu.UnitId = f.UnitId AND lu.RowNumber = 1
    WHERE (f.Converted = 1 AND li.ItemId IS NOT NULL)
       OR (f.Converted = 0 AND lu.ItemId IS NOT NULL);
END
