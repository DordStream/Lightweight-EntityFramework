using BcwebtonTechnologies.EntityFramework.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Helpers
{
    internal class IndexKeyHelper
    {

        public static void CreateIndex(Type type, DatabaseEngine databaseEngine,string tableNames)
        {
           
                string query = CreateQuery(type, tableNames);
                if (!string.IsNullOrEmpty(query))
                {
                    Console.WriteLine(query);
                    databaseEngine.ExecuteScalar(query);
                }
            
        }
        private static string GetColumnNames(Type type, string tableName)
        {
            StringBuilder builder = new StringBuilder();
            PropertyInfo[] propertyInfos = type.GetProperties();
            foreach (PropertyInfo property in propertyInfos)
            {
                IndexKeyAttribute? indexKey = property.GetCustomAttribute<IndexKeyAttribute>();
                if (indexKey != null)
                {
                    string ColumnName = DbTableHelper.GetColumnName(property);
                    builder.Append(ColumnName +",");
                }
            }
            string trimmedString = builder.ToString().Trim().Trim(',');
            return trimmedString;
        }
        private static string CreateQuery(Type type,string tableName)
        {
            string columnNames = GetColumnNames(type,tableName);
            if (!string.IsNullOrEmpty(columnNames))
            {
                string columnName = "(" + columnNames +")";
                string query = "CREATE INDEX " + tableName + "_" + "index" +" ON "+ tableName +columnName;
                
                return query;
            }
            else
            {
                return string.Empty;
            }
           
        }

    }
}
