using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Quic;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.EntityBuilder
{
    internal class SelectQueryBuilder
    {
        public static string SelectAllSQL(string tableName)
        {
            StringBuilder queryBuilder = new StringBuilder();
            queryBuilder.AppendLine($"SELECT * FROM  {tableName}");
            return queryBuilder.ToString();
        }
        public static string FirstSqlQuery(string tableName,string column1,string column2, string operator1,string operator2,string joinCondition)
        {
            string query = $"SELECT TOP 1 * FROM {tableName} WHERE {column1} {operator1} @{column1} {joinCondition} {column2} {operator2} @{column2}";
            return query;
        } 
        public static string FirstSqlQuery(string tableName,string column1,string operator1)
        {
            string query = $"SELECT TOP 1 * FROM {tableName} WHERE {column1} {operator1} @{column1}";
            return query;
        } 
        public static string FirstSqlQuery(string tableName)
        {
            string query = $"SELECT TOP 1 * FROM {tableName}";
            return query;
        }
        public static string RangeSqlQuery(string tableName, string column)
        {
            string query = $"SELECT * FROM {tableName} WHERE {column} BETWEEN  @value1 AND @value2";
            return query;
        }
        public static string TakeQuery(int? number)
        {
            string query = " ";
            if(number == null || number == 0)
            {
                query += "* ";
            }
            else
            {
                query += "TOP " + number + " * ";
            }
            return query;
        }
        public static string WhereQuery(string column1,string @operator )
        {
            string query = column1 +" "+ @operator +" @" + column1;
            return query;
        }
        public static string WhereQuery(string column1, string @operator1,string column2,string @operator2, string joinCondition)
        {
            string query = column1 + " " + @operator1 + " @" +column1 +"  " + joinCondition + "  " + column2 +" " + operator2 +" @" + column2;
            return query;
        }
        public static string ContainsQuery(string column1, bool ignoreCase)
        {
            string query = column1 + "  LIKE " + "  @" + column1;
            if (ignoreCase)
            {
                query = "UPPER("+ column1 +")" + "  LIKE " + " UPPER(@" + column1 + ")";
            }
            return query;
        }
        public static string ContainsQuery(string column1,  string column2, string joinCondition, bool ignoreCase)
        {
            string query = column1 + "  LIKE " + "  @" + column1 +"  " + joinCondition +" " +column2 + "  LIKE  " + "@" + column2;
            if (ignoreCase)
            {
                query = "UPPER(" + column1 + ")" + "  LIKE " + "UPPER(@" + column1 + ")" +" "+ joinCondition + "  " + "UPPER("+ column2 +")" + "  LIKE" + "  UPPER(@" + column2 + ")";
            }
            return query;
        }
        public static string OrderQuery(string column,string orderType = "DESC")
        {
            string query = " ORDER BY  " + column + "  " + orderType;
            return query;
        }
        public static string GroupByQuery(string column)
        {
            string query = " GROUP BY  " + column;
            return query;
        }
        public static string BuildSelectByColumns(string tableName,params string[] columns)
        {
            StringBuilder queryBuilder = new StringBuilder();
            string columnQuery = BuildColumns(columns);
            queryBuilder.AppendLine($"SELECT {columnQuery}  FROM  {tableName}");
            return queryBuilder.ToString();
        }
        public static string BuildDistinct(string tableName, string columns, string? condition = null)
        {
            StringBuilder queryBuilder = new StringBuilder();

            string conditionQuery = !string.IsNullOrEmpty(condition) ? "WHERE "+ condition : "";
            string columnQuery = BuildColumns(columns);
            queryBuilder.AppendLine($"SELECT  DISTINCT {columns} FROM {tableName} As DistincTTable  {conditionQuery}");
            return queryBuilder.ToString();
        }
     
        public static string BuildCount(string tableName, string Column, string? condition = null)
        {
            StringBuilder queryBuilder = new StringBuilder();

            string conditionQuery = !string.IsNullOrEmpty(condition) ? "WHERE "+ condition : "";
            if (Column == "*")
            {
                queryBuilder.AppendLine($"SELECT COUNT(*) FROM {tableName}  {conditionQuery}");
            }
            else
            {
                queryBuilder.AppendLine($"SELECT COUNT({Column}) FROM {tableName} AS TotalCount  {conditionQuery}");
            }
            return queryBuilder.ToString();
        }
        public static string BuildAVG(string tableName,string Column, string? condition = null)
        {
            StringBuilder queryBuilder = new StringBuilder();
            string conditionQuery = !string.IsNullOrEmpty(condition) ? "WHERE "+ condition : "";
            queryBuilder.AppendLine($"SELECT AVG({Column}) FROM {tableName} AS TotalAVG {conditionQuery}");
            return queryBuilder.ToString();
        }
        public static string BuildSum(string tableName,string Column,string? condition =null)
        {
            StringBuilder queryBuilder = new StringBuilder();
            string conditionQuery = !string.IsNullOrEmpty(condition) ? "WHERE "+ condition : "";
            queryBuilder.AppendLine($"SELECT SUM({Column}) FROM {tableName} AS TotalSum  {conditionQuery}");
            return queryBuilder.ToString();
        }
        public static string BuildMin(string tableName,string Column, string? condition = null)
        {
            StringBuilder queryBuilder = new StringBuilder();
            string conditionQuery = !string.IsNullOrEmpty(condition) ? "WHERE "+ condition : "";
            queryBuilder.AppendLine($"SELECT MIN({Column}) FROM {tableName} As TotalMin  {conditionQuery}");
            return queryBuilder.ToString();
        }
        public static string BuildMax(string tableName,string Column, string? condition = null)
        {
            StringBuilder queryBuilder = new StringBuilder();
            string conditionQuery = !string.IsNullOrEmpty(condition) ? "WHERE "+ condition : "";
            queryBuilder.AppendLine($"SELECT MAX({Column}) FROM {tableName}  As TotalMax  {conditionQuery}");
            return queryBuilder.ToString();
        }
        public static string SelectQuery(string TableName,string ColumnName)
        {
            string query = "SELECT * FROM " + TableName + " WHERE " + ColumnName + " =@"+ColumnName;
            return query;

        }
        public static string InnerJoinQuery(string TableName,string table2, Type type, string table1ForeignKey,string table2PrimaryKey)
        {
            string query = "SELECT " + GetPropertyNameFromType(type) + " FROM "+ TableName +" INNER JOIN " + table2 + " ON " +TableName +"." + table1ForeignKey +"= "+table2 +"."+ table2PrimaryKey;
            return query;
        }
       
      private static string GetPropertyNameFromType(Type type)
        {
            StringBuilder stringBuilder = new StringBuilder();
            var propertyInfos = type.GetProperties();
            bool isForeignFound = false;
            foreach (PropertyInfo propertyInfo in propertyInfos)
            {
                stringBuilder.Append(type.Name +"." + propertyInfo.Name +",");
              
                if (!isForeignFound)
                {
                    MethodInfo[] accessor = propertyInfo.GetAccessors();

                    ForeignKeyAttribute? foreignKeyAttribute = propertyInfo.GetCustomAttribute<ForeignKeyAttribute>();
                    if (accessor[0].IsVirtual && accessor[1].IsVirtual && propertyInfo.PropertyType.IsClass || foreignKeyAttribute !=null)
                    {
                        isForeignFound = true;
                        string innerStringType = GetPropertyNameFromType(propertyInfo.PropertyType);
                        stringBuilder.Append(innerStringType +",");
                      
                     
                       
                    }
                }
               
            }
            string trimmedValue = stringBuilder.ToString().Trim().TrimEnd(',');
            return trimmedValue;
        }
    
        private static string BuildColumns(params string[] columns)
        {
            StringBuilder queryBuilder = new StringBuilder();
            foreach(string column in columns)
            {
                queryBuilder.Append(column + ",");
            }
            return queryBuilder.ToString().Trim().TrimEnd(',');
        }
    }
}
