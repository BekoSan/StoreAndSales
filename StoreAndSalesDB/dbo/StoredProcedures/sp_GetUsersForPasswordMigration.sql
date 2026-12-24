CREATE PROCEDURE [dbo].[sp_GetUsersForPasswordMigration]
AS
BEGIN
	SET NOCOUNT ON;

	-- المستخدمون الذين ما زالت كلمات مرورهم نصاً صريحاً (قبل التحويل إلى PBKDF2)
	SELECT Id, UserName, [Password], [Status], RoleId
	FROM Users
	WHERE [Password] NOT LIKE 'PBKDF2$%'
END
GO