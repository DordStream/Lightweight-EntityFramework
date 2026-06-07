using DordStream.Builder.ClassBuilder;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    internal class Helper
    {
    
        public static IEnumerable<dynamic> ConvertDbDataReaderToObjectWithForeign(DbConnection connection, DbDataReader reader, string TableName, HandlingDatabaseProcess? handlingDatabaseProcess)
        {

            List<dynamic> dataObject = new List<dynamic>();
            if (reader == null) return dataObject;
            List<Property> properties = new List<Property>();
            var foreignKeys = ForeignKeyHelper.GetForeignKeys(TableName, connection);
            ClassBuilder classBuilder = new ClassBuilder(TableName);
            using (reader)
            {
                while (reader.Read())
                {

                    int fieldCount = reader.FieldCount;
                    if (fieldCount > 1)
                    {
                        for (int i = 0; i < fieldCount; i++)
                        {
                            object lockObject = new object();
                            lock (lockObject)
                            {
                                string fieldName = reader.GetName(i);
                                object? fieldValue = reader.GetValue(i);
                                var foreignKey = foreignKeys?.FirstOrDefault(x => x.Column.Equals(fieldName, StringComparison.OrdinalIgnoreCase));

                                fieldValue = ConvertDBNull(fieldValue, fieldValue.GetType());
                                if (!string.IsNullOrEmpty(foreignKey?.Column))
                                {
                                    object foreignObject = ForeignKeyHelper.GetForeignWithAnonymousObject(foreignKey?.ForeignTableName, foreignKey?.ForeignColumn, fieldValue, connection);

                                    Property foreignProperty = new Property { Name = fieldName, Value = foreignObject, Type = typeof(object) };
                                    properties.Add(foreignProperty);
                                }
                                else
                                {

                                    Property property = new Property { Name = fieldName, Type = fieldValue.GetType(), Value = fieldValue };
                                    properties.Add(property);
                                }

                            }
                        }



                        dynamic rowObject = classBuilder.CreateObject(properties);
                        InvokeDelegateIfNotNull(dataObject, rowObject,handlingDatabaseProcess);
                      
                    }
                    else
                    {
                        object value = reader.GetValue(0);
                        dataObject.Add(value);

                    }


                    }
                }
                return dataObject;
        }

        public static IEnumerable<dynamic> ConvertDbDataReaderToObject(DbDataReader reader,string TableName, HandlingDatabaseProcess? handlingDatabaseProcess)
        {

            List<dynamic> dataObject = new List<dynamic>();
            if (reader == null) return dataObject;
            List<Property> properties = new List<Property>();
            ClassBuilder classBuilder = new ClassBuilder(TableName);
            using (reader)
            {
                while (reader.Read())
                {

                    int fieldCount = reader.FieldCount;
                     if(fieldCount >= 1)
                    {
                    for (int i = 0; i < fieldCount; i++)
                    {
                            object lockObject = new object();
                            lock (lockObject)
                            {
                                string fieldName = reader.GetName(i);
                                object? fieldValue = reader.GetValue(i);
                                fieldValue = ConvertDBNull(fieldValue, fieldValue.GetType());
                                Property property = new Property { Name = fieldName, Type = fieldValue.GetType(), Value = fieldValue };
                                properties.Add(property);

                            }

                    }

                        dynamic rowObject = classBuilder.CreateObject(properties);


                        InvokeDelegateIfNotNull(dataObject, rowObject, handlingDatabaseProcess);

                    }
                    else
                {
                    object value = reader.GetValue(0);
                        dataObject.Add(value);

                }
              

                }
            }
                return dataObject;
        }

        public static IEnumerable<T> ConvertDbDataReaderWithForeign<T>(DbConnection connection, DbDataReader reader, HandlingDatabaseProcess? handlingDatabaseProcess)
        {

            List<T> items = new List<T>();
            if (reader == null) return items;
            string tableName = EntityHelper.GetTableName(typeof(T));
            var foreignKeys = ForeignKeyHelper.GetForeignKeys(tableName, connection);
            using (reader)
            {
                while (reader.Read())
                {
                    int fieldCount = reader.FieldCount;
                    if (fieldCount >= 1)
                    {
                        object? instance = Activator.CreateInstance(typeof(T));

                        for (int i = 0; i < fieldCount; i++)
                        {
                            object lockObject = new object();
                            lock (lockObject)
                            {
                                string fieldName = reader.GetName(i);
                                object? fieldValue = reader.GetValue(i);
                                var foreignKey = foreignKeys?.FirstOrDefault(x => x.Column.Equals(fieldName, StringComparison.OrdinalIgnoreCase));

                                if (!string.IsNullOrEmpty(foreignKey?.Column))
                                {
                                    PropertyInfo? foreignPropertyInfo = EntityHelper.GetPropertyInfo<T>(fieldName);
                                    if (foreignPropertyInfo != null)
                                    {
                                        Type foreignType = foreignPropertyInfo.PropertyType;
                                        object? foreignInstance = Activator.CreateInstance(foreignType);
                                        object? foreignItem = ForeignKeyHelper.GetForeignWithGenericObject(foreignInstance, foreignKey?.ForeignTableName, foreignKey?.ForeignColumn, fieldValue, connection);

                                        MapToObject(typeof(T), instance, fieldName, foreignItem);
                                    }
                                    else
                                    {
                                        throw new DatabaseException($"the property name {fieldName} of the foreign type has been modified or changed. change the property name  on {typeof(T).Name} to the initial name ({fieldName}) to rectify the error");
                                    }

                                }
                                else
                                {


                                    MapToObject(typeof(T), instance, fieldName, fieldValue);
                                }
                            }
                        }
                        InvokeDelegateIfNotNull(items, instance, handlingDatabaseProcess);
                    }
                    else
                        {
                            object value = reader.GetValue(0);
                            items.Add((T)value);
                      
                    }
                }
            }
            return items;
        }
        private static void InvokeDelegateIfNotNull<T>(List<T> items,object? instance, HandlingDatabaseProcess? handlingDatabaseProcess)
        {
            if (instance == null) throw new DatabaseException("the object must be parameterless");
            if (handlingDatabaseProcess != null)
            {
                bool isInvoke = handlingDatabaseProcess.Invoke((T)instance);
                if (isInvoke)
                {

                    items.Add((T)instance);
                }
            }
            else
            {
                items.Add((T)instance);
            }
        }
        private static void InvokeDelegateIfNotNull(List<dynamic> items, object? instance, HandlingDatabaseProcess? handlingDatabaseProcess)
        {
            if (instance == null) throw new DatabaseException("the object must be parameterless");
            if (handlingDatabaseProcess != null)
            {
                bool isInvoke = handlingDatabaseProcess.Invoke(instance);
                if (isInvoke)
                {

                    items.Add(instance);
                }
            }
            else
            {
                items.Add(instance);
            }
        }
        public static IEnumerable<T> ConvertDbDataReaderType<T>(Type currentType, DbDataReader reader, HandlingDatabaseProcess? handlingDatabaseProcess) where T : class
        {

            List<T> items = new List<T>();
            if (reader == null) return items;
            using (reader)
            {
                while (reader.Read())
                {
                    int fieldCount = reader.FieldCount;
                    if (fieldCount >= 1)
                    {
                        object? instance = Activator.CreateInstance(currentType);
                        for (int i = 0; i < fieldCount; i++)
                        {
                            object lockObject = new object();
                            lock (lockObject)
                            {
                                string fieldName = reader.GetName(i);
                                object? fieldValue = reader.GetValue(i);

                                MapToObject(currentType, instance, fieldName, fieldValue);
                            }

                        }

                        InvokeDelegateIfNotNull(items, instance, handlingDatabaseProcess);
                    }
                    else
                    {
                        object value = reader.GetValue(0);
                        items.Add((T)value);

                    }
                }
            }
            return items;
        }

        public static IEnumerable<T> ConvertDbDataReader<T>(T type, DbDataReader reader,HandlingDatabaseProcess? handlingDatabaseProcess) where T : class
        {
            Type currentType = type.GetType();
            IEnumerable<T> items = ConvertDbDataReaderType<T>(currentType,reader,handlingDatabaseProcess);
            return items;
        }
        public static IEnumerable<T> ConvertDbDataReader<T>(DbDataReader reader,HandlingDatabaseProcess? handlingDatabaseProcess) where T :class
        {
            Type currentType = typeof(T);
            IEnumerable<T> items = ConvertDbDataReaderType<T>(currentType, reader, handlingDatabaseProcess);
            return items;
        }




        private static void MapToObject(Type type, object? instance, string propertyName, object? propertyValue)
        {
            
               
                if (instance == null) throw new DatabaseException("the object must be parameterless");
            PropertyInfo[] propertyInfos = type.GetProperties();
            PropertyInfo? propertyInfo = null;
            foreach(PropertyInfo property in propertyInfos)
            {
                ColumnAttribute? columnAttribute = property.GetCustomAttribute<ColumnAttribute>();
                if(columnAttribute != null)
                {
                    if(columnAttribute.Name == propertyName)
                    {
                        propertyInfo = property;
                    }
                }
                else
                {
                   if(property.Name == propertyName)
                    {
                        propertyInfo = property;
                    }
                }
            }
                
                 
            if (propertyInfo == null) throw new DatabaseException($"the table Column({propertyName}) does not exist in the entity. unable to bind the property");

            propertyValue = ConvertDBNull(propertyValue, propertyInfo.PropertyType);
          
            propertyInfo.SetValue(instance, propertyValue);
            
           
        }
        private static object? ConvertDBNull(object? propertyValue,Type propertyType)
        {
            if (propertyValue != null)
            {
                Type propertyValueType = propertyValue.GetType();
                if (propertyValueType == typeof(System.DBNull))
                {

                    if (propertyType == typeof(System.ValueType))
                    {
                        propertyValue = default(ValueType) ?? 0;
                    }
                    else
                    {
                        propertyValue = default(object);
                    }

                }

            }
            return propertyValue;
        }
        public static IEnumerable<PropertyInfo> GetColumnsAtrribute<AttributeType>(Type type) where AttributeType: Attribute
        {
            IEnumerable<PropertyInfo>? propertyInfos = type.GetProperties().Where(x => x.GetCustomAttribute<AttributeType>() != null);
            List<PropertyInfo> columns = new List<PropertyInfo>();
            if (propertyInfos != null)
            {
                if (propertyInfos.Any())
                {
                    foreach (PropertyInfo propertyInfo in propertyInfos)
                    {
                        columns.Add(propertyInfo);
                    }
                }
                else
                {

                    throw new DatabaseException($"the entity doesnot not contain {typeof(AttributeType).FullName}");

                }

            }
            else
            {
                throw new DatabaseException($"the entity doesnot not contain {typeof(AttributeType).FullName}");
            }
            return columns;

        }
    
    
    
    public static IEnumerable<(string Name, string Value)> GetDataConnectionString(string connectionString)
        {
            string[] connectionsData = connectionString.Split(';',StringSplitOptions.RemoveEmptyEntries);
            List<(string, string)> values = new System.Collections.Generic.List<(string, string)>();
            foreach (string connectionData in connectionsData) {

                string[] names = connectionData.Split('=', StringSplitOptions.TrimEntries);
                if (names.Length ==2)
                {
                    string key = names[0].Trim();
                    string value = names[1].Trim();
                    values.Add((key, value));
                }
            }
            return values;
        }
      public static string GetOrder(OrderBy orderBy)
        {
            switch(orderBy)
            {
                case OrderBy.Ascending:
                    return "ASC";
                case OrderBy.Descending:
                    return "DESC";
                default:
                    return null;
            }
        }

    }
}
