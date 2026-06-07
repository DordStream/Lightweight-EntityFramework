using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using BcwebtonTechnologies.EntityFramework.Helpers;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    public class DbEntity
    {
        internal Dictionary<string, (string Query, object Entity)> QueryDictionary;
        internal DatabaseEngine Engine { get; }
     
        internal HandlingDatabaseProcess? HandlingDatabaseProcess { get; set; }
        internal string? TableName { get; set; }
        internal object? IncludedObject { get; set; }
        internal string TakeQuery { get; set; }
        internal string WhereQuery { get; set; }
        internal string OrderQuery { get; set; }
        internal int? TakeNumber { get; set; }

        internal string GroupByQuery { get; set; }
        internal List<(string Name, object Value)>? DatabaseValues { get; set; }

        internal DbEntity(DatabaseEngine databaseOperation, Dictionary<string, (string Query, object Entity)> queryDictionary)
        {

            Engine = databaseOperation;
            QueryDictionary = queryDictionary;

        }

        public dynamic Add(dynamic entity,string tableName, AddOperation addOperation = AddOperation.Record)
        {
            if (entity == null) throw new DatabaseException("the entity can not be null");
            string? TableName = tableName;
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

        public Task<dynamic> AddAsync(dynamic entity,string tableName, AddOperation addOperation = AddOperation.Record)
        {
            Task<dynamic> result = Task.Run(() => { }).ContinueWith(t => Add(entity,tableName, addOperation));

            return result;
        }

        public dynamic Remove(dynamic entity,string tableName, RemoveOperation removeOperation = RemoveOperation.Record)
        {
            if (entity == null) throw new DatabaseException("the entity can not be null");
            string query = string.Empty;
            int index = new Random().Next(100, 200);

            string? TableName = tableName;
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

        public Task<dynamic> RemoveAsync(dynamic entity,string tableName, RemoveOperation removeOperation = RemoveOperation.Record)
        {
            Task<dynamic> result = Task.Run(() => { }).ContinueWith(t => Remove(entity,tableName, removeOperation));
            return result;
        }

        public Task<dynamic> UpdateAsync(dynamic entity, string tableName, UpdateOperation updateOperation = UpdateOperation.Record)
        {

            Task<dynamic> result = Task.Run(() => { }).ContinueWith(t => Update(entity,tableName));
            return result;
        }

        public dynamic Update(dynamic entity,string tableName, UpdateOperation updateOperation = UpdateOperation.Record)
        {
            if (entity == null) throw new DatabaseException("the entity can not be null");
            string query = string.Empty;
            int index = new Random().Next(200, 300);
            string? TableName = tableName;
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



        public object CreateTable(object entity,string tableName)
        {

            Type type = entity.GetType();

            object? instance = Activator.CreateInstance(type);

            if (instance != null)
            {
                IEnumerable<DbProperty> properties = QueryHelper.GetDbProperties(instance, ref tableName);

                string query = TableQuery.CreateTableIfNotExistSQL(tableName, properties);

                Engine.ExecuteScalar(query);
            }
            else
            {
                throw new DatabaseException("invalid entity type. the entity type must be parameterless");
            }
            return instance;
        }

        public Task<object> CreateTableAsync(object entity,string tableName)
        {
            Task<object> result = Task.Run(() => CreateTable(entity, tableName));
            return result;
        }
        public void Clear()
        {
            QueryDictionary.Clear();
        }



       
        public IEnumerable<dynamic>? ToEnumerable(string tableName)
        {
            IEnumerable<DbProperty> properties = DbProperty.SetProperty(this.GetType(), this);
            string query = QueryBuilder.Build(tableName, this);
            var databaseValue = this.DatabaseValues;
            IEnumerable<object>? value = this.Engine.GetReader(tableName, query, databaseValue,this.HandlingDatabaseProcess);

            this.WhereQuery = "";
            this.TakeQuery = "";
            this.GroupByQuery ="";
            this.OrderQuery = "";

            return value;
        }
        public Task<IEnumerable<dynamic>?> ToEnumerableAsync(string tableName)
        {
            Task<IEnumerable<dynamic>?> result = Task.Run(() => ToEnumerable(tableName));
            return result;
        }
    }
}
