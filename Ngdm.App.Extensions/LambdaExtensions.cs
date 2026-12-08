using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions
{
    public static class LambdaExtensions
    {

        public static bool PropertyIsRequired<TModel>(this LambdaExpression expression)
        {
            string propertyName = expression.PropertyName();
            PropertyInfo pInfo = typeof(TModel).GetProperties().FirstOrDefault(p => p.Name == propertyName);
            if (pInfo == null)
                return false;
            object[] customAttributes = pInfo.GetCustomAttributes(true);
            if (customAttributes?.Length == 0)
                return false;
            return customAttributes.Any(att => att is RequiredAttribute);
        }
        public static int PropertyMaxLength<TModel>(this LambdaExpression expression)
        {
            string propertyName = expression.PropertyName();
            PropertyInfo pInfo = typeof(TModel).GetProperties().FirstOrDefault(p => p.Name == propertyName);
            if (pInfo == null)
                return 0;
            object[] customAttributes = pInfo.GetCustomAttributes(true);
            if (customAttributes?.Length == 0)
                return 0;
            object attStringLength = customAttributes.FirstOrDefault(att => att is StringLengthAttribute);
            if (attStringLength != null)
                return (attStringLength as StringLengthAttribute).MaximumLength;
            else
                return 0;
        }

        /// <summary>
        /// SST et MCA 01/06/17  - ne plus utiliser car ne génère pas le chemin complet de la propriété Exemple
        /// ne donne pas AYAN_DROIT_ADRE_FISC.ADRE_TITR mais AYAN_DROIT_ADRE_FISC.ADRE_TITR
        /// A ne pas utilise dans le data-bind="value:CHEMIN_PROP"
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static string PropertyName(this LambdaExpression expression)
        {
            return ((MemberExpression)expression?.Body)?.Member?.Name;
        }
        // code adjusted to prevent horizontal overflow
        //static string GetFullPropertyName<T, TProperty>(Expression<Func<T, TProperty>> exp)
        public static string PropertyName<T, TProperty>(this Expression<Func<T, TProperty>> exp)
        {
            MemberExpression memberExp;
            if (!TryFindMemberExpression(exp.Body, out memberExp))
                return string.Empty;

            var memberNames = new Stack<string>();
            do
            {
                memberNames.Push(memberExp.Member.Name);
            }
            while (TryFindMemberExpression(memberExp.Expression, out memberExp));

            return string.Join(".", memberNames.ToArray());
        }

        // code adjusted to prevent horizontal overflow
        private static bool TryFindMemberExpression
        (Expression exp, out MemberExpression memberExp)
        {
            memberExp = exp as MemberExpression;
            if (memberExp != null)
            {
                // heyo! that was easy enough
                return true;
            }

            // if the compiler created an automatic conversion,
            // it'll look something like...
            // obj => Convert(obj.Property) [e.g., int -> object]
            // OR:
            // obj => ConvertChecked(obj.Property) [e.g., int -> long]
            // ...which are the cases checked in IsConversion
            if (IsConversion(exp) && exp is UnaryExpression)
            {
                memberExp = ((UnaryExpression)exp).Operand as MemberExpression;
                if (memberExp != null)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsConversion(Expression exp)
        {
            return (
                exp.NodeType == ExpressionType.Convert ||
                exp.NodeType == ExpressionType.ConvertChecked
            );
        }
    }
}
