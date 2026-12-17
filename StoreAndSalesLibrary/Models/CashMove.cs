using System;

namespace StoreAndSalesLibrary.Models
{
    public class CashMove
    {
        public int Id { get; set; }
        public byte Account { get; set; }
        public decimal Amount { get; set; }
        public string Kind { get; set; }
        public int? RefId { get; set; }
        public string Notes { get; set; }
        public DateTime MoveDate { get; set; }
    }
}
