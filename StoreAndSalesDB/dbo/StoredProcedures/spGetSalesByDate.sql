CREATE PROCEDURE [dbo].[spGetSalesByDate]
@DateFrom date,
@DateTo date

AS
BEGIN
Select * from Sale  WHERE SaleDate >= @DateFrom
AND SaleDate < DATEADD(DAY, 1, @DateTo)
END
