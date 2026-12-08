using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions
{
    public static class StringSqlExtension
    {

        public static string FormatSql(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return "";
            str = str.Replace("'", "''");
            return str;
        }


        public static string ElimineAccentSQL(this string param)
        {
            //return $"LTRIM(RTRIM(LOWER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER({ param }), 'ê', 'e'), 'è', 'e'), 'ë', 'e'), 'é', 'e'), 'ô', 'o'), 'ö', 'o'), 'î', 'i'), 'ï', 'i'), 'à', 'a'), 'â', 'a'), '?', ''), '!', ''), '-', ' '), '.', ''), 'ç', 'c'), 'û', 'u'), '  ', ' '), ':', ''))))";
            return $"[dbo].[FN_ElimineAccentSQL]({param.FormatSql()})";
        }

        public static string ToSqlValue(this decimal field)
        {
            return $"{field}".SetDecimalSeparator();
        }

        public static string ToSqlValue(this decimal? field)
        {
            if (field == null)
            {
                return "NULL";
            }
            else
            {
                return field.Value.ToSqlValue().SetDecimalSeparator();
            }
        }
        public static string ToSqlValue(this string field)
        {
            if (field == null)
            {
                return "NULL";
            }
            else
            {
                return $"'{field.FormatSql()}'";
            }
        }

        public static int ToSqlValue(this bool field)
        {
            if (field == true)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        private static string SetDecimalSeparator(this string decimalValue)
        {
            decimalValue = decimalValue.Replace(",", ".");
            return decimalValue;
        }

        public static string ToSqlValue(this DateTime field)
        {
            if (field == null)
            {
                return "NULL";
            }
            else
            {
                return $"'{field.ToSqlDate()}'";
            }
        }
        public static string ToSqlValue(this DateTime? field)
        {
            if (field == null)
            {
                return "NULL";
            }
            else
            {
                return $"'{field.ToSqlDate()}'";
            }
        }


    }
}
