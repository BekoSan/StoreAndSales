namespace StoreAndSalesUI.ViewModels
{
    public class ItemUnitView
    {
        public int ItemUnitId { get; set; }
        public int Id { get; set; }
        public string UnitName { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? ConversionFactor { get; set; }
    }
}
