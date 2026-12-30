using StoreAndSalesLibrary.Calculations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace StoreAndSalesLibrary.Reports
{
    /// <summary>بيانات المحل المتغيرة في الفاتورة (من App.config)</summary>
    public sealed class ShopInfo
    {
        public string Title { get; set; }
        public string Address { get; set; }
        public string Phones { get; set; }
    }

    public sealed class SaleInvoiceLine
    {
        public string ItemName { get; set; }
        public string UnitName { get; set; }
        public string Quantity { get; set; }
        public string Price { get; set; }
        public string LineTotal { get; set; }
    }

    /// <summary>كل ما تحتاجه الفاتورة للعرض، كنصوص منسّقة جاهزة</summary>
    public sealed class SaleInvoiceModel
    {
        public ShopInfo Shop { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string CustomerName { get; set; }
        /// <summary>إجمالي الفاتورة قبل الخصم = مجموع (السعر × الكمية)</summary>
        public string Subtotal { get; set; }
        /// <summary>إجمالي المدفوع = Sale.Total (الصافي بعد الخصم)</summary>
        public string Paid { get; set; }
        public List<SaleInvoiceLine> Lines { get; set; } = new List<SaleInvoiceLine>();

        public DataTable ToLinesTable()
        {
            var table = new DataTable("Lines");
            table.Columns.Add("ItemName", typeof(string));
            table.Columns.Add("UnitName", typeof(string));
            table.Columns.Add("Quantity", typeof(string));
            table.Columns.Add("Price", typeof(string));
            table.Columns.Add("LineTotal", typeof(string));
            foreach (SaleInvoiceLine line in Lines)
            {
                table.Rows.Add(line.ItemName, line.UnitName, line.Quantity, line.Price, line.LineTotal);
            }
            return table;
        }
    }

    public static class SaleInvoiceMapper
    {
        public const string DefaultCustomerName = "بيع عادي";

        /// <summary>
        /// يحوّل جداول StoreDataSet (Sale, SaleDetail, Customer, Item, Unit) إلى نموذج الفاتورة.
        /// يطابق معادلات التقرير القديم: السطر = السعر × الكمية، والإجمالي = مجموع الأسطر.
        /// </summary>
        public static SaleInvoiceModel Map(DataSet ds, int saleId, ShopInfo shop)
        {
            DataRow sale = FindById(ds.Tables["Sale"], saleId);
            if (sale == null)
                throw new ArgumentException("الفاتورة رقم " + saleId + " غير موجودة في البيانات المحمّلة.");

            int customerId = Convert.ToInt32(sale["CustomerId"]);
            DataRow customer = FindById(ds.Tables["Customer"], customerId);
            string customerName = customer != null && customer["CustomerName"] != DBNull.Value
                ? Convert.ToString(customer["CustomerName"])
                : DefaultCustomerName;

            var model = new SaleInvoiceModel
            {
                Shop = shop ?? new ShopInfo(),
                InvoiceNo = Convert.ToString(sale["Id"]),
                InvoiceDate = Convert.ToDateTime(sale["SaleDate"]).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                CustomerName = customerName,
                Paid = Money(Convert.ToDecimal(sale["Total"]))
            };

            var calcLines = new List<SaleLine>();
            foreach (DataRow detail in ds.Tables["SaleDetail"].Rows.Cast<DataRow>()
                         .Where(r => Convert.ToInt32(r["SaleId"]) == saleId))
            {
                int quantity = Convert.ToInt32(detail["Quantity"]);
                decimal price = Convert.ToDecimal(detail["Price"]);
                calcLines.Add(new SaleLine { Quantity = quantity, Price = price });

                model.Lines.Add(new SaleInvoiceLine
                {
                    ItemName = NameOf(ds.Tables["Item"], Convert.ToInt32(detail["ItemId"]), "ItemName"),
                    UnitName = NameOf(ds.Tables["Unit"], Convert.ToInt32(detail["UnitId"]), "UnitName"),
                    Quantity = quantity.ToString(CultureInfo.InvariantCulture),
                    Price = Money(price),
                    LineTotal = Money(SaleCalculator.LineTotal(quantity, price))
                });
            }

            model.Subtotal = Money(SaleCalculator.Subtotal(calcLines));
            return model;
        }

        public static string Money(decimal value)
        {
            return value.ToString("#,0.##", CultureInfo.InvariantCulture);
        }

        private static DataRow FindById(DataTable table, int id)
        {
            if (table == null) return null;
            return table.Rows.Cast<DataRow>().FirstOrDefault(r => Convert.ToInt32(r["Id"]) == id);
        }

        private static string NameOf(DataTable table, int id, string column)
        {
            DataRow row = FindById(table, id);
            return row == null ? string.Empty : Convert.ToString(row[column]);
        }
    }
}
