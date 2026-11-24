using Dapper;
using StoreAndSalesLibrary.Internal;
using StoreAndSalesLibrary.Models;
using System.Linq;

namespace StoreAndSalesLibrary.DataAccess
{
    public class ExchangeRateData
    {
        private SqlDataAccess _sql = new SqlDataAccess();

        /// آخر سعر صرف تم تحديده، أو null إذا لم يُحدد أي سعر بعد
        public ExchangeRate GetCurrentExchangeRate()
        {
            return _sql.LoadData<ExchangeRate, dynamic>("spGetCurrentExchangeRate", null, _sql.GetConnectionName()).FirstOrDefault();
        }

        public void CreateExchangeRate(decimal rate, int userId)
        {
            var p = new DynamicParameters();

            p.Add("@Rate", rate);
            p.Add("@UserId", userId);

            _sql.SaveData("spCreateExchangeRate", p, _sql.GetConnectionName());
        }
    }
}
