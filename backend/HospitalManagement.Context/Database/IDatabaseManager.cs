using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Context.Database
{
    public interface IDatabaseManager
    {
        IDbConnection GetConnection { get; }

        void CloseConnection();
    }
}
