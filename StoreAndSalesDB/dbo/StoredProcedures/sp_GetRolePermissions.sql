CREATE PROCEDURE [dbo].[sp_GetRolePermissions]
    @RoleId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Permission FROM dbo.RolePermissions WHERE RoleId = @RoleId ORDER BY Permission;
END
