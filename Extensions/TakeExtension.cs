using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public static class TakeExtension
    {

        public static DbEntity Take(this DbEntity entity,int? number)
        {
            entity.TakeNumber = number;
           
            return entity;
        }
        public static Task<DbEntity> TakeAsync(this DbEntity entity,int? number)
        {
            Task<DbEntity> result = Task.Run(() => Take(entity,number));
            return result;
        }
        public static EntitySet<T> Take<T>(this EntitySet<T> entity, int? number) where T: class
        {
            entity.TakeNumber = number;

            return entity;
        }
        public static Task<EntitySet<T>> TakeAsync<T>(this EntitySet<T> entity, int? number) where T: class
        {
            Task<EntitySet<T>> result = Task.Run(() => Take(entity, number));
            return result;
        }
    }
}
