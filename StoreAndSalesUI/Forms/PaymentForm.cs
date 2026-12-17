using System;
using System.Windows.Forms;
using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesUI.Helpers;

namespace StoreAndSalesUI
{
    public partial class PaymentForm : Form
    {
        private decimal _due;

        public PaymentForm()
        {
            InitializeComponent();
            ControlBox = false;
            AcceptButton = okButton;
        }

        // direction: +1 داخل للخزينة، -1 خارج منها
        public static void Record(string kind, int? refId, decimal due, int direction)
        {
            if (due <= 0) return;
            using (var form = new PaymentForm())
            {
                form._due = due;
                form.dueLabel.Text = $"{kind} - المبلغ: {due:N2}";
                form.cashBox.Value = due;
                form.ShowDialog();
                try
                {
                    var data = new CashData();
                    data.Add(1, form.cashBox.Value * direction, kind, refId, "", LoginDataHelper.UserId);
                    data.Add(2, form.bankBox.Value * direction, kind, refId, "", LoginDataHelper.UserId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حُفظت العملية لكن لم تُسجل في الخزينة: " + ex.Message);
                    UsefulMethods.LogException(ex);
                }
            }
        }

        private void bankBox_ValueChanged(object sender, EventArgs e) =>
            cashBox.Value = Math.Max(0, _due - bankBox.Value);

        private void okButton_Click(object sender, EventArgs e)
        {
            if (cashBox.Value + bankBox.Value > _due)
                MessageBox.Show("المجموع أكبر من المبلغ المطلوب");
            else
                DialogResult = DialogResult.OK;
        }
    }
}
