CREATE PROCEDURE [dbo].[sp_Login]
@UserName nvarchar(50)
AS
BEGIN
	SET NOCOUNT ON;

	-- تُرجع المستخدم باسمه فقط. التحقق من كلمة المرور يتم في التطبيق (PBKDF2)
	SELECT Id, UserName, [Password], [Status], RoleId
	FROM Users
	WHERE UserName = @UserName
END
GO