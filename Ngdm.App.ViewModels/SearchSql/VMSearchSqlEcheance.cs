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
    public class VMSearchSqlEcheance : ISqlClause
    {
        private ISearchCritere _searchCritere;
        public VMSearchSqlEcheance(ISearchCritere searchCritere)
        {
            _searchCritere = searchCritere;
        }
        public string ToSqlClause()
        {
            string clauseSql = "  ";
            DateTime today = DateTime.Now;

            if (_searchCritere.ListMode == EnumListMode.ListEcheanceNonSoldees)// retard
            {
                _searchCritere.CritereEtat = CST_Echeances.STI_ECHE_ECHU_NON_SOLDE;
            }

            // Filtre sur le type de l'échéance
            if (!string.IsNullOrEmpty(_searchCritere.CritereFiltre?.Trim())) // le type de l'échéance : MG, %, V%
            {
                clauseSql += $" AND ECHEANCE.ECHE_TYPE = '{_searchCritere.CritereFiltre?.Trim()}'";
            }

            // Filtre des echeances talents contractant et oeuvre
            switch (_searchCritere.CritereEtat)
            {
                case CST_Echeances.STI_ECHE_ECHU_SOLDE:
                    clauseSql += $" AND CONVERT(DATE,ECHE_DATE,103)   <=   CONVERT(DATE,'{today.ToSQLFormat()}',103) ";
                    clauseSql += $" AND ECHE_COMM_SOLD=0 AND ECHE_TALE_SOLD=0 ";
                    break;

                case CST_Echeances.STI_ECHE_ECHU_NON_SOLDE:
                    clauseSql += $" AND CONVERT(DATE,ECHE_DATE,103) <= CONVERT(DATE,'{today.ToSQLFormat()}',103)";
                    clauseSql += $" AND (ECHE_COMM_SOLD<> 0 OR ECHE_TALE_SOLD<>0) ";
                    break;
                case CST_Echeances.STI_ECHE_A_ECHOIR:
                    clauseSql += $" AND CONVERT(DATE,ECHE_DATE,103) > CONVERT(DATE,'{today.ToSQLFormat()}',103)";
                    break;
            }

            // Filtre echeance production periode filtre sur selection
            string champDate = "";
            switch (_searchCritere.CritereFacturation)
            {
                case CST_Echeances.STI_ECHE_ESCOMPT_CERTAIN:
                    champDate = "ECHE_DATE";
                    clauseSql += $" AND ECHE_DATE_STAT = 'C' AND ECHE_MONT_STAT = 'C' ";
                    clauseSql += $" AND (ECHE_FACO_STAT <> 'FAC' OR ECHE_FACO_STAT IS NULL) AND (ECHE_FARE_STAT <> 'FAC' OR ECHE_FARE_STAT IS NULL) AND (ECHE_FARE_STAT <> 'AE' OR ECHE_FARE_STAT IS NULL) ";
                    clauseSql += $" AND ECHE_TALE_MONT <> 0 AND ECHE_COMM_MONT <> 0 ";
                    break;

                case CST_Echeances.STI_ECHE_ESCOMPT_POSSIBLE:
                    champDate = "ECHE_DATE";
                    clauseSql += $" AND (ECHE_DATE_STAT = 'I' OR ECHE_MONT_STAT = 'I') ";
                    clauseSql += $" AND (ECHE_FACO_STAT <> 'FAC' OR ECHE_FACO_STAT IS NULL) AND (ECHE_FARE_STAT <> 'FAC' OR ECHE_FARE_STAT IS NULL) AND (ECHE_FARE_STAT <> 'AE' OR ECHE_FARE_STAT IS NULL) ";
                    clauseSql += $" AND ECHE_TALE_MONT <> 0 AND ECHE_COMM_MONT <> 0 ";
                    break;

                case CST_Echeances.STI_ECHE_FACTURE:
                    champDate = "ECHE_FACO_DATE_EDIT";
                    clauseSql += $" AND (ECHE_FACO_STAT = 'FAC' OR ECHE_COMM_MONT = 0) ";
                    clauseSql += $" AND (ECHE_FARE_STAT = 'FAC' OR ECHE_TALE_MONT = 0 OR ECHE_FARE_STAT = 'AE') ";
                    break;

                case CST_Echeances.STI_ECHE_ENCAISSE:
                    champDate = "ECHE_DATE";
                    clauseSql += $" AND  (ECHE_TALE_CUMU <> 0 OR ECHE_COMM_CUMU <> 0) ";
                    break;
            }

            // Filtre echeance production periode tri sur période
            if (!string.IsNullOrEmpty(_searchCritere.CritereTrimestre))
            {
                switch (_searchCritere.CritereTrimestre)
                {
                    case CST_Common.STI_PREM_TRIM:
                        clauseSql += $" AND  CONVERT(DATE,{champDate},103)  >= CONVERT(DATE,'01/01/{_searchCritere.CritereAnnee}',103) AND  CONVERT(DATE,{champDate},103) <=CONVERT(DATE,'31/03/{_searchCritere.CritereAnnee}',103)  ";
                        if (champDate == "ECHE_FACO_DATE_EDIT")
                        {
                            clauseSql += $" AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103) >= CONVERT(DATE,'01/01/{_searchCritere.CritereAnnee}',103) AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103) <=CONVERT(DATE,'31/03/{_searchCritere.CritereAnnee}',103)  ";
                        }
                        break;
                    case CST_Common.STI_DEUX_TRIM:
                        clauseSql += $" AND  CONVERT(DATE,{champDate},103)  >= CONVERT(DATE,'01/04/{_searchCritere.CritereAnnee}',103) AND  CONVERT(DATE,{champDate},103) <=CONVERT(DATE,'30/06/{_searchCritere.CritereAnnee}',103)";
                        if (champDate == "ECHE_FACO_DATE_EDIT")
                        {
                            clauseSql += $" AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103) >= CONVERT(DATE,'01/04/{_searchCritere.CritereAnnee}',103) AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103) <= CONVERT(DATE,'30/06/{_searchCritere.CritereAnnee}',103) ";
                        }
                        break;
                    case CST_Common.STI_TROIS_TRIM:
                        clauseSql += $" AND  CONVERT(DATE,{champDate},103)  >=   AND  CONVERT(DATE,{champDate},103) <= CONVERT(DATE,'30/09/{_searchCritere.CritereAnnee}',103)";
                        if (champDate == "ECHE_FACO_DATE_EDIT")
                        {
                            clauseSql += $" AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103) >=CONVERT(DATE,'01/07/{_searchCritere.CritereAnnee}',103)  AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103) <=CONVERT(DATE,'30/09/{_searchCritere.CritereAnnee}',103) ";
                        }
                        break;
                    case CST_Common.STI_QUATR_TRIM:
                        clauseSql += $" AND  CONVERT(DATE,{champDate},103)  >= CONVERT(DATE,'01/10/{_searchCritere.CritereAnnee}',103)  AND  CONVERT(DATE,{champDate},103) <=CONVERT(DATE,'31/12/{_searchCritere.CritereAnnee}',103)";
                        if (champDate == "ECHE_FACO_DATE_EDIT")
                        {
                            clauseSql += $" AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103) >= CONVERT(DATE,'01/10/{_searchCritere.CritereAnnee}',103)  AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103) <= CONVERT(DATE,'31/12/{_searchCritere.CritereAnnee}',103) ";
                        }
                        break;
                }
            }
            else if (_searchCritere.CritereAnnee != null && !string.IsNullOrEmpty(_searchCritere.CritereMois))
            {
                string strDateLastDay = $"{DateTools.GetLastDayInMonth(_searchCritere.CritereAnnee?.ToString(), _searchCritere.CritereMois)}/{_searchCritere.CritereMois}/{_searchCritere.CritereAnnee}";
                clauseSql += $" AND  CONVERT(DATE,{champDate},103)  >=  CONVERT(DATE,'01/{_searchCritere.CritereMois}/{_searchCritere.CritereAnnee}',103) AND  CONVERT(DATE,{champDate},103) <= CONVERT(DATE,'{strDateLastDay}',103) ";
                if (champDate == "ECHE_FACO_DATE_EDIT")
                {
                    clauseSql += $" AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103)   >= CONVERT(DATE,'01/{_searchCritere.CritereMois}/{_searchCritere.CritereAnnee}',103) AND CONVERT(DATE,ECHE_FARE_DATE_EDIT,103)  <= CONVERT(DATE,'{strDateLastDay}',103)";
                }
            }
            else if (_searchCritere.CritereAnnee != null)
            {
                // Filtre sur l'année
                clauseSql += $" AND CONVERT(DATE,ECHE_DATE,103) >= CONVERT(DATE,'01/01/{_searchCritere.CritereAnnee}',103)  AND CONVERT(DATE,ECHE_DATE,103) <= CONVERT(DATE,'31/12/{_searchCritere.CritereAnnee}',103)";
            }

            clauseSql = clauseSql.Replace("'null'", "null");

            return clauseSql;
        } 
    }
}
/*  AND ECHE_DATE >= CONVERT(DATETIME, '01/02/2018', 103 ) 
  AnD ECHE_DATE <= CONVERT(DATETIME, '28/02/2018', 103 )*/
