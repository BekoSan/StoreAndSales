CREATE PROCEDURE [dbo].[spGetItemLatestPrice]
    @ItemId INT,
    @UnitId INT,
    @StoreId INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ResolvedStoreId INT = ISNULL(NULLIF(@StoreId, 0),
        (SELECT TOP (1) Id FROM dbo.Store WHERE Status = 1 ORDER BY IsDefault DESC, Id));

    DECLARE @Factor DECIMAL(18,4), @Converted BIT;
    SELECT @Factor = Factor, @Converted = Converted
    FROM dbo.vItemUnitFactor WHERE ItemId = @ItemId AND UnitId = @UnitId;

    IF ISNULL(@Converted, 0) = 1
    BEGIN
        -- آخر شراء للصنف بأي وحدة: السعر الأساسي = السعر / معامل وحدة الشراء، ثم × معامل الوحدة المطلوبة
        SELECT ISNULL((
            SELECT TOP (1) CAST(pd.Price / pf.Factor * @Factor AS MONEY)
            FROM dbo.PurchaseDetail pd
            INNER JOIN dbo.Purchase p ON p.Id = pd.PurchaseId
            INNER JOIN dbo.vItemUnitFactor pf ON pf.ItemId = pd.ItemId AND pf.UnitId = pd.UnitId
            WHERE pd.ItemId = @ItemId AND p.StoreId = @ResolvedStoreId
            ORDER BY p.PurchaseDate DESC, p.Id DESC, pd.Id DESC), 0) AS ItemPrice;
    END
    ELSE
    BEGIN
        SELECT ISNULL((
            SELECT TOP (1) pd.Price FROM dbo.PurchaseDetail pd
            INNER JOIN dbo.Purchase p ON p.Id = pd.PurchaseId
            WHERE pd.ItemId = @ItemId AND pd.UnitId = @UnitId AND p.StoreId = @ResolvedStoreId
            ORDER BY p.PurchaseDate DESC, p.Id DESC, pd.Id DESC), 0) AS ItemPrice;
    END
END
