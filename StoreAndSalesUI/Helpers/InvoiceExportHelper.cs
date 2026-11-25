using CrystalDecisions.Shared;
using StoreAndSalesUI.Properties;
using StoreAndSalesUI.Reports;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace StoreAndSalesUI.Helpers
{
    public static class InvoiceExportHelper
    {
        // يصدّر فاتورة المبيعات إلى: <المجلد الرئيسي>\<رقم العميل>_<اسم العميل>\<رقم الفاتورة>_<التاريخ>.pdf
        // يمكن استدعاؤه من خيط خلفي. المجلد الرئيسي يُجلب أولاً من الواجهة عبر GetRootPath.
        public static string ExportSaleInvoice(string rootPath, int saleId, int customerId, string customerName)
        {
            string customerFolder = Path.Combine(rootPath, CleanName(customerId + "_" + customerName));
            Directory.CreateDirectory(customerFolder);

            string connectionString = ConfigurationManager.ConnectionStrings[UsefulMethods.ConnectionStringName()].ConnectionString;

            SaleReport report = new SaleReport();
            try
            {
                string filePath;

                using (SqlConnection con = new SqlConnection(connectionString))
                using (StoreDataSet ds = new StoreDataSet())
                {
                    Fill(ds, con, "Select * From Sale Where Id = @SaleId", "Sale", saleId);
                    Fill(ds, con, "Select * From SaleDetail Where SaleId = @SaleId", "SaleDetail", saleId);
                    Fill(ds, con, "Select * From Customer Where Id = (Select CustomerId From Sale Where Id = @SaleId)", "Customer", saleId);
                    Fill(ds, con, "Select * From Item Where Id In (Select ItemId From SaleDetail Where SaleId = @SaleId)", "Item", saleId);
                    Fill(ds, con, "Select * From Unit Where Id In (Select UnitId From SaleDetail Where SaleId = @SaleId)", "Unit", saleId);

                    DateTime saleDate = DateTime.Now;
                    if (ds.Tables["Sale"].Rows.Count > 0)
                        saleDate = Convert.ToDateTime(ds.Tables["Sale"].Rows[0]["SaleDate"]);

                    filePath = Path.Combine(customerFolder, saleId + "_" + saleDate.ToString("yyyy-MM-dd") + ".pdf");

                    report.SetDataSource(ds);
                    report.SetParameterValue(0, saleId);
                    report.ExportToDisk(ExportFormatType.PortableDocFormat, filePath);
                }

                return filePath;
            }
            finally
            {
                report.Close();
                report.Dispose();
            }
        }

        private static void Fill(DataSet ds, SqlConnection con, string query, string tableName, int saleId)
        {
            using (SqlDataAdapter da = new SqlDataAdapter(query, con))
            {
                da.SelectCommand.Parameters.AddWithValue("@SaleId", saleId);
                da.Fill(ds, tableName);
            }
        }

        // يجب استدعاؤه من خيط الواجهة لأنه قد يفتح نافذة اختيار المجلد. يرجع null إذا أُلغي الاختيار.
        public static string GetRootPath()
        {
            string path = Settings.Default.InvoicesRootPath;

            if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
                return path;

            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "اختر المجلد الرئيسي لحفظ فواتير العملاء";
                if (dialog.ShowDialog() != DialogResult.OK) return null;

                Settings.Default.InvoicesRootPath = dialog.SelectedPath;
                Settings.Default.Save();
                return dialog.SelectedPath;
            }
        }

        private static string CleanName(string name)
        {
            StringBuilder sb = new StringBuilder(name.Trim());
            foreach (char c in Path.GetInvalidFileNameChars())
                sb.Replace(c, '_');
            return sb.ToString().TrimEnd('.', ' ');
        }
    }
}
