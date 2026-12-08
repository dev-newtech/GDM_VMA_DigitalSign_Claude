using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Ngdm.App.ViewModels.Base
{
    public interface ISearchCritere
    {
        [ScriptIgnore]
        EnumListMode ListMode { get; set; }

        decimal? CritereItemId { get; set; }

        string CritereItemCode { get; set; }

        string CritereFiltre { get; set; }

        string CritereSelection { get; set; }

        DateTime CritereDateStart { get; set; }

        DateTime CritereDateEnd { get; set; }

        string SocieteCode { get; set; }

        string CritereTrimestre { get; set; }
        string CritereMois { get; set; }
        string CritereMoisDebut { get; set; }
        string CritereMoisFin { get; set; }
        int? CritereAnnee { get; set; }
        string CritereEtat { get; set; }
        string CritereFacturation { get; set; }

        string CritereType { get; set; }

        string CritereSousType { get; set; }
        string callingPage { get; set; }
        string ToSqlClause<VM>() where VM : ViewModelBase;
        [ScriptIgnore]
        string SortField { get; set; }
        [ScriptIgnore]
        string SortDirection { get; set; }
        [ScriptIgnore]
        string SortDirectionSql { get; }

        //YTR Pagination
        int? CriterePage { get; set; }
        int? CriterePageSize { get; set; }
        int CritereTotalPage { get; set; }
    }
}
