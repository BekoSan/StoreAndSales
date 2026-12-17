CREATE PROCEDURE [dbo].[spGetCashDay] @Day date
AS
    SELECT * FROM CashMove WHERE MoveDate >= @Day AND MoveDate < DATEADD(day,1,@Day) ORDER BY Id
