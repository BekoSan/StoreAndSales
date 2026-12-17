CREATE PROCEDURE [dbo].[spGetTotalPurchasesByDate]
@DateFrom date,
@DateTo date

AS
BEGIN
Select Sum(Total) From Purchase WHERE PurchaseDate >= @DateFrom
AND PurchaseDate < DATEADD(DAY, 1, @DateTo)
END
