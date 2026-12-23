using StoreAndSalesUI.Helpers;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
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

        #region Private Methods


        public void BackupDatabase(string backupFilePath)
        {
          
            string dbName = UsefulMethods.GetReportDBName();
            string connectionString = ConfigurationManager.ConnectionStrings[UsefulMethods.ConnectionStringName()].ConnectionString;

            string query = $@"BACKUP DATABASE [{dbName}] TO DISK = '{backupFilePath}' WITH FORMAT, MEDIANAME = 'Z_SQLServerBackups', NAME = 'Full Backup of {dbName}';";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تمت عملية النسخ الاحتياطي بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء النسخ: " + ex.Message);
                }
            }
        }

        public void RestoreDatabase(string backupFilePath, string targetFolder)
        {
            string dbName = UsefulMethods.GetReportDBName(); // اسم قاعدة البيانات داخل السيرفر
            string logicalNameMdf = "ProStoreAndSalesDB"; // الاسم المنطقي لملف البيانات
            string logicalNameLog = "ProStoreAndSalesDB_log"; // الاسم المنطقي لملف السجل

            // إنشاء المسارات الكاملة للملفات الجديدة
            string newMdfPath = Path.Combine(targetFolder, dbName + ".mdf");
            string newLdfPath = Path.Combine(targetFolder, dbName + ".ldf");

            // الاتصال بقاعدة master للقيام بالعملية
            string connectionString = $@"Data Source={UsefulMethods.GetServerName()};Initial Catalog=master;Integrated Security=True";

            string query = $@"
        ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
        RESTORE DATABASE [{dbName}] 
        FROM DISK = '{backupFilePath}' 
        WITH REPLACE,
        MOVE '{logicalNameMdf}' TO '{newMdfPath}', 
        MOVE '{logicalNameLog}' TO '{newLdfPath}';
        ALTER DATABASE [{dbName}] SET MULTI_USER;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"تم استعادة قاعدة البيانات ونقل الملفات إلى:\n{targetFolder}", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء الاستعادة: " + ex.Message);
                }
            }
        }

        #endregion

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
