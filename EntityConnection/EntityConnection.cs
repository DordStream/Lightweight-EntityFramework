using BcwebtonTechnologies.EntityFramework.Helpers;
using BcwebtonTechnologies.EntityFramework.V2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.EntityConnection
{
    public enum SwitchType
    {
        Insert, Create, Update, Delete
    }
    public class EntityConnection
    {


        public static DbTable Switch(Type type,object instance, SwitchType switchType)
        {
            DbTable table = new DbTable();
            table.Name = DbTableHelper.GetTableName(type);
             table.Columns = GetColumns(instance, type,switchType);
            return table;
        }

        private static IEnumerable<DbColumn> GetColumns(object instance, Type type, SwitchType switchType)
        {
            PropertyInfo[] properties = type.GetProperties();
            List<DbColumn> columns = new List<DbColumn>();
            foreach (PropertyInfo property in properties)
            {

                DbColumn dbColumn = GetDbColumn(instance, property,type);
                bool ignoreNotMapped = ColumnAction.IgnoreNotMappedColumn(property);
                if (!ignoreNotMapped)
                {
                    switch (switchType)
                    {
                        case SwitchType.Create:
                        case SwitchType.Update:
                        case SwitchType.Delete:
                            columns.Add(dbColumn);
                            continue;
                        case SwitchType.Insert:
                            bool ignore = ColumnAction.IgnoreColumn(dbColumn);
                            if (ignore)
                            {
                                columns.Add(dbColumn);
                            }
                            continue;



                    }
                }

            }

            return columns;
        }

        private static DbColumn GetDbColumn(object instance, PropertyInfo property,Type type)
        {
            DbColumn dbColumn = new DbColumn();
            dbColumn.Name = DbTableHelper.GetColumnName(property);
            dbColumn.Action = ColumnAction.GetColumnAction(property);
            dbColumn.Type = DbTypeHelper.GetDbType(property.PropertyType);
            dbColumn.KeyType = DbTableHelper.GetDbKeyType(property);
            switch (dbColumn.KeyType)
            {
                case DbKeyType.UNIQUE:
                case DbKeyType.FOREIGN:
                    if (dbColumn.Type == DbType.String)
                    {
                        dbColumn.Type = DbType.FixedString;
                    }
                    break;
                case DbKeyType.GuidForeign:
                case DbKeyType.GuidIndex:
                case DbKeyType.GuidUnique:
                case DbKeyType.Guid:
                case DbKeyType.GuidPrimary:
                    dbColumn.Type = DbType.Guid;
                    break;
                case DbKeyType.Index:
                    if(dbColumn.Type == DbType.String)
                    {
                        dbColumn.Type = DbType.Index;
                    }
                    break;
            }
          
          

            dbColumn.Value = property.GetValue(instance);
            dbColumn.DbNull = DbNullHelper.GetDbNull(property);
            dbColumn.Tag = DbTagHelper.GetTagValue(property, type,dbColumn.KeyType);
            return dbColumn;
        }



    }
}
