using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace StoreAndSalesUI.Helpers
{
    public static class DatabaseBackupService
    {
        private class DbInfo
        {
            public string Name, DataFile, LogFile, MasterConnection;
        }

        public static string BackupFolder
        {
            get
            {
                string f = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                Directory.CreateDirectory(f);
                return f;
            }
        }

        private static string Lit(string s) { return "N'" + s.Replace("'", "''") + "'"; }
        private static string Id(string s) { return "[" + s.Replace("]", "]]") + "]"; }

        private static void Exec(string cs, string sql)
        {
            using (var conn = new SqlConnection(cs))
            using (var cmd = new SqlCommand(sql, conn) { CommandTimeout = 0 })
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // يسأل السيرفر عن اسم القاعدة الحقيقي ومسار ملفاتها
        private static DbInfo GetInfo()
        {
            string cs = ConfigurationManager
                .ConnectionStrings[UsefulMethods.ConnectionStringName()].ConnectionString;
            var info = new DbInfo();

            using (var conn = new SqlConnection(cs))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT DB_NAME()", conn))
                    info.Name = (string)cmd.ExecuteScalar();

                using (var cmd = new SqlCommand("SELECT type, physical_name FROM sys.database_files", conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        byte type = r.GetByte(0);
                        if (type == 0 && info.DataFile == null) info.DataFile = r.GetString(1);
                        else if (type == 1 && info.LogFile == null) info.LogFile = r.GetString(1);
                    }
                }
            }

            // اتصال بـ master على نفس نسخة LocalDB دون AttachDbFileName
            var b = new SqlConnectionStringBuilder(cs);
            b.Remove("AttachDbFilename");
            b.InitialCatalog = "master";
            info.MasterConnection = b.ConnectionString;
            return info;
        }

        private static void BackupCore(DbInfo info, string bakPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(bakPath));
            Exec(info.MasterConnection,
                "BACKUP DATABASE " + Id(info.Name) + " TO DISK = " + Lit(bakPath) +
                " WITH INIT, FORMAT, CHECKSUM, NAME = N'StoreAndSales Full Backup';");
            // تأكد أن الملف سليم فعلاً
            Exec(info.MasterConnection,
                "RESTORE VERIFYONLY FROM DISK = " + Lit(bakPath) + " WITH CHECKSUM;");
        }

        public static void Backup(string bakPath)
        {
            BackupCore(GetInfo(), bakPath);
        }

        // نسخة يومية تلقائية، تحتفظ بآخر keepLast نسخة
        public static void AutoBackup(int keepLast = 14)
        {
            string file = Path.Combine(BackupFolder, "Auto_" + DateTime.Now.ToString("yyyyMMdd") + ".bak");
            if (File.Exists(file)) return;
            Backup(file);
            foreach (var old in new DirectoryInfo(BackupFolder).GetFiles("Auto_*.bak")
                         .OrderByDescending(f => f.Name).Skip(keepLast))
                old.Delete();
        }

        // تعيد مسار نسخة الأمان التي أُخذت قبل الاستعادة
        public static string Restore(string bakPath)
        {
            var info = GetInfo();
            string master = info.MasterConnection;

            // 1) تحقق من الملف قبل لمس القاعدة الحالية
            Exec(master, "RESTORE VERIFYONLY FROM DISK = " + Lit(bakPath) + ";");

            // 2) الأسماء المنطقية من داخل الملف نفسه
            string dataLogical = null, logLogical = null;
            using (var conn = new SqlConnection(master))
            using (var cmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK = " + Lit(bakPath), conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string type = r["Type"].ToString();
                        if (type == "D" && dataLogical == null) dataLogical = r["LogicalName"].ToString();
                        else if (type == "L" && logLogical == null) logLogical = r["LogicalName"].ToString();
                    }
                }
            }
            if (dataLogical == null || logLogical == null)
                throw new InvalidOperationException("ملف النسخة لا يحتوي ملف بيانات وسجل صالحين");

            // 3) أغلق اتصالات التطبيق، ثم انسخ القاعدة الحالية احتياطاً
            SqlConnection.ClearAllPools();
            string safety = Path.Combine(BackupFolder,
                "PreRestore_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
            BackupCore(info, safety);

            // 4) الاستعادة فوق نفس الملفات الفعلية
            string db = Id(info.Name);
            Exec(master, "ALTER DATABASE " + db + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE;");
            try
            {
                Exec(master,
                    "RESTORE DATABASE " + db + " FROM DISK = " + Lit(bakPath) +
                    " WITH REPLACE, RECOVERY, " +
                    "MOVE " + Lit(dataLogical) + " TO " + Lit(info.DataFile) + ", " +
                    "MOVE " + Lit(logLogical) + " TO " + Lit(info.LogFile) + ";");
            }
            finally
            {
                try { Exec(master, "ALTER DATABASE " + db + " SET MULTI_USER;"); } catch { }
                SqlConnection.ClearAllPools();
            }
            return safety;
        }
    }
}
