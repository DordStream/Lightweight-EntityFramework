using BcwebtonTechnologies.EntityFramework.Attributes;
using BcwebtonTechnologies.EntityFramework.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    internal class ParameterSetters
    {

        public static void SetParameterToCommand(object value, ref DbCommand Command)
        {
            Type dynameType = value.GetType();
            PropertyInfo[] propertyInfos = dynameType.GetProperties();
            if (!propertyInfos.Any()) throw new DatabaseException($"The database can not perform operation on entity with empty property. The entity ({dynameType.Name}) can not contain empty property");

            foreach (PropertyInfo propertyInfo in propertyInfos)
            {
                
                    SetNameAndValue(value,Command, propertyInfo);


            }


        }
        public static void SetParameters(object? value, ref DbCommand Command,bool isInsert)
        {
            if (value !=null)
            {

                Type dynameType = value.GetType();
                PropertyInfo[] propertyInfos = dynameType.GetProperties();
                if (!propertyInfos.Any()) throw new DatabaseException($"The database can not perform operation on entity with empty property. The entity ({dynameType.Name}) can not contain empty property");
          
                foreach (PropertyInfo propertyInfo in propertyInfos)
                {
                    NotMappedAttribute? notMappedAttribute = propertyInfo.GetCustomAttribute<NotMappedAttribute>();
                    if (notMappedAttribute == null)
                    {
                        if (isInsert)
                        {
                            SetNameAndValue(value, Command, propertyInfo);
                        }
                        else
                        {
                            SetNameAndValueForUpdate(value, Command, propertyInfo);
                        }
                        
                    }
                  


                }

            }

        }

        public static void SetParameterToCommandForReader(IEnumerable<(string Name, object Value)> values, ref DbCommand Command)
        {
            if (values != null)
            {
                if (values.Any())
                {
                    foreach (var value in values)
                    {

                        string Name = "@" + value.Name;
                        object? Value = value.Value;
                        DbParameter dbParameter = Command.CreateParameter();
                        dbParameter.ParameterName = Name;
                       

                        if (Value is string convertedValue)
                        {
                           convertedValue = convertedValue.Trim();
                            bool isGuid = Guid.TryParse(convertedValue, out var _guid);
                           
                            if (isGuid)
                            {
                                Value = _guid;
                                dbParameter.DbType = System.Data.DbType.Guid;
                            }
                            else
                            {

                                Value = convertedValue;
                            }
                        }
                        dbParameter.Value = Value;
                        Command.Parameters.Add(dbParameter);


                    }
                }
            }


        }

   
        private static void SetNameAndValue(object value,DbCommand Command,  PropertyInfo propertyInfo)
        {
           Attributes.GuidAttribute? guidAtrribute = propertyInfo.GetCustomAttribute<Attributes.GuidAttribute>();
            if (guidAtrribute == null)
            {
                object? Value = propertyInfo.GetValue(value);
                string Name = "@" + EntityHelper.GetColumnName(propertyInfo);
                DbParameter dbParameter = Command.CreateParameter();

                ForeignKeyAttribute? foreignkey = propertyInfo.GetCustomAttribute<ForeignKeyAttribute>();
                if (foreignkey != null)
                {
                    if (foreignkey.IsObject)
                    {

                        var innerClass = EntityHelper.GetPrimaryKeyOrUniqueKeyValue(propertyInfo.PropertyType, Value);
                        Value = innerClass.Value;
                    }
                    else
                    {
                        var foreignObject = DbTableHelper.GetForeignPrimaryKey(value.GetType(), foreignkey.TypeName, Name.Replace("@","").Trim());
                        GuidAttribute? propertyGuidAttribute = foreignObject.PropertyInfo.GetCustomAttribute<GuidAttribute>();
                        if(propertyGuidAttribute !=null)
                        {
                            dbParameter.DbType = System.Data.DbType.Guid;
                            Value = Guid.Parse(Value.ToString());
                        }
                    }
                }
                else
                {

                    if ((propertyInfo.GetAccessors()[0].IsVirtual || propertyInfo.GetAccessors()[1].IsVirtual) && propertyInfo.PropertyType.IsClass)
                    {

                        var innerClass = EntityHelper.GetPrimaryKeyOrUniqueKeyValue(propertyInfo.PropertyType, Value);
                        Value = innerClass.Value;


                    }
                }



                dbParameter.ParameterName = Name;
                if (Value is string convertedValue)
                {
                    Value = convertedValue.Trim();
                }
                dbParameter.Value = Value;


              // dbParameter.DbType = SetDataType(propertyInfo.PropertyType);
                Command.Parameters.Add(dbParameter);
            }
        }
 private static void SetNameAndValueForUpdate(object value,DbCommand Command,  PropertyInfo propertyInfo)
        {
           
                object? Value = propertyInfo.GetValue(value);
                string Name = "@" + EntityHelper.GetColumnName(propertyInfo);
                DbParameter dbParameter = Command.CreateParameter();

                ForeignKeyAttribute? foreignkey = propertyInfo.GetCustomAttribute<ForeignKeyAttribute>();
                if (foreignkey != null)
                {
                    if (foreignkey.IsObject)
                    {

                        var innerClass = EntityHelper.GetPrimaryKeyOrUniqueKeyValue(propertyInfo.PropertyType, Value);
                        Value = innerClass.Value;
                    }
                    else
                    {
                        var foreignObject = DbTableHelper.GetForeignPrimaryKey(value.GetType(), foreignkey.TypeName, Name.Replace("@","").Trim());
                        GuidAttribute? propertyGuidAttribute = foreignObject.PropertyInfo.GetCustomAttribute<GuidAttribute>();
                        if(propertyGuidAttribute !=null)
                        {
                            dbParameter.DbType = System.Data.DbType.Guid;
                            Value = Guid.Parse(Value.ToString());
                        }
                    }
                }
                else
                {

                    if ((propertyInfo.GetAccessors()[0].IsVirtual || propertyInfo.GetAccessors()[1].IsVirtual) && propertyInfo.PropertyType.IsClass)
                    {

                        var innerClass = EntityHelper.GetPrimaryKeyOrUniqueKeyValue(propertyInfo.PropertyType, Value);
                        Value = innerClass.Value;


                    }
                }



                dbParameter.ParameterName = Name;
                if (Value is string convertedValue)
                {
                    Value = convertedValue.Trim();
                }
                dbParameter.Value = Value;


              // dbParameter.DbType = SetDataType(propertyInfo.PropertyType);
                Command.Parameters.Add(dbParameter);
            }
        


       
    }
}
