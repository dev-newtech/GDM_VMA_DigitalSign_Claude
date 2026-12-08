using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions
{
    public static class ObjectExtension
    {
        public static string GetStringValue(this object value, bool getNullValue = false)
        {
            if (getNullValue)
            {
                if (value == null)
                    return "null";
                else if (Convert.IsDBNull(value))
                    return "null";
                else if (string.IsNullOrEmpty(value.ToString()))
                    return "null";
            }
            else
            {
                if (value == null)
                    return "";
                else if (Convert.IsDBNull(value))
                    return "";
            }
            return value.ToString();
        }
        public static bool GetBoolValue(this object value)
        {
            if (value == null)
                return false;
            return value.ToString().IsTrue();
        }

        public static string FormatComptaDateValue(this object value, string format)
        {
            DateTime? dt = GetDateValue(value);

            if (dt == null)
                return "";
            else
                return dt.Value.ToString(format);
        }

        public static DateTime? GetDateValue(this object value)
        {
            DateTime returnValue = DateTime.MinValue;

            if (value == null)
                return null;

            if (Convert.IsDBNull(value))
                return null;

            if (DateTime.TryParse(value.ToString(), out returnValue) == false)
                return null;

            return returnValue;
        }

        public static DateTime? ParseShortDateValue(this object value)
        {
            DateTime returnValue = DateTime.MinValue;

            if (value == null)
                return null;

            if (Convert.IsDBNull(value))
                return null;

            if (DateTime.TryParseExact(value.ToString(), "ddMMyy", new CultureInfo("fr-FR"), DateTimeStyles.None, out returnValue) == false)
                return null;

            return returnValue;
        }

        public static DateTime GetDateValueNotNullable(this object value)
        {
            DateTime returnValue = DateTime.MinValue;

            if (value == null)
                return returnValue;

            if (Convert.IsDBNull(value))
                return returnValue;

            if (DateTime.TryParse(value.ToString(), out returnValue) == false)
                return returnValue;

            return returnValue;
        }



        public static int? ToIntValue(this decimal? value, bool allowNull = true)
        {
            int? returnValue = null;

            if (value != null)
            {
                try
                {
                    returnValue = Decimal.ToInt32(value.Value);
                }
                catch
                {
                    returnValue = null;
                }
            }
            if (!allowNull && returnValue == null)
            {
                returnValue = 0;
            }
            return returnValue;
        }


        public static int GetIntValue(this object value)
        {
            int returnValue = 0;

            if (value == null)
                return 0;

            if (Convert.IsDBNull(value))
                return 0;


            if (int.TryParse(value.ToString(), out returnValue) == false)
                return 0;

            return returnValue;
        }
        public static Int64 GetInt64Value(this object value)
        {
            Int64 returnValue = 0;

            if (value == null)
                return 0;

            if (Convert.IsDBNull(value))
                return 0;


            if (Int64.TryParse(value.ToString(), out returnValue) == false)
                return 0;

            return returnValue;
        }
        public static int? GetNullableIntValue(this object value)
        {
            int returnValue = 0;

            if (value == null)
                return null;

            if (Convert.IsDBNull(value))
                return null;

            if (int.TryParse(value.ToString(), out returnValue) == false)
                return null;

            return returnValue;
        }

        public static decimal GetAmount(this object value, int nbRound = 2)
        {
            decimal returnValue = 0;

            if (value == null)
                return 0;

            if (Convert.IsDBNull(value))
                return 0;

            if (decimal.TryParse(value.ToString(), out returnValue) == false)
                return 0;

            return Math.Round(returnValue, nbRound);
        }

        public static decimal GetDecimalValue(this object value)
        {
            decimal returnValue = 0;

            if (value == null)
                return 0;

            if (Convert.IsDBNull(value))
                return 0;

            if (decimal.TryParse(value.ToString(), out returnValue) == false)
                return 0;

            return returnValue;
        }

        public static decimal GetDecimalValueLocalCulture(this object value)
        {
            decimal returnValue = 0;

            if (value == null)
                return 0;

            if (Convert.IsDBNull(value))
                return 0;

            string strValue = value.ToString().Replace(".", ",");

            if (decimal.TryParse(strValue, out returnValue) == false)
                return 0;

            return returnValue;
        }

        public static decimal? GetNullableDecimalValue(this object value)
        {
            decimal returnValue = 0;

            if (value == null)
                return null;

            if (Convert.IsDBNull(value))
                return null;

            if (decimal.TryParse(value.ToString(), out returnValue) == false)
                return null;

            return returnValue;
        }
        public static double GetDoubleValue(this object value)
        {
            double returnValue = 0;

            if (value == null)
                return 0;

            if (Convert.IsDBNull(value))
                return 0;

            if (double.TryParse(value.ToString(), out returnValue) == false)
                return 0;

            return returnValue;
        }

        public static string PruneField(this string value)
        {
            if (value == null)
                return "";
            else
                return value?.Replace(":", " ").Replace("\n", " ").Replace("\r", " ");
        }
    }
}
