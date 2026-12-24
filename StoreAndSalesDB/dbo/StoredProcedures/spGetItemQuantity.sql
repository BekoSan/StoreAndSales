CREATE PROCEDURE [dbo].[spGetItemQuantity]
	@ItemId int,
	@UnitId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL((SELECT CASE WHEN Quantity < 0 THEN 0 ELSE Quantity END
                   FROM dbo.fnItemUnitStock(NULL, NULL, 0, @ItemId)
                   WHERE UnitId = @UnitId), 0) AS ItemQuantity;
END
