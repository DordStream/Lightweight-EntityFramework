using BcwebtonTechnologies.EntityFramework.Helpers;
using DordStream.Builder.ClassBuilder;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace BcwebtonTechnologies.EntityFramework
{
    internal class DbReader
    {

        public static IEnumerable<T>? GetReader<T>(DbDataReader reader,HandlingDatabaseProcess? handlingDatabaseProcess)
        {
            List<T> list = new List<T>();
            string tableName = DbTableHelper.GetTableName(typeof(T));
            int foundContent = 0;
            using (reader)
            {
                while (reader.Read())
                {

                    int fieldCount = reader.FieldCount;
                    if (fieldCount == 0) return null;
                   else if (fieldCount > 1)
                    {

                        

                            object? objectInstance = Activator.CreateInstance(typeof(T));
                            if (objectInstance == null) throw new DatabaseException("the object instance can not be created. the type must be parameterless");
                            IDictionary<string, List<(Type, PropertyInfo)>> propertiesDictionary = ResolveTypeToDictionary(objectInstance.GetType());


                            for (int i = 0; i < fieldCount; i++)
                            {

                                string fieldName = reader.GetName(i);
                                object fieldValue = reader.GetValue(i);
                                bool isMapped = MapToObject<T>(propertiesDictionary, objectInstance, tableName, fieldName, fieldValue);
                                if (isMapped) break;


                            }
                            handlingDatabaseProcess?.Invoke(objectInstance);
                            list.Add((T)objectInstance);
                        

                    }
                    else if (fieldCount == 1)
                    {
                       
                        object? value = reader.GetValue(0);

                        object? nullableValue = ConvertDBNull<T>(value,value.GetType());
                        if (nullableValue is System.Guid)
                        {
                            Guid guid = (Guid)nullableValue;
                            nullableValue = guid.ToString();
                        }
                        list.Add((T)nullableValue);

                    }

                    foundContent++;
                }

                if (foundContent == 0) return null;
                return list;
            }
        }


        public static IEnumerable<dynamic>? GetReader(string tableName, DbDataReader reader,HandlingDatabaseProcess? handlingDatabaseProcess)
        {
            List<dynamic> dynamics = new List<dynamic>();
            int foundContent = 0;
        
            using (reader)
            {
                while (reader.Read())
                {

                    int fieldCount = reader.FieldCount;
                    if (fieldCount == 0) return null;
                    else if (fieldCount > 1)
                    {
                        Dictionary<string, ExpandoObject> foreignDictionary = new Dictionary<string, ExpandoObject>();
                        ExpandoObject mainExpando = new ExpandoObject();

                        for (int i = 0; i < fieldCount; i++)
                        {

                            object lockObject = new object();
                            lock (lockObject)
                            {
                                string fieldName = reader.GetName(i).Trim();

                                object fieldValue = reader.GetValue(i);
                              
                               MapToDynamic(mainExpando,tableName,foreignDictionary, fieldName, fieldValue);

                            }
                        }

                      mainExpando =  AddDictionaryToExpando(mainExpando, foreignDictionary);
                        handlingDatabaseProcess?.Invoke(mainExpando);
                        dynamics.Add(mainExpando);

                    }
                    else if (fieldCount == 1)
                    {
                       
                        object value = reader.GetValue(0);
                       object? nullableValue = ConvertDBNull<dynamic>(reader.GetValue(0), value.GetType());
                        dynamics.Add(nullableValue);

                    }
                    foundContent++;
                }
                if (foundContent == 0) return null;
                return dynamics;
            }
        } 



        private static ExpandoObject AddDictionaryToExpando(ExpandoObject mainObject, Dictionary<string,ExpandoObject> expandoDictionary)
        {
            if (expandoDictionary.Count > 0)
            {
                foreach (var dictionaryContent in expandoDictionary)
                {
                    mainObject.TryAdd(dictionaryContent.Key, dictionaryContent.Value);
                }
            }
            return mainObject;
        }

        private static IDictionary<string,List<(Type Type, PropertyInfo Property)>> ResolveTypeToDictionary(Type type)
        {
            Dictionary<string,List<(Type,PropertyInfo)>> propertiesDico = new Dictionary<string,List<(Type,PropertyInfo)>>();
           
            PropertyInfo[] propertyInfos = type.GetProperties();
            foreach (PropertyInfo propertyInfo in propertyInfos)
            {
                List<(Type, PropertyInfo)> propertyInfoList = new List<(Type, PropertyInfo)>();
                MethodInfo[] accessor = propertyInfo.GetAccessors();
               
                string propertyName = propertyInfo.Name;
                propertyInfoList.Add((type, propertyInfo));
                ColumnAttribute? columnAttribute = propertyInfo.GetCustomAttribute<ColumnAttribute>();
                if (columnAttribute !=null) propertyName = columnAttribute.Name;
                propertiesDico.TryAdd(propertyName.Trim(), propertyInfoList);

                /*
                 *  ForeignKeyAttribute?  foreignKeyAttribute = propertyInfo.GetCustomAttribute<ForeignKeyAttribute>();

                if ((accessor[0].IsVirtual && accessor[1].IsVirtual && propertyInfo.PropertyType.IsClass) || foreignKeyAttribute !=null)
                {
                    Type ForeignType = propertyInfo.PropertyType;
                    string name = ForeignType.Name+ "." + propertyInfo.Name;
                    PropertyInfo[] foreignPropertyInfo = ForeignType.GetProperties();
                    foreach (PropertyInfo foreignProperty in foreignPropertyInfo)
                    {
                        propertyInfoList.Add((ForeignType, foreignProperty));
                    }
                    TableAttribute? tableAttribute = ForeignType.GetCustomAttribute<TableAttribute>();
                    if (tableAttribute != null) name = tableAttribute.Name +"." + propertyInfo.Name;
                    propertiesDico.TryAdd(name.Trim(),propertyInfoList);
                  
                }
                else
                {
                    string propertyName = propertyInfo.Name;
                    propertyInfoList.Add((type, propertyInfo));
                    ColumnAttribute? columnAttribute = propertyInfo.GetCustomAttribute<ColumnAttribute>();
                    if(columnAttribute !=null) propertyName = columnAttribute.Name;
                    propertiesDico.TryAdd(propertyName.Trim(), propertyInfoList);
                }

                */


            }
            return propertiesDico;
        }

        private static bool MapToObject<T>(IDictionary<string, List<(Type Type, PropertyInfo Property)>> propertiesDictionary,object? mainInstnace, string mainTableName, string propertyName, object propertyValue)
        {
            if (propertiesDictionary.Count > 0)
            {
                string typeName = propertyName.Trim();
                string _name = string.Empty;
                /*
                if (propertyName.Contains("."))
                {
                    string[] splits = propertyName.Split('.');
                    if (splits.Length == 2)
                    {
                        typeName = splits[0].Trim();
                        _name = splits[1].Trim();
                    }
                    if (mainTableName.Equals(typeName))
                    {
                        typeName = _name;
                    }
                }
                */
                bool valueFound = propertiesDictionary.TryGetValue(typeName, out var values);
                if (valueFound && values !=null)
                {
                    if (!typeName.Contains("."))
                    {


                        var objectType = values.First();
                       
                       object? nullableValue = ConvertDBNull<T>(propertyValue, propertyValue.GetType());
                        if(nullableValue is System.Guid)
                        {
                            Guid guid = (Guid)nullableValue;
                            nullableValue = guid.ToString();
                        }
                          objectType.Property.SetValue(mainInstnace, nullableValue);
                            propertiesDictionary.Remove(typeName);
                        
                           

                    }
                    else 
                    {
                       int index = 0;
                        _name = propertyName.Split('.').Last();
                        foreach (var foreign in values)
                        {
                           
                            string foreignPropertyName = foreign.Property.Name.Trim();

                            ColumnAttribute? columnAttribute = foreign.Property.GetCustomAttribute<ColumnAttribute>();

                            
                            if (columnAttribute != null) foreignPropertyName = columnAttribute.Name.Trim();
                            if (foreignPropertyName == _name)
                            {
                               object? foreignInstance = Activator.CreateInstance(foreign.Type);
                                if (foreignInstance ==null) throw new DatabaseException("the inner object with virtual keyword must be a parameterless object");


                                object? nullableValue = ConvertDBNull<T>(propertyValue, propertyValue.GetType());
                                foreign.Property.SetValue(foreignInstance, nullableValue);

                                propertiesDictionary[typeName].Remove(foreign);


                            }
                            
                            index++;
                        }

                    }

                    return false;
                }

                else
                {
                    return false;
                }

            }
            else
            {


                return true;
            }
            
        }
        private static object? ConvertDBNull<T>(object? propertyValue, Type propertyType)
        {
            if (propertyValue != null)
            {
                Type propertyValueType = propertyValue.GetType();
                if (propertyValueType == typeof(System.DBNull))
                {

                   propertyValue = default(T);

                }

            }
            return propertyValue;
        }
        private static void MapToDynamic(ExpandoObject mainObject,string tableName,Dictionary<string, ExpandoObject> foreignDico, string propertyName, object propertyValue)
        {
            
                string typeName = propertyName.Trim();
                string _name = string.Empty;

                if (propertyName.Contains("."))
                {
                    string[] splits = propertyName.Split('.');
                    if (splits.Length == 2)
                    {
                        typeName = splits[0].Trim();
                        _name = splits[1].Trim();
                    }
                    if (tableName.Equals(typeName))
                    {
                        typeName = _name;
                    }
                }

                    if (string.IsNullOrEmpty(_name) || typeName == _name)
                    {
                        object? nullableValue = ConvertDBNull<dynamic>(propertyValue, propertyValue.GetType());

                        mainObject.TryAdd(typeName, nullableValue);

                      }
                    else if (!string.IsNullOrEmpty(_name) && typeName != _name)
                    {

                       bool isFound = foreignDico.TryGetValue(typeName, out var foreign);
                          if (isFound && foreign !=null)
                             {
                              

                           object? nullableValue = ConvertDBNull<dynamic>(propertyValue, propertyValue.GetType());
                         foreign.TryAdd(_name, nullableValue);
                         foreignDico.Remove(typeName);
                        foreignDico.Add(typeName, foreign);


                }
                                else
                                 {
                            ExpandoObject newForeign = new ExpandoObject();

                    object? nullableValue = ConvertDBNull<dynamic>(propertyValue, propertyValue.GetType());
                       newForeign.TryAdd(_name, nullableValue);
                      foreignDico.Add(typeName, newForeign);
                                 
                }

                         


                    }


        }

    }
}
