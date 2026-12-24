CREATE PROCEDURE [dbo].[spFilterQuantitiesAfterDate]
	@ItemId int,
	@UnitId int,
	@FilterDate datetime2(7)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL((SELECT CASE WHEN Quantity < 0 THEN 0 ELSE Quantity END
                   FROM dbo.fnItemUnitStock(NULL, @FilterDate, 0, @ItemId)
                   WHERE UnitId = @UnitId), 0) AS ItemQuantity;
END
