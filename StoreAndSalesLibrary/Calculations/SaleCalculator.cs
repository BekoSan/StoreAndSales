using System.Collections.Generic;

namespace StoreAndSalesLibrary.Calculations
{
    /// <summary>
    /// حسابات الفاتورة كدوال نقية: لا واجهة ولا قاعدة ولا حالة.
    /// كل دالة تعيد النتيجة نفسها التي كانت تُحسب داخل SalesForm قبل النقل.
    /// </summary>
    public static class SaleCalculator
    {
        /// <summary>قيمة سطر = الكمية × السعر</summary>
        public static decimal LineTotal(int quantity, decimal price)
        {
            return quantity * price;
        }

        /// <summary>إجمالي الأصناف قبل الخصم</summary>
        public static decimal Subtotal(IEnumerable<SaleLine> lines)
        {
            decimal total = 0;
            foreach (SaleLine line in lines)
            {
                total += LineTotal(line.Quantity, line.Price);
            }
            return total;
        }

        /// <summary>
        /// الصافي: الإجمالي مطروحاً منه الخصم (أو المتبقي). هذا ما يُحفظ في Sale.Total.
        /// </summary>
        public static decimal NetTotal(decimal subtotal, decimal discount)
        {
            return discount == 0 ? subtotal : subtotal - discount;
        }

        /// <summary>
        /// الفاتورة "غير خالصة" إن كان فيها خصم/متبقٍّ ولم تُعلَّم كخصم مُسجَّل.
        /// قيمة Status المحفوظة: true = مسددة، false = عليها متبقٍّ.
        /// </summary>
        public static bool IsSettled(decimal discount, bool isDiscountChecked)
        {
            return !(discount != 0 && !isDiscountChecked);
        }

        /// <summary>
        /// القيمة المعروضة في خانة الإجمالي عند تطبيق الخصم.
        /// الواجهة تتحقق من وجود أصناف قبل العرض (كما كانت).
        /// </summary>
        public static decimal PreviewTotal(decimal subtotal, decimal discount)
        {
            return subtotal - discount;
        }
    }

    /// <summary>سطر بيع مستقل عن الواجهة: الكمية والسعر فقط</summary>
    public sealed class SaleLine
    {
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
