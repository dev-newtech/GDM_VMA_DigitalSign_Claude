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
    public class VMSearchSqlAyDroit : ISqlClause
    {
        private ISearchCritere _searchCritere;
        public VMSearchSqlAyDroit(ISearchCritere searchCritere)
        {
            _searchCritere = searchCritere;
        }
        public string ToSqlClause()
        {
            string clauseSql = "  ";

            return clauseSql;
        }
    }
}
