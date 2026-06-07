using BcwebtonTechnologies.EntityFramework.Attributes;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    
    internal class EntityHelper
    {

        internal static string GetColumnsAsString<T>()
        {
            StringBuilder stringBuilder = new StringBuilder();
            Type type = typeof(T);
            var propertyInfos = type.GetProperties().Where(x => x.GetCustomAttribute<NotMappedAttribute>() == null);
            foreach(PropertyInfo propertyInfo in propertyInfos)
            {
                string columnName = GetColumnName(propertyInfo);
                stringBuilder.Append(columnName +",");
            }
            return stringBuilder.ToString().Trim().TrimEnd(',');
        }
        private static IEnumerable<(string ForeignKey, Type ForeignType)>? GetForeignKeyAndType(IEnumerable<PropertyInfo> propertyInfos, bool enableForeignKey)
        {
            if (enableForeignKey)
            {
                var result = GetForeignKeys(propertyInfos);
                return result;
            }
            return null;
        }
        public static object? GetValue(object entity,string propertyName)
        {
            Type type = entity.GetType();
            PropertyInfo? propertyInfo = type.GetProperties().FirstOrDefault(x => x.Name == propertyName);
            object? result = null;
            if(propertyInfo != null)
            {
                result = propertyInfo.GetValue(entity);
            }
            return result;
        }
        public static PropertyInfo? GetPropertyInfo<T>(string propertyName)
        {
            Type type = typeof(T);
            PropertyInfo? propertyInfo = type.GetProperties().FirstOrDefault(x => x.Name.Equals(propertyName,StringComparison.OrdinalIgnoreCase));

            return propertyInfo;
        }
        public static void SetValue(object entity, string propertyName,object propertyValue)
        {
            Type type = entity.GetType();
            PropertyInfo? propertyInfo = type.GetProperties().FirstOrDefault(x => x.Name == propertyName);
            
            if (propertyInfo != null)
            {
             propertyInfo.SetValue(entity,propertyValue);
            }
          ;
        }
        public static string  GetTableName(Type type)
        {
            TableAttribute? table = type.GetCustomAttribute<TableAttribute>();
            if(table == null)
            {
                return type.Name;
            }
            return table.Name;
        }
        internal static string GetColumnName(PropertyInfo propertyInfo)
        {
            ColumnAttribute? column = propertyInfo.GetCustomAttribute<ColumnAttribute>();
            if(column == null)
            {
                return propertyInfo.Name;
            }
            
            return column.Name;
        }
        public static string GetPrimaryKey(IEnumerable<PropertyInfo> propertyInfos)
        {
          
            PropertyInfo? propertyInfo = propertyInfos.FirstOrDefault(x => x.GetCustomAttribute<PrimaryKeyAttribute>() != null);
            if(propertyInfo == null)
            {
              propertyInfo = propertyInfos.FirstOrDefault(x => x.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase));

            }
            if (propertyInfo == null) throw new DatabaseException($"Primary key is not present in the entity use key attribute or append Id to the property name");
           return propertyInfo.Name;
            
          
        }  
        public static string GetPrimaryKey(Type type)
        {
          
            PropertyInfo? propertyInfo =type.GetProperties().FirstOrDefault(x => x.GetCustomAttribute<PrimaryKeyAttribute>() != null || x.GetCustomAttribute<AutoIncreamentKeyAttribute>() !=null);
           
            if (propertyInfo == null) throw new DatabaseException($"Primary key is not present in the entity {GetTableName(type)} use key or autoincreament attribute to the property name");
           return propertyInfo.Name;
            
          
        }
        public static string GetPrimaryKeyOrUniqueKey(Type type)
        {
            IEnumerable<PropertyInfo> propertyInfos = type.GetProperties().Where(x => x.GetCustomAttribute<NotMappedAttribute>() == null);
            PropertyInfo? primaryKeyPropertyInfo = propertyInfos.FirstOrDefault(x => x.GetCustomAttribute<PrimaryKeyAttribute>() != null);
            string? Name = primaryKeyPropertyInfo?.Name;
            if (primaryKeyPropertyInfo == null) {
                 primaryKeyPropertyInfo = propertyInfos.FirstOrDefault(x => x.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase));
                Name = primaryKeyPropertyInfo?.Name;
                if (primaryKeyPropertyInfo == null)
                {
                    PropertyInfo? uniqueKeyProperyInfo = propertyInfos.FirstOrDefault(x => x.GetCustomAttribute<UniqueKeyAttribute>() != null);
                    Name = uniqueKeyProperyInfo?.Name;
                }

            }
            if(Name == null) throw new DatabaseException($"The referenced table ( {GetTableName(type)})  doesnot has any index key, such as primary key or unique key");

            return Name;


        }
        public static Type GetPrimaryKeyOrUniqueKeyType(Type type)
        {
            IEnumerable<PropertyInfo> propertyInfos = type.GetProperties().Where(x => x.GetCustomAttribute<NotMappedAttribute>() == null);
            if (!propertyInfos.Any()) throw new DatabaseException($"the referenced type {type.Name} has no property. the referenced type with empty or no property can not be accessed");
            PropertyInfo? primaryKeyPropertyInfo = propertyInfos.FirstOrDefault(x => x.GetCustomAttribute<PrimaryKeyAttribute>() != null || x.GetCustomAttribute<AutoIncreamentKeyAttribute>() !=null);
            Type? resulttype = primaryKeyPropertyInfo?.PropertyType;
            if (primaryKeyPropertyInfo == null)
            {

                PropertyInfo? uniqueKeyProperyInfo = propertyInfos.FirstOrDefault(x => x.GetCustomAttribute<UniqueKeyAttribute>() != null);
                resulttype = uniqueKeyProperyInfo?.PropertyType;
            }
            if (resulttype == null) throw new DatabaseException($"The referenced table ( {GetTableName(type)})  doesnot has any index key, such as primary key or unique key");

            return resulttype;


        }
        public static (string Name,object Value) GetPrimaryKeyOrUniqueKeyValue(Type type,object? instance)
        {
            if (instance == null) throw new DatabaseException($"the type {type.Name} can not be null");
            IEnumerable<PropertyInfo> propertyInfos = type.GetProperties().Where(x => x.GetCustomAttribute<NotMappedAttribute>() == null);
            if (!propertyInfos.Any()) throw new DatabaseException($"the referenced type {type.Name} has no property. the referenced type with empty or no property can not be accessed");
            PropertyInfo? primaryKeyPropertyInfo = propertyInfos.FirstOrDefault(x => x.GetCustomAttribute<PrimaryKeyAttribute>() != null || x.GetCustomAttribute<AutoIncreamentKeyAttribute>() !=null);
            object? value = primaryKeyPropertyInfo?.GetValue(instance);
            string? name = primaryKeyPropertyInfo?.Name;
            if (primaryKeyPropertyInfo == null)
            {
             
                    PropertyInfo? uniqueKeyProperyInfo = propertyInfos.FirstOrDefault(x => x.GetCustomAttribute<UniqueKeyAttribute>() != null);
                    name = uniqueKeyProperyInfo?.Name;
                    value = uniqueKeyProperyInfo?.GetValue(instance);
               
            }
            if (name == null) throw new DatabaseException($"The referenced table ( {GetTableName(type)})  does not has any index key, such as primary key or unique key");

            return (name,value);


        }
        private static IEnumerable<(string foreignKey,Type ForeignType)>? GetForeignKeys(IEnumerable<PropertyInfo> propertyInfos)
        {
           IEnumerable<PropertyInfo>? ForeignKeyPropertyInfos = propertyInfos?.Where(x => x.GetCustomAttribute<ForeignKeyAttribute>() != null || ((x.GetAccessors()[0].IsVirtual || x.GetAccessors()[1].IsVirtual) && x.PropertyType.IsClass));
          IList<(string, Type)>? foreignKeys = null;
            if (ForeignKeyPropertyInfos != null)
            {
                if (ForeignKeyPropertyInfos.Any())
                {
                    foreignKeys = new List<(string, Type)>();
                    foreach (PropertyInfo propertyInfo in ForeignKeyPropertyInfos)
                    {
                        foreignKeys.Add((propertyInfo.Name, propertyInfo.PropertyType));
                    }
                    return foreignKeys;
                }
            }
            return foreignKeys;
           

        } 
        public static string? GetForeignKeys(Type type)
        {
           var propertyInfo = type.GetProperties().FirstOrDefault(x => x.GetCustomAttribute<ForeignKeyAttribute>() != null || ((x.GetAccessors()[0].IsVirtual || x.GetAccessors()[1].IsVirtual) && x.PropertyType.IsClass));
            if (propertyInfo !=null) return propertyInfo.Name;

            return null;
           

        }
        private static string? GetUniqueKey(IEnumerable<PropertyInfo> propertyInfos)
        {
            PropertyInfo? propertyInfo = propertyInfos.FirstOrDefault(x => x.GetCustomAttribute<UniqueKeyAttribute>() != null);
            if (propertyInfo == null) return null;
            return propertyInfo.Name;

        }
        public static void AddDictionary<T>(Dictionary<string,(string query,object? entity)> dictionary,string key, string query, T value)
        {
            dictionary.TryAdd(key,(query,value));
            
           /*
            dictionary.AddOrUpdate(key,(query,value), (key, update)=>
            {
                    update = (query, value);
                return update;
            });
           */
        }
        public static string GetColumns(IEnumerable<string> values)
        {
            StringBuilder builder = new StringBuilder();
            foreach (var name in values)
            {
                builder.AppendLine(name + ",");
            }
            return builder.ToString().Trim().TrimEnd(',');
        }
        public static string GetValues(IEnumerable<string> values)
        {
            StringBuilder builder = new StringBuilder();
            foreach (var name in values)
            {
                builder.AppendLine("@" + name + ",");
            }
            return builder.ToString().Trim().TrimEnd(',');
        }
      public static string GetQueryFromFramework(string query)
        {
            StringBuilder builder = new StringBuilder();
            string[] queries = query.Split(' ');
            foreach(string queryString in queries)
            {
               if(!queryString.Contains("}") || !queryString.Contains("{"))
                {
                    builder.Append(queryString);
                }
            }
            return builder.ToString();
        }
    }
}
