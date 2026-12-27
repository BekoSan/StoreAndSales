using StoreAndSalesLibrary.DataAccess;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StoreAndSalesUI.Helpers
{
    /// <summary>جلسة المستخدم الحالي وصلاحياته. تُبدأ عند تسجيل الدخول وتنتهي عند الخروج.</summary>
    public static class UserSession
    {
        public const int AdminRoleId = 1;

        private static HashSet<string> _permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static int UserId { get; private set; }
        public static int RoleId { get; private set; }
        public static bool IsAdmin { get { return RoleId == AdminRoleId; } }

        public static void Start(int userId, int roleId)
        {
            // التحميل أولاً: إن فشل لا تبقى جلسة نصف مبنية
            var loaded = new HashSet<string>(new RoleData().GetPermissions(roleId), StringComparer.OrdinalIgnoreCase);
            UserId = userId;
            RoleId = roleId;
            _permissions = loaded;
        }

        public static void End()
        {
            UserId = 0;
            RoleId = 0;
            _permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        public static bool Can(string permission)
        {
            return IsAdmin || (permission != null && _permissions.Contains(permission));
        }

        // permission = null يعني: للمدير فقط
        public static bool CanOpen(string permission)
        {
            return permission == null ? IsAdmin : Can(permission);
        }

        public static bool Require(string permission)
        {
            if (CanOpen(permission)) return true;

            MessageBox.Show("ليس لديك صلاحية لتنفيذ هذه العملية.", "الصلاحيات",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        public static bool RequireAdmin()
        {
            return Require(null);
        }
    }
}
