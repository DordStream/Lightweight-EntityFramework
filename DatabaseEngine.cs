using DordStream.Builder.ClassBuilder;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    internal class DatabaseEngine : IDisposable
    {
        public DbConnection Connection;
        private DbCommand? Command;
        private bool connectionAlive;
        public DatabaseEngine(DatabaseOptions databaseOptions)
        {

            if (databaseOptions == null) throw new DatabaseException("the database configuration can not be null");
            if (databaseOptions.Connection == null)
            {
                string? connectionString = ConnectionStringBuilder.BuildConnectionString(databaseOptions.ConnectionStringBuilder) ?? databaseOptions.ConnectionString;
                if (string.IsNullOrEmpty(connectionString)) throw new DatabaseException("ConnectionString can not be null or empty");
                databaseOptions.ConnectionString = connectionString;
               Connection = new SqlConnection(connectionString);
                try
                {
                    Connection.Open();
                }
                catch { }
               
            }
            else
            {
                Connection = databaseOptions.Connection;
                databaseOptions.ConnectionString = Connection.ConnectionString;
            }

            connectionAlive = databaseOptions.ConnectionAlive;

        }
        public void SwitchConnection(string connectionString)
        {
        
            this.Connection = new SqlConnection(connectionString);
        }
        public object? ExecuteScalar(string query,bool isConnectionOpen=true)
        {
            try
            {
                OpenIfClosed(isConnectionOpen);
                using (Command = Connection.CreateCommand())
                {
                   
                    Command.CommandText = query;
                

                    object? result = Command.ExecuteScalar();
                    return result;
                }

            }

            catch (DbException ex)
            {
                throw new DatabaseException(ex.Message);

            }
            finally
            {
              //  CloseIfOpened(isConnectionOpen);
            }

        }
         
        public int ExecuteNonQuery(string query, object? value,bool isInsert,bool isConnectionOpen=true)
        {

            try
            {
                OpenIfClosed(isConnectionOpen);
                using (Command = Connection.CreateCommand())
                {

                    Command.CommandText = query;
                   if(value !=null) ParameterSetters.SetParameters(value, ref Command,isInsert);


                    int result = Command.ExecuteNonQuery();
                    return result;
                }

            }

            catch (DbException ex)
            {
                throw new DatabaseException(ex.Message);
            }
            finally
            {
               // CloseIfOpened(isConnectionOpen);
            }

        }
        public DbDataReader ExecuteReader(string query, object? value)
        {
            OpenIfClosed(true);
            using (Command = Connection.CreateCommand())
                {
                    Command.CommandText = query;
                    if (value != null) ParameterSetters.SetParameterToCommand(value, ref Command);
                    DbDataReader reader = Command.ExecuteReader();
                    return reader;

                }
           


        }
        public IEnumerable<T>? GetReader<T>(string query, object? value,HandlingDatabaseProcess? handlingDatabaseProcess)
        {
            DbDataReader reader = ExecuteReader(query, value);
            IEnumerable<T>? mapped = DbReader.GetReader<T>(reader, handlingDatabaseProcess);
            return mapped;
        } 
        public IEnumerable<T>? GetReader<T>(string query, List<(string Name,object Value)>? values, HandlingDatabaseProcess? handlingDatabaseProcess)
        {
            OpenIfClosed(true);
            using (Command = Connection.CreateCommand())
            {
                Command.CommandText = query;
                
                if (values != null) ParameterSetters.SetParameterToCommandForReader(values, ref Command);
               
                DbDataReader reader =  Command.ExecuteReader();

                IEnumerable<T>? mapped = DbReader.GetReader<T>(reader,handlingDatabaseProcess);
                return mapped;
            }
        } 
        public IEnumerable<dynamic>? GetReader(string tableName, string query, object? value,HandlingDatabaseProcess? handlingDatabaseProcess)
        {
            DbDataReader reader = ExecuteReader(query, value);
           IEnumerable<dynamic>? mapped = DbReader.GetReader(tableName, reader,handlingDatabaseProcess);
            return mapped;
        }
        public void ExecuteFromDictionary(Dictionary<string, (string Query, object Entity)>? QueryAndValue)
        {
            if (QueryAndValue == null) throw new DatabaseException("the Queries Dictionary can not be null");
            try
            {
                OpenIfClosed(true);
                
                if (QueryAndValue.Any())
                {
                    foreach (var kvp in QueryAndValue)
                    {
                        if (kvp.Value.Entity !=null)
                        {
                            Console.WriteLine(kvp.Value.Query);
                            if (kvp.Key.Contains("create"))
                            {
                                ExecuteScalar(kvp.Value.Query, false);
                            }
                            else if (kvp.Key.Contains("insert"))
                            {
                                ExecuteNonQuery(kvp.Value.Query, kvp.Value.Entity, true);
                            }


                            else if (kvp.Key.Contains("update"))
                            {
                                ExecuteNonQuery(kvp.Value.Query, kvp.Value.Entity, false);
                            }


                            QueryAndValue.Remove(kvp.Key, out var item1);
                        }
                      
                    }
                }
            }
            catch(Exception ex)
            {
                QueryAndValue.Clear();
               
                string message = ex.Message.Replace("Invalid object name", "The table doesn't not exist in the database ").Replace("The INSERT statement conflicted with the FOREIGN KEY constraint. The conflict occurred in database,.\r\nThe statement has been terminated.","The specified foreign unique value does not exist in the foreign table.");

                throw new DatabaseException(message);
              
            }
            finally
            {
                QueryAndValue.Clear();
               // CloseIfOpened(true);
            }
        }
        public Task ExecuteFromDictionaryAsync(Dictionary<string, (string Query, object Entity)>? QueryAndValue)
        {
            Task task = Task.Run(() => ExecuteFromDictionary(QueryAndValue));
            return task;
        }
        ~DatabaseEngine()
        {
            Connection.Close();
         
        }
        private void OpenIfClosed(bool isConnectionOpen)
        {
              
            if(Connection.State != System.Data.ConnectionState.Open)  
              {
                    Connection.Open();
             }
            
        }
        private void CloseIfOpened(bool isConnectionClosed)
        {
            if (!connectionAlive)
            {
                if (isConnectionClosed)
                {
                    if (Connection.State == System.Data.ConnectionState.Open)
                    {
                        Connection.Close();
                    }
                }
            }

        }

        public void Dispose()
        {
            Connection.Close();
        }
    }
}
