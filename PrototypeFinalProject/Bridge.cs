using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeFinalProject
{
    internal class Bridge
    {
        private string DatabaseName;
        private string connectionString;
        private static Bridge instance;
        public Bridge()
        {

        }

        public static Bridge GetInstance()
        {
            if (instance == null)
            {
                instance = new Bridge();
            }
            return instance;
        }


        public string GetDatabaseName()
        {
            return DatabaseName;
        }

        public void SetDatabaseName(string paramDatabaseName)
        {
            DatabaseName = paramDatabaseName;
        }

        public void SetConnectionString(string paramConnectionString)
        {
            connectionString = paramConnectionString;
        }

        public string GetConnectionString() {
            return connectionString;
        }
    }
}
