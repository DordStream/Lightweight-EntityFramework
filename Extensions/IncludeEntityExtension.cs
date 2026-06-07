using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Extensions
{
    public static class IncludeEntityExtension
    {
        public static DbEntity Include(this DbEntity entity, object includedObject)
        {
            entity.IncludedObject = includedObject;
            return entity;
        }
        public static Task<DbEntity> IncludeAsync(this DbEntity entity, object includedObject)
        {
            Task<DbEntity> task = Task.Run(() => Include(entity, includedObject));
            return task;
        }
        public static DbEntity Include(this DbEntity entity, HandlingDatabaseProcess handlingDatabaseProcess)
        {
            entity.HandlingDatabaseProcess = handlingDatabaseProcess;
            return entity;
        }
        public static Task<DbEntity> IncludeAsync(this DbEntity entity, HandlingDatabaseProcess handlingDatabaseProcess)
        {
            Task<DbEntity> task = Task.Run(() => Include(entity, handlingDatabaseProcess));
            return task;
        }
        public static DbEntity IncludeTable(this DbEntity entity, string tableName)
        {
           entity.TableName = tableName;
            return entity;
        }
        public static Task<DbEntity> IncludeTableAsync(this DbEntity entity, string tableName)
        {
            Task<DbEntity> task = Task.Run(() => IncludeTable(entity, tableName));
            return task;
        }



    }
}
