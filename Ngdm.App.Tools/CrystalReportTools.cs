using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public class CrystalReportTools
    {
        public static TableLogOnInfo GetCrystalSqlConnection(string connectionString)
        {
            TableLogOnInfo tli = new TableLogOnInfo();
            System.Data.SqlClient.SqlConnectionStringBuilder builder = new System.Data.SqlClient.SqlConnectionStringBuilder(connectionString);
            tli.ConnectionInfo.ServerName = builder.DataSource;
            tli.ConnectionInfo.DatabaseName = builder.InitialCatalog;
            tli.ConnectionInfo.UserID = builder.UserID;
            tli.ConnectionInfo.Password = builder.Password;
            return tli;
        }


    }
}
