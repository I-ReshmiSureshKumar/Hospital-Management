using HospitalManagement.Context.Common;
using HospitalManagement.Context.Database;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagement.Repository
{
    public class DatabaseManagerImpl: IDatabaseManager
    {
        private IDbConnection _dbConnection;

        private string connectionString { get; set; }

        private DatabaseManagerImpl()
        {
            connectionString = AppSettings.Database.ConnectionString;
        }

        public IDbConnection GetConnection
        {
            get
            {
                _dbConnection = new SqlConnection(connectionString);

                if(_dbConnection.State != ConnectionState.Open)
                {
                    _dbConnection.Open();
                }
                return _dbConnection;
            }
        }

        public  void CloseConnection()
        {
            if(_dbConnection.State == ConnectionState.Open)
            {
                _dbConnection.Close();
            }
        }
    }
}
