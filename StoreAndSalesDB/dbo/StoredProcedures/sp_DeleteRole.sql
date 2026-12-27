CREATE PROCEDURE [dbo].[sp_DeleteRole]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id = 1
        THROW 52013, N'دور المدير لا يُحذف.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Users WHERE RoleId = @Id)
        THROW 52012, N'لا يمكن حذف دور مرتبط بمستخدمين. انقلهم إلى دور آخر أولاً.', 1;

    DELETE dbo.UserRoles WHERE Id = @Id;   -- صلاحيات الدور تُحذف تلقائياً (CASCADE)
END
