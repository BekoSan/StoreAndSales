/* صلاحيات الأدوار */
IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RolePermissions
    (
        RoleId INT NOT NULL,
        Permission NVARCHAR(50) NOT NULL,
        CONSTRAINT PK_RolePermissions PRIMARY KEY CLUSTERED (RoleId, Permission),
        CONSTRAINT FK_RolePermissions_UserRoles FOREIGN KEY (RoleId) REFERENCES dbo.UserRoles(Id) ON DELETE CASCADE
    );
END
GO
/* بذور تحافظ على سلوك النسخ السابقة (الدور 1 مدير ضمنياً):
   الدور 2 = البيع والمرتجع والعملاء والأصناف والسندات ، الدور 3 = المشتريات.
   تُنفَّذ مرة واحدة فقط لأن الترحيل لا يتكرر. */
IF NOT EXISTS (SELECT 1 FROM dbo.RolePermissions)
BEGIN
    INSERT dbo.RolePermissions (RoleId, Permission)
    SELECT r.Id, p.Permission
    FROM dbo.UserRoles r
    INNER JOIN (VALUES
        (2, N'Sales'), (2, N'SaleReturns'), (2, N'Customers'), (2, N'Items'), (2, N'Vouchers'),
        (3, N'Purchases')
    ) AS p (RoleId, Permission) ON p.RoleId = r.Id;
END
GO
