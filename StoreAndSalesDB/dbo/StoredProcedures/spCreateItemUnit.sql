CREATE PROCEDURE [dbo].[spCreateItemUnit]
@Id int = 0 output,
@ItemId int,
@UnitId int,
@UnitPrice money,
@ConversionFactor decimal(18,4) = NULL

As
BEGIN

Insert Into ItemUnit(ItemId,UnitId,UnitPrice,ConversionFactor) Values(@ItemId,@UnitId,@UnitPrice,@ConversionFactor)

Select @Id = SCOPE_IDENTITY()
END
