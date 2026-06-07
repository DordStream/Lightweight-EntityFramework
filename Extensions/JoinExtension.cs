using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BcwebtonTechnologies.EntityFramework.Extensions
{
    public static class JoinExtension
    {

        private static (string query, List<(string Name, object Value)> values) _join<T>(DatabaseEngine engine, Expression<Func<T, object>> expression) where T : class
        {
            string query = "";
            List<(string Name, object Value)>? databaseValue = null;

            string tableName = EntityHelper.GetTableName(typeof(T));
            string memberName = ExtensionHelper.GetNameFromExpression(expression);
           PropertyInfo? propertyInfo = typeof(T).GetProperty(memberName);
            if (propertyInfo != null)
            {
                Type? type = propertyInfo.PropertyType;
                if (type !=null)
                {
                    var primaryKey = EntityHelper.GetPrimaryKey(type);
                    string table2 = EntityHelper.GetTableName(type);
                    var foriegnKey = EntityHelper.GetForeignKeys(typeof(T));
                    if (foriegnKey == null) throw new DatabaseException("the entity does not contain foreign key");
                    query = SelectQueryBuilder.InnerJoinQuery(tableName, table2, typeof(T), foriegnKey, primaryKey);
              

                }

            }

            return (query,databaseValue);
        }
        public static IEnumerable<T>? Join<T>(this EntitySet<T> entity, Expression<Func<T, object>> expression) where T : class
        {
            ExpressionHelper.IncludedObject = entity.IncludedObject;
            var r  =_join(entity.Engine, expression);

            IEnumerable<T>? values = entity.Engine.GetReader<T>(r.query,r.values, null);
            return values;

        }
        public static IEnumerable<T>? Join<T>(this DbEntity entity, Expression<Func<T, object>> expression) where T : class
        {
            ExpressionHelper.IncludedObject = entity.IncludedObject;

            var r =_join(entity.Engine, expression);

            IEnumerable<T>? values = entity.Engine.GetReader<T>(r.query, r.values, null);
            return values;

        }



    }
}
