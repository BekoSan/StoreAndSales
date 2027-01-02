using System;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    /// <summary>
    /// شكل القوائم للشاشة الرئيسية. القائمة مرسومة في المصمم (mainMenu) وتُعرض عند MainMenuStyle = "menu".
    /// كل بند يحمل اسم الزر الأصلي في Tag، والمعالج يستدعيه بـ PerformClick فتبقى الصلاحيات والمعالجات كما هي.
    /// </summary>
    public partial class DashboardForm
    {
        public static bool UseMenuStyle()
        {
            return string.Equals(ConfigurationManager.AppSettings["MainMenuStyle"], "menu", StringComparison.OrdinalIgnoreCase);
        }

        private void ApplyMainMenuStyle()
        {
            if (!UseMenuStyle()) return;

            mainMenu.Visible = true;
            // لا نخفي الأزرار: PerformClick لا ينفذ الحدث لزر مخفي (Visible = false).
            // نبعدها خارج الشاشة ونمنع التنقل إليها بلوحة المفاتيح، فتبقى فعّالة برمجياً ولا تُرى.
            foreach (Button button in Controls.OfType<Button>())
            {
                button.Location = new System.Drawing.Point(-10000, -10000);
                button.TabStop = false;
            }
        }

        private void menuItem_Click(object sender, EventArgs e)
        {
            var item = sender as ToolStripItem;
            if (item == null || item.Tag == null) return;

            Button button = Controls.Find(item.Tag.ToString(), true).OfType<Button>().FirstOrDefault();
            if (button != null) button.PerformClick();
        }

        /// <summary>يطابق تفعيل بنود القائمة مع الأزرار الأصلية (وهي تعكس الصلاحيات)</summary>
        private void SyncMainMenu()
        {
            if (mainMenu == null) return;
            foreach (ToolStripItem item in mainMenu.Items)
            {
                SyncItem(item);
            }
        }

        private void SyncItem(ToolStripItem item)
        {
            var menu = item as ToolStripMenuItem;
            if (menu != null && menu.DropDownItems.Count > 0)
            {
                foreach (ToolStripItem child in menu.DropDownItems) SyncItem(child);
                menu.Enabled = menu.DropDownItems.Cast<ToolStripItem>().Any(c => c.Enabled);
                return;
            }

            if (item.Tag == null) return;
            Button button = Controls.Find(item.Tag.ToString(), true).OfType<Button>().FirstOrDefault();
            if (button != null) item.Enabled = button.Enabled;
        }
    }
}
