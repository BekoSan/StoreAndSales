CREATE PROCEDURE [dbo].[sp_SaveRolePermissions]
    @RoleId INT,
    @Permissions dbo.PermissionListType READONLY
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.UserRoles WHERE Id = @RoleId)
        THROW 52010, N'الدور غير موجود.', 1;
    IF @RoleId = 1
        THROW 52013, N'دور المدير يملك كل الصلاحيات ولا يُعدَّل.', 1;

    BEGIN TRAN;
    DELETE dbo.RolePermissions WHERE RoleId = @RoleId;
    INSERT dbo.RolePermissions (RoleId, Permission)
    SELECT DISTINCT @RoleId, Permission FROM @Permissions;
    COMMIT;
END
