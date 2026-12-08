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
    public class VMSearchSqlOeuvre : ISqlClause
    {
        private ISearchCritere _searchCritere;
        public VMSearchSqlOeuvre(ISearchCritere searchCritere)
        {
            _searchCritere = searchCritere;
        }
        public string ToSqlClause()
        {
            string clauseSql = "  ";
            string categorie = _searchCritere.CritereFiltre?.Trim();

            switch (categorie) // la catégorie de l'oeuvre
            {
                case CST_Oeuvres.STI_TOUTES:
                    // Aucun critère dans ce cas
                    break;
                case CST_Oeuvres.STI_SUPPRIME:
                    clauseSql += $" AND Oeuvre.OEUV_SUPP = 'O' ";
                    break;
                default:
                    clauseSql += $" AND Oeuvre.CATE_OEUV_CODE = '{categorie.GetStringValue(true)}' AND  Oeuvre.OEUV_SUPP = 'N' ";
                    break;
            }
            //MCA : 01/03/2018
            // probleme des datetimes  
            clauseSql += $" AND ( CONVERT(DATE,Oeuvre.OEUV_DATE_CREA,103) >=   CONVERT(DATE, '{_searchCritere.CritereDateStart.ToSQLFormat()}', 103 ) ) ";
            clauseSql += $" AND ( CONVERT(DATE,Oeuvre.OEUV_DATE_CREA,103) <=  CONVERT(DATE, '{_searchCritere.CritereDateEnd.ToSQLFormat()}', 103 ) ) ";

            clauseSql = clauseSql.Replace("'null'", "null");

            return clauseSql;
        }
    }
}
//format(Oeuvre.OEUV_DATE_CREA,'dd/mm/yyyy')