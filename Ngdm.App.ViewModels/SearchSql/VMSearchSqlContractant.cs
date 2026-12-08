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
    public class VMSearchSqlContractant : ISqlClause
    {
        private ISearchCritere _searchCritere;
        public VMSearchSqlContractant(ISearchCritere searchCritere)
        {
            _searchCritere = searchCritere;
        }
        public string ToSqlClause()
        {
            string clauseSql = "  ";
            string selectionContractant = _searchCritere.CritereFiltre?.Trim();

            
            return clauseSql;
        }
    }
}
