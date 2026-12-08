using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.SearchSql
{
    public class VMSearchSqlAffectation : ISqlClause
    {
        private ISearchCritere _searchCritere;
        public VMSearchSqlAffectation(ISearchCritere searchCritere)
        {
            _searchCritere = searchCritere;
        }
        public string ToSqlClause()
        {
            string clauseSql = "  ";
            DateTime today = DateTime.Now;

            if (!string.IsNullOrEmpty(_searchCritere.CritereMoisDebut))
            {
                clauseSql += $" AND MVTF_DATE_OPER >= '01/{_searchCritere.CritereMoisDebut}/{_searchCritere.CritereAnnee}'";
            }
            if (!string.IsNullOrEmpty(_searchCritere.CritereMoisFin))
            {
                string strDateLastDay = $"{DateTools.GetLastDayInMonth(_searchCritere.CritereAnnee?.ToString(), _searchCritere.CritereMoisFin)}/{_searchCritere.CritereMoisFin}/{_searchCritere.CritereAnnee}";
                clauseSql += $" AND MVTF_DATE_OPER <= '{strDateLastDay}'";
            }
            if (string.IsNullOrEmpty(_searchCritere.CritereMoisDebut) && string.IsNullOrEmpty(_searchCritere.CritereMoisFin)
                && _searchCritere.CritereAnnee != null)
            {
                clauseSql += $" AND MVTF_DATE_OPER >= '01/01/{_searchCritere.CritereAnnee}'";
                clauseSql += $" AND MVTF_DATE_OPER <= '31/12/{_searchCritere.CritereAnnee}'";
            }

            clauseSql = clauseSql.Replace("'null'", "null");

            return clauseSql;
        }

    }
}
