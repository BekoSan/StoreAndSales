CREATE PROCEDURE [dbo].[spGetCashSummary] @Day date
AS
    DECLARE @Next date = DATEADD(day,1,@Day)
    SELECT
     ISNULL((SELECT SUM(Amount) FROM CashMove WHERE Account=1 AND MoveDate<@Day),0) OpenCash,
     ISNULL((SELECT SUM(Amount) FROM CashMove WHERE Account=2 AND MoveDate<@Day),0) OpenBank,
     ISNULL((SELECT SUM(Disscount) FROM Sale WHERE IsDisscount=0 AND IsReturn=0 AND SaleDate>=@Day AND SaleDate<@Next),0) Debts,
     ISNULL((SELECT SUM(Total) FROM Sale WHERE IsReturn=1 AND SaleDate>=@Day AND SaleDate<@Next),0) Returns
