using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public static class OrderByEntension
    {

        public static DbEntity OrderBy<T>(this DbEntity entity,Expression<Func<T,object>> expression,   OrderBy orderBy= EntityFramework.OrderBy.Ascending)
        {
            
            string columnName = ExtensionHelper.GetNameFromExpression(expression);
            string? order = GetOrder(orderBy);
            string query = SelectQueryBuilder.OrderQuery(columnName,order);
            entity.OrderQuery = query;
            return entity;
        }
       public static Task<DbEntity> OrderByAsync<T>(this DbEntity entity, Expression<Func<T, object>> expression, OrderBy orderBy = EntityFramework.OrderBy.Ascending)
        {
            Task<DbEntity> result = Task.Run(() => OrderBy(entity, expression, orderBy));
            return result;
        }
        public static DbEntity OrderByDescending<T>(this DbEntity entity, Expression<Func<T, object>> expression)
        {
             entity = OrderBy(entity,expression, EntityFramework.OrderBy.Descending);
            return entity;
        }
        public static Task<DbEntity> OrderByDescendingAsync<T>(this DbEntity entity, Expression<Func<T, object>> expression)
        {
            Task<DbEntity> result = Task.Run(() => OrderByDescending(entity, expression));
            return result;
        }
        public static EntitySet<T> OrderBy<T>(this EntitySet<T> entity, Expression<Func<T, object>> expression, OrderBy orderBy = EntityFramework.OrderBy.Ascending) where T:class
        {

            string columnName = ExtensionHelper.GetNameFromExpression(expression);
            string? order = GetOrder(orderBy);
            string query = SelectQueryBuilder.OrderQuery(columnName, order);
            entity.OrderQuery = query;
            return entity;
        }
        public static Task<EntitySet<T>> OrderByAsync<T>(this EntitySet<T> entity, Expression<Func<T, object>> expression, OrderBy orderBy = EntityFramework.OrderBy.Ascending) where T: class
        {
            Task<EntitySet<T>> result = Task.Run(() => OrderBy(entity, expression, orderBy));
            return result;
        }
        public static EntitySet<T> OrderByDescending<T>(this EntitySet<T> entity, Expression<Func<T, object>> expression) where T:class
        {
            entity = OrderBy(entity, expression, EntityFramework.OrderBy.Descending);
            return entity;
        }
        public static Task<EntitySet<T>> OrderByDescendingAsync<T>(this EntitySet<T> entity, Expression<Func<T, object>> expression) where T: class
        {
            Task<EntitySet<T>> result = Task.Run(() => OrderByDescending(entity, expression));
            return result;
        }

        internal static string? GetOrder(OrderBy orderBy) { 
           switch (orderBy)
            {
                case EntityFramework.OrderBy.Ascending:
                    return "ASC";
                    case EntityFramework.OrderBy.Descending:
                    return "DESC";
                default:
                    return null; 
            }
        
        }
    }
}
