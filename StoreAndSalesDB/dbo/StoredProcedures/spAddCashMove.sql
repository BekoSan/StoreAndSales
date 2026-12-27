CREATE PROCEDURE [dbo].[spAddCashMove]
    @Account tinyint, @Amount money, @Kind nvarchar(50), @RefId int, @Notes nvarchar(500), @UserId int
AS
BEGIN
    SET NOCOUNT ON;

    IF dbo.fnUserHasPermission(@UserId, N'Treasury') = 0
        THROW 52001, N'ليس لديك صلاحية تنفيذ هذه العملية.', 1;

    INSERT INTO CashMove(Account,Amount,Kind,RefId,Notes,UserId)
    VALUES(@Account,@Amount,@Kind,@RefId,@Notes,@UserId)
END
