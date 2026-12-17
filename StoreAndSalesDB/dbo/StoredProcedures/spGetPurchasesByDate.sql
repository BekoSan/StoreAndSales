CREATE PROCEDURE [dbo].[spGetPurchasesByDate]

@DateFrom date,
@DateTo date

AS
BEGIN
Select * From Purchase WHERE PurchaseDate >= @DateFrom
AND PurchaseDate < DATEADD(DAY, 1, @DateTo)
END
