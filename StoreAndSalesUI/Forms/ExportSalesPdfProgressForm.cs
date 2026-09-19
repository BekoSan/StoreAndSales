using StoreAndSalesUI.Helpers;
using StoreAndSalesUI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    /// <summary>
    /// نافذة تقدم تصدير فواتير المبيعات إلى ملفات PDF.
    /// تُنشأ عناصرها بالكود (بدون ملف Designer أو resx) لتسهيل إضافتها للمشروع.
    /// </summary>
    public class ExportSalesPdfProgressForm : Form
    {
        #region Private Members

        private readonly List<SaleView> _sales;
        private readonly string _outputFolder;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        private Label _statusLabel;
        private Label _fileNameLabel;
        private ProgressBar _progressBar;
        private Button _cancelButton;

        private bool _isRunning;

        #endregion

        public SaleExportResult Result { get; private set; }

        public ExportSalesPdfProgressForm(List<SaleView> sales, string outputFolder)
        {
            _sales = sales;
            _outputFolder = outputFolder;

            BuildUi();
        }

        #region Private Methods

        private void BuildUi()
        {
            Text = "تصدير الفواتير إلى PDF";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            ShowInTaskbar = false;
            BackColor = Color.White;
            ClientSize = new Size(520, 165);
            Font = new Font("Arial", 11F);

            _statusLabel = new Label
            {
                AutoSize = false,
                Location = new Point(18, 20),
                Size = new Size(484, 26),
                Font = new Font("Arial", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 55, 82),
                Text = "جاري تجهيز البيانات ..."
            };

            _fileNameLabel = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                Location = new Point(18, 50),
                Size = new Size(484, 24),
                Font = new Font("Arial", 9F),
                ForeColor = Color.FromArgb(90, 100, 110),
                Text = string.Empty
            };

            _progressBar = new ProgressBar
            {
                Location = new Point(18, 80),
                Size = new Size(484, 24),
                Minimum = 0,
                Maximum = Math.Max(_sales.Count, 1),
                Style = ProgressBarStyle.Continuous
            };

            _cancelButton = new Button
            {
                Text = "إيقاف",
                Location = new Point(18, 116),
                Size = new Size(120, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                Font = new Font("Arial", 10F, FontStyle.Bold)
            };
            _cancelButton.FlatAppearance.BorderSize = 0;
            _cancelButton.Click += CancelButton_Click;

            Controls.Add(_statusLabel);
            Controls.Add(_fileNameLabel);
            Controls.Add(_progressBar);
            Controls.Add(_cancelButton);
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            _cancellationTokenSource.Cancel();
            _cancelButton.Enabled = false;
            _statusLabel.Text = "جاري الإيقاف بعد إكمال الفاتورة الحالية ...";
        }

        private void StartExport()
        {
            _isRunning = true;

            IProgress<SaleExportProgress> progress = new Progress<SaleExportProgress>(OnProgress);

            // محرك Crystal Reports يفضّل خيط STA، لذلك لا نستخدم Task.Run (ThreadPool = MTA)
            Thread worker = new Thread(() =>
            {
                SaleExportResult result = null;
                Exception failure = null;

                try
                {
                    result = SaleInvoicePdfExporter.ExportToFolder(
                        _sales, _outputFolder, progress, _cancellationTokenSource.Token);
                }
                catch (Exception ex)
                {
                    failure = ex;
                }

                Action finish = () =>
                {
                    _isRunning = false;

                    if (failure != null)
                    {
                        result = new SaleExportResult
                        {
                            Total = _sales.Count,
                            OutputFolder = _outputFolder
                        };
                        result.Errors.Add(failure.Message);

                        try { UsefulMethods.LogException(failure); }
                        catch { }
                    }

                    Result = result;
                    DialogResult = DialogResult.OK;
                    Close();
                };

                if (IsHandleCreated && !IsDisposed)
                    BeginInvoke(finish);
                else
                    finish();
            });

            worker.IsBackground = true;
            worker.SetApartmentState(ApartmentState.STA);
            worker.Start();
        }

        private void OnProgress(SaleExportProgress progress)
        {
            if (IsDisposed) return;

            _progressBar.Maximum = Math.Max(progress.Total, 1);
            _progressBar.Value = Math.Min(progress.Current, _progressBar.Maximum);
            _statusLabel.Text = string.Format("جاري تصدير الفاتورة {0} من {1} ...", progress.Current, progress.Total);
            _fileNameLabel.Text = progress.CurrentFileName;
        }

        #endregion

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartExport();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // منع إغلاق النافذة أثناء التصدير، ونحوّل الإغلاق إلى طلب إيقاف
            if (_isRunning && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                CancelButton_Click(this, EventArgs.Empty);
                return;
            }

            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _cancellationTokenSource.Dispose();

            base.Dispose(disposing);
        }
    }
}
