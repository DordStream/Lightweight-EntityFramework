
using BcwebtonTechnologies.EntityFramework.Attributes;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Helpers
{
    internal class DbTableHelper
    {
        public static string GetTableName(Type type)
        {
           BcwebtonTechnologies.EntityFramework.TableAttribute? table = type.GetCustomAttribute<TableAttribute>(false);
            if (table == null) return type.Name;
            return table.Name;
        }
        public static string GetColumnName(PropertyInfo property) { 
          ColumnAttribute? column = property.GetCustomAttribute<ColumnAttribute>(false);
            if(column == null) return property.Name;
            return column.Name;
        }

        public static DbKeyType GetDbKeyType(PropertyInfo property) {

            KeyAttribute? attribute = property.GetCustomAttribute<KeyAttribute>(false);

            if(attribute !=null)
            {
                switch (attribute)
                {
                    case PrimaryKeyAttribute:
                        return DbKeyType.PRIMARY;
                    case UniqueKeyAttribute:
                        return DbKeyType.UNIQUE;
                    case PrimaryKeyAsGuid:
                        return DbKeyType.GuidPrimary;
                    case UniqueKeyAsGuid:
                        return DbKeyType.GuidUnique;
                    case IndexKeyAttribute:
                        return DbKeyType.Index;
                    case GuidAttribute:
                        return DbKeyType.Guid;
                  case AutoIncreamentKeyAttribute:
                        return DbKeyType.AutoPrimary;
                    case ForeignKeyAttribute:
                        return DbKeyType.FOREIGN;
                    case ForeignKeyAsGuid:
                        return DbKeyType.GuidForeign;
                    case IndexKeyAsGuid:
                        return DbKeyType.GuidIndex;
                       
                }
            }
            return DbKeyType.NONE;


        
        }
        public static (string? PrimaryKey, string? PrimaryKeyValue)  GetPrimaryKey(IEnumerable<DbProperty> dbProperties,DbKeyType keyType= DbKeyType.PRIMARY)
        {
            StringBuilder columnBuilder = new StringBuilder();
            string? primaryKey = null;
            string? primaryKeyValue = null;
          
            DbProperty? dbProperty = dbProperties.FirstOrDefault(x => x.Key == keyType);
            if (dbProperty == null) return (null, null);
              primaryKey = dbProperty.Name;
            primaryKeyValue = dbProperty.Value?.ToString();
            return (primaryKey, primaryKeyValue);
        } 
      
        public static (string? Name,Type? Type) GetForeignPrimaryKey(Type type)
        {
            PropertyInfo? propertyInfo = type.GetProperties().FirstOrDefault(x=> x.GetCustomAttribute<PrimaryKeyAttribute>() != null);
            if(propertyInfo != null) return (propertyInfo.Name,propertyInfo.PropertyType);
         PropertyInfo? autopropertyInfo = type.GetProperties().FirstOrDefault(x=> x.GetCustomAttribute<AutoIncreamentKeyAttribute>() != null);
            if(autopropertyInfo !=null) return (autopropertyInfo.Name, autopropertyInfo.PropertyType);
            return (null,null);
        }
        public static DbType GetIndexType(PropertyInfo propertyInfo)
        {
            DbType dbType = DbTypeHelper.GetDbType(propertyInfo?.PropertyType);
            dbType = dbType == DbType.String ? DbType.Index : dbType;
            return dbType;

        }
        public static (string? Name,Type? Type,string TableName,DbType DbType,PropertyInfo PropertyInfo) GetForeignPrimaryKey(Type type, string typeName,string propertyName)
        {
            Type? newType = type.Assembly.GetTypes().FirstOrDefault(x=> x.Name == typeName);
            if (newType == null) throw new Exception("the foreign Type can not be found");
            PropertyInfo? propertyInfo = newType.GetProperties().FirstOrDefault(x => x.Name == propertyName);
            string TableName = DbTableHelper.GetTableName(newType);
            GuidAttribute? guidAttribute = propertyInfo?.GetCustomAttribute<GuidAttribute>();
            DbType dbType = DbTypeHelper.GetDbType(propertyInfo?.PropertyType);
            dbType = guidAttribute != null ? DbType.Guid : dbType == DbType.String ? DbType.FixedString : dbType;
             if(propertyInfo !=null) return (propertyInfo.Name, propertyInfo.PropertyType,TableName,dbType,propertyInfo);
            throw new Exception("the foreign key must be an index key (primary or unique or index key)");
        }
    }
}
