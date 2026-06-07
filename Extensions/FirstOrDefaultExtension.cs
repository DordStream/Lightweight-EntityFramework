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
    public static class FirstOrDefaultExtension
    {


        private static (string query, List<(string Name,object Value)> values) firstOrDefault<T>(DatabaseEngine engine, (string JoinCondition, IEnumerable<(string Name, object Value, string Operator)> ColumnValue)? Values =null, Expression<Func<T, bool>>? expression = null) where T : class
        {
            string query = "";
            List<(string Name, object Value)>? databaseValue = null;
        
            string tableName = EntityHelper.GetTableName(typeof(T));
            if (expression == null)
            {
                query = SelectQueryBuilder.FirstSqlQuery(tableName);
            }
            else
            {
                databaseValue = new List<(string Name, object Value)>();
                var expressionHelper = Values;
                string conditionalOperator = expressionHelper?.JoinCondition;
                var columns = expressionHelper?.ColumnValue.ToArray();

                if (columns.Length > 1)
                {
                    query = SelectQueryBuilder.FirstSqlQuery(tableName, columns[0].Name, columns[1].Name, columns[0].Operator, columns[1].Operator, conditionalOperator);
                    databaseValue.Add((columns[0].Name, columns[0].Value));
                    databaseValue.Add((columns[1].Name, columns[1].Value));
                }
                else
                {
                    query = SelectQueryBuilder.FirstSqlQuery(tableName, columns[0].Name, columns[0].Operator);

                    databaseValue.Add((columns[0].Name, columns[0].Value));

                }
            }
           
            return (query, databaseValue);
        }
        public static T? FirstOrDefault<T>(this EntitySet<T> entity, Expression<Func<T, bool>>? expression =null) where T : class
        {

            if (expression != null)
            {
                ExpressionHelper.IncludedObject = entity.IncludedObject;
            var columnValues = ExtensionHelper.GetExpressionDetails<T>(expression, entity);
                var result = firstOrDefault(entity.Engine, columnValues, expression);
                IEnumerable<T>? values = entity.Engine.GetReader<T>(result.query, result.values, entity.HandlingDatabaseProcess);
                return values?.FirstOrDefault();

            }
            var r = firstOrDefault<T>(entity.Engine);
            IEnumerable<T>? _v = entity.Engine.GetReader<T>(r.query, r.values, entity.HandlingDatabaseProcess);
            return _v?.FirstOrDefault();


        }
        public static T? FirstOrDefault<T>(this DbEntity entity, Expression<Func<T, bool>>? expression = null) where T : class
        {
            if (expression != null)
            {
                ExpressionHelper.IncludedObject = entity.IncludedObject;
                var columnValues = ExtensionHelper.GetExpressionDetails<T>(expression, entity);
                var result = firstOrDefault(entity.Engine, columnValues, expression);
                IEnumerable<T>? values = entity.Engine.GetReader<T>(result.query, result.values, entity.HandlingDatabaseProcess);
                return values?.FirstOrDefault();

            }
            var r = firstOrDefault<T>(entity.Engine);
            IEnumerable<T>? _v = entity.Engine.GetReader<T>(r.query, r.values, entity.HandlingDatabaseProcess);
            return _v?.FirstOrDefault();

        }
    }
}
