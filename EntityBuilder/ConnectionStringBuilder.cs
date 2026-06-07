using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{

    public class ConnectionStringBuilder
    {
        public string? DataSource { get; set; }
        public int? ConnectionTimeOut { get; set; }
        public string? DatabaseName { get; set; }
        public int? ConnectRetryCount { get; set; }
        public int? ConnectRetryInterval { get; set; }
        public bool? Encrypt { get; set; }
        public bool? IntegratedSecurity { get; set; }
        public bool? TrustServerCertificate { get; set; }
        public bool? MultipleActiveResultSets { get; set; }
        public bool? PersistSecurityInfo { get; set; }
        public string? Password { get; set; }
        public string? UserName { get; set; }
        public bool? UserInstance { get; set; }
        public bool? TrustedConnection { get; set; }

        public string? BuildConnectionString()
        {
            string? connectionString = BuildConnectionString(this);
            return connectionString;
        }
        public static ConnectionStringBuilder UseDefaultBuilder(string databaseName, string instanceName = "SQLEXPRESS")
        {
            return DefaultConnectionStringBuilder.UseDefaultBuilder(databaseName,instanceName);
        }

        public static string? BuildConnectionString(ConnectionStringBuilder? connectionString)
        {
            if (connectionString != null)
            {
                SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder();
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.ConnectionTimeOut, (builder) => builder.ConnectTimeout = connectionString.ConnectionTimeOut.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.DataSource, (builder) => builder.DataSource = connectionString.DataSource);
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.DatabaseName, (builder) => builder.InitialCatalog = connectionString.DatabaseName);
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.ConnectRetryCount, (builder) => builder.ConnectRetryCount = connectionString.ConnectRetryCount.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.ConnectRetryInterval, (builder) => builder.ConnectRetryInterval = connectionString.ConnectRetryInterval.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.Encrypt, (builder) => builder.Encrypt = connectionString.Encrypt.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.IntegratedSecurity, (builder) => builder.IntegratedSecurity = connectionString.IntegratedSecurity.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.TrustServerCertificate, (builder) => builder.TrustServerCertificate = connectionString.TrustServerCertificate.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.MultipleActiveResultSets, (builder) => builder.MultipleActiveResultSets = connectionString.MultipleActiveResultSets.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.PersistSecurityInfo, (builder) => builder.PersistSecurityInfo = connectionString.PersistSecurityInfo.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.TrustedConnection, (builder) => builder.Add("Trusted_Connection", connectionString.TrustedConnection.GetValueOrDefault()));

                SetConnectionStringBuilder(connectionStringBuilder, connectionString.Password, (builder) => builder.Password = connectionString.Password);
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.UserName, (builder) => builder.UserID = connectionString.UserName);
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.UserInstance, (builder) => builder.UserInstance = connectionString.UserInstance.GetValueOrDefault());
                SetConnectionStringBuilder(connectionStringBuilder, connectionString.TrustedConnection, (builder) => builder.Add("Trusted_Connection", connectionString.TrustedConnection.GetValueOrDefault()));

                return connectionStringBuilder.ConnectionString;
            }
            return null;

        }
        private static void SetConnectionStringBuilder(SqlConnectionStringBuilder sqlConnectionBuilder, object? value, Action<SqlConnectionStringBuilder> builderAction)
        {
            if (value != null)
            {
                builderAction(sqlConnectionBuilder);
            }
        }
    }
}
