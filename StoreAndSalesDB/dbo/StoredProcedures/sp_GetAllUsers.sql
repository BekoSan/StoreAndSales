CREATE PROCEDURE [dbo].[sp_GetAllUsers] 

AS
BEGIN
	SET NOCOUNT ON;
-- لا تُرجع عمود كلمة المرور إلى الواجهة
Select Id, UserName, [Status], RoleId From Users
END
GO