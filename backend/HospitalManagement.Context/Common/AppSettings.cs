using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Context.Common
{
    public class AppSettings
    {
        public static DatabaseConfig Database { get; set; }
        public static IdentityConfig Identity { get; set; }

    }

    public class DatabaseConfig
    {
        public string DatabaseName { get; set; }
        public string ConnectionString { get; set; }
    }

    public class IdentityConfig
    {
        public string JwtKey { get; set; }
        public int TokenExpiryTimespan { get; set; }
    }
}
