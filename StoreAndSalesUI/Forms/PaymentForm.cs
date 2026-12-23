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

        // تسأل المستخدم كم من المبلغ يمر عبر البنك (والباقي نقد) وتعيد مبلغ البنك فقط.
        // لا تكتب في الخزينة: الكتابة تتم داخل الإجراء المخزن نفسه ضمن نفس المعاملة.
        public static decimal AskBank(string kind, decimal due)
        {
            if (due <= 0) return 0m;
            using (var form = new PaymentForm())
            {
                form._due = due;
                form.dueLabel.Text = $"{kind} - المبلغ: {due:N2}";
                form.cashBox.Value = due;
                form.cashBox.Enabled = false;   // النقد = المبلغ - البنك
                form.ShowDialog();
                return form.bankBox.Value;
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
