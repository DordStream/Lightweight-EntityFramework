using BcwebtonTechnologies.EntityFramework.EntityBuilder;
using BcwebtonTechnologies.EntityFramework.Helpers;
using BcwebtonTechnologies.EntityFramework.TableDesign;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BcwebtonTechnologies.EntityFramework
{
    internal class ExtensionHelper
    {
        public static string GetNameFromExpression<TIn,TOut>(Expression<Func<TIn,TOut>> expression)
        {
            object obj = new object();
            lock (obj)
            {
                if (expression == null) throw new DatabaseException("The expression can not be null");
                MemberExpression? member = GetMemberExpression(expression);
                if (member == null) throw new InvalidCastException($"invalid expression can not be cast, the value can only be inherited from {expression.Parameters[0]} property");
                string name = member.Member.Name;
                member = null;
                return name;
            }
        }
 

        public static MemberExpression? GetMemberExpression<TIn, TOut>(Expression<Func<TIn, TOut>> expression)
        {
            MemberExpression? member = null;
            if (expression.Body is MemberExpression)
            {
                member = (MemberExpression)expression.Body;
                return member;
            }
            else if(expression.Body is UnaryExpression unaryExpression)
            {
                if(unaryExpression.Operand is MemberExpression)
                {
                    member =(MemberExpression)unaryExpression.Operand;
                    return member;
                }
            }
            return member;
        }

        
       public static (string JoinCondition,IEnumerable<(string Name, object Value, string Operator)> ColumnValue) GetExpressionDetails<T>(Expression<Func<T, bool>> expression,DbEntity entity)
        {
             object? activate = Activator.CreateInstance(typeof(T));
            ExpressionHelper.IncludedObject = entity.IncludedObject;
            var expressionHelper = ExpressionHelper.GetFromExpressions(expression, activate);
            string conditionalOperator = expressionHelper.Condition;
            var columns = expressionHelper.Expression;
            return (conditionalOperator, columns);
        } 
        public static (string JoinCondition, IEnumerable<(string Name, object Value, string Operator)> ColumnValue) GetExpressionDetails<T>(Expression<Func<T, bool>> expression, EntitySet<T> entity) where T : class
        {
            object? activate = Activator.CreateInstance(typeof(T));
            ExpressionHelper.IncludedObject = entity.IncludedObject;
           
            var expressionHelper = ExpressionHelper.GetFromExpressions(expression, activate);
           
            string conditionalOperator = expressionHelper.Condition;
            var columns = expressionHelper.Expression;
            return (conditionalOperator, columns);
        }
       




    }
}
