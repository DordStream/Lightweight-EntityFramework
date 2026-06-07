using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public static class SumEntityExtension
    {
        public  static decimal Sum<TIn>(this DbEntity entity,Expression<Func<TIn,object>> columnExpression,  Expression<Func<TIn, bool>>? conditionExpression=null) where TIn : class
        {
            decimal value = 0;
            if (conditionExpression != null)
            {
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
       public static decimal Sum<TIn>(this EntitySet<TIn> entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn : class
        {
            decimal value = 0;
            if (conditionExpression != null)
            {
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
        public static  Task<decimal> SumAsync<TIn>(this DbEntity Entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn: class
        {
            decimal value = Sum(Entity, columnExpression, conditionExpression);
            return Task.FromResult(value);
        } 
        public static  Task<decimal> SumAsync<TIn>(this EntitySet<TIn> Entity, Expression<Func<TIn, object>> columnExpression, Expression<Func<TIn, bool>>? conditionExpression = null) where TIn: class
        {
            decimal value = Sum(Entity, columnExpression, conditionExpression);
            return Task.FromResult(value);
        }
       private static string GetQueryWithoutCondition<TIn>(Expression<Func<TIn, object>> columnExpression)
        {
            string tableName = EntityHelper.GetTableName(typeof(TIn));
            string columnName = ExtensionHelper.GetNameFromExpression(columnExpression);
            string query = SelectQueryBuilder.BuildSum(tableName, columnName);

            return query;
        }
        private static (string Query, List<(string Name,object Value)> DatabaseValue) GetQueryWithCondition<TIn>(Expression<Func<TIn,object>> columnExpression, (string JoinCondition, IEnumerable<(string Name, object Value, string Operator)> ColumnValue) expressiionHelper)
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
            
            string query = SelectQueryBuilder.BuildSum(tableName, columnName,whereQuery);

            return (query,list);
        }
    }
}
