using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using BcwebtonTechnologies.EntityFramework.Helpers;
using System.Collections.Concurrent;
using System.Data.Common;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace BcwebtonTechnologies.EntityFramework
{
    public class DatabaseContext : IDisposable
    {
        private readonly DatabaseEngine DatabaseEngine;
        private DatabaseOptions options;
        internal Dictionary<string, (string Query, object Entity)> QueryDictionary;
        public DbEntity Entity { get; }
        public string? ConnectionString { get; }
        public DatabaseContext(DatabaseOptions databaseOptions)
        {
            options = databaseOptions;
            DatabaseEngine = new DatabaseEngine(databaseOptions);
            QueryDictionary = new Dictionary<string, (string Query, object Entity)>();
            Entity = new DbEntity(DatabaseEngine, QueryDictionary);
            this.InitilizeEntitySetsProperties();
        }


        public Task CreateDatabase(string databaseName,bool checkIFExist=false)
        {
        
            string query = DatabaseQuery.CreateDatabase(databaseName);
          
            if(checkIFExist) query = DatabaseQuery.CreateDatabaseifNotExist(databaseName);
          
              DatabaseEngine.ExecuteScalar(query);
             return Task.CompletedTask;

        }
        public Task Create(bool checkIfExist=false)
        {
            string? connectionString = this.options.ConnectionString;
            if (!string.IsNullOrEmpty(connectionString))
            {
               var databaseData = Helper.GetDataConnectionString(connectionString).FirstOrDefault(x=> x.Name =="Initial Catalog");

                if (databaseData.Name == null) throw new DatabaseException("database name does not specified in the connectionString");
                string databaseName = databaseData.Value;
                CreateDatabase(databaseName, checkIfExist).Wait();
            
            
            }
            return Task.CompletedTask;
        
        }
        public Task Delete(bool checkIfExist = false)
        {
            string? connectionString = this.options.ConnectionString;
            if (!string.IsNullOrEmpty(connectionString))
            {
                var databaseData = Helper.GetDataConnectionString(connectionString).FirstOrDefault(x => x.Name =="Initial Catalog");

                if (databaseData.Name == null) throw new DatabaseException("database name does not specified in the connectionString");
                string databaseName = databaseData.Value;
                DeleteDatabase(databaseName, checkIfExist).Wait();

            }
            return Task.CompletedTask;
        }
        public Task DeleteDatabase(string databaseName,bool checkIFExist=false)
        {
           
            string query = DatabaseQuery.DeleteDatabase(databaseName);
            if (checkIFExist) query = DatabaseQuery.DeleteDatabaseIfExist(databaseName);
            DatabaseEngine.ExecuteScalar(query);
            return Task.CompletedTask;


        }
        private string? GenerateConnectionString(string databaseName)
        {
            string? connectionString = this.options.ConnectionString;
            if (!string.IsNullOrEmpty(connectionString))
            {
                var connectionData = Helper.GetDataConnectionString(connectionString).FirstOrDefault(x => x.Name =="Initial Catalog");
                string oldValue = connectionData.Name +"="+connectionData.Value;
                string newValue = connectionData.Name + "="+ databaseName;
                string newConnectionString = connectionString.Replace(oldValue, newValue);
                return newConnectionString;
            }
            return null;
        }
        public Task Update(bool checkIFExist = false)
        {
            string temporaryDatabase = "UpdateTemporary";
            string initialConnection = this.options.ConnectionString;
            CreateDatabase(temporaryDatabase, checkIFExist).Wait();
            string? newConnectionString = GenerateConnectionString(temporaryDatabase);
            if (newConnectionString == null) throw new DatabaseException("no connectionString specified");
            DatabaseEngine.SwitchConnection(newConnectionString);
            Delete(checkIFExist).Wait();
            Create(checkIFExist).Wait();
            DatabaseEngine.SwitchConnection(initialConnection);
            DeleteDatabase(temporaryDatabase).Wait();
            return Task.CompletedTask;
        }
        public  Task Switch(string databaseName)
        {
            string? connectionString = this.options.ConnectionString;
            if (!string.IsNullOrEmpty(connectionString))
            {
                var connectionData = Helper.GetDataConnectionString(connectionString).FirstOrDefault(x => x.Name =="Initial Catalog");
                string oldValue = connectionData.Name +"="+connectionData.Value;
                string newValue = connectionData.Name + "="+ databaseName;
                string newConnectionString = connectionString.Replace(oldValue, newValue);
                DatabaseEngine.SwitchConnection(newConnectionString);
            }
            return Task.CompletedTask;
        }
        public  Task UpdateDatabase(string databaseName, bool checkIFExist = false)
        {
            DeleteDatabase(databaseName, checkIFExist).Wait();

            CreateDatabase(databaseName, checkIFExist).Wait();
            return Task.CompletedTask;
        }
        public bool EnsureCreateTable(Assembly? assemblyInheritDatabaseContext=null)
        {
            bool isDone = false;
            if (assemblyInheritDatabaseContext == null)
            {
                assemblyInheritDatabaseContext = Assembly.GetExecutingAssembly();
            }
            Type? databaseContextType = assemblyInheritDatabaseContext.GetTypes().FirstOrDefault(x=> x.IsAssignableFrom(typeof(DatabaseContext)));
          if(databaseContextType != null)
            {
               CreateTablesAsync(databaseContextType).Wait();
                isDone = true;
            }
            return isDone;

        }
        public bool EnsureCreateTable()
        {
            bool isDone = false;
           
            Type? databaseContextType = this.GetType();
            if (databaseContextType != null)
            {
                CreateTables(databaseContextType);
                isDone = true;
            }
            return isDone;

        }
        public Task<bool> EnsureCreateTableAsync()
        {
            Task<bool> task = Task.Run(()=> EnsureCreateTable());
            return task;
        }
        public async Task<bool> EnsureCreateTableAsync<T>() where T: DatabaseContext
        {
          
           
             await CreateTablesAsync(typeof(T));
           
            return true;

        }
        internal bool InitilizeEntitySetsProperties()
        {
            Type type =this.GetType();
            IEnumerable<PropertyInfo> properties = type.GetProperties().Where(x => x.PropertyType.IsGenericType);

            if (properties.Any())
            {
                foreach (PropertyInfo property in properties)
                {

                    object? createEntitySetInstance = Activator.CreateInstance(property.PropertyType, BindingFlags.NonPublic | BindingFlags.Instance, null, new object[] { DatabaseEngine,QueryDictionary }, null);
                  
                    if (createEntitySetInstance != null)
                    {
                        property.SetValue(this, createEntitySetInstance);
                   
                    }

                }
            }
            return true;
        }
        private void OpenIfClosed(bool isConnectionOpen)
        {

            if (DatabaseEngine.Connection.State != System.Data.ConnectionState.Open)
            {
                DatabaseEngine.Connection.Open();
            }

        }
        internal void CreateTables(Type type)
        {


           try
            {

                IEnumerable<PropertyInfo> properties = type.GetProperties().Where(x => x.PropertyType.IsGenericType);
          
                if (properties.Any())
                {
                    OpenIfClosed(true);
                    foreach (PropertyInfo property in properties)
                    {

                        object? createEntitySetInstance = Activator.CreateInstance(property.PropertyType,BindingFlags.NonPublic| BindingFlags.Instance,null,new object[] {DatabaseEngine,QueryDictionary},null);
                       
                        if (createEntitySetInstance != null)
                        {
                            Type EntitySet = createEntitySetInstance.GetType();
                            PropertyInfo? entityProperty =EntitySet.GetProperty("Entity", BindingFlags.NonPublic| BindingFlags.Instance);
                           
                            if (entityProperty != null)
                            {
                                object? entityInstance = Activator.CreateInstance(entityProperty.PropertyType);
                                if (entityInstance != null)
                                {
                                    IEnumerable<DbProperty> dbProperties = DbProperty.SetProperty(entityInstance.GetType(), entityInstance);
                                    string tableName = DbTableHelper.GetTableName(entityProperty.PropertyType);
                                    string query = TableQuery.CreateTableIfNotExistSQL(tableName, dbProperties, entityProperty.PropertyType);
                                  
                                    Console.WriteLine(query);
                                 DatabaseEngine.ExecuteScalar(query, false);
                                   IndexKeyHelper.CreateIndex(entityProperty.PropertyType, DatabaseEngine, tableName);
                                }
                                else
                                {
                                    throw new DatabaseException($"The {entityProperty.PropertyType.Name} object must be parameterless ");
                                }

                            }
                        }
                      
                    }
                }
            }
            catch
            {
                throw;
            }
          


        }

        internal Task CreateTablesAsync(Type table)
        {
            Task tableAction = Task.Run(() => CreateTables(table));
            return tableAction;
        }
        /// <summary>
        /// Save the all underline context
        /// </summary>
        public void SaveChanges()
        {
            try
            {
                if (Entity.QueryDictionary.Any())
                {
                    DatabaseEngine.ExecuteFromDictionary(Entity.QueryDictionary);
                }
            }
            catch
            {
                QueryDictionary.Clear();
                throw;
            }
        }
        /// <summary>
        /// Save the all underline context
        /// </summary>
        public async Task SaveChangesAsync()
        {
            try
            {
                if (Entity.QueryDictionary.Any())
                {
                    await DatabaseEngine.ExecuteFromDictionaryAsync(Entity.QueryDictionary);
                }
            }
            catch
            {
                QueryDictionary.Clear();
                throw;
            }
        }
        public void ExecuteFromSql(string sql)
        {
            try
            {
               OpenIfClosed(true);
                string[] sqls = sql.Split("GO", StringSplitOptions.TrimEntries);
           
                foreach (string s in sqls)
                {
                    if (!string.IsNullOrEmpty(s))
                    {
                        DatabaseEngine.ExecuteScalar(s.Trim(), false);
                    }

                }


            }
            catch 
            {
                throw;
            }
          

        }  
        public void ExecuteFromSql(string sql,object parametersObject)
        {
            try
            {
                OpenIfClosed(true);
                string[] sqls = sql.Split("GO", StringSplitOptions.TrimEntries);
                foreach (string s in sqls)
                {

                    DatabaseEngine.ExecuteNonQuery(s,parametersObject, false);

                }


            }
            catch 
            {
                throw;
            }
           

        }
        public void Clear()
        {
            QueryDictionary.Clear();
        }
        public void Close()
        {
            if (DatabaseEngine.Connection.State == System.Data.ConnectionState.Open)
            {
                DatabaseEngine.Connection.Close();
            }
        }
        public async Task CloseAsync()
        {
            if (DatabaseEngine.Connection.State == System.Data.ConnectionState.Open)
            {
               await DatabaseEngine.Connection.CloseAsync();
            }
        }
        public void Dispose()
        {
          
            DatabaseEngine.Dispose();
        }
        ~DatabaseContext()
        {
            DatabaseEngine.Dispose();
        }
    }
}