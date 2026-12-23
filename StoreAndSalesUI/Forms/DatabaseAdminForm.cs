using StoreAndSalesUI.Helpers;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    public partial class DatabaseAdminForm : Form
    {
        public DatabaseAdminForm()
        {
            InitializeComponent();
        }

        private async void backupButton_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "حدد مكان حفظ النسخة الاحتياطية";
                sfd.Filter = "Backup Files (*.bak)|*.bak";
                sfd.InitialDirectory = DatabaseBackupService.BackupFolder;
                sfd.FileName = "StoreAndSales_" + DateTime.Now.ToString("yyyy-MM-dd_HHmm") + ".bak";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                string path = sfd.FileName;
                try
                {
                    Enabled = false; UseWaitCursor = true;
                    await Task.Run(() => DatabaseBackupService.Backup(path));
                    MessageBox.Show("تمت النسخة الاحتياطية وتم التحقق من سلامتها", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    UsefulMethods.LogException(ex);
                    MessageBox.Show("فشل النسخ الاحتياطي:\n" + ex.Message, "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally { Enabled = true; UseWaitCursor = false; }
            }
        }

        private async void restoreButton_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "اختيار ملف النسخة الاحتياطية";
                ofd.Filter = "Backup Files (*.bak)|*.bak";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                if (MessageBox.Show(
                    "ستُستبدل كل البيانات الحالية ببيانات هذه النسخة، وسيُغلق البرنامج ويُعاد تشغيله.\nيُؤخذ نسخة أمان تلقائياً قبل الاستعادة. المتابعة؟",
                    "تأكيد الاستعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                string path = ofd.FileName;
                try
                {
                    Enabled = false; UseWaitCursor = true;
                    string safety = await Task.Run(() => DatabaseBackupService.Restore(path));
                    MessageBox.Show("تمت الاستعادة بنجاح.\nنسخة الأمان السابقة:\n" + safety, "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Restart();
                }
                catch (Exception ex)
                {
                    UsefulMethods.LogException(ex);
                    MessageBox.Show("فشلت الاستعادة:\n" + ex.Message +
                        "\nإن ظهرت القاعدة تالفة فاستعدها من آخر ملف PreRestore في مجلد Backups.",
                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally { Enabled = true; UseWaitCursor = false; }
            }
        }
    }
}
