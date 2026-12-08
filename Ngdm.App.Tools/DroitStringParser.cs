using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public class DroitStringParser
    {
        public static string SetDroits(Dictionary<int, string> droits)
        {
            if (droits == null)
                return "";

            List<string> suites = getSuites(droits);
            if (suites == null || suites.Any() == false)
                return "";

            string str = "";
            for (int i = 0; i < suites.Count; i++)
            {
                var suit = suites[i].Split('.');
                if (suit.Count() == 1)
                    str += suites[i] + ";";
                else
                {
                    str += suit.FirstOrDefault() + "-" + suit.LastOrDefault() + ";";
                }
            }
            return str;
        }

        private static List<string> getSuites(Dictionary<int, string> droits)
        {
            List<int> suite = droits.Keys.ToList();
            List<string> strSuite = new List<string>();

            int i = 0;
            while (i < suite.Count - 1)
            {
                if (suite[i] + 1 == suite[i + 1])
                {
                    int j = i;
                    string str = "";
                    while (j < suite.Count - 1 && suite[j] + 1 == suite[j + 1])
                        str += suite[j++] + ".";
                    if (j > i + 1)
                    {
                        strSuite.Add(str + suite[j]);
                        i = j;
                    }
                }
                else
                {
                    strSuite.Add(suite[i] + "");
                }
                i++;
            }
            if (i == suite.Count - 1)
            {
                strSuite.Add(suite[i] + "");
            }
            return strSuite;
        }


        public static IEnumerable<int> GetDroitsSociete(string liste, int maxDroit)
        {
            List<int> lstDroits = new List<int>();

            if (liste?.Trim() == CST_Core.NEO_DROIT_ALL) // *
            {
                for (int i = 0; i < maxDroit; i++)
                {
                    lstDroits.Add(i+1);
                }
                return lstDroits;
            }

            foreach (string s in liste.Trim().Split('-'))
            {
                int num;
                if (int.TryParse(s, out num))
                {
                    lstDroits.Add(num);
                }

            }
            return lstDroits;
        }

        public static IEnumerable<CST_Droits> GetDroitsDomaine(string liste)
        {
            int maxDroit = (int)CST_Droits.STI_DROIT_MAX;

            if (liste?.Trim() == CST_Core.NEO_DROIT_ALL) // *
            {
                List<int> lstDroits = new List<int>();
                for (int i = 0; i <= maxDroit; i++)
                {
                    CST_Droits droitValue = (CST_Droits)i;
                    yield return droitValue;
                }
            }

            foreach (string s in liste.Split(';'))
            {
                int num;
                if (int.TryParse(s, out num))
                {
                    CST_Droits droitValue = (CST_Droits)num;
                    yield return droitValue;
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
                        CST_Droits droitValue = (CST_Droits)i;
                        yield return droitValue;
                    }
                }
            }
        }

    }
}
