using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.SearchSql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.ViewModels.Search
{
    public class VMSearchCritere : ISearchCritere
    {
        public EnumListMode ListMode { get; set; }

        public VMSearchCritere()
        {
            CritereDateStart = DateTime.Now.GetMinDate();
            CritereDateEnd = DateTime.Now.GetLastMonthDayDate();
        }
        public VMSearchCritere(EnumListMode listMode) : this()
        {
            ListMode = listMode;
        }

        public VMSearchCritere(string filtre = null, string selection = null, DateTime? dateStart = null,
            DateTime? dateEnd = null, decimal? itemId = null)
        {
            if (dateStart == null)
            {
                CritereDateStart = DateTime.Now.GetMinDate();
            }
            else
            {
                CritereDateStart = dateStart.Value;
            }

            if (dateEnd == null)
            {
                CritereDateEnd = DateTime.Now.GetLastMonthDayDate();
            }
            else
            {
                CritereDateEnd = dateEnd.Value;
            }
            CritereFiltre = filtre;
            CritereSelection = selection;
            CritereItemId = itemId;
        }

        public decimal? CritereItemId { get; set; }

        public string CritereFiltre { get; set; }

        public string CritereSelection { get; set; }

        public DateTime CritereDateStart { get; set; }

        public DateTime CritereDateEnd { get; set; }

        public string CritereItemCode { get; set; }

        public string CritereTrimestre { get; set; }
        public string CritereMois { get; set; }
        public string CritereMoisDebut { get; set; }
        public string CritereMoisFin { get; set; }
        public int? CritereAnnee { get; set; }

        public string CritereEtat { get; set; }

        public string CritereType { get; set; }

        public string CritereSousType { get; set; }

        public string CritereFacturation { get; set; }
        public string SortField { get; set; }

        public string SortDirection { get; set; }
        public string SortDirectionSql
        {
            get
            {
                return SortDirection?.Replace("ending", "").ToUpper();
            }
        }

        public string SocieteCode { get; set; }
        public string callingPage { get; set; }
        public string ToSqlClause<VM>() where VM : ViewModelBase
        {
            string sqlClause = "";
            string vmDataType = typeof(VM).Name;
            switch (vmDataType)
            {
                case "VMOeuvre":
                    sqlClause = new VMSearchSqlOeuvre(this as ISearchCritere).ToSqlClause();
                    break;
                case "VMTalent":
                    sqlClause = new VMSearchSqlTalent(this as ISearchCritere).ToSqlClause();
                    break;
                case "VMContractant":
                    sqlClause = new VMSearchSqlContractant(this as ISearchCritere).ToSqlClause();
                    break;
                case "VMAgent":
                    sqlClause = new VMSearchSqlAgent(this as ISearchCritere).ToSqlClause();
                    break;
                case "VMAyant_droit":
                    sqlClause = new VMSearchSqlAyDroit(this as ISearchCritere).ToSqlClause();
                    break;
                case "VMAffaire":
                    sqlClause = new VMSearchSqlAffaire(this as ISearchCritere).ToSqlClause();
                    break;
                case "VMEcheance":
                    sqlClause = new VMSearchSqlEcheance(this as ISearchCritere).ToSqlClause();
                    break;
                case "VMAffectation":
                    sqlClause = new VMSearchSqlAffectation(this as ISearchCritere).ToSqlClause();
                    break;

            }
            return sqlClause;
        }
        public int? CriterePage { get; set; }
        public int? CriterePageSize { get; set; }
        public int CritereTotalPage { get; set; }
    }
}
