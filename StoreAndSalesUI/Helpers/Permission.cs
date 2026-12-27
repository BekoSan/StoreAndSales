using System.Collections.Generic;

namespace StoreAndSalesUI.Helpers
{
    /// <summary>
    /// مفاتيح الصلاحيات. القيم نفسها مخزنة في جدول RolePermissions وتُفحص داخل الإجراءات المخزنة،
    /// فلا تغيّر نصاً منها دون تغيير القاعدة.
    /// المدير (الدور 1) يملك كل شيء، وإدارة المستخدمين والأدوار والنسخ الاحتياطي للمدير فقط.
    /// </summary>
    public static class Permission
    {
        public const string Sales = "Sales";
        public const string SaleReturns = "SaleReturns";
        public const string Purchases = "Purchases";
        public const string Customers = "Customers";
        public const string Suppliers = "Suppliers";
        public const string Items = "Items";
        public const string Units = "Units";
        public const string StoreView = "StoreView";
        public const string Stores = "Stores";
        public const string StoreTransfer = "StoreTransfer";
        public const string Vouchers = "Vouchers";
        public const string Treasury = "Treasury";
        public const string UserLogs = "UserLogs";
        public const string DeleteRecords = "DeleteRecords";

        public sealed class Info
        {
            public string Key { get; set; }
            public string Label { get; set; }
        }

        // الصلاحيات التي يمكن منحها لدور غير المدير (ترتيب العرض في شاشة الأدوار)
        public static readonly List<Info> Grantable = new List<Info>
        {
            new Info { Key = Sales, Label = "البيع" },
            new Info { Key = SaleReturns, Label = "مرتجعات البيع" },
            new Info { Key = Purchases, Label = "المشتريات" },
            new Info { Key = Customers, Label = "العملاء" },
            new Info { Key = Suppliers, Label = "الموردين" },
            new Info { Key = Items, Label = "الأصناف" },
            new Info { Key = Units, Label = "الوحدات" },
            new Info { Key = StoreView, Label = "عرض المخزن" },
            new Info { Key = Stores, Label = "المخازن" },
            new Info { Key = StoreTransfer, Label = "الترحيل بين المخازن" },
            new Info { Key = Vouchers, Label = "السندات (استلام ودفع)" },
            new Info { Key = Treasury, Label = "الخزينة" },
            new Info { Key = UserLogs, Label = "سجل المستخدمين" },
            new Info { Key = DeleteRecords, Label = "حذف الأصناف والعملاء والموردين" },
        };
    }
}
