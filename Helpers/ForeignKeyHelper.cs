using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using DordStream.Builder.ClassBuilder;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    internal class ForeignKeyHelper
    {

        public static dynamic GetForeignWithAnonymousObject(string foreignTableName,string foreignColumnName,object value, DbConnection dbConnection)
        {
           DbDataReader reader = GetForeignDataReader(foreignTableName, foreignColumnName, value, dbConnection);
            dynamic? result = Helper.ConvertDbDataReaderToObject(reader, foreignTableName,null)?.FirstOrDefault();
           
            if (result == null) throw new DatabaseException("the foreign data is null");
            return result;
        }
        public static T GetForeignWithGenericObject<T>(T item, string foreignTableName, string foreignColumnName, object value, DbConnection dbConnection) where T: class
        {
            DbDataReader reader = GetForeignDataReader(foreignTableName,foreignColumnName, value, dbConnection);
            T? result = Helper.ConvertDbDataReader(item, reader,null)?.FirstOrDefault();
            if (result == null) throw new DatabaseException("the foreign data is null");
            return result;
        }
        private static DbDataReader GetForeignDataReader(string foreignTableName, string foreignColumnName, object value, DbConnection dbConnection)
        {
            string query = SelectQueryBuilder.SelectQuery(foreignTableName, foreignColumnName);
            DbCommand command = dbConnection.CreateCommand();
            command.CommandText = query;
            DbParameter parameter = command.CreateParameter();
            parameter.ParameterName = "@" + foreignColumnName;
            parameter.Value = value;
            command.Parameters.Add(parameter);
            DbDataReader reader = command.ExecuteReader();
            return reader;
        }
        public static IEnumerable<(string Column, string ForeignTableName, string ForeignColumn)>? GetForeignKeys(string tableName,DbConnection connection)
        {
            string[] RestrictionForeignKey = new string[4];
            RestrictionForeignKey[2] = tableName;
            List<(string TableName, string ForeignTableName, string ForeignColumn)>? values = null;
            using (DataTable dataTable = connection.GetSchema("ForeignKeys", RestrictionForeignKey))
            {


                if (dataTable.Rows.Count > 0) {
                    DataTableReader dataTableReader = new DataTableReader(dataTable);
                   
                    if (dataTableReader.HasRows)
                    {
                        values = new List<(string TableName, string ForeignTableName, string ForeignColumn)>();
                        using (dataTableReader)
                        {
                            while (dataTableReader.Read())
                            {
                               
                                string? foreignKeyName = dataTableReader[2]?.ToString().Trim();
                                if (!string.IsNullOrEmpty(foreignKeyName))
                                {
                                    string[] foreignKeyNames = foreignKeyName.Split('_', StringSplitOptions.RemoveEmptyEntries);
                                    string currentTableName = foreignKeyNames[1].Trim();
                                    string foreignTableName = foreignKeyNames[2].Trim();
                                    string foreignColumnName = foreignKeyNames[3].Trim();
                                    string currentColumnName = foreignKeyNames[4].Trim();
                                    var item = (currentColumnName, foreignTableName, foreignColumnName);
                                       values.Add(item);
                                }
                            }
                        }
                    }
                }
            }
            return values;
        }





    }
}
