using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Helpers
{
    internal class QueryHelper
    {
        public static IEnumerable<DbProperty> GetDbProperties<T>(T entity, ref string? tableName)
        {
            IEnumerable<DbProperty> properties = DbProperty.SetProperty(typeof(T), entity);
            if (string.IsNullOrEmpty(tableName)) tableName = DbTableHelper.GetTableName(typeof(T));
            return properties;

        }
    }
}
