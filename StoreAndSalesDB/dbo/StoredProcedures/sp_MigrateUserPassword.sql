CREATE PROCEDURE [dbo].[sp_MigrateUserPassword]
	@UserId int,
	@OldPassword nvarchar(200),
	@NewPassword nvarchar(200)
AS
BEGIN
	SET NOCOUNT ON;

	-- يستبدل القيمة القديمة (النص الصريح) بالبصمة، ولا يمس كلمة مرور غُيّرت في الأثناء
	UPDATE Users
	SET [Password] = @NewPassword
	WHERE Id = @UserId
	  AND [Password] = @OldPassword
	  AND [Password] NOT LIKE 'PBKDF2$%'
END
GO