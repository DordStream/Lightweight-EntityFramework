using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BcwebtonTechnologies.EntityFramework.Extensions
{
    public static class RangeExtension
    {
        private static (string query, List<(string Name, object Value)> values) _range<T>(DatabaseEngine engine, Expression<Func<T, object>> expression, object value1, object value2) where T : class
        {
          
            List<(string Name, object Value)> values = new List<(string Name, object Value)>();
            string TableName = EntityHelper.GetTableName(typeof(T));
            string columnName = ExtensionHelper.GetNameFromExpression(expression);
            string query = SelectQueryBuilder.RangeSqlQuery(TableName, columnName);
            values.Add(("value1", value1));
            values.Add(("value2", value2));
            return (query,values);
        }
        public static IEnumerable<T>? Range<T>(this EntitySet<T> entity, Expression<Func<T, object>> expression,object value1,object value2) where T : class
        {
            ExpressionHelper.IncludedObject = entity.IncludedObject;
            var r =_range(entity.Engine,expression,value1,value2);

            IEnumerable<T>? result = entity.Engine.GetReader<T>(r.query, r.values,entity.HandlingDatabaseProcess);
            return result;
        }
          public static IEnumerable<T>? Range<T>(this DbEntity entity, Expression<Func<T, object>> expression,object value1,object value2) where T : class
        {
            ExpressionHelper.IncludedObject = entity.IncludedObject;
         var r = _range(entity.Engine,expression,value1,value2);

            IEnumerable<T>? result = entity.Engine.GetReader<T>(r.query, r.values,entity.HandlingDatabaseProcess);
            return result;
        }


    }
}
