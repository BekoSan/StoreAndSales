/*
  المصدر الوحيد لحساب المخزون (مشتريات - مبيعات +/- ترحيلات) مع تحويل الوحدات.
    @StoreId  : NULL = كل المخازن (الترحيل بين المخازن يلغي بعضه فلا يُحسب)
    @FromDate : NULL = بلا تصفية. وإلا الحركات بعد هذا التاريخ
    @Inclusive: 1 = (>=)  ، 0 = (>)  للحفاظ على سلوك الإجراءات القديمة
    @ItemId   : NULL = كل الأصناف
  الناتج: الكمية المتاحة بكل وحدة. قد تكون سالبة، وعلى المستدعي تقريبها إلى صفر إن أراد.
  الصنف المحوَّل: المخزون بالوحدة الأساسية، وكل وحدة = الجزء الصحيح من (الرصيد الأساسي / معاملها).
*/
CREATE FUNCTION [dbo].[fnItemUnitStock]
(
    @StoreId   INT,
    @FromDate  DATETIME2(7),
    @Inclusive BIT,
    @ItemId    INT
)
RETURNS TABLE
AS
RETURN
(
    WITH Movements AS
    (
        SELECT pd.ItemId, pd.UnitId, CAST(pd.Quantity AS DECIMAL(18,4)) AS Qty
        FROM dbo.PurchaseDetail pd
        INNER JOIN dbo.Purchase p ON p.Id = pd.PurchaseId
        WHERE (@ItemId IS NULL OR pd.ItemId = @ItemId)
          AND (@StoreId IS NULL OR p.StoreId = @StoreId)
          AND (@FromDate IS NULL OR p.PurchaseDate > @FromDate OR (@Inclusive = 1 AND p.PurchaseDate = @FromDate))

        UNION ALL

        SELECT sd.ItemId, sd.UnitId, -CAST(sd.Quantity AS DECIMAL(18,4))
        FROM dbo.SaleDetail sd
        INNER JOIN dbo.Sale s ON s.Id = sd.SaleId
        WHERE (@ItemId IS NULL OR sd.ItemId = @ItemId)
          AND (@StoreId IS NULL OR s.StoreId = @StoreId)
          AND (@FromDate IS NULL OR s.SaleDate > @FromDate OR (@Inclusive = 1 AND s.SaleDate = @FromDate))

        UNION ALL

        SELECT td.ItemId, td.UnitId, CAST(td.Quantity AS DECIMAL(18,4))
        FROM dbo.StoreTransferDetail td
        INNER JOIN dbo.StoreTransfer t ON t.Id = td.TransferId
        WHERE @StoreId IS NOT NULL AND t.ToStoreId = @StoreId
          AND (@ItemId IS NULL OR td.ItemId = @ItemId)
          AND (@FromDate IS NULL OR t.TransferDate > @FromDate OR (@Inclusive = 1 AND t.TransferDate = @FromDate))

        UNION ALL

        SELECT td.ItemId, td.UnitId, -CAST(td.Quantity AS DECIMAL(18,4))
        FROM dbo.StoreTransferDetail td
        INNER JOIN dbo.StoreTransfer t ON t.Id = td.TransferId
        WHERE @StoreId IS NOT NULL AND t.FromStoreId = @StoreId
          AND (@ItemId IS NULL OR td.ItemId = @ItemId)
          AND (@FromDate IS NULL OR t.TransferDate > @FromDate OR (@Inclusive = 1 AND t.TransferDate = @FromDate))
    ),
    PerUnit AS
    (
        SELECT ItemId, UnitId, SUM(Qty) AS UnitQty
        FROM Movements
        GROUP BY ItemId, UnitId
    ),
    BaseStock AS
    (
        SELECT f.ItemId, SUM(m.UnitQty * f.Factor) AS BaseQty
        FROM PerUnit m
        INNER JOIN dbo.vItemUnitFactor f ON f.ItemId = m.ItemId AND f.UnitId = m.UnitId
        WHERE f.Converted = 1
        GROUP BY f.ItemId
    )
    SELECT
        f.ItemId,
        f.UnitId,
        CAST(CASE WHEN f.Converted = 1
                  THEN FLOOR(ISNULL(b.BaseQty, 0) / f.Factor)
                  ELSE ISNULL(u.UnitQty, 0)
             END AS INT) AS Quantity
    FROM dbo.vItemUnitFactor f
    LEFT JOIN BaseStock b ON b.ItemId = f.ItemId
    LEFT JOIN PerUnit u ON u.ItemId = f.ItemId AND u.UnitId = f.UnitId
    WHERE @ItemId IS NULL OR f.ItemId = @ItemId
)
