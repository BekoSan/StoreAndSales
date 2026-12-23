using Dapper;
using StoreAndSalesLibrary.Internal;
using StoreAndSalesLibrary.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace StoreAndSalesLibrary.DataAccess
{
    public class PostingData
    {
        private readonly SqlDataAccess _sql = new SqlDataAccess();

        public void PostSale(Sale s, decimal bank = 0)
        {
            var p = InvoiceParameters(s.StoreId, s.Total, s.Disscount, s.Notes,
                s.PaymentType, s.IsDisscount, s.Status, s.UserId);
            p.Add("@CustomerId", s.CustomerId);
            p.Add("@Details", ToTable(s.SaleDetails.Select(d => new object[] { d.ItemId, d.UnitId, d.Quantity, d.Price }))
                .AsTableValuedParameter("dbo.SaleDetailType"));
            p.Add("@Bank", bank);
            AddOutput(p, "@SaleId");
            Run("dbo.spPostSale", p);
            s.Id = p.Get<int>("@SaleId");
        }

        public void PostPurchase(Purchase x, decimal bank = 0)
        {
            var p = InvoiceParameters(x.StoreId, x.Total, x.Disscount, x.Notes,
                x.PaymentType, x.IsDisscount, x.Status, x.UserId);
            p.Add("@SupplierId", x.SupplierId);
            p.Add("@Details", ToTable(x.PurchaseDetails.Select(d => new object[] { d.ItemId, d.UnitId, d.Quantity, d.Price }))
                .AsTableValuedParameter("dbo.PurchaseDetailType"));
            p.Add("@Bank", bank);
            AddOutput(p, "@PurchaseId");
            Run("dbo.spPostPurchase", p);
            x.Id = p.Get<int>("@PurchaseId");
        }

        // الكميات هنا موجبة
        // cashRefund: المبلغ الذي خرج فعلاً من الخزينة (بعد خصم جزء الدين)
        public int PostSaleReturn(int originalSaleId, int userId, List<SaleDetail> lines,
            decimal bank, out decimal cashRefund)
        {
            var p = new DynamicParameters();
            p.Add("@OriginalSaleId", originalSaleId);
            p.Add("@UserId", userId);
            p.Add("@Details", ToTable(lines.Select(d => new object[] { d.ItemId, d.UnitId, d.Quantity, d.Price }))
                .AsTableValuedParameter("dbo.SaleDetailType"));
            p.Add("@Bank", bank);
            AddOutput(p, "@ReturnId");
            p.Add("@CashRefund", dbType: DbType.Currency, direction: ParameterDirection.Output);
            Run("dbo.spPostSaleReturn", p);
            cashRefund = p.Get<decimal>("@CashRefund");
            return p.Get<int>("@ReturnId");
        }

        // invoiceId = 0 يعني سنداً غير مرتبط بفاتورة. تعيد الرصيد الجديد
        public decimal PostVoucher(Voucher v, int invoiceId, int userId, decimal bank)
        {
            var p = new DynamicParameters();
            p.Add("@VoucherType", v.VoucherType);
            p.Add("@Amount", v.Amount);
            p.Add("@CustomerId", v.CustomerId == 0 ? (int?)null : v.CustomerId);
            p.Add("@SupplierId", v.SupplierId == 0 ? (int?)null : v.SupplierId);
            p.Add("@InvoiceId", invoiceId == 0 ? (int?)null : invoiceId);
            p.Add("@Notes", v.Notes);
            p.Add("@UserId", userId);
            p.Add("@Bank", bank);
            AddOutput(p, "@VoucherId");
            p.Add("@NewBalance", dbType: DbType.Currency, direction: ParameterDirection.Output);
            Run("dbo.spPostVoucher", p);
            v.Id = p.Get<int>("@VoucherId");
            return p.Get<decimal>("@NewBalance");
        }

        private static DynamicParameters InvoiceParameters(int storeId, decimal total, decimal disscount,
            string notes, bool paymentType, bool isDisscount, bool status, int userId)
        {
            var p = new DynamicParameters();
            p.Add("@StoreId", storeId);
            p.Add("@Total", total);
            p.Add("@Disscount", disscount);
            p.Add("@Notes", notes ?? "");
            p.Add("@PaymentType", paymentType);
            p.Add("@IsDisscount", isDisscount);
            p.Add("@Status", status);
            p.Add("@UserId", userId);
            return p;
        }

        private static DataTable ToTable(IEnumerable<object[]> rows)
        {
            var t = new DataTable();
            t.Columns.Add("ItemId", typeof(int));
            t.Columns.Add("UnitId", typeof(int));
            t.Columns.Add("Quantity", typeof(int));
            t.Columns.Add("Price", typeof(decimal));
            foreach (var r in rows) t.Rows.Add(r);
            return t;
        }

        private static void AddOutput(DynamicParameters p, string name)
        {
            p.Add(name, dbType: DbType.Int32, direction: ParameterDirection.Output);
        }

        private void Run(string procedure, DynamicParameters p)
        {
            using (var c = new SqlConnection(_sql.GetConnectionString(_sql.GetConnectionName())))
            {
                c.Execute(procedure, p, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
