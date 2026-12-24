CREATE PROCEDURE [dbo].[sp_EditUser] 
     @UserId int,
     @UserName nvarchar(50),
     @Password nvarchar(200) = NULL,   -- NULL = إبقاء كلمة المرور الحالية
     @RoleId int
AS
BEGIN
	SET NOCOUNT ON;
Update Users  Set

     UserName = @UserName,
     [Password] = ISNULL(@Password, [Password]),
     RoleId = @RoleId

	 Where Id = @UserId
END
GO