using FastReport;
using FastReport.Export.Html;
using StoreAndSalesLibrary.Reports;
using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace StoreAndSalesUI.Helpers
{
    public static class SaleInvoiceRenderer
    {
        private const string TemplateResource = "StoreAndSalesUI.Reports.SaleInvoice.frx";

        /// <summary>بيانات المحل من App.config (ShopTitle و ShopAddress و ShopPhones) مع قيم افتراضية</summary>
        public static ShopInfo LoadShopInfo()
        {
            return new ShopInfo
            {
                Title = Setting("ShopTitle", "نظام هاتسوومي للمبيعات"),
                Address = Setting("ShopAddress", ""),
                Phones = Setting("ShopPhones", "")
            };
        }

        /// <summary>يكتب الفاتورة ملف HTML ويعيد مساره (للعرض والطباعة من المتصفح)</summary>
        public static string RenderHtml(DataSet ds, int saleId, string outputPath)
        {
            using (Report report = BuildPrepared(ds, saleId))
            using (var export = new HTMLExport())
            {
                export.EmbedPictures = true;
                export.SinglePage = true;
                export.SubFolder = false;
                export.Navigator = false;
                report.Export(export, outputPath);
            }
            return outputPath;
        }

        /// <summary>
        /// يكتب الفاتورة ملف PDF: تُصدَّر HTML إلى ملف مؤقت ثم يطبعها Edge أو Chrome
        /// بوضع headless (FastReport.OpenSource لا يحتوي مُصدِّر PDF).
        /// </summary>
        public static string RenderPdf(DataSet ds, int saleId, string outputPath)
        {
            string browser = FindChromiumBrowser();
            if (browser == null)
                throw new InvalidOperationException(
                    "تعذّر إنشاء PDF: لم يُعثر على Microsoft Edge أو Google Chrome على الجهاز.");

            string workFolder = Path.Combine(Path.GetTempPath(), "StoreAndSalesPdf");
            Directory.CreateDirectory(workFolder);
            string htmlPath = Path.Combine(workFolder, Guid.NewGuid().ToString("N") + ".html");

            try
            {
                RenderHtml(ds, saleId, htmlPath);

                // ملف قديم بنفس الاسم يجعل فشل الطباعة يبدو نجاحاً
                if (File.Exists(outputPath))
                    File.Delete(outputPath);

                // user-data-dir مستقل: بدونه قد يسلّم المتصفح المفتوح أصلاً الأمر ويخرج دون طباعة
                var startInfo = new ProcessStartInfo
                {
                    FileName = browser,
                    Arguments = "--headless --disable-gpu --no-pdf-header-footer" +
                                " --user-data-dir=\"" + Path.Combine(workFolder, "profile") + "\"" +
                                " --print-to-pdf=\"" + outputPath + "\"" +
                                " \"" + new Uri(htmlPath).AbsoluteUri + "\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(startInfo))
                {
                    if (!process.WaitForExit(60000))
                    {
                        try { process.Kill(); } catch { }
                        throw new InvalidOperationException("انتهت مهلة إنشاء PDF للفاتورة رقم " + saleId + ".");
                    }
                }

                if (!File.Exists(outputPath))
                    throw new InvalidOperationException("لم يُنشأ ملف PDF للفاتورة رقم " + saleId + ".");
            }
            finally
            {
                try { File.Delete(htmlPath); } catch { }
            }

            return outputPath;
        }

        private static string FindChromiumBrowser()
        {
            string x86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string x64 = Environment.GetEnvironmentVariable("ProgramW6432")
                         ?? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            string[] candidates =
            {
                Path.Combine(x86, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(x64, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(x64, @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(x86, @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(local, @"Google\Chrome\Application\chrome.exe")
            };

            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate)) return candidate;
            }
            return null;
        }

        private static Report BuildPrepared(DataSet ds, int saleId)
        {
            SaleInvoiceModel model = SaleInvoiceMapper.Map(ds, saleId, LoadShopInfo());

            var report = new Report();
            report.Load(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(LoadTemplate())));
            report.RegisterData(model.ToLinesTable(), "Lines");
            report.GetDataSource("Lines").Enabled = true;

            report.SetParameterValue("ShopTitle", model.Shop.Title);
            report.SetParameterValue("ShopAddress", model.Shop.Address);
            report.SetParameterValue("ShopPhones", model.Shop.Phones);
            report.SetParameterValue("InvoiceNo", model.InvoiceNo);
            report.SetParameterValue("InvoiceDate", model.InvoiceDate);
            report.SetParameterValue("CustomerName", model.CustomerName);
            report.SetParameterValue("Subtotal", model.Subtotal);
            report.SetParameterValue("Paid", model.Paid);

            report.Prepare();
            return report;
        }

        private static string LoadTemplate()
        {
            Assembly assembly = typeof(SaleInvoiceRenderer).Assembly;
            using (Stream stream = assembly.GetManifestResourceStream(TemplateResource))
            {
                if (stream == null)
                    throw new InvalidOperationException("قالب الفاتورة SaleInvoice.frx غير مضمّن في البرنامج.");
                using (var reader = new StreamReader(stream, System.Text.Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        private static string Setting(string key, string fallback)
        {
            string value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
    }
}
