using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesUI.Helpers;
using StoreAndSalesUI.Interfaces;
using StoreAndSalesUI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    public partial class ChooseSaleForm : Form
    {
        private const int MaxExportBatchSize = 10;

        public ChooseSaleForm()
        {
            InitializeComponent();
            AddReturnFilter();
            AddExportSelectionColumn();
            AddExportToPdfButton();
            AddSalesCountStatusLabel();
        }

        public ChooseSaleForm(ISaleRequester caller)
        {
            InitializeComponent();
            CallingForm = caller;
            AddReturnFilter();
            AddExportSelectionColumn();
            AddExportToPdfButton();
            AddSalesCountStatusLabel();
        }

        #region Private Members

        private SaleData _saleData = new SaleData();
        private List<SaleView> _sales = new List<SaleView>();
        private Dictionary<int, bool> _saleStatuses = new Dictionary<int, bool>();
        private ISaleRequester CallingForm;

        private decimal _currentPeriodTotalCost = 0;
        private CheckBox _showReturnsCheckBox;
        private decimal _bankakTotal = 0;
        private decimal _cashTotal = 0;

        private Button _exportPdfButton;
        private ToolTip _exportPdfToolTip;
        private ToolStripStatusLabel _salesCountTextLabel;
        private ToolStripStatusLabel _salesCountValueLabel;
        private ToolStripStatusLabel _selectedCountTextLabel;
        private ToolStripStatusLabel _selectedCountValueLabel;
        private DataGridViewCheckBoxColumn _exportSelectColumn;
        private bool _isAdjustingSelection;

        #endregion

        #region Private Methods


        private void AddReturnFilter()
        {
            _showReturnsCheckBox = new CheckBox
            {
                Name = "showReturnsCheckBox",
                Text = "إظهار فواتير المرتجع",
                AutoSize = true,
                Location = new Point(18, 14),
                Font = new Font("Arial", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 55, 82)
            };
            _showReturnsCheckBox.CheckedChanged += (sender, args) => ApplyFilters();
            Controls.Add(_showReturnsCheckBox);
            _showReturnsCheckBox.BringToFront();
        }

        private void AddExportSelectionColumn()
        {
            // الشبكة كاملة ReadOnly=true من الـ Designer، وكل الأعمدة الحالية معلَّمة
            // ReadOnly=true بشكل صريح أيضاً، لذا فتح الشبكة هنا لا يجعلها قابلة للتعديل
            // إلا من خلال العمود الجديد فقط.
            salesDataGridView.ReadOnly = false;

            _exportSelectColumn = new DataGridViewCheckBoxColumn
            {
                Name = "exportSelectColumn",
                HeaderText = "تصدير PDF",
                DataPropertyName = "IsSelectedForExport",
                ReadOnly = false,
                Width = 80,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            // يُضاف كعمود أخير حتى لا يغيّر فهرسة الأعمدة الحالية (Cells[5] في SelectSale
            // تعتمد على هذا الترتيب)، ثم يُعرض بصرياً في المقدمة عبر DisplayIndex فقط.
            salesDataGridView.Columns.Add(_exportSelectColumn);
            _exportSelectColumn.DisplayIndex = 1;

            salesDataGridView.CurrentCellDirtyStateChanged += SalesDataGridView_CurrentCellDirtyStateChanged;
            salesDataGridView.CellValueChanged += SalesDataGridView_CellValueChanged;
        }

        private void SalesDataGridView_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // تأكيد فوري لقيمة الـ CheckBox بنقرة واحدة بدل الحاجة لفقدان التركيز عن الخلية
            if (salesDataGridView.CurrentCell is DataGridViewCheckBoxCell &&
                salesDataGridView.IsCurrentCellDirty)
            {
                salesDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void SalesDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isAdjustingSelection) return;
            if (_exportSelectColumn == null || e.ColumnIndex != _exportSelectColumn.Index) return;
            if (e.RowIndex < 0) return;

            SaleView sale = salesDataGridView.Rows[e.RowIndex].DataBoundItem as SaleView;
            if (sale == null) return;

            int selectedCount = _sales.Count(s => s.IsSelectedForExport);

            if (sale.IsSelectedForExport && selectedCount > MaxExportBatchSize)
            {
                // تراجع عن التحديد الذي تجاوز الحد: نعدّل الخلية نفسها حتى ينعكس التغيير
                // على العنصر المرتبط بها عبر الـ Binding، لا الكائن مباشرة فقط.
                _isAdjustingSelection = true;
                salesDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = false;
                _isAdjustingSelection = false;

                MessageBox.Show(
                    $"لا يمكن تحديد أكثر من {MaxExportBatchSize} فواتير في المرة الواحدة للتصدير.\n\nألغِ تحديد فاتورة أخرى أولاً.",
                    "تصدير الفواتير", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                selectedCount = _sales.Count(s => s.IsSelectedForExport);
            }

            UpdateSelectedCountLabel(selectedCount);
        }

        private void UpdateSelectedCountLabel(int selectedCount)
        {
            if (_selectedCountValueLabel != null)
                _selectedCountValueLabel.Text = selectedCount.ToString();

            UpdateExportButtonState(selectedCount);
        }

        private void AddExportToPdfButton()
        {
            _exportPdfButton = new Button
            {
                Name = "exportPdfButton",
                Text = $"تصدير الفواتير المحددة PDF (حتى {MaxExportBatchSize})",
                Size = new Size(260, 36),
                Location = new Point(630, 12),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            _exportPdfButton.FlatAppearance.BorderSize = 0;
            _exportPdfButton.Click += ExportPdfButton_Click;

            Controls.Add(_exportPdfButton);
            _exportPdfButton.BringToFront();

            _exportPdfToolTip = new ToolTip();
            UpdateExportButtonState(0);
        }

        private void AddSalesCountStatusLabel()
        {
            _salesCountTextLabel = new ToolStripStatusLabel
            {
                Font = new Font("Arial Black", 11F, FontStyle.Bold),
                Text = "عدد الفواتير :"
            };

            _salesCountValueLabel = new ToolStripStatusLabel
            {
                Font = new Font("Consolas", 15F, FontStyle.Bold),
                Text = "0"
            };

            _selectedCountTextLabel = new ToolStripStatusLabel
            {
                Font = new Font("Arial Black", 11F, FontStyle.Bold),
                Text = "المحدد للتصدير :"
            };

            _selectedCountValueLabel = new ToolStripStatusLabel
            {
                Font = new Font("Consolas", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 150, 136),
                Text = "0"
            };

            // نضيفها في بداية شريط الحالة حتى تكون أول ما يُقرأ (يمين الشاشة في RTL)
            periodTotalCostStatusStrip.Items.Insert(0, _salesCountTextLabel);
            periodTotalCostStatusStrip.Items.Insert(1, _salesCountValueLabel);
            periodTotalCostStatusStrip.Items.Insert(2, _selectedCountTextLabel);
            periodTotalCostStatusStrip.Items.Insert(3, _selectedCountValueLabel);
        }

        private void UpdateExportButtonState(int selectedCount)
        {
            if (_exportPdfButton == null) return;

            if (selectedCount == 0)
            {
                _exportPdfButton.Enabled = false;
                _exportPdfToolTip.SetToolTip(_exportPdfButton,
                    "حدّد فاتورة واحدة على الأقل من عمود \"تصدير PDF\" في الجدول");
            }
            else if (selectedCount > MaxExportBatchSize)
            {
                _exportPdfButton.Enabled = false;
                _exportPdfToolTip.SetToolTip(_exportPdfButton,
                    $"تم تحديد {selectedCount} فاتورة. الحد الأقصى {MaxExportBatchSize} فواتير في المرة الواحدة.");
            }
            else
            {
                _exportPdfButton.Enabled = true;
                _exportPdfToolTip.SetToolTip(_exportPdfButton,
                    $"تصدير الفواتير المحددة ({selectedCount}) إلى ملفات PDF منفصلة");
            }
        }

        private void ExportSelectedSalesToPdf()
        {
            List<SaleView> salesToExport = _sales
                .Where(sale => sale.IsSelectedForExport)
                .ToList();

            if (salesToExport.Count == 0)
            {
                MessageBox.Show("لم يتم تحديد أي فاتورة. ضع علامة صح في عمود \"تصدير PDF\" أولاً.",
                    "تصدير الفواتير", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (salesToExport.Count > MaxExportBatchSize)
            {
                MessageBox.Show(
                    $"لا يمكن تصدير أكثر من {MaxExportBatchSize} فواتير في المرة الواحدة.\n\n" +
                    $"عدد الفواتير المحددة حالياً {salesToExport.Count}. ألغِ تحديد بعضها حتى تصبح {MaxExportBatchSize} فواتير أو أقل ثم أعد المحاولة.",
                    "تصدير الفواتير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string outputFolder;

            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "إختر المجلد الذي سيتم حفظ ملفات الـ PDF بداخله";
                folderDialog.ShowNewFolderButton = true;

                if (folderDialog.ShowDialog(this) != DialogResult.OK)
                    return;

                outputFolder = folderDialog.SelectedPath;
            }

            string confirmMessage =
                $"سيتم تصدير {salesToExport.Count} فاتورة إلى ملفات PDF منفصلة داخل المجلد:\n\n{outputFolder}\n\nهل تريد المتابعة ؟";

            if (MessageBox.Show(confirmMessage, "تأكيد التصدير",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            SaleExportResult result;

            using (ExportSalesPdfProgressForm progressForm =
                new ExportSalesPdfProgressForm(salesToExport, outputFolder))
            {
                progressForm.ShowDialog(this);
                result = progressForm.Result;
            }

            if (result == null)
                return;

            ShowExportSummary(result);
        }

        private void ShowExportSummary(SaleExportResult result)
        {
            StringBuilder summary = new StringBuilder();

            summary.AppendLine(result.WasCancelled
                ? "تم إيقاف التصدير قبل إكماله."
                : "إكتمل التصدير.");

            summary.AppendLine();
            summary.AppendLine($"عدد الفواتير المطلوبة : {result.Total}");
            summary.AppendLine($"تم تصديرها بنجاح     : {result.Succeeded}");
            summary.AppendLine($"فشل تصديرها          : {result.Failed}");
            summary.AppendLine($"المدة                : {result.Elapsed.TotalSeconds:0.0} ثانية");
            summary.AppendLine();
            summary.AppendLine($"المجلد : {result.OutputFolder}");

            if (result.Failed > 0)
            {
                summary.AppendLine();
                summary.AppendLine("أول الأخطاء :");

                foreach (string error in result.Errors.Take(5))
                    summary.AppendLine(" - " + error);
            }

            summary.AppendLine();
            summary.AppendLine("هل تريد فتح المجلد الآن ؟");

            MessageBoxIcon icon = result.Failed > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information;

            if (MessageBox.Show(summary.ToString(), "نتيجة التصدير",
                MessageBoxButtons.YesNo, icon) != DialogResult.Yes)
                return;

            try
            {
                if (Directory.Exists(result.OutputFolder))
                    Process.Start("explorer.exe", "\"" + result.OutputFolder + "\"");
            }
            catch (Exception ex)
            {
                UsefulMethods.LogException(ex);
            }
        }

        private async Task LoadSalesByDate(DateTime dateFrom, DateTime dateTo)
        {
            loadingLabel.Visible = true;
            await Task.Run(() =>
            {
                _sales = _saleData.GetSalesByDate<SaleView>(dateFrom.Date,
dateTo.Date);
                _saleStatuses = _saleData.GetSalesByDate(dateFrom.Date, dateTo.Date)
                    .ToDictionary(sale => sale.Id, sale => sale.Status);

            });
            loadingLabel.Visible = false;

            ApplyFilters();
        }

        private void SelectSale()
        {
            int saleId = salesDataGridView.CurrentRow.Cells[5].Value.ToString().ParseToInt();
            var sale = _saleData.GetSaleById(saleId);

            if (CallingForm != null)
            {
                CallingForm.PreviewSale(sale);
                Hide();
            }
        }

        private void CalculatePeriodTotalCost(List<SaleView> currentSales)
        {
            _currentPeriodTotalCost = 0;
            _bankakTotal = 0;
            _cashTotal = 0;

            foreach (SaleView saleView in currentSales)
            {
                _currentPeriodTotalCost += saleView.Total;
                _bankakTotal += saleView.PaymentType ? saleView.Total : 0;
                _cashTotal += !saleView.PaymentType ? saleView.Total : 0;
            }
        }

        private void ViewCurrentPeroidTotalCost()
        {
            periodTotalValueToolStripStatusLabel.Text = _currentPeriodTotalCost.ToString("#,0");
            bankakToolStripStatusValueLabel.Text = _bankakTotal.ToString("#,0");
            cashToolStripStatusValueLabel.Text = _cashTotal.ToString("#,0");
        }

        private void ApplySaleRowColors()
        {
            foreach (DataGridViewRow row in salesDataGridView.Rows)
            {
                ApplySaleRowColor(row);
            }
        }

        private void ApplySaleRowColor(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow) return;

            SaleView sale = row.DataBoundItem as SaleView;
            bool isUnpaid = sale != null
                && _saleStatuses.TryGetValue(sale.SaleId, out bool status)
                && !status;

            if (isUnpaid)
            {
                row.DefaultCellStyle.BackColor = Color.MistyRose;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
                row.DefaultCellStyle.SelectionBackColor = Color.IndianRed;
                row.DefaultCellStyle.SelectionForeColor = Color.White;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.FromArgb(48, 58, 70);
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 150, 136);
                row.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private void salesDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ApplySaleRowColor(salesDataGridView.Rows[e.RowIndex]);
            }
        }

        private void ApplyFilters()
        {
            var filter = _sales
                .Where(sale => _showReturnsCheckBox == null || _showReturnsCheckBox.Checked || !sale.IsReturn)
                .Where(sale => string.IsNullOrWhiteSpace(customerNameTextBox.Text) || (sale.CustomerName ?? string.Empty).Contains(customerNameTextBox.Text))
                .ToList();

            salesDataGridView.AutoGenerateColumns = false;
            salesDataGridView.DataSource = filter;
            ApplySaleRowColors();

            CalculatePeriodTotalCost(filter);

            ViewCurrentPeroidTotalCost();

            if (_salesCountValueLabel != null)
                _salesCountValueLabel.Text = filter.Count.ToString();

            UpdateSelectedCountLabel(_sales.Count(sale => sale.IsSelectedForExport));
        }


        #endregion

        private async void ChooseSaleForm_Load(object sender, EventArgs e)
        {
            //await  LoadSalesByDate(DateTime.Parse($"{DateTime.Now.Year}-{DateTime.Now.Month}-01").Date, DateTime.Today.Date);
            if (customerNameTextBox.Text.Trim().Length != 0)
            {
                await LoadSalesByDate(dateFromDateTimePicker.Value, dateToDateTimePicker.Value);
                ApplyFilters();
            }
            else
            {
                await LoadSalesByDate(dateFromDateTimePicker.Value, dateToDateTimePicker.Value);
            }
        }

        private async void dateFromDateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            await LoadSalesByDate(dateFromDateTimePicker.Value.Date, dateToDateTimePicker.Value.Date);
        }

        private async void dateToDateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            await LoadSalesByDate(dateFromDateTimePicker.Value.Date, dateToDateTimePicker.Value.Date);
        }

        private void salesDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != 0) return;
            SelectSale();
        }

        private void customerNameTextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ExportPdfButton_Click(object sender, EventArgs e)
        {
            try
            {
                _exportPdfButton.Enabled = false;
                ExportSelectedSalesToPdf();
            }
            catch (Exception ex)
            {
                UsefulMethods.LogException(ex);
                MessageBox.Show("حدث خطأ أثناء تصدير الفواتير :\n" + ex.Message,
                    "تصدير الفواتير", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateSelectedCountLabel(_sales.Count(sale => sale.IsSelectedForExport));
            }
        }

        private void salesDataGridView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

        }

        private void salesDataGridView_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void salesDataGridView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //Thread.Sleep(70);
        }
    }
}
