using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public static class DateTools
    {
        public static DateTime GetLastMonthDayDate(this DateTime dateValue)
        {
            DateTime returnValue = dateValue;
            int month = returnValue.Month;
            int year = returnValue.Year;
            int lastDay = DateTime.DaysInMonth(year, month);
            DateTime returnDate = new DateTime(year, month, lastDay);
            return returnDate;
        }
        public static DateTime GetMinDate(this DateTime dateValue)
        {
            DateTime returnValue = dateValue;
            int month = returnValue.Month;
            int year = CST_Core.NEO_MIN_DATE_YEAR;
            int firstDay = 1;
            DateTime returnDate = new DateTime(year, month, firstDay);
            return returnDate;
        }

        public static string GetTimeSpan()
        {
            return DateTime.Now.Ticks.ToString();
        }


        public static string GetLastDayInMonth(string year, string month)
        {
            return LastDayInMonth(year, month).ToString("00");
        }

        public static int LastDayInMonth(string year, string month)
        {
            int firstDay = 1;
            DateTime dateValue = new DateTime(year: Convert.ToInt32(year), month: Convert.ToInt32(month), day: firstDay);
            DateTime lastDayInMonthDate = dateValue.GetLastMonthDayDate();
            return lastDayInMonthDate.Day;
        }

        public static string ToSQLFormat(this DateTime dateValue)
        {
            return dateValue.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
        }

        public static string ToFileNameFormat(this DateTime dateValue)
        {
            return dateValue.ToString(CST_Core.NEO_SHORT_DATE_FILE_NAME_FORMAT, CultureInfo.InvariantCulture);
        }

        public static string ToShortDate(this DateTime? dateValue)
        {
            if (dateValue == null)
                return string.Empty;
            else
                return dateValue.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT, CultureInfo.InvariantCulture);
        }

        public static IEnumerable<int> GetPlageDays(string plageDate)
        {

            foreach (string s in plageDate.Split(';'))
            {
                int num;
                if (int.TryParse(s, out num))
                {
                    yield return num;
                    continue;
                }

                string[] subs = s.Split('-');
                int start, end;

                if (subs.Length > 1 &&
                    int.TryParse(subs[0], out start) &&
                    int.TryParse(subs[1], out end) &&
                    end >= start)
                {
                    int rangeLength = end - start + 1;
                    foreach (int i in Enumerable.Range(start, rangeLength))
                    {
                        yield return i;
                    }
                }
            }
        }
        public static DateTime? GetPlageDateLimit(List<int> plageDate, DateTime refDate, bool needMinValue)
        {
            if (plageDate == null)
                return null;

            if (plageDate.Any() == false)
                return null;

            int day = 0;
            if (needMinValue)
                day = plageDate.Min();
            else
                day = plageDate.Max();

            int firstRefDay = 1;
            int lastRefDay = LastDayInMonth(refDate.Year.ToString(), refDate.Month.ToString());

            // Si le premier jour n'est pas dans le mois, date non valdie
            if (day < 1 || day > lastRefDay)
                return null;

            // Fabriquer la date résultat
            DateTime returnDate = new DateTime(refDate.Year, refDate.Month, day);

            return returnDate;
        }
        public static DateTime? GetPlageDatStart(string plageDate, DateTime refDate)
        {
            if (string.IsNullOrEmpty(plageDate))
                return null;
            List<int> plageDays = GetPlageDays(plageDate).ToList();
            return GetPlageDateLimit(plageDays, refDate, needMinValue: true);
        }
        public static DateTime? GetPlageDateEnd(string plageDate, DateTime refDate)
        {
            if (string.IsNullOrEmpty(plageDate))
                return null;
            List<int> plageDays = GetPlageDays(plageDate).ToList();
            return GetPlageDateLimit(plageDays, refDate, needMinValue: false);
        }
    }
}
