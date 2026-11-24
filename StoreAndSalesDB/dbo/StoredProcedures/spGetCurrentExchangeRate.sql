CREATE PROCEDURE [dbo].[spGetCurrentExchangeRate]

AS
BEGIN

Select Top 1 * from ExchangeRate Order By Id Desc

END
