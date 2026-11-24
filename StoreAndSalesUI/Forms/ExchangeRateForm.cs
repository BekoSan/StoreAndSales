using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesLibrary.Models;
using StoreAndSalesUI.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace StoreAndSalesUI.Forms
{
    // شاشة تحديد سعر الدولار (بالجنيه السوداني) - مبنية بالكود بدون Designer
    public class ExchangeRateForm : Form
    {
        private readonly ExchangeRateData _exchangeRateData = new ExchangeRateData();
        private readonly UserLogData _userLogData = new UserLogData();
        private TextBox rateTextBox;
        private Label lastUpdateLabel;
        private Button saveButton;
        private Button cancelButton;

        public ExchangeRateForm()
        {
            InitializeControls();
            LoadCurrentRate();
        }

        private void InitializeControls()
        {
            Label titleLabel = new Label
            {
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(10, 15),
                Size = new Size(360, 23),
                Text = "سعر الدولار الواحد بالجنيه السوداني"
            };

            rateTextBox = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(10, 45),
                Size = new Size(360, 29),
                TextAlign = HorizontalAlignment.Center
            };
            rateTextBox.KeyPress += rateTextBox_KeyPress;

            lastUpdateLabel = new Label
            {
                Font = new Font("Arial", 9F),
                Location = new Point(10, 82),
                Size = new Size(360, 20)
            };

            saveButton = new Button
            {
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(250, 120),
                Size = new Size(120, 33),
                Text = "حفــــظ",
                UseVisualStyleBackColor = true
            };
            saveButton.Click += saveButton_Click;

            cancelButton = new Button
            {
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(124, 120),
                Size = new Size(120, 33),
                Text = "إلغـــاء",
                UseVisualStyleBackColor = true
            };

            AcceptButton = saveButton;
            CancelButton = cancelButton;
            ClientSize = new Size(380, 168);
            Controls.Add(titleLabel);
            Controls.Add(rateTextBox);
            Controls.Add(lastUpdateLabel);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            RightToLeft = RightToLeft.Yes;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "سعر الدولار";
        }

        private void LoadCurrentRate()
        {
            ExchangeRate currentRate = _exchangeRateData.GetCurrentExchangeRate();

            if (currentRate == null)
            {
                lastUpdateLabel.Text = "لم يتم تحديد سعر الدولار بعد";
                return;
            }

            rateTextBox.Text = currentRate.Rate.ToString("0.####");
            lastUpdateLabel.Text = "آخر تحديث: " + currentRate.EffectiveDate.ToString("yyyy/MM/dd HH:mm");
        }

        private void rateTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
            {
                return;
            }

            if (e.KeyChar == '.' && !rateTextBox.Text.Contains("."))
            {
                return;
            }

            e.Handled = true;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            decimal rate = rateTextBox.Text.ParseToDecimal();

            if (rate <= 0)
            {
                MessageBox.Show("يجب إدخال سعر دولار أكبر من صفر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rateTextBox.Focus();
                return;
            }

            try
            {
                _exchangeRateData.CreateExchangeRate(rate, LoginDataHelper.UserId);
                _userLogData.AddLog(LoginDataHelper.UserId, $"تم تحديد سعر الدولار بـ {rate:0.####} جنيه");

                MessageBox.Show("تم حفظ سعر الدولار بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UsefulMethods.LogException(ex);
            }
        }
    }
}
