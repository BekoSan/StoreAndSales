CREATE PROCEDURE [dbo].[spCreateExchangeRate]
@Rate decimal(18, 4),
@UserId int = NULL

AS
BEGIN

	IF @Rate <= 0
	BEGIN
		RAISERROR(N'يجب أن يكون سعر الدولار أكبر من صفر.', 16, 1)
		RETURN
	END

	Insert Into ExchangeRate(Rate, UserId) Values(@Rate, @UserId)

END
