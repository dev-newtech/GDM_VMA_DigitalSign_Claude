using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace Ngdm.App.Extensions
{
    public static class MemberExtensions
    {

        public static bool IsTrue(this string propValue)
        {
            if (string.IsNullOrEmpty(propValue))
                return false;
            else if (string.IsNullOrWhiteSpace(propValue))
                return false;
            else if (propValue.Trim().ToUpper() == "N")
                return false;
            //AFA 10/10/2017:
            //Pour une chaine False on renvoie le bool false
            else if (propValue.Trim().ToUpper() == "FALSE")
                return false;
            //AFA 10/10/2017:
            //Pour une chaine False on renvoie le bool false
            else if (propValue.Trim().ToUpper() == "OFF")
                return false;
            else
                return true;
        }

        public static string ToStrBool(this bool propValue, string sequenceTrue = "O",
        string sequenceFalse = "N")
        {
            return propValue ? sequenceTrue : sequenceFalse;
        }


        public static string ToStrBool(this bool? propValue)
        {
            if (propValue == null)
                return "";
            if (propValue == true)
                return "O";
            return "N";
        }
        public static int ToIntBool(this bool propValue)
        {
            if (propValue == true)
                return 1;
            else return 0;
        }
        public static string ToSqlDate(this DateTime dateValue)
        {
            string returnValue = "";
            if (dateValue == null)
                return "null";
            returnValue = dateValue.ToString(CST_Core.NEO_SQL_DATE_FORMAT);
            return returnValue;
        }
        public static string ToSqlDate(this DateTime? dateValue, string format = CST_Core.NEO_SQL_DATE_FORMAT)
        {
            string returnValue = "";
            if (dateValue == null)
                return "null";
            returnValue = dateValue.Value.ToString(format);
            return returnValue;
        }
        public static string ToSqlDecimal(this decimal? numericValue)
        {
            string returnValue = "";
            if (numericValue == null)
                return "null";
            returnValue = numericValue.ToString().Replace(",", ".");
            return returnValue;
        }

        public static string ToSqlDecimal(this decimal numericValue)
        {
            string returnValue = "";
            returnValue = numericValue.ToString().Replace(",", ".");
            return returnValue;
        }
        public static string ToSqlDecimalFormat(this decimal numericValue, string format)
        {
            string returnValue = numericValue.ToString(format);
            returnValue = returnValue.ToString().Replace(",", ".");
            return returnValue;
        }
        public static string MonthYear(this DateTime? dateValue)
        {
            string returnValue = "";
            if (dateValue == null)
                return "null";

            returnValue = dateValue.Value.ToString(CST_Core.NEO_MONTH_YEAR_DATE_FORMAT);

            // dateValue.ToString().mo
            return returnValue;
        }
        public static string Year(this DateTime? dateValue)
        {
            string returnValue = "";
            if (dateValue == null)
                return "null";

            returnValue = dateValue.Value.ToString(CST_Core.NEO_YEAR_DATE_FORMAT);

            // dateValue.ToString().mo
            return returnValue;
        }
        public static int ObjectToIntValue(this object propValue)
        {
            if (propValue == null)
            {
                return 0;
            }
            else return 1;
        }
        public static string GetViewModelKeyProperty<TModel>() where TModel : class
        {
            string propertyName = "";
            List<PropertyInfo> propList = typeof(TModel).GetProperties().ToList();
            List<PropertyInfo> propListId = propList.Where(p => p.Name.ToLower().EndsWith("_id") || p.Name.ToLower() == "id").ToList();

            foreach (PropertyInfo pInfo in propListId)
            {
                object[] customAttributes = pInfo.GetCustomAttributes(true);
                if (customAttributes?.Length == 0)
                    continue;
                if (customAttributes.Any(att => att is KeyAttribute))
                {
                    propertyName = pInfo.Name;
                    break;
                }
            }
            return propertyName;
        }
    }
}
