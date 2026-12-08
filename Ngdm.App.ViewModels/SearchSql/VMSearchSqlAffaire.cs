using Ngdm.App.ViewModels.Base;
using Ngdm.App.Enums.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.Tools;
using Ngdm.App.Enums.Core;

namespace Ngdm.App.ViewModels.SearchSql
{
    class VMSearchSqlAffaire : ISqlClause
    {
        private ISearchCritere _searchCritere;

        public VMSearchSqlAffaire(ISearchCritere searchCritere)
        {
            _searchCritere = searchCritere;
        }

        public string ToSqlClause()
        {
            string clauseSql = "  ";
            string etatAffaire = _searchCritere.CritereFiltre?.Trim();

            int firstDay = Convert.ToInt32(_searchCritere.CritereDateStart.ToString("yyyyMM"));
            int lastDay = Convert.ToInt32(_searchCritere.CritereDateEnd.ToString("yyyyMM"));

            switch (etatAffaire)
            {
                case BST_Affaires.STI_AFFAIRE_EN_COURS:
               
                    clauseSql = $"{clauseSql} AND (AFFA_TYPE_CLOT = '' OR AFFA_TYPE_CLOT IS NULL) ";
                    clauseSql = $"{clauseSql} AND ( LEFT(Affaire.AFFA_ID,6) >= '{firstDay}' )";
                    clauseSql = $"{clauseSql} AND ( LEFT(Affaire.AFFA_ID,6) <= '{lastDay}' )";
                    break;

                case BST_Affaires.STI_AFFAIRE_TERMINEE:

                    clauseSql = $"{clauseSql} AND ( AFFA_TYPE_CLOT <> '' AND NOT AFFA_TYPE_CLOT IS NULL  )";
                    clauseSql = $"{clauseSql} AND ( LEFT(Affaire.AFFA_ID,6) >= '{firstDay}' )";
                    clauseSql = $"{clauseSql} AND ( LEFT(Affaire.AFFA_ID,6) <= '{lastDay}' )";
                    break;

                case BST_Affaires.STI_AFFAIRE_TOUTES:

                    clauseSql = $"{clauseSql} AND ( LEFT(Affaire.AFFA_ID,6) >= '{firstDay}' )";
                    clauseSql = $"{clauseSql} AND ( LEFT(Affaire.AFFA_ID,6) <= '{lastDay}' )";

                    break;
            }
            clauseSql = clauseSql.Replace("'null'", "null");

            return clauseSql;
        }
    }
}
