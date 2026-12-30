using Microsoft.VisualStudio.TestTools.UnitTesting;
using StoreAndSalesLibrary.Reports;
using System;
using System.Data;

namespace StoreAndSales.Tests
{
    [TestClass]
    public class SaleInvoiceMapperTests
    {
        private static DataSet BuildData(bool withCustomer)
        {
            var ds = new DataSet();

            var sale = new DataTable("Sale");
            sale.Columns.Add("Id", typeof(int));
            sale.Columns.Add("SaleDate", typeof(DateTime));
            sale.Columns.Add("CustomerId", typeof(int));
            sale.Columns.Add("Total", typeof(decimal));
            sale.Rows.Add(2, new DateTime(2026, 12, 30), withCustomer ? 7 : 0, 900m);
            ds.Tables.Add(sale);

            var detail = new DataTable("SaleDetail");
            detail.Columns.Add("SaleId", typeof(int));
            detail.Columns.Add("ItemId", typeof(int));
            detail.Columns.Add("UnitId", typeof(int));
            detail.Columns.Add("Quantity", typeof(int));
            detail.Columns.Add("Price", typeof(decimal));
            detail.Rows.Add(2, 1, 1, 2, 500m);     // 1000
            detail.Rows.Add(2, 2, 1, 1, 50m);      // 50
            detail.Rows.Add(9, 1, 1, 99, 1m);      // فاتورة أخرى يجب ألا تدخل
            ds.Tables.Add(detail);

            var customer = new DataTable("Customer");
            customer.Columns.Add("Id", typeof(int));
            customer.Columns.Add("CustomerName", typeof(string));
            customer.Rows.Add(7, "أحمد");
            ds.Tables.Add(customer);

            var item = new DataTable("Item");
            item.Columns.Add("Id", typeof(int));
            item.Columns.Add("ItemName", typeof(string));
            item.Rows.Add(1, "قاتوس أخضر");
            item.Rows.Add(2, "لبن");
            ds.Tables.Add(item);

            var unit = new DataTable("Unit");
            unit.Columns.Add("Id", typeof(int));
            unit.Columns.Add("UnitName", typeof(string));
            unit.Rows.Add(1, "قطعة");
            ds.Tables.Add(unit);

            return ds;
        }

        private static readonly ShopInfo Shop = new ShopInfo { Title = "محل", Address = "كوستي", Phones = "" };

        [TestMethod]
        public void Map_BuildsOnlyLinesOfRequestedSale()
        {
            SaleInvoiceModel m = SaleInvoiceMapper.Map(BuildData(true), 2, Shop);
            Assert.AreEqual(2, m.Lines.Count);
        }

        [TestMethod]
        public void Map_LineTotalIsPriceTimesQuantity()
        {
            SaleInvoiceModel m = SaleInvoiceMapper.Map(BuildData(true), 2, Shop);
            Assert.AreEqual("1,000", m.Lines[0].LineTotal);
            Assert.AreEqual("قاتوس أخضر", m.Lines[0].ItemName);
            Assert.AreEqual("قطعة", m.Lines[0].UnitName);
        }

        [TestMethod]
        public void Map_SubtotalIsBeforeDiscountAndPaidIsSaleTotal()
        {
            SaleInvoiceModel m = SaleInvoiceMapper.Map(BuildData(true), 2, Shop);
            Assert.AreEqual("1,050", m.Subtotal);   // قبل الخصم
            Assert.AreEqual("900", m.Paid);         // Sale.Total
        }

        [TestMethod]
        public void Map_UsesCustomerNameOrDefaultForWalkIn()
        {
            Assert.AreEqual("أحمد", SaleInvoiceMapper.Map(BuildData(true), 2, Shop).CustomerName);
            Assert.AreEqual(SaleInvoiceMapper.DefaultCustomerName,
                SaleInvoiceMapper.Map(BuildData(false), 2, Shop).CustomerName);
        }

        [TestMethod]
        public void Map_ThrowsWhenSaleMissing()
        {
            Assert.ThrowsException<ArgumentException>(() => SaleInvoiceMapper.Map(BuildData(true), 404, Shop));
        }

        [TestMethod]
        public void ToLinesTable_HasOneRowPerLine()
        {
            DataTable t = SaleInvoiceMapper.Map(BuildData(true), 2, Shop).ToLinesTable();
            Assert.AreEqual(2, t.Rows.Count);
            Assert.IsTrue(t.Columns.Contains("LineTotal"));
        }
    }
}
