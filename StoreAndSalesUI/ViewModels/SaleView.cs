using System;

namespace StoreAndSalesUI.ViewModels
{
  public   class SaleView
    {
        public int SaleId { get; set; }
        public string CustomerName { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal Total { get; set; }
        public decimal Disscount { get; set; }
        public string UserName { get; set; }
        public bool IsReturn { get; set; }
        public bool PaymentType { get; set; }

        /// <summary>
        /// حالة تحديد الفاتورة للتصدير كـ PDF من شاشة ChooseSaleForm.
        /// لا علاقة لها بأي حقل في قاعدة البيانات — تُستخدم فقط لربط عمود CheckBox في الشبكة.
        /// </summary>
        public bool IsSelectedForExport { get; set; }
    }
}
