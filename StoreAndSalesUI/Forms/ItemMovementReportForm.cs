using FastReport;
using FastReport.Export.Html;
using StoreAndSalesUI.Helpers;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    public class ItemMovementReportForm : Form
    {
        private readonly int _itemId;
        private readonly string _itemName;
        private readonly WebBrowser _previewBrowser = new WebBrowser();
        private string _previewFilePath;

        public ItemMovementReportForm(int itemId, string itemName)
        {
            _itemId = itemId;
            _itemName = itemName ?? string.Empty;
            InitializeForm();
        }

        private void InitializeForm()
        {
            Text = "معاينة تقرير حركة الصنف";
            StartPosition = FormStartPosition.CenterParent;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            ShowIcon = false;
            MinimizeBox = false;
            Width = 1050;
            Height = 700;
            BackColor = Color.White;

            _previewBrowser.Dock = DockStyle.Fill;
            _previewBrowser.AllowWebBrowserDrop = false;
            _previewBrowser.IsWebBrowserContextMenuEnabled = true;
            _previewBrowser.WebBrowserShortcutsEnabled = true;
            Controls.Add(_previewBrowser);
            Load += ItemMovementReportForm_Load;
            FormClosed += ItemMovementReportForm_FormClosed;
        }

        private void ItemMovementReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable movements = LoadMovements();
                _previewFilePath = CreateHtmlPreview(movements);
                _previewBrowser.Navigate(_previewFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ في التقرير", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private DataTable LoadMovements()
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings[UsefulMethods.ConnectionStringName()].ConnectionString;
            const string query = @"
SELECT s.SaleDate AS MovementDate, N'بيع' AS MovementType,
       ISNULL(c.CustomerName, N'نقدي') AS PersonName, u.UnitName,
       sd.Quantity, sd.Price, sd.Quantity * sd.Price AS Total
FROM SaleDetail sd
INNER JOIN Sale s ON s.Id = sd.SaleId
LEFT JOIN Customer c ON c.Id = s.CustomerId
INNER JOIN Unit u ON u.Id = sd.UnitId
WHERE sd.ItemId = @ItemId
UNION ALL
SELECT p.PurchaseDate AS MovementDate, N'شراء' AS MovementType,
       ISNULL(su.SupplierName, N'غير محدد') AS PersonName, u.UnitName,
       pd.Quantity, pd.Price, pd.Quantity * pd.Price AS Total
FROM PurchaseDetail pd
INNER JOIN Purchase p ON p.Id = pd.PurchaseId
LEFT JOIN Supplier su ON su.Id = p.SupplierId
INNER JOIN Unit u ON u.Id = pd.UnitId
WHERE pd.ItemId = @ItemId
ORDER BY MovementDate, MovementType";

            DataTable table = new DataTable("Movement");
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                adapter.SelectCommand.Parameters.Add("@ItemId", SqlDbType.Int).Value = _itemId;
                adapter.Fill(table);
            }
            return table;
        }

        private string CreateHtmlPreview(DataTable movements)
        {
            string template = ReadReportTemplate();
            string previewDirectory = Path.Combine(Path.GetTempPath(), "StoreAndSalesReports");
            Directory.CreateDirectory(previewDirectory);
            string reportFilePath = Path.Combine(previewDirectory, "ItemMovement_" + _itemId + ".html");

            using (Report report = new Report())
            {
                report.Load(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(template)));



                int saleCount = movements.AsEnumerable()
                .Count(r => r["MovementType"].ToString() == "بيع");

                int purchaseCount = movements.AsEnumerable()
                    .Count(r => r["MovementType"].ToString() == "شراء");

                decimal totalSaleValue = movements.AsEnumerable()
                    .Where(r => r["MovementType"].ToString() == "بيع")
                    .Sum(r => r.Field<decimal>("Total"));

                decimal totalPurchaseValue = movements.AsEnumerable()
                    .Where(r => r["MovementType"].ToString() == "شراء")
                    .Sum(r => r.Field<decimal>("Total"));

                report.SetParameterValue("ItemName", _itemName);
                report.SetParameterValue("SaleCount", saleCount);
                report.SetParameterValue("PurchaseCount", purchaseCount);
                report.SetParameterValue("TotalSaleValue", totalSaleValue);
                report.SetParameterValue("TotalPurchaseValue", totalPurchaseValue);
                report.RegisterData(movements, "MovementData");
                report.GetDataSource("MovementData").Enabled = true;

                // FastReport compiles Highlight expressions at runtime.
                // Add Microsoft.CSharp.dll to the report's referenced assemblies so it
                // is always found regardless of the machine's .NET installation path.
                var existingAssemblies = report.ReferencedAssemblies ?? new string[0];
                // Ensure Microsoft.CSharp.dll (needed for highlight expression compilation)
                // and FastReport.Compat.dll are in the report's referenced assemblies list.
                // Both DLLs land next to the .exe on a standard NuGet + MSBuild publish.
                var needed = new[] { "Microsoft.CSharp.dll", "FastReport.Compat.dll" };
                var asmList = new System.Collections.Generic.List<string>(existingAssemblies);
                foreach (string needed_asm in needed)
                {
                    bool found = System.Array.Exists(asmList.ToArray(),
                        a => a.IndexOf(System.IO.Path.GetFileNameWithoutExtension(needed_asm),
                             System.StringComparison.OrdinalIgnoreCase) >= 0);
                    if (!found) asmList.Add(needed_asm);
                }
                report.ReferencedAssemblies = asmList.ToArray();

                report.Prepare();

                using (HTMLExport htmlExport = new HTMLExport())
                {
                    htmlExport.EmbedPictures = true;
                    htmlExport.SinglePage = true;
                    htmlExport.SubFolder = false;
                    htmlExport.Layers = true;
                    htmlExport.Navigator = false;
                    report.Export(htmlExport, reportFilePath);
                }
            }

            return reportFilePath;
        }

        private static string ReadReportTemplate()
        {
            string reportFilePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Reports",
                "ItemMovement.frx");

            if (File.Exists(reportFilePath))
            {
                return File.ReadAllText(reportFilePath, System.Text.Encoding.UTF8);
            }

            Assembly assembly = typeof(ItemMovementReportForm).Assembly;
            const string resourceName = "StoreAndSalesUI.Reports.ItemMovement.frx";
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException(
                        "تعذر تحميل قالب تقرير حركة الصنف. تأكد من وجود الملف Reports\\ItemMovement.frx بجانب البرنامج.");
                }

                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        private void ItemMovementReportForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_previewFilePath))
            {
                try
                {
                    File.Delete(_previewFilePath);
                }
                catch (IOException)
                {
                    // قد يكون WebBrowser ما زال يستخدم الملف؛ يترك لتنظيف النظام المؤقت.
                }
            }
        }
    }
}
