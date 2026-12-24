namespace StoreAndSalesLibrary.Models
{
    public class ItemUnit
    {
        public int Id { get; set; }

        public int ItemId { get; set; }

        public int UnitId { get; set; }

        public decimal UnitPrice { get; set; }
        // عدد الوحدات الأساسية داخل هذه الوحدة (كرتونة = 12 ، حبة = 1). null = غير محدد
        public decimal? ConversionFactor { get; set; }
    }
}
