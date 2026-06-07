using BcwebtonTechnologies.EntityFramework.Attributes;
using BcwebtonTechnologies.EntityFramework.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BcwebtonTechnologies.EntityFramework.V2;
namespace BcwebtonTechnologies.EntityFramework.EntityConnection
{
    internal class ColumnAction
    {

        public static bool  IgnoreColumn(DbColumn dbColumn)
        {
          switch (dbColumn.KeyType)
            {
                case DbKeyType.AutoPrimary:
                case DbKeyType.GuidPrimary:
                case DbKeyType.GuidUnique:
                case DbKeyType.Guid:
                    return false;
                default: return true;
            }
           
        } 
        public static bool  IgnoreNotMappedColumn(PropertyInfo propertyInfo)
        {
            NotMappedAttribute? notMappedAttribute = propertyInfo.GetCustomAttribute<NotMappedAttribute>(false);
            if(notMappedAttribute != null) return true;
            return false;
        }
        public static DbAction GetColumnAction(PropertyInfo propertyInfo)
        {
            ColumnActionAttribute? attribute = propertyInfo.GetCustomAttribute<ColumnActionAttribute>(false);
            if (attribute != null)
            {
                switch (attribute)
                {
                    case RenameColumnAttribute:
                        return DbAction.RenameColumn;
                        case ChangeDataTypeAttribute:
                        return DbAction.ChangeType;
                        case DropColumnAttribute: 
                        return DbAction.DropColumn;
                        case AddColumnAttribute:
                        return DbAction.AddColumn;
                }
            }
            return DbAction.NoAction;
        }
    }
}
