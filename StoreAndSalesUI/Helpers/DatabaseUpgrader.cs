using StoreAndSalesLibrary.Internal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace StoreAndSalesUI.Helpers
{
    /// <summary>
    /// يرقّي قاعدة البيانات عند بدء التشغيل: سكربتات ترحيل مرقمة للجداول (Database/Migrations)
    /// + إعادة تطبيق الإجراءات والدوال والعروض من ملفات مشروع القاعدة (CREATE OR ALTER).
    /// كل شيء في معاملة واحدة بعد نسخة احتياطية، وما طُبّق يُسجَّل في SchemaVersion.
    /// </summary>
    public static class DatabaseUpgrader
    {
        private const string MigrationPrefix = "StoreAndSalesDb.Migrations.";
        private const string RepeatablePrefix = "StoreAndSalesDb.Repeatable.";
        private const string RepeatableRow = "R:objects";
        private const int KeepBackups = 3;

        // الجداول التي يجب أن توجد ليكون الترقي ممكناً (الخط الأساسي)
        private static readonly string[] RequiredTables =
        {
            "Item", "ItemUnit", "Unit", "Sale", "SaleDetail", "Purchase", "PurchaseDetail", "Voucher",
            "Customer", "Supplier", "Users", "UserRoles", "Store", "StoreTransfer", "StoreTransferDetail",
            "CashMove", "UserLog"
        };

        private static readonly Regex GoLine = new Regex(@"^[ \t]*GO[ \t]*(?:--.*)?\r?$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase);

        private static readonly Regex SqlComments = new Regex(@"/\*.*?\*/|--[^\r\n]*", RegexOptions.Singleline);

        private static readonly Regex CreateObject = new Regex(@"\bCREATE\s+(PROCEDURE|PROC|FUNCTION|VIEW)\b",
            RegexOptions.IgnoreCase);

        private sealed class Script
        {
            public string Name;
            public string Sql;
        }

        /// <summary>يعيد true إن كانت القاعدة محدّثة (أو تحدّثت الآن)، وfalse إن فشلت الترقية (بعد إظهار رسالة).</summary>
        public static bool EnsureUpToDate()
        {
            string backupPath = null;
            try
            {
                Run(path => backupPath = path);
                return true;
            }
            catch (Exception ex)
            {
                UsefulMethods.LogException(ex);

                string message = VersionMismatchMessage(ex);
                if (message == null)
                {
                    message = "تعذّر تحديث قاعدة البيانات، وتم التراجع عن كل التغييرات (بياناتك لم تتأثر).\n\n" + ex.Message;
                    if (backupPath != null)
                        message += "\n\nنسخة احتياطية أُخذت قبل المحاولة:\n" + backupPath;
                    message += "\n\nسيُغلق البرنامج. تواصل مع الدعم الفني وأرسل ملف log.txt.";
                }

                MessageBox.Show(message, "تحديث قاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static readonly Regex DbVersionError = new Regex(
            @"version (\d+)\. This server supports version (\d+)", RegexOptions.IgnoreCase);

        private static string SqlServerName(int internalVersion)
        {
            switch (internalVersion)
            {
                case 706: return "SQL Server 2012";
                case 782: return "SQL Server 2014";
                case 852: return "SQL Server 2016";
                case 869: return "SQL Server 2017";
                case 904: return "SQL Server 2019";
                case 957: return "SQL Server 2022";
                default: return "إصدار داخلي " + internalVersion;
            }
        }

        // الخطأ 948: ملف القاعدة أنشئ بمحرّك أحدث من المحرّك الذي يحاول فتحه (لا تراجع للأقدم).
        // لم يبدأ أي تغيير هنا، لذلك لا نقول إننا "تراجعنا" عن شيء.
        private static string VersionMismatchMessage(Exception ex)
        {
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                var sql = e as SqlException;
                if (sql == null) continue;

                foreach (SqlError error in sql.Errors)
                {
                    if (error.Number != 948) continue;

                    string details = "";
                    Match m = DbVersionError.Match(error.Message ?? "");
                    if (m.Success)
                    {
                        int fileVersion = int.Parse(m.Groups[1].Value);
                        int serverVersion = int.Parse(m.Groups[2].Value);
                        details = "\n\nملف القاعدة أُنشئ بمحرّك: " + SqlServerName(fileVersion) +
                                  "\nالمحرّك المثبّت يفتح حتى: " + SqlServerName(serverVersion);
                    }

                    return "ملف قاعدة البيانات أحدث من محرّك SQL Server LocalDB على هذا الجهاز، فلا يمكن فتحه." + details +
                           "\n\nلم يتغيّر شيء في بياناتك." +
                           "\n\nالحل: أنشئ ملف القاعدة بمحرّك أقدم أو بنفس إصدار محرّك العميل، أو غيّر اسم النسخة (Server=) في ملف StoreAndSalesApp.exe.config إلى نسخة LocalDB أحدث." +
                           "\n\nسيُغلق البرنامج.";
                }
            }
            return null;
        }

        private static void Run(Action<string> onBackup)
        {
            string connectionString = ConfigurationManager.ConnectionStrings[ConnectionSettings.Name].ConnectionString;

            List<Script> migrations = LoadScripts(MigrationPrefix);
            List<Script> repeatables = LoadScripts(RepeatablePrefix);
            string repeatableChecksum = Checksum(repeatables);

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                CheckServerVersion(conn);
                CheckBaseline(conn);

                string storedChecksum;
                HashSet<string> applied = ReadApplied(conn, null, out storedChecksum);
                bool anyPending = migrations.Any(m => !applied.Contains(m.Name)) || storedChecksum != repeatableChecksum;
                if (!anyPending) return;

                using (var splash = new UpgradeSplash())
                {
                    splash.Show();
                    splash.Refresh();
                    Application.DoEvents();

                    // نسخة احتياطية قبل أي تغيير. إن فشلت لا نكمل
                    string backupPath = Path.Combine(DatabaseBackupService.BackupFolder,
                        "PreUpgrade_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
                    try
                    {
                        DatabaseBackupService.Backup(backupPath);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException("تعذّر أخذ نسخة احتياطية قبل الترقية: " + ex.Message, ex);
                    }
                    onBackup(backupPath);

                    Apply(conn, migrations, repeatables, repeatableChecksum);
                    PruneBackups();
                }
            }
        }

        private static void Apply(SqlConnection conn, List<Script> migrations, List<Script> repeatables, string repeatableChecksum)
        {
            string current = "بدء الترقية";
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                try
                {
                    // قفل يمنع نسختين من البرنامج من الترقية معاً
                    Execute(conn, tx, @"DECLARE @r INT;
EXEC @r = sp_getapplock @Resource = N'StoreAndSales.Upgrade', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 60000;
IF @r < 0 THROW 53000, N'تعذّر الحصول على قفل الترقية، ربما نسخة أخرى من البرنامج تقوم بها الآن.', 1;");

                    Execute(conn, tx, @"IF OBJECT_ID(N'dbo.SchemaVersion', N'U') IS NULL
CREATE TABLE dbo.SchemaVersion
(
    Id INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    ScriptName NVARCHAR(200) NOT NULL,
    Checksum NVARCHAR(64) NULL,
    AppliedOn DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    AppVersion NVARCHAR(50) NULL,
    CONSTRAINT UQ_SchemaVersion_ScriptName UNIQUE (ScriptName)
);");

                    // إعادة القراءة داخل القفل: قد تكون نسخة أخرى أنهت الترقية قبلنا
                    string storedChecksum;
                    HashSet<string> applied = ReadApplied(conn, tx, out storedChecksum);
                    string appVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();

                    foreach (Script migration in migrations.Where(m => !applied.Contains(m.Name)))
                    {
                        current = "ترحيل " + migration.Name;
                        RunBatches(conn, tx, migration.Sql, false);
                        using (var cmd = new SqlCommand("INSERT dbo.SchemaVersion (ScriptName, AppVersion) VALUES (@n, @v)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@n", migration.Name);
                            cmd.Parameters.AddWithValue("@v", appVersion);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    if (storedChecksum != repeatableChecksum)
                    {
                        foreach (Script script in repeatables)
                        {
                            current = "كائن " + script.Name;
                            RunBatches(conn, tx, script.Sql, true);
                        }

                        current = "تسجيل الإصدار";
                        using (var cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.SchemaVersion WHERE ScriptName = @n)
    UPDATE dbo.SchemaVersion SET Checksum = @c, AppliedOn = SYSDATETIME(), AppVersion = @v WHERE ScriptName = @n
ELSE
    INSERT dbo.SchemaVersion (ScriptName, Checksum, AppVersion) VALUES (@n, @c, @v)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@n", RepeatableRow);
                            cmd.Parameters.AddWithValue("@c", repeatableChecksum);
                            cmd.Parameters.AddWithValue("@v", appVersion);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }
                catch (Exception ex)
                {
                    try { tx.Rollback(); } catch { /* المعاملة قد تكون أُنهيت تلقائياً */ }
                    throw new InvalidOperationException("فشل تنفيذ: " + current + "\n" + ex.Message, ex);
                }
            }
        }

        private static void RunBatches(SqlConnection conn, SqlTransaction tx, string sql, bool repeatable)
        {
            foreach (string rawBatch in GoLine.Split(sql))
            {
                // دفعة فارغة أو تعليقات فقط: لا شيء لتنفيذه
                if (string.IsNullOrWhiteSpace(SqlComments.Replace(rawBatch, ""))) continue;

                string batch = repeatable ? CreateObject.Replace(rawBatch, "CREATE OR ALTER $1", 1) : rawBatch;
                Execute(conn, tx, batch);
            }
        }

        private static void Execute(SqlConnection conn, SqlTransaction tx, string sql)
        {
            using (var cmd = new SqlCommand(sql, conn, tx) { CommandTimeout = 0 })
            {
                cmd.ExecuteNonQuery();
            }
        }

        // يقرأ ما طُبّق ومجموع التحقق للكائنات. إن لم يوجد الجدول بعد يعيد مجموعة فارغة
        private static HashSet<string> ReadApplied(SqlConnection conn, SqlTransaction tx, out string repeatableChecksum)
        {
            var applied = new HashSet<string>(StringComparer.Ordinal);
            repeatableChecksum = null;

            using (var exists = new SqlCommand("SELECT CASE WHEN OBJECT_ID(N'dbo.SchemaVersion', N'U') IS NULL THEN 0 ELSE 1 END", conn, tx))
            {
                if ((int)exists.ExecuteScalar() == 0) return applied;
            }

            using (var cmd = new SqlCommand("SELECT ScriptName, Checksum FROM dbo.SchemaVersion", conn, tx))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string name = reader.GetString(0);
                    if (name == RepeatableRow)
                        repeatableChecksum = reader.IsDBNull(1) ? null : reader.GetString(1);
                    else
                        applied.Add(name);
                }
            }
            return applied;
        }

        private static void CheckServerVersion(SqlConnection conn)
        {
            using (var cmd = new SqlCommand("SELECT CAST(PARSENAME(CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(32)), 4) AS INT)", conn))
            {
                int major = (int)cmd.ExecuteScalar();
                if (major < 13)
                    throw new InvalidOperationException("إصدار SQL Server قديم (مطلوب 2016 أو أحدث) لترقية قاعدة البيانات.");
            }
        }

        private static void CheckBaseline(SqlConnection conn)
        {
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = new SqlCommand("SELECT name FROM sys.tables", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read()) existing.Add(reader.GetString(0));
            }

            string[] missing = RequiredTables.Where(t => !existing.Contains(t)).ToArray();
            if (missing.Length > 0)
                throw new InvalidOperationException("قاعدة البيانات أقدم من أن تُرقّى تلقائياً. الجداول الناقصة: " + string.Join("، ", missing));
        }

        private static List<Script> LoadScripts(string prefix)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            var scripts = new List<Script>();

            foreach (string resource in assembly.GetManifestResourceNames()
                         .Where(n => n.StartsWith(prefix, StringComparison.Ordinal))
                         .OrderBy(n => n, StringComparer.Ordinal))
            {
                using (Stream stream = assembly.GetManifestResourceStream(resource))
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    scripts.Add(new Script { Name = resource.Substring(prefix.Length), Sql = reader.ReadToEnd() });
                }
            }
            return scripts;
        }

        // مجموع تحقق ثابت على الأجهزة (يُوحَّد شكل نهاية السطر)
        private static string Checksum(List<Script> scripts)
        {
            var text = new StringBuilder();
            foreach (Script script in scripts)
            {
                text.Append(script.Name).Append('\n').Append(script.Sql.Replace("\r\n", "\n")).Append('\n');
            }

            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString()));
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }

        private static void PruneBackups()
        {
            try
            {
                foreach (FileInfo old in new DirectoryInfo(DatabaseBackupService.BackupFolder)
                             .GetFiles("PreUpgrade_*.bak")
                             .OrderByDescending(f => f.Name)
                             .Skip(KeepBackups))
                {
                    old.Delete();
                }
            }
            catch
            {
                // تنظيف النسخ القديمة ثانوي ولا يجب أن يوقف التشغيل
            }
        }

        private sealed class UpgradeSplash : Form
        {
            public UpgradeSplash()
            {
                FormBorderStyle = FormBorderStyle.None;
                StartPosition = FormStartPosition.CenterScreen;
                Size = new Size(440, 90);
                BackColor = Color.White;
                RightToLeft = RightToLeft.Yes;
                TopMost = true;
                ShowInTaskbar = false;

                Controls.Add(new Label
                {
                    Text = "جاري تحديث قاعدة البيانات، يرجى الانتظار وعدم إغلاق البرنامج...",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Arial", 12F, FontStyle.Bold)
                });
            }
        }
    }
}
