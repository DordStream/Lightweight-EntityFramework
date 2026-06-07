using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Extensions
{
    public static class ContainsExtension
    {
      
        public static DbEntity Contains<T>(this DbEntity entity, Expression<Func<T, bool>> expression, StringComparison? stringComparison=null)
        {
            entity.DatabaseValues = new List<(string Name, object Value)>();
            var expressiionHelper = ExtensionHelper.GetExpressionDetails<T>(expression, entity);
            string conditionalOperator = expressiionHelper.JoinCondition;
            var columns = expressiionHelper.ColumnValue.ToArray();
            bool ignoreCase = GetBoolean(stringComparison);
            string query = "";
            if (columns.Any())
            {
                if (columns.Length > 1)
                {
                    query = SelectQueryBuilder.ContainsQuery(columns[0].Name, columns[1].Name, conditionalOperator, ignoreCase);
                    entity.DatabaseValues.Add((columns[0].Name, "%" + columns[0].Value + "%"));
                    entity.DatabaseValues.Add((columns[1].Name, "%" + columns[1].Value + "%"));
                }
                else
                {
                    query = SelectQueryBuilder.ContainsQuery(columns[0].Name, ignoreCase);
                    entity.DatabaseValues.Add((columns[0].Name, "%" + columns[0].Value + "%"));
                }
                entity.WhereQuery = "WHERE  " + query;
            }

            return entity;
        }
        public static Task<DbEntity> ContainsAsync<T>(this DbEntity entity, Expression<Func<T, bool>> expression, StringComparison? stringComparison = null)
        {
            Task<DbEntity> entityTask = Task.Run(()=> Contains(entity, expression, stringComparison));
            return entityTask;
        }

        public static EntitySet<T> Contains<T>(this EntitySet<T> entity, Expression<Func<T, bool>> expression, StringComparison? stringComparison = null) where T:class
        {
            entity.DatabaseValues = new List<(string Name, object Value)>();
            var expressiionHelper = ExtensionHelper.GetExpressionDetails<T>(expression, entity);
            string conditionalOperator = expressiionHelper.JoinCondition;
            var columns = expressiionHelper.ColumnValue.ToArray();
            bool ignoreCase = GetBoolean(stringComparison);
            string query = "";
            if (columns.Any())
            {
                if (columns.Length > 1)
                {
                    query = SelectQueryBuilder.ContainsQuery(columns[0].Name, columns[1].Name, conditionalOperator, ignoreCase);
                    entity.DatabaseValues.Add((columns[0].Name,"%"+ columns[0].Value +"%"));
                    entity.DatabaseValues.Add((columns[1].Name,"%"+ columns[1].Value +"%"));
                }
                else
                {
                    query = SelectQueryBuilder.ContainsQuery(columns[0].Name, ignoreCase);
                    entity.DatabaseValues.Add((columns[0].Name, "%" + columns[0].Value + "%"));
                }
                entity.WhereQuery = "WHERE  " + query;
            }

            return entity;
        }
        public static Task<EntitySet<T>> ContainsAsync<T>(this EntitySet<T> entity, Expression<Func<T, bool>> expression, StringComparison? stringComparison = null) where T: class
        {
            Task<EntitySet<T>> entityTask = Task.Run(() => Contains(entity, expression, stringComparison));
            return entityTask;
        }


        internal static bool GetBoolean(StringComparison? comparison)
        {
            if (comparison != null)
            {
                if (comparison == StringComparison.OrdinalIgnoreCase)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
