CREATE PROCEDURE [dbo].[sp_CreateUser] 
     @Id int = 0 output ,
     @UserName nvarchar(50),
     @Password nvarchar(200),   -- بصمة PBKDF2 وليست كلمة المرور نفسها
     @RoleId int
AS
BEGIN
	SET NOCOUNT ON;
Insert Into Users 
(
     UserName,
     [Password],
     RoleId) 
	 Values (
     @UserName,
     @Password,
     @RoleId)

	 Select @Id = SCOPE_IDENTITY()
END
GO