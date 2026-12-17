CREATE PROCEDURE [dbo].[spAddCashMove]
    @Account tinyint, @Amount money, @Kind nvarchar(50), @RefId int, @Notes nvarchar(500), @UserId int
AS
    INSERT INTO CashMove(Account,Amount,Kind,RefId,Notes,UserId)
    VALUES(@Account,@Amount,@Kind,@RefId,@Notes,@UserId)
