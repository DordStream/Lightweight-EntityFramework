using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using BcwebtonTechnologies.EntityFramework.Helpers;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public class EntitySet<T>  where T : class
    {
        internal Dictionary<string, (string Query, object Entity)> QueryDictionary;
        internal DatabaseEngine Engine { get; }
        internal T? Entity { get; }
        internal HandlingDatabaseProcess? HandlingDatabaseProcess { get; set; }
        internal string? TableName => null;
        internal object? IncludedObject { get; set; }
        internal string TakeQuery { get; set; }
        internal string WhereQuery { get; set; }
        internal string OrderQuery { get; set; }
        internal int? TakeNumber { get; set; }

        internal string GroupByQuery { get; set; }
        internal List<(string Name, object Value)>? DatabaseValues { get; set; }
        internal EntitySet(DatabaseEngine databaseOperation, Dictionary<string, (string Query, object Entity)> queryDictionary )
        {

            Engine = databaseOperation;
            QueryDictionary = queryDictionary;
            
        }

        public T Add(T entity, AddOperation addOperation = AddOperation.Record)
        {
            if (entity == null) throw new DatabaseException("the entity can not be null");
            string? TableName = null;
            IEnumerable<DbProperty> properties = QueryHelper.GetDbProperties(entity, ref TableName);
            
            string query = ColumnQuery.InsertQuery.InsertSQL(TableName, properties);
          
            int index = new Random().Next(0, 100);

            switch (addOperation)
            {
                case AddOperation.Record:
                    break;
                case AddOperation.CreateAndAdd:
                    string _createQuery = TableQuery.CreateTableSQL(TableName, properties);

                    EntityHelper.AddDictionary(QueryDictionary, "create" + index, _createQuery, entity);
                    break;
                case AddOperation.CreateIfNotExistAndAdd:
                    string _query = TableQuery.CreateTableIfNotExistSQL(TableName, properties);

                    EntityHelper.AddDictionary(QueryDictionary, "createifnoexist" + index, _query, entity);

                    break;
                case AddOperation.PrimaryKey:
                    query = KeysQuery.AddPrimaryKeySql(TableName, properties);

                    break;
                case AddOperation.UniqueKey:
                    query = KeysQuery.AddUniqueKeySql(TableName, properties);
                    break;
                case AddOperation.Column:
                    string columnQuery = ColumnQuery.AlterTableQuery.AddColumnSQL(TableName, properties);
                
                    EntityHelper.AddDictionary(QueryDictionary, "newColumn" + index, columnQuery, entity);
                    break;
                default:
                    break;

            }
            EntityHelper.AddDictionary(QueryDictionary, "insert" + index, query, entity);
            return entity;
        }

        public Task<T> AddAsync(T entity, AddOperation addOperation = AddOperation.Record)
        {
            Task<T> result = Task.Run(() => { }).ContinueWith(t => Add(entity, addOperation));

            return result;
        }

        public T Remove(T entity, RemoveOperation removeOperation = RemoveOperation.Record)
        {
            if (entity == null) throw new DatabaseException("the entity can not be null");
            string query = string.Empty;
            int index = new Random().Next(100, 200);

            string? TableName = null;
            IEnumerable<DbProperty> properties = QueryHelper.GetDbProperties(entity, ref TableName);
            switch (removeOperation)
            {
                case RemoveOperation.Record:
                    query = ColumnQuery.DeleteQuery.DeleteSQL(TableName, properties);
                    break;
                case RemoveOperation.AllRows:
                    query = TableQuery.DeleteAllTableDataSQL(TableName);
                    entity = null;
                    break;
                case RemoveOperation.DropTable:
                    query = TableQuery.DeleteTableSQL(TableName);
                    entity = null;
                    break;
              
                case RemoveOperation.PrimaryKey:
                    query = KeysQuery.RemovePrimaryKeySql(TableName);
                    break;
                case RemoveOperation.UniqueKey:
                    query = KeysQuery.RemoveUniqueKeySql(TableName);
                    break;
                case RemoveOperation.Column:
                    query = ColumnQuery.AlterTableQuery.DeleteColumnSQL(TableName, properties);
                    break;
                default: break;
            }

            EntityHelper.AddDictionary(QueryDictionary, "remove" + index, query, entity);
         

            return entity;

        }

        public Task<T> RemoveAsync(T entity, RemoveOperation removeOperation = RemoveOperation.Record)
        {
            Task<T> result = Task.Run(() => { }).ContinueWith(t => Remove(entity, removeOperation));
            return result;
        }

        public Task<T> UpdateAsync(T entity, UpdateOperation updateOperation = UpdateOperation.Record)
        {

            Task<T> result = Task.Run(() => { }).ContinueWith(t => Update(entity));
            return result;
        }

        public T Update(T entity, UpdateOperation updateOperation = UpdateOperation.Record)
        {
            if (entity == null) throw new DatabaseException("the entity can not be null");
            string query = string.Empty;
            int index = new Random().Next(200, 300);
            string? TableName = null;
            object? value = (object)entity;
            IEnumerable<DbProperty> properties = QueryHelper.GetDbProperties(entity, ref TableName);

            switch (updateOperation)
            {
                case UpdateOperation.Record:
                    query = ColumnQuery.UpdateQuery.UpdateSQL(TableName, properties);

                    break;
                case UpdateOperation.Column:
                    query = ColumnQuery.AlterTableQuery.ChangeColumnDataType(TableName, properties);
                  
                    break;
                case UpdateOperation.RenameColumn:
                    query = ColumnQuery.AlterTableQuery.RenameColumnSQL(TableName, properties);
                  
                    break;
                default: break;

            }

            EntityHelper.AddDictionary(QueryDictionary, "update" + index, query, entity);

            return entity;
        }

      

        public T CreateTable()
        {

            Type type = typeof(T);
          
            object? instance = Activator.CreateInstance(type);

            if (instance != null)
            {
                string? tableName = null;   
                IEnumerable<DbProperty> properties = QueryHelper.GetDbProperties(instance, ref tableName);

                string query = TableQuery.CreateTableIfNotExistSQL(tableName, properties);

                Engine.ExecuteScalar(query);
            }
            else
            {
                throw new DatabaseException("invalid entity type. the entity type must be parameterless");
            }
            return instance as T;
        }

        public Task<T> CreateTableAsync()
        {
            Task<T> result = Task.Run(() => CreateTable());
            return result;
        }
        public void Clear()
        {
            QueryDictionary.Clear();
        }



      
       
       
       

        

       

      
       
      
      
        public EntitySet<T> Include(object includedObject)
        {
            this.IncludedObject = includedObject;
            return this;
        }
        public Task<EntitySet<T>> IncludeAsync(object includedObject)
        {
            Task<EntitySet<T>> task = Task.Run(() => Include(includedObject));
            return task;
        }
        public EntitySet<T> Include(HandlingDatabaseProcess handlingDatabaseProcess)
        {
            this.HandlingDatabaseProcess = handlingDatabaseProcess;
            return this;
        }
        public Task<EntitySet<T>> IncludeAsync(HandlingDatabaseProcess handlingDatabaseProcess)
        {
            Task<EntitySet<T>> task = Task.Run(() => Include(handlingDatabaseProcess));
            return task;
        }

        public IEnumerable<T>? ToEnumerable()
        {
            IEnumerable<DbProperty> properties = DbProperty.SetProperty(this.GetType(), this);
            string query = QueryBuilder.Build(this);
            var databaseValue = this.DatabaseValues;
            IEnumerable<T>? value = this.Engine.GetReader<T>(query,databaseValue,this.HandlingDatabaseProcess);
        
            this.WhereQuery = "";
            this.TakeQuery = "";
            this.GroupByQuery ="";
            this.OrderQuery = "";
            return value;
        }
        public Task<IEnumerable<T>?> ToEnumerableAsync()
        {
            Task<IEnumerable<T>?> result = Task.Run(() => ToEnumerable());
            return result;
        }
    }
}
