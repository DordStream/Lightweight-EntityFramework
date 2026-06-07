using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public static class ConvertToIEnumerableExtension
    {
       
      
        public static IEnumerable<T>? ToEnumerable<T>(this DbEntity entity) where T : class
        {
            QueryBuilder queryBuilder = new QueryBuilder(entity);
            string query = queryBuilder.Build<T>();
         
            var databaseValue = entity.DatabaseValues;
             IEnumerable<T>? value = entity.Engine.GetReader<T>(query, databaseValue,entity.HandlingDatabaseProcess);

           entity.WhereQuery = "";
            entity.TakeQuery = "";
            entity.GroupByQuery ="";
            entity.OrderQuery = "";
            entity.DatabaseValues = null;
            return value;
        }
       
        public static Task<IEnumerable<T>?> ToEnumerableAsync<T>(this DbEntity entity) where T : class
        {
            Task<IEnumerable<T>?> values = Task.Run(() => { }).ContinueWith(t => ToEnumerable<T>(entity));
            return values;
        }

        public static IEnumerable<dynamic>? ToEnumerable(this DbEntity entity, string tableName)
        {
            if (entity.TableName == null) throw new DatabaseException("the table name can not be null or empty for anonymous object. use includeTable to include the table name");
            string query = SelectQueryBuilder.SelectAllSQL(tableName);
            IEnumerable<dynamic>? value = entity.Engine.GetReader(tableName, query, null,entity.HandlingDatabaseProcess);

            return value;
        }
        public static Task<IEnumerable<dynamic>?> ToEnumerableAsync(this DbEntity entity,string tableName)
        {
            Task<IEnumerable<dynamic>?> values = Task.Run(() => { }).ContinueWith(t => ToEnumerable(entity,tableName));
            return values;
        }

    }
}
