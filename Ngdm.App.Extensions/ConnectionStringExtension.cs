using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions
{
    public static class ConnectionStringExtension
    {
        public static string ToSqlConnection(this string entityConnection)
        {
            entityConnection = entityConnection.Replace("metadata=res://*/NGDM.csdl|res://*/NGDM.ssdl|res://*/NGDM.msl;provider=System.Data.SqlClient;provider connection string=\"", "");
            entityConnection = entityConnection.Replace("MultipleActiveResultSets=True;App=EntityFramework\"", "");
            return entityConnection;
        }
    }
}
