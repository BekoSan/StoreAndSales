/* الدور 1 = مدير: كل الصلاحيات. غيره: ما مُنح في RolePermissions. المستخدم الموقوف لا يملك شيئاً. */
CREATE FUNCTION [dbo].[fnUserHasPermission]
(
    @UserId INT,
    @Permission NVARCHAR(50)
)
RETURNS BIT
AS
BEGIN
    DECLARE @Result BIT = 0;

    IF EXISTS (SELECT 1 FROM dbo.Users WHERE Id = @UserId AND [Status] = 1 AND RoleId = 1)
        SET @Result = 1;
    ELSE IF EXISTS (SELECT 1
                    FROM dbo.Users u
                    INNER JOIN dbo.RolePermissions rp ON rp.RoleId = u.RoleId
                    WHERE u.Id = @UserId AND u.[Status] = 1 AND rp.Permission = @Permission)
        SET @Result = 1;

    RETURN @Result;
END
