using System;
using System.Collections.Generic;

namespace StoreAndSalesLibrary.Models
{
    public class StoreTransfer
    {
        public int Id { get; set; }
        public int FromStoreId { get; set; }
        public int ToStoreId { get; set; }
        public DateTime TransferDate { get; set; }
        public string Notes { get; set; }
        public int UserId { get; set; }
        public List<StoreTransferDetail> Details { get; set; } = new List<StoreTransferDetail>();
    }

    public class StoreTransferDetail
    {
        public int Id { get; set; }
        public int TransferId { get; set; }
        public int ItemId { get; set; }
        public int UnitId { get; set; }
        public int Quantity { get; set; }
    }
}
