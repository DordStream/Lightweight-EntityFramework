using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public interface IDbEntity
    {
        void CreateTables<T>(T? table =null) where T : class;
        void Clear();
        Task CreateTablesAsync<T>(T? table=null) where T : class;
        T CreateTable<T>(T? table=null) where T: class;
        Task<T> CreateTableAsync<T>(T? table=null) where T: class;
        T Add<T>(T entity,AddOperation addOperation= AddOperation.Record);
        Task<T> AddAsync<T>(T entity, AddOperation addOperation = AddOperation.Record);
        T Update<T>(T entity, UpdateOperation updateOperation= UpdateOperation.Record);
        Task<T> UpdateAsync<T>(T entity, UpdateOperation updateOperation = UpdateOperation.Record);
        T Remove<T>(T entity,RemoveOperation removeOperation= RemoveOperation.Record);
        Task<T> RemoveAsync<T>(T entity,RemoveOperation removeOperation = RemoveOperation.Record);
    }
}
