using order_api_csharp.models;
using Microsoft.Extensions.Logging;
namespace order_api_csharp.services;
    public class MetricService
    {
        public int ActiveUsers()
        {
            return DB.UserCount();
        }
    }
