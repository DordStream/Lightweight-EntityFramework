using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    internal  class ExpressionHelper
    {
       public static object? IncludedObject { get; set; }
        public static (string Condition, IEnumerable<(string Left, object Right, string Operator)> Expression) GetFromExpressions<T>(Expression<Func<T, bool>> expression, object? objectValue = null)
        {
            List<(string Left, object Right, string Operator)> values = new List<(string Left, object Right, string Operator)> ();
            string? condition = null;
          

            if (expression.Body is BinaryExpression binaryExpression)
            {
              
                string? nodeType = GetNodeType(binaryExpression.NodeType);
             
                if (binaryExpression.NodeType == ExpressionType.OrElse || binaryExpression.NodeType == ExpressionType.AndAlso)
                {
                    var leftDetails = GetFromExpression<T>(binaryExpression.Left, objectValue);
                    var rightDetails = GetFromExpression<T>(binaryExpression.Right, objectValue);
                 
                    condition = GetOperatorType(binaryExpression.NodeType);
                    values.Add(leftDetails);
                    values.Add(rightDetails);
                }
              
                else 
                {
                    if (nodeType != null)
                    {

                        var leftDetails = GetFromExpression<T>(binaryExpression, objectValue);
                        values.Add(leftDetails);
                    }

                }
            }
            else
            {
                
               throw new DatabaseException("the expression does not support method call. you can either use  field or property");

                
            }
            return (condition, values);


        }
        public static(string? Left,object? Right,string Operator) GetFromExpression<T>(Expression expression,object? objectValue=null)
        {        
            if (expression is MemberExpression || expression is UnaryExpression)
            {
                throw new DatabaseException("the expression does not support direct uses of field. the expression uses the propery Name");
             
            }
            else if (expression is BinaryExpression)
            {
                BinaryExpression binaryExpression = (BinaryExpression)expression;
                string? nodeType = GetNodeType(binaryExpression.NodeType);
                
                if(nodeType != null)
                {
                 Expression leftExpression = binaryExpression.Left;
                  Expression rightExpression = binaryExpression.Right;
                    string? left = null;
                    object? right = null;

                    
                    if (leftExpression is MemberExpression memberExpression)
                    {

                        left = memberExpression.Member.Name;
                    }
                    else if(leftExpression is ConstantExpression constantExpression)
                    {
                        throw new DatabaseException("the parameter name must be from the entity object. e.g x.Name. local variable can not be used as database parameter");
                    }
                    else if( leftExpression is MethodCallExpression)
                    {
                        throw new DatabaseException("the expression does not support method compile at the moment. wait for later version");
                    }

                    
                    
                  var rightObject = GetMemeberFromExpression(rightExpression, objectValue);
                   right = rightObject.Value;
                    





                    return (left,right,nodeType);
                    
                }
                else
                {
                    throw new DatabaseException("the expression does not support arguments. you can either use  field or property");

                }

            }
            else if (expression is MethodCallExpression methodCallExpression)
            {
               
                throw new DatabaseException("the expression does not support method call. you can either use  field or property");
            }
            else
            {
                throw new DatabaseException("the expression does not support arguments. you can either use  field or property");

            }
        }

     
        private static (string? NodeType,string? Name,object? Value) GetMemeberFromExpression(Expression expression, object objectInstance)
        {
            string? nodeType = null;
            string? Name = null;
            object? Value = null;
            if (expression is ConstantExpression constantExpression)
            {
                Name = "Null";
               Value = constantExpression.Value;
                return (nodeType, Name, Value);
            }
            MemberExpression? memberExpression = GetMemberExpression(expression);
         
            if (memberExpression != null)
            {
                


                object? instanceObject = GetObjectInstance(memberExpression, objectInstance);
              

                if (instanceObject != null)
                {
                    var memberInfo = GetMemberInfo(memberExpression.Member, instanceObject);
                    nodeType = GetNodeType(memberExpression.NodeType);
                    Name = memberInfo.Name;
                 Value = memberInfo.Value;
                }
            }
            return(nodeType, Name, Value);
        }



        private static string? GetNodeType(ExpressionType expressionType)
        {
            switch (expressionType)
            {
                case ExpressionType.Equal:
                    return "=";
                case ExpressionType.NotEqual:
                    return "<>";
                case ExpressionType.GreaterThanOrEqual:
                case ExpressionType.GreaterThan:
                    return ">";
                case ExpressionType.LessThan:
                case ExpressionType.LessThanOrEqual:
                    return "<";
                default: return null;
            }
        }
        private static string? GetOperatorType(ExpressionType expressionType)
        {
            switch (expressionType)
            {
                case ExpressionType.AndAlso:
                    return "AND";
                case ExpressionType.OrElse:
                    return "OR";
                default: return null;
            }
        }

        private static (string? Name, object? Value) GetMemberInfo(MemberInfo memberInfo, object? objectInsatnce)
        {
            object? Value = null;
            string? Name = string.IsNullOrEmpty(memberInfo.Name) ? null : memberInfo.Name;
            switch (memberInfo)
            {
                case FieldInfo fieldInfo:
                   
                    Value = fieldInfo.GetValue(objectInsatnce);
                    break;
                case PropertyInfo propertyInfo:
                    Value = propertyInfo?.GetValue(objectInsatnce);
                   
                    break;
                default:
                    break;

            }
            return (Name, Value);
        }




        private static object? GetObjectInstance(MemberExpression? expression = null, object? targetedObject = null)
        {
            if (expression?.Expression is ConstantExpression constantExpression)
            {
                return constantExpression.Value;

            }
            else if(expression?.Expression is MemberExpression memberExpression)
            {
                if (IncludedObject == null)
                {
                    throw new DatabaseException("The expression does not has sufficient information about the current object " + memberExpression.Member.Name + ":" + memberExpression.Expression?.ToString()  + ":" +  memberExpression.Member.MemberType+ "  declare the object as local variable or use Include Extension to include the object");
                }
                else
                {
                    return IncludedObject;
                }
            }
            else
            {

                return targetedObject;
            }
        }

        private static MemberExpression? GetMemberExpression(Expression expression)
        {
            switch (expression)
            {
                case UnaryExpression ex:
                    return (MemberExpression)ex.Operand;
                case MemberExpression member:
                   
                    return member;
                 
                default:
                    return null;

            }
        }
    }
}
