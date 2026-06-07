using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.EntityBuilder
{
    public class QueryBuilder
    {
        DbEntity DbEntity { get; set; }
        
        public QueryBuilder(DbEntity entity) {
            DbEntity = entity;
        }
       

        public string Build<T>()
        {
            StringBuilder builder = new StringBuilder();
            string tableName = string.IsNullOrEmpty(DbEntity.TableName) ? EntityHelper.GetTableName(typeof(T)) : DbEntity.TableName;
            if (string.IsNullOrEmpty(tableName)) throw new DatabaseException("the table name can not be null or empty");
            builder.AppendLine("SELECT ");
            string takeQuery = SelectQueryBuilder.TakeQuery(DbEntity.TakeNumber);
            builder.AppendLine(takeQuery + " FROM " + tableName +" ");
            builder.AppendLine(DbEntity.WhereQuery);
            builder.AppendLine(DbEntity.GroupByQuery);
            builder.AppendLine(DbEntity.OrderQuery);
            string query = builder.ToString().Trim();
            DbEntity.WhereQuery = "";
            DbEntity.GroupByQuery = "";
            DbEntity.OrderQuery = "";
            return query;
        }
        public static string Build(string tableName,DbEntity dbEntity)
        {
            StringBuilder builder = new StringBuilder();
            if (string.IsNullOrEmpty(tableName)) throw new DatabaseException("the table name can not be null or empty");
            builder.AppendLine("SELECT ");
            string takeQuery = SelectQueryBuilder.TakeQuery(dbEntity.TakeNumber);
            builder.AppendLine(takeQuery + " FROM " + tableName +" ");
            builder.AppendLine(dbEntity.WhereQuery);
            builder.AppendLine(dbEntity.GroupByQuery);
            builder.AppendLine(dbEntity.OrderQuery);
            string query = builder.ToString().Trim();
            dbEntity.WhereQuery = "";
            dbEntity.GroupByQuery = "";
            dbEntity.OrderQuery = "";
            return query;
        }
        public static string Build<T>(EntitySet<T> entitySet) where T:class
        {

            StringBuilder builder = new StringBuilder();
            string tableName = string.IsNullOrEmpty(entitySet.TableName) ? EntityHelper.GetTableName(typeof(T)) : entitySet.TableName;
            if (string.IsNullOrEmpty(tableName)) throw new DatabaseException("the table name can not be null or empty"); builder.AppendLine("SELECT ");
            string takeQuery = SelectQueryBuilder.TakeQuery(entitySet.TakeNumber);
            builder.AppendLine(takeQuery + "  FROM  " + tableName + " ");
            builder.AppendLine(entitySet.WhereQuery);
            builder.AppendLine(entitySet.GroupByQuery);
            builder.AppendLine(entitySet.OrderQuery);
            string query = builder.ToString().Trim();
            entitySet.WhereQuery = "";
            entitySet.GroupByQuery = "";
            entitySet.OrderQuery = "";
            return query;
        }
    }
}
