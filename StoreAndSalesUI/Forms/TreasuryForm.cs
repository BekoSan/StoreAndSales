using StoreAndSalesLibrary.DataAccess;
using StoreAndSalesUI.Helpers;
using System;
using System.Linq;
using System.Security.Principal;
using System.Windows.Forms;

namespace StoreAndSalesUI
{
    public partial class TreasuryForm : Form
    {
        private readonly CashData _data = new CashData();
        private decimal _closingCash;

        public TreasuryForm()
        {
            InitializeComponent();
            typeBox.SelectedIndex = 0;
            accountBox.SelectedIndex = 0;
            Load += Reload;
        }

        private void Reload(object sender, EventArgs e)
        {
            try
            {
                var moves = _data.GetDay(datePicker.Value);
                var s = _data.GetSummary(datePicker.Value);
                Func<byte, decimal, string> line = (account, open) =>
                {
                    var list = moves.Where(m => m.Account == account).ToList();
                    decimal income = list.Where(m => m.Amount > 0).Sum(m => m.Amount);
                    decimal outcome = -list.Where(m => m.Amount < 0).Sum(m => m.Amount);
                    return $"أول اليوم: {open:N2}   داخل: {income:N2}   خارج: {outcome:N2}   الرصيد: {open + income - outcome:N2}";
                };
                _closingCash = s.OpenCash + moves.Where(m => m.Account == 1).Sum(m => m.Amount);
                cashLabel.Text = "الكاش ← " + line(1, s.OpenCash);
                bankLabel.Text = "بنكك ← " + line(2, s.OpenBank);
                debtLabel.Text = $"ديون مبيعات اليوم: {s.Debts:N2}     مرتجع اليوم: {s.Returns:N2}";
               
                grid.DataSource = moves.Select(m => new
                {
                    الوقت = m.MoveDate.ToString("HH:mm"),
                    الحساب = m.Account == 1 ? "كاش" : "بنكك",
                    العملية = m.Kind,
                    المبلغ = m.Amount.ToString("N2"),
                    رقم = m.RefId,
                    ملاحظات = m.Notes
                }).ToList();
                countBox_ValueChanged(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                UsefulMethods.LogException(ex);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (amountBox.Value <= 0 || (typeBox.SelectedIndex == 0 && notesBox.Text.Trim() == ""))
            {
                MessageBox.Show("أدخل المبلغ، وبيان المنصرف");
                return;
            }
            try
            {
                decimal amount = typeBox.SelectedIndex == 1 ? amountBox.Value : -amountBox.Value;
                _data.Add((byte)(accountBox.SelectedIndex + 1), amount, typeBox.Text, null, notesBox.Text.Trim(), LoginDataHelper.UserId);
                amountBox.Value = 0;
                notesBox.Clear();
                datePicker.Value = DateTime.Now;
                Reload(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                UsefulMethods.LogException(ex);
            }
        }

        private void countBox_ValueChanged(object sender, EventArgs e) =>
            diffLabel.Text = $"الفرق (عجز بالسالب): {countBox.Value - _closingCash:N2}";

        private void grid_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //grid.Rows[e.RowIndex].Cells[1].Value = "بنكك";
        }
    }
}
