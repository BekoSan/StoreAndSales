using FastReport;
using FastReport.Export.Html;
using StoreAndSalesLibrary.Reports;
using System;
using System.Configuration;
using System.Data;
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

        /// <summary>يبني فاتورة واحدة ويكتبها ملف HTML. يعيد مسار الملف</summary>
        public static string RenderHtml(DataSet ds, int saleId, string outputPath)
        {
            SaleInvoiceModel model = SaleInvoiceMapper.Map(ds, saleId, LoadShopInfo());

            using (var report = new Report())
            {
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

                using (var export = new HTMLExport())
                {
                    export.EmbedPictures = true;
                    export.SinglePage = true;
                    export.SubFolder = false;
                    export.Navigator = false;
                    report.Export(export, outputPath);
                }
            }
            return outputPath;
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
