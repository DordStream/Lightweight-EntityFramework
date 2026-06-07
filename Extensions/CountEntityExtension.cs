using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System.Runtime.CompilerServices;
using System.Runtime;

namespace BcwebtonTechnologies.EntityFramework
{
    public static class CountEntityExtension
    {

        public static int  Count<TIn>(this DbEntity entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn : class
        {
            int value = 0;
            if (conditionExpression != null)
            {

                ExpressionHelper.IncludedObject = entity.IncludedObject;
                var expression = ExtensionHelper.GetExpressionDetails(conditionExpression, entity);
                var details = GetQueryWithCondition(columnExpression, expression);

                var result = entity.Engine.GetReader<int>(details.Query, details.DatabaseValue, entity.HandlingDatabaseProcess);
                value = result?.FirstOrDefault() ?? 0;
              
            }
            else
            {
                string query = GetQueryWithoutCondition(columnExpression);

                var result = entity.Engine.GetReader<int>(query, null, entity.HandlingDatabaseProcess);
                value = result?.FirstOrDefault() ?? 0;

            }
            return value;
        }
        public static int Count<TIn>(this DbEntity Entity) where TIn : class
        {
            string tableName = EntityHelper.GetTableName(typeof(TIn));
            string query = SelectQueryBuilder.BuildCount(tableName, "*");

            IEnumerable<int>? value = Entity.Engine.GetReader<int>(query, null, Entity.HandlingDatabaseProcess);
            int result = value?.FirstOrDefault() ?? 0;
            return result;
        }
        public static Task<int> CountAsync<TIn>(this DbEntity entity) where TIn:class
        {
            Task<int> result = Task.Run(() => Count<TIn>(entity));
            return result;
        }
        public static int Count<TIn>(this EntitySet<TIn> entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn : class
        {
            int value = 0;
            if (conditionExpression != null)
            {

                ExpressionHelper.IncludedObject = entity.IncludedObject;
                var expression = ExtensionHelper.GetExpressionDetails(conditionExpression, entity);
                var details = GetQueryWithCondition(columnExpression, expression);

                var result = entity.Engine.GetReader<int>(details.Query, details.DatabaseValue, entity.HandlingDatabaseProcess);
                value = result?.FirstOrDefault() ?? 0;
             
            }
            else
            {
                string query = GetQueryWithoutCondition(columnExpression);

                var result = entity.Engine.GetReader<int>(query, null, entity.HandlingDatabaseProcess);
                value = result?.FirstOrDefault() ?? 0;

            }
            return value;
        }
        public static int Count<TIn>(this EntitySet<TIn> Entity) where TIn : class
        {
            string tableName = EntityHelper.GetTableName(typeof(TIn));
            string query = SelectQueryBuilder.BuildCount(tableName, "*");

            IEnumerable<int>? value = Entity.Engine.GetReader<int>(query, null, Entity.HandlingDatabaseProcess);
            int result = value?.FirstOrDefault() ?? 0;
            return result;
        }
        public static Task<int> CountAsync<TIn>(this DbEntity Entity, Expression<Func<TIn, object>> expression) where TIn : class
        {
         
            Task<int> value = Task.Run(() => Count(Entity, expression));
            return value;
        }
        private static string GetQueryWithoutCondition<TIn>(Expression<Func<TIn, object>> columnExpression)
        {
            string tableName = EntityHelper.GetTableName(typeof(TIn));
            string columnName = ExtensionHelper.GetNameFromExpression(columnExpression);
            string query = SelectQueryBuilder.BuildCount(tableName, columnName);

            return query;
        }
        private static (string Query, List<(string Name, object Value)> DatabaseValue) GetQueryWithCondition<TIn>(Expression<Func<TIn, object>> columnExpression, (string JoinCondition, IEnumerable<(string Name, object Value, string Operator)> ColumnValue) expressiionHelper)
        {
            string tableName = EntityHelper.GetTableName(typeof(TIn));
            string columnName = ExtensionHelper.GetNameFromExpression(columnExpression);
            string? whereQuery = null;
            var list = new List<(string Name, object Value)>();
            string conditionalOperator = expressiionHelper.JoinCondition;
            var columns = expressiionHelper.ColumnValue.ToArray();

            if (columns.Any())
            {
                if (columns.Length > 1)
                {
                    whereQuery = SelectQueryBuilder.WhereQuery(columns[0].Name, columns[0].Operator, columns[1].Name, columns[1].Operator, conditionalOperator);
                    list.Add((columns[0].Name, columns[0].Value));
                    list.Add((columns[1].Name, columns[1].Value));

                }
                else
                {

                    whereQuery = SelectQueryBuilder.WhereQuery(columns[0].Name, columns[0].Operator);
                    list.Add((columns[0].Name, columns[0].Value));
                }

            }

            string query = SelectQueryBuilder.BuildCount(tableName, columnName, whereQuery);

            return (query, list);
        }

    }
}
