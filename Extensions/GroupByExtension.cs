using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public static class GroupByExtension
    {
        public static DbEntity Group<T>(this DbEntity entity)
        {

            string columnName = EntityHelper.GetColumnsAsString<T>();
            string query = SelectQueryBuilder.GroupByQuery(columnName);
            entity.GroupByQuery = query;
            return entity;
        }
       public static Task<DbEntity> GroupAsync<T>(this DbEntity entity)
        {
            Task<DbEntity> result = Task.Run(() => Group<T>(entity));
            return result;
        }
    
        public static EntitySet<T> Group<T>(this EntitySet<T> entity) where T : class
        {

            string columnName = EntityHelper.GetColumnsAsString<T>();
            string query = SelectQueryBuilder.GroupByQuery(columnName);
            entity.GroupByQuery = query;
            return entity;
        }
        public static Task<EntitySet<T>> GroupAsync<T>(this EntitySet<T> entity) where T : class
        {
            Task<EntitySet<T>> result = Task.Run(() => Group(entity));
            return result;
        }
     

    }
}
