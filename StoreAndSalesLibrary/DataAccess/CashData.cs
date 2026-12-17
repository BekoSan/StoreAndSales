using StoreAndSalesLibrary.Internal;
using StoreAndSalesLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StoreAndSalesLibrary.DataAccess
{

    public class CashSummary
    {
        public decimal OpenCash { get; set; }
        public decimal OpenBank { get; set; }
        public decimal Debts { get; set; }
        public decimal Returns { get; set; }
    }

    public class CashData
    {
        private readonly SqlDataAccess _sql = new SqlDataAccess();

        public void Add(byte account, decimal amount, string kind, int? refId, string notes, int userId)
        {
            if (amount == 0) return;
            _sql.SaveData("spAddCashMove", new { Account = account, Amount = amount, Kind = kind, RefId = refId, Notes = notes ?? "", UserId = userId }, _sql.GetConnectionName());
        }

        public List<CashMove> GetDay(DateTime day) =>
            _sql.LoadData<CashMove, object>("spGetCashDay", new { Day = day.Date }, _sql.GetConnectionName());

        public CashSummary GetSummary(DateTime day) =>
            _sql.LoadData<CashSummary, object>("spGetCashSummary", new { Day = day.Date }, _sql.GetConnectionName()).First();
    }
}
