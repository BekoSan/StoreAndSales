/*
  بذور الصلاحيات: تُنفَّذ مرة واحدة فقط (عندما يكون جدول RolePermissions فارغاً) وتحافظ على سلوك النسخ السابقة:
    الدور 1 = مدير (كل الصلاحيات ضمنياً، لا يحتاج صفوفاً)
    الدور 2 = البيع، مرتجعات البيع، العملاء، الأصناف، السندات (سندات العميل من شاشة العملاء)
    الدور 3 = المشتريات
  بعد ذلك يعدّلها المدير من شاشة "الأدوار والصلاحيات" ولا يمسّها النشر.
*/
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
