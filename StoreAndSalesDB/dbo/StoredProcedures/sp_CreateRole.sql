CREATE PROCEDURE [dbo].[sp_CreateRole]
    @RoleName NVARCHAR(50),
    @Id INT = 0 OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @RoleName = LTRIM(RTRIM(ISNULL(@RoleName, N'')));
    IF @RoleName = N''
        THROW 52014, N'اسم الدور مطلوب.', 1;
    IF EXISTS (SELECT 1 FROM dbo.UserRoles WHERE RoleName = @RoleName)
        THROW 52011, N'يوجد دور بنفس الاسم.', 1;

    INSERT dbo.UserRoles (RoleName) VALUES (@RoleName);
    SET @Id = CONVERT(INT, SCOPE_IDENTITY());
END
