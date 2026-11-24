using System;

namespace StoreAndSalesLibrary.Models
{
    public class ExchangeRate
    {
        public int Id { get; set; }

        // عدد الجنيهات السودانية مقابل دولار واحد
        public decimal Rate { get; set; }

        public DateTime EffectiveDate { get; set; }

        public int? UserId { get; set; }
    }
}
