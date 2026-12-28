/* أنواع الجداول التي تستخدمها إجراءات الحفظ (TVP) */
IF TYPE_ID(N'dbo.SaleDetailType') IS NULL
    CREATE TYPE dbo.SaleDetailType AS TABLE
    (ItemId INT NOT NULL, UnitId INT NOT NULL, Quantity INT NOT NULL, Price MONEY NOT NULL);
GO
IF TYPE_ID(N'dbo.PurchaseDetailType') IS NULL
    CREATE TYPE dbo.PurchaseDetailType AS TABLE
    (ItemId INT NOT NULL, UnitId INT NOT NULL, Quantity INT NOT NULL, Price MONEY NOT NULL);
GO
IF TYPE_ID(N'dbo.PermissionListType') IS NULL
    CREATE TYPE dbo.PermissionListType AS TABLE
    (Permission NVARCHAR(50) NOT NULL);
GO
