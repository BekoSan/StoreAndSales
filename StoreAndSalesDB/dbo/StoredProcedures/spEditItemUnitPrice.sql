CREATE PROCEDURE [dbo].[spEditItemUnitPrice]
@ItemId int,
@UnitId int,
@UnitPrice money,
@ConversionFactor decimal(18,4) = NULL

As
BEGIN

Update ItemUnit Set UnitPrice = @UnitPrice, ConversionFactor = @ConversionFactor

Where ItemId = @ItemId and UnitId = @UnitId

END
