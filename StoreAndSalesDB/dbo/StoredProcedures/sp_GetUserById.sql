CREATE PROCEDURE [dbo].[sp_GetUserById]
	@UserId int
AS
BEGIN
SET NOCOUNT ON;
-- لا تُرجع عمود كلمة المرور إلى الواجهة
Select Id, UserName, [Status], RoleId From Users Where Id = @UserId

END
GO