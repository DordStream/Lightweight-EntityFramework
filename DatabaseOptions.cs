using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public class DatabaseOptions
    {
        private bool connectionAlive = false;
        public string? ConnectionString { get; set; }
        public DbConnection? Connection { get; set; }
        public ConnectionStringBuilder? ConnectionStringBuilder { get; set; }
        public bool ConnectionAlive { get { return connectionAlive; } set { connectionAlive = value; } }
    }
}
