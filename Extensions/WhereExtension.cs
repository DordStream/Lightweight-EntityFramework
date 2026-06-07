using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Extensions
{
    public static class WhereExtension
    {
        public static DbEntity Where<T>(this DbEntity entity,  Expression<Func<T, bool>> expression)
        {
            entity.DatabaseValues = new List<(string Name, object Value)>();
            var expressiionHelper = ExtensionHelper.GetExpressionDetails<T>(expression, entity);
            string conditionalOperator = expressiionHelper.JoinCondition;
            var columns = expressiionHelper.ColumnValue.ToArray();
            string query = "";
            if (columns.Any())
            {
                if (columns.Length > 1)
                {
                    query = SelectQueryBuilder.WhereQuery(columns[0].Name, columns[0].Operator, columns[1].Name, columns[1].Operator, conditionalOperator);
                    entity.DatabaseValues.Add((columns[0].Name, columns[0].Value));
                    entity.DatabaseValues.Add((columns[1].Name, columns[1].Value));

                }
                else
                {

                    query = SelectQueryBuilder.WhereQuery(columns[0].Name, columns[0].Operator);
                    entity.DatabaseValues.Add((columns[0].Name, columns[0].Value));
                }
                entity.WhereQuery = "WHERE  " + query;
            }
            return entity;
        }
        public static Task<DbEntity> WhereAsync<T>(this DbEntity entity, Expression<Func<T, bool>> expression)
        {
            Task<DbEntity> result = Task.Run(() => Where(entity, expression));
            return result;
        }
        public static EntitySet<T> Where<T>(this EntitySet<T> entity, Expression<Func<T, bool>> expression) where T : class
        {
            entity.DatabaseValues = new List<(string Name, object Value)>();
            var expressiionHelper = ExtensionHelper.GetExpressionDetails(expression, entity);
            string conditionalOperator = expressiionHelper.JoinCondition;
            var columns = expressiionHelper.ColumnValue.ToArray();
            string query = "";
            if (columns.Any())
            {
                if (columns.Length > 1)
                {
                    query = SelectQueryBuilder.WhereQuery(columns[0].Name, columns[0].Operator, columns[1].Name, columns[1].Operator, conditionalOperator);
                    entity.DatabaseValues.Add((columns[0].Name, columns[0].Value));
                    entity.DatabaseValues.Add((columns[1].Name, columns[1].Value));

                }
                else
                {

                    query = SelectQueryBuilder.WhereQuery(columns[0].Name, columns[0].Operator);
                    entity.DatabaseValues.Add((columns[0].Name, columns[0].Value));
                }
                entity.WhereQuery = "WHERE  " + query;
            }
            return entity;
        }
        public static Task<EntitySet<T>> WhereAsync<T>(this EntitySet<T> entity, Expression<Func<T, bool>> expression) where T:class
        {
            Task<EntitySet<T>> result = Task.Run(() => Where(entity, expression));
            return result;
        }
    }
}
