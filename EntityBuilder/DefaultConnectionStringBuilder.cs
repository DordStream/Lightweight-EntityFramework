using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    internal static class DefaultConnectionStringBuilder
    {
        public static ConnectionStringBuilder UseDefaultBuilder(string databaseName,string instanceName= "SQLEXPRESS")
        {
            ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder();
            connectionStringBuilder.DatabaseName = databaseName;
            connectionStringBuilder.DataSource = ".\\" + instanceName;
            connectionStringBuilder.TrustedConnection = true;
            connectionStringBuilder.MultipleActiveResultSets = true;
            connectionStringBuilder.IntegratedSecurity = true;
            connectionStringBuilder.TrustServerCertificate = true;
            return connectionStringBuilder;
        }
    }
}
