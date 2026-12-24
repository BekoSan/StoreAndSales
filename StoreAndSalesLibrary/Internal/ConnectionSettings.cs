using System;
using System.Configuration;

namespace StoreAndSalesLibrary.Internal
{
    public static class ConnectionSettings
    {
        // متغير البيئة STORESALES_CONNECTION (للمطور فقط) يغلب إعداد ConnectionName في App.config
        public static string Name
        {
            get
            {
                string fromEnvironment = Environment.GetEnvironmentVariable("STORESALES_CONNECTION");
                return string.IsNullOrWhiteSpace(fromEnvironment)
                    ? ConfigurationManager.AppSettings["ConnectionName"]
                    : fromEnvironment.Trim();
            }
        }
    }
}
