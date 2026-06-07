using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using BcwebtonTechnologies.Reflection;
namespace BcwebtonTechnologies.EntityFramework.Extensions
{
    public static class CopyTableExtension
    {

        public static void CopyTableTo<From,To>(this EntitySet<From> entity, Expression<Func<From, bool>>? conditionExpression = null) where From : class 
        {
            Type destinationType = typeof(To);
            Type existingType = typeof(From);
            if (conditionExpression != null) {
                ExpressionHelper.IncludedObject = entity.IncludedObject;

                var expression = ExtensionHelper.GetExpressionDetails(conditionExpression, entity);

                var details = GetQuery(existingType, destinationType, expression);
               
             
                entity.Engine.ExecuteNonQuery(details.Query,details.value,true);
             
             
            }
            else
            {
                string query = GetQueryWithoutCondition(existingType, destinationType);
                entity.Engine.ExecuteNonQuery(query, null,true);
            }
        }
       public static void CopyTableTo<From, To>(this DbEntity entity, Expression<Func<From, bool>>? conditionExpression = null) where From : class
        {
            Type destinationType = typeof(To);
            Type existingType = typeof(From);
            if (conditionExpression != null) {
                ExpressionHelper.IncludedObject = entity.IncludedObject;

                var expression = ExtensionHelper.GetExpressionDetails(conditionExpression, entity);

                var details = GetQuery(existingType, destinationType, expression);
               
             
                entity.Engine.ExecuteNonQuery(details.Query,details.value,true);
             
             
            }
            else
            {
                string query = GetQueryWithoutCondition(existingType, destinationType);
                entity.Engine.ExecuteNonQuery(query, null, true);
            }
        }
     
        private static string GetQueryWithoutCondition(Type type1,Type type2)
        {

            string query = InsertQuery.CopyTableSQL(type1, type2, null);

            return query;
        }

        private static (string Query,object value) GetQuery(Type type1, Type type2, (string JoinCondition, IEnumerable<(string Name, object Value, string Operator)> ColumnValue) expressiionHelper)
        {
           string? whereQuery = null;
            BcwebtonTechnologies.Reflection.ClassBuilder classBuilder = new ClassBuilder("RuntimeClass");
            List<Property> properties = new List<Property>();
            string conditionalOperator = expressiionHelper.JoinCondition;
            var columns = expressiionHelper.ColumnValue.ToArray();

            if (columns.Any())
            {
                if (columns.Length > 1)
                {
                    whereQuery = SelectQueryBuilder.WhereQuery(columns[0].Name, columns[0].Operator, columns[1].Name, columns[1].Operator, conditionalOperator);

                    Property property1 = new Property { Name =columns[0].Name, Value = columns[0].Value, Type = columns[0].Value.GetType() };
                    Property property2 = new Property { Name = columns[1].Name, Value = columns[1].Value, Type= columns[1].Value.GetType() };
                    properties.Add(property1);
                    properties.Add(property2);

                }
                else
                {
                   
                    whereQuery = SelectQueryBuilder.WhereQuery(columns[0].Name, columns[0].Operator);

                    Property property1 = new Property { Name =columns[0].Name, Value = columns[0].Value, Type = columns[0].Value.GetType() };
                    properties.Add(property1);

                }

            }

            string query = InsertQuery.CopyTableSQL(type1, type2, whereQuery);
           
            object value = classBuilder.CreateObject(properties);
            return (query,value);
        }



    }
}
