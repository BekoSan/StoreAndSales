CREATE PROCEDURE [dbo].[spGetTotalSalesByDate]
@DateFrom date,
@DateTo date
AS
BEGIN
Select Sum(Total) from Sale WHERE SaleDate >= @DateFrom
AND SaleDate < DATEADD(DAY, 1, @DateTo)
END
