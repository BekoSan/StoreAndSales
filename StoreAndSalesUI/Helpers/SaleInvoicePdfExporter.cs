using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using StoreAndSalesUI.Reports;
using StoreAndSalesUI.ViewModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace StoreAndSalesUI.Helpers
{
    /// <summary>
    /// حالة التقدم أثناء تصدير الفواتير
    /// </summary>
    public class SaleExportProgress
    {
        public int Current { get; set; }
        public int Total { get; set; }
        public string CurrentFileName { get; set; }
    }

    /// <summary>
    /// نتيجة عملية التصدير
    /// </summary>
    public class SaleExportResult
    {
        public int Total { get; set; }
        public int Succeeded { get; set; }
        public bool WasCancelled { get; set; }
        public string OutputFolder { get; set; }
        public TimeSpan Elapsed { get; set; }
        public List<string> Errors { get; private set; }

        public SaleExportResult()
        {
            Errors = new List<string>();
        }

        public int Failed { get { return Errors.Count; } }
    }

    /// <summary>
    /// يصدّر تقرير SaleReport لكل فاتورة في قائمة الفواتير إلى ملف PDF مستقل.
    /// يتم تحميل البيانات من قاعدة البيانات مرة واحدة فقط، ويعاد استخدام نفس نسخة
    /// التقرير لكل الفواتير لتفادي خطأ "maximum report processing jobs limit".
    /// </summary>
    public static class SaleInvoicePdfExporter
    {
        private const int SqlCommandTimeoutSeconds = 300;
        private const int IdChunkSize = 1000;
        private const int MaxFullPathLength = 245;

        /// <summary>
        /// يجب استدعاؤها من خيط STA (راجع ExportSalesPdfProgressForm).
        /// </summary>
        public static SaleExportResult ExportToFolder(
            IList<SaleView> sales,
            string outputFolder,
            IProgress<SaleExportProgress> progress,
            CancellationToken token)
        {
            if (sales == null) throw new ArgumentNullException("sales");
            if (string.IsNullOrWhiteSpace(outputFolder)) throw new ArgumentException("مجلد الحفظ غير محدد", "outputFolder");

            SaleExportResult result = new SaleExportResult
            {
                Total = sales.Count,
                OutputFolder = outputFolder
            };

            Stopwatch watch = Stopwatch.StartNew();

            if (sales.Count == 0)
            {
                watch.Stop();
                result.Elapsed = watch.Elapsed;
                return result;
            }

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            HashSet<string> usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<int> saleIds = sales.Select(s => s.SaleId).Distinct().ToList();

            SaleReport report = null;
            StoreDataSet dataSet = null;

            try
            {
                dataSet = LoadReportData(saleIds);

                report = new SaleReport();

                for (int i = 0; i < sales.Count; i++)
                {
                    if (token.IsCancellationRequested)
                    {
                        result.WasCancelled = true;
                        break;
                    }

                    SaleView sale = sales[i];
                    string fileName = BuildUniqueFileName(sale, usedNames);
                    string fullPath = BuildFullPath(outputFolder, fileName);

                    if (progress != null)
                    {
                        progress.Report(new SaleExportProgress
                        {
                            Current = i + 1,
                            Total = sales.Count,
                            CurrentFileName = fileName
                        });
                    }

                    try
                    {
                        // إعادة ربط مصدر البيانات قبل كل تصدير تضمن إعادة توليد التقرير
                        // بقيمة الباراميتر الجديدة بدلاً من إعادة إخراج آخر فاتورة.
                        report.SetDataSource(dataSet);
                        report.SetParameterValue(0, sale.SaleId);
                        report.ExportToDisk(ExportFormatType.PortableDocFormat, fullPath);
                        result.Succeeded++;
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add(string.Format("فاتورة رقم {0}: {1}", sale.SaleId, ex.Message));
                    }
                }
            }
            finally
            {
                if (report != null)
                {
                    try { report.Close(); } catch { }
                    try { report.Dispose(); } catch { }
                }

                if (dataSet != null)
                {
                    try { dataSet.Dispose(); } catch { }
                }

                watch.Stop();
                result.Elapsed = watch.Elapsed;
            }

            return result;
        }

        #region Private Methods

        /// <summary>
        /// نفس الجداول التي يستخدمها ShowReportForm.FillReport، لكن جدولا Sale و SaleDetail
        /// محمّلان فقط للفواتير المطلوبة بدل تحميل الجدول كاملاً.
        /// </summary>
        internal static StoreDataSet LoadReportData(List<int> saleIds)
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings[UsefulMethods.ConnectionStringName()].ConnectionString;

            StoreDataSet dataSet = new StoreDataSet();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                foreach (List<int> chunk in Chunk(saleIds, IdChunkSize))
                {
                    string idList = string.Join(",", chunk);

                    Fill(dataSet, connection, "Select * From Sale Where Id In (" + idList + ")", "Sale");
                    Fill(dataSet, connection, "Select * From SaleDetail Where SaleId In (" + idList + ")", "SaleDetail");
                }

                Fill(dataSet, connection, "Select * From Customer", "Customer");
                Fill(dataSet, connection, "Select * From Item", "Item");
                Fill(dataSet, connection, "Select * From Unit", "Unit");
            }

            return dataSet;
        }

        private static void Fill(StoreDataSet dataSet, SqlConnection connection, string query, string tableName)
        {
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                adapter.SelectCommand.CommandTimeout = SqlCommandTimeoutSeconds;
                adapter.Fill(dataSet, tableName);
            }
        }

        private static IEnumerable<List<int>> Chunk(List<int> source, int size)
        {
            for (int i = 0; i < source.Count; i += size)
                yield return source.GetRange(i, Math.Min(size, source.Count - i));
        }

        private static string BuildUniqueFileName(SaleView sale, HashSet<string> usedNames)
        {
            string kind = sale.IsReturn ? "مرتجع" : "فاتورة";
            string customer = Sanitize(sale.CustomerName);

            if (customer.Length > 40)
                customer = customer.Substring(0, 40).Trim();

            string baseName = string.Format("{0}-{1}-{2}", kind, sale.SaleId, sale.SaleDate.ToString("yyyy-MM-dd"));

            if (customer.Length > 0)
                baseName += "-" + customer;

            string name = baseName + ".pdf";
            int counter = 2;

            while (usedNames.Contains(name))
            {
                name = string.Format("{0} ({1}).pdf", baseName, counter);
                counter++;
            }

            usedNames.Add(name);
            return name;
        }

        private static string BuildFullPath(string folder, string fileName)
        {
            string fullPath = Path.Combine(folder, fileName);

            if (fullPath.Length <= MaxFullPathLength)
                return fullPath;

            // مسار طويل جداً: نختصر اسم الملف مع الحفاظ على الامتداد
            int allowed = MaxFullPathLength - folder.Length - 1 - 4;
            if (allowed < 8) allowed = 8;

            string shortName = Path.GetFileNameWithoutExtension(fileName);
            if (shortName.Length > allowed)
                shortName = shortName.Substring(0, allowed);

            return Path.Combine(folder, shortName.Trim() + ".pdf");
        }

        private static string Sanitize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            char[] invalidChars = Path.GetInvalidFileNameChars();
            StringBuilder builder = new StringBuilder(value.Length);

            foreach (char character in value.Trim())
                builder.Append(invalidChars.Contains(character) ? '_' : character);

            return builder.ToString().Trim().TrimEnd('.');
        }

        #endregion
    }
}
