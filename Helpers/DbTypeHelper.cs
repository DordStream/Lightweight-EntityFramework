using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework.Helpers
{
    internal class DbTypeHelper
    {



        public static string GetDbTypeString(BcwebtonTechnologies.EntityFramework.DbType dbType)
        {

            string databaseDataType = "";
            switch (dbType)
            {
                case DbType.String:
                    databaseDataType= "NVARCHAR(max)";
                    break;
                case DbType.FixedString:
                    databaseDataType= "NVARCHAR(300)";
                    break;
                case DbType.Index:
                    databaseDataType ="NVARCHAR(980)";
                    break; 
                case DbType.Char:
                    databaseDataType ="NCHAR(1)";
                    break;
                case DbType.DateTime:
                    databaseDataType ="DATETIME";
                    break;
                case DbType.Int:

                    databaseDataType ="INT";
                    break;
                case DbType.Long:
                    databaseDataType ="BIGINT";
                    break;
                case DbType.Cursor:
                    databaseDataType = "CURSOR";
                    break;
                case DbType.Boolean:
                    databaseDataType = "BIT";
                    break;
                case DbType.Binary:
                    databaseDataType = "VARBINARY(max)";
                    break;
                case DbType.Double:
                    databaseDataType = "REAL";
                    break;
                case DbType.Float:
                    databaseDataType ="FLOAT";
                    break;
                case DbType.Guid:
                    databaseDataType ="UNIQUEIDENTIFIER";
                    break;
                case DbType.Money:
                    databaseDataType = "MONEY";
                    break;
                case DbType.Short:
                    databaseDataType = "SMALLINT";
                    break;
                case DbType.Table:
                    databaseDataType = "TABLE";
                    break;
                case DbType.Xml:
                    databaseDataType ="XML";
                    break;
                case DbType.Timespan:
                    databaseDataType = "TIMESTAMP";
                    break;
            }
            return databaseDataType;
        }



        public static DbType GetDbType(Type type)
        {
            DbType dbType = DbType.String;
            string typeString = type.ToString();
            switch (typeString)
            {
                case "System.String":
                    dbType = DbType.String;
                    break;
                case "System.Int32":
                    dbType= DbType.Int;
                    break;
                case "System.Int64":
                    dbType= DbType.Long;
                    break;
                case "System.Int16":
                    dbType = DbType.Short;
                    break;
                case "System.Char":
                    dbType = DbType.Char;
                    break;
                case "System.Single":
                    dbType = DbType.Float;
                    break;
                case "System.Decimal":
                    dbType = DbType.Money;
                    break;
                case "System.Double":
                    dbType = DbType.Double;
                    break;
                case "System.Boolean":
                    dbType = DbType.Boolean;
                    break;
                case "System.DateTime":
                    dbType = DbType.DateTime;
                    break;
                case "System.Byte[]":
                    dbType = DbType.Binary;
                    break;
                case "System.TimeSpan":
                    dbType = DbType.Timespan;
                    break;
                   

            }
         
            return dbType;
        }




       
    }
}
