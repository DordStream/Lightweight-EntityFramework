using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace BcwebtonTechnologies.EntityFramework
{
    public static class AverageEntityExtension
    {

        public static decimal Average<TIn>(this DbEntity entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn : class
        {
            decimal value = 0;
            if (conditionExpression != null)
            {
                ExpressionHelper.IncludedObject = entity.IncludedObject;
                var expression = ExtensionHelper.GetExpressionDetails(conditionExpression, entity);
                var details = GetQueryWithCondition(columnExpression, expression);

               var result = entity.Engine.GetReader<decimal>(details.Query, details.DatabaseValue, entity.HandlingDatabaseProcess);
                value = result?.FirstOrDefault() ?? 0;
            }
            else
            {
                string query = GetQueryWithoutCondition(columnExpression);

                var result = entity.Engine.GetReader<decimal>(query, null, entity.HandlingDatabaseProcess);
                value = result?.FirstOrDefault() ?? 0;

            }
            return value;
        }
        public static Task<decimal> AverageAsync<TIn>(this DbEntity entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn : class 
        {
          
            Task<decimal> value = Task.Run(() => Average<TIn>(entity, columnExpression, conditionExpression));
        
            return value;
        }
          public static Task<decimal> AverageAsync<TIn>(this EntitySet<TIn> entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn : class 
        {
          
            Task<decimal> value = Task.Run(() => Average<TIn>(entity, columnExpression, conditionExpression));
        
            return value;
        }

        public static decimal Average<TIn>(this EntitySet<TIn> entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn : class
        {
            decimal value = 0;
            if (conditionExpression != null)
            {

                ExpressionHelper.IncludedObject = entity.IncludedObject;
                var expression = ExtensionHelper.GetExpressionDetails(conditionExpression, entity);
                var details = GetQueryWithCondition(columnExpression, expression);

               var result = entity.Engine.GetReader<decimal>(details.Query, details.DatabaseValue, entity.HandlingDatabaseProcess);
                value = result?.FirstOrDefault() ?? 0;
            }
            else
            {
                string query = GetQueryWithoutCondition(columnExpression);

               var result = entity.Engine.GetReader<decimal>(query, null, entity.HandlingDatabaseProcess);
                value = result?.FirstOrDefault() ?? 0;

            }
            return value;
        }




        private static string GetQueryWithoutCondition<TIn>(Expression<Func<TIn, object>> columnExpression)
        {
            string tableName = EntityHelper.GetTableName(typeof(TIn));
            string columnName = ExtensionHelper.GetNameFromExpression(columnExpression);
            string query = SelectQueryBuilder.BuildAVG(tableName, columnName);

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

            string query = SelectQueryBuilder.BuildAVG(tableName, columnName, whereQuery);

            return (query, list);
        }

    }
}
