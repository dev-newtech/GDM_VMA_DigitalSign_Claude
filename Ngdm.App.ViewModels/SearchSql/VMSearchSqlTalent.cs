using Ngdm.App.Enums.Business;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.SearchSql
{
    public class VMSearchSqlTalent : ISqlClause
    {
        private ISearchCritere _searchCritere;
        public VMSearchSqlTalent(ISearchCritere searchCritere)
        {
            _searchCritere = searchCritere;
        }
        public string ToSqlClause()
        {
            string clauseSql = "  ";
            string etatTalent = _searchCritere.CritereFiltre?.Trim();
            string selectionTalent = _searchCritere.CritereSelection?.Trim();

            switch (etatTalent) 
            {
                case BST_Talents.STI_TALENT_EN_ATTENTES:
                    clauseSql = $"{clauseSql} AND (Talent.STAT_TALE_CODE='{ CST_Talents.STI_STATUT_TALENT_EN_ATTENTE }'";
                    clauseSql = $"{clauseSql} or Talent.STAT_TALE_CODE='{ CST_Talents.STI_STATUT_TALENT_EN_ATTENTE_PARTI }'";
                    clauseSql = $"{clauseSql} or Talent.STAT_TALE_CODE='')";
                    break;
                case BST_Talents.STI_TALENT_MANDANTS:

                    clauseSql = $"{clauseSql} AND Talent.STAT_TALE_CODE<>'{ CST_Talents.STI_STATUT_TALENT_EN_ATTENTE }'";
                    clauseSql = $"{clauseSql} AND Talent.STAT_TALE_CODE<>'{ CST_Talents.STI_STATUT_TALENT_EN_ATTENTE_PARTI }'";
                    clauseSql = $"{clauseSql} AND Talent.STAT_TALE_CODE<>''";
                    break;
            }
            if (!string.IsNullOrEmpty(selectionTalent))
            {
                clauseSql = $"{clauseSql} AND Talent.STAT_TALE_CODE  = '{selectionTalent}' ";
            }

            return clauseSql;
        }
    }
}
