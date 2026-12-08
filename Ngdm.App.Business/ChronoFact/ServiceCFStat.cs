using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels.ChronoFact;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.ChronoFact
{
    public class ServiceCFStat : ServiceBase
    {
        public ServiceCFStat(VMUserProfile currentUser) : base(currentUser)
        {

        }

        public List<VMCFResultStat> StatFactureChiffreAffaireMois(VMCFCriteriaStat critereStat)
        {
            List<VMCFResultStat> lstItem = new List<VMCFResultStat>();
            List<VMCFResultStat> lstFa_Stat_FAC = new List<VMCFResultStat>();
            List<VMCFResultStat> lstFa_Stat_AVO = new List<VMCFResultStat>();

            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                string sqlAvoir = "";
                switch (critereStat.Type_Facture_Stat)
                {
                    case "Commission":
                        strSQL = chaineSqlFactureAffaireMoisCommission(critereStat, "FAC");
                        sqlAvoir = chaineSqlFactureAffaireMoisCommission(critereStat, "AVO");
                        break;
                    case "Talent":
                        strSQL = chaineSqlFactureAffaireMoisRemuneration(critereStat, "FAC");
                        sqlAvoir = chaineSqlFactureAffaireMoisRemuneration(critereStat, "AVO");
                        break;
                }
                lstFa_Stat_FAC = _context.Database.SqlQuery<VMCFResultStat>(strSQL).ToList();
                lstFa_Stat_AVO = _context.Database.SqlQuery<VMCFResultStat>(sqlAvoir).ToList();
                /* For j = 1 To recStat.RecordCount
                chrtarr(j, 1) = recStat("X")
                bTrouve = False
                If recAvoir.RecordCount > 0 Then
                    recAvoir.MoveFirst
                    For Y = 1 To recAvoir.RecordCount
                        If recStat("X") = recAvoir("X") Then
                            chrtarr(j, 2) = CDec(recStat("CA_HT")) - CDec(recAvoir("CA_HT"))
                            bTrouve = True
                            Exit For
                        End If
                        recAvoir.MoveNext
                    Next Y
                End If
                If Not bTrouve Then chrtarr(j, 2) = CDec(recStat("CA_HT"))
                recStat.MoveNext
            Next j*/
                foreach (VMCFResultStat vmFAC in lstFa_Stat_FAC)
                {
                    bool bTrouve = false;
                    foreach (VMCFResultStat vmAVO in lstFa_Stat_AVO)
                    {
                        if (bTrouve)
                            break;
                        if (vmFAC.X == vmAVO.X)
                        {
                            lstItem.Add(new VMCFResultStat { X = vmFAC.X, CA_HT = vmFAC.CA_HT.GetDecimalValue() - vmAVO.CA_HT.GetDecimalValue() });
                            bTrouve = true;
                        }
                    }
                    if (bTrouve == false)
                        lstItem.Add(new VMCFResultStat { X = vmFAC.X, CA_HT = vmFAC.CA_HT.GetDecimalValue() });
                }
                return lstItem;
            }

        }

        //Annee
        public List<VMCFResultStat> StatFactureChiffreAffaireAnnee(VMCFCriteriaStat critereStat)
        {
            List<VMCFResultStat> lstItem = new List<VMCFResultStat>();
            List<VMCFResultStat> lstFa_Stat_FAC = new List<VMCFResultStat>();
            List<VMCFResultStat> lstFa_Stat_AVO = new List<VMCFResultStat>();

            string lstAnnee = "(";
            for (int i = critereStat.Annee_Deb_Stat.GetIntValue(); i <= critereStat.Annee_Fin_Stat.GetIntValue(); i++)
            {
                if (i == critereStat.Annee_Fin_Stat.GetIntValue())
                {
                    lstAnnee += $"'{i}')";
                }
                else
                    lstAnnee += $"'{i}',";
            }
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                string sqlAvoir = "";
                switch (critereStat.Type_Facture_Stat)
                {
                    case "Commission":
                        strSQL = chaineSqlFactureAffaireAnneeCommission(critereStat, "FAC", lstAnnee);
                        //Avoir
                        sqlAvoir = chaineSqlFactureAffaireAnneeCommission(critereStat, "AVO", lstAnnee);
                        break;
                    case "Talent":
                        strSQL = chaineSqlFactureAffaireAnneeRemuneration(critereStat, "FAC", lstAnnee);
                        //Avoir
                        sqlAvoir = chaineSqlFactureAffaireAnneeRemuneration(critereStat, "AVO", lstAnnee);
                        break;
                }
                lstFa_Stat_FAC = _context.Database.SqlQuery<VMCFResultStat>(strSQL).ToList();
                lstFa_Stat_AVO = _context.Database.SqlQuery<VMCFResultStat>(sqlAvoir).ToList();

                foreach (VMCFResultStat vmFAC in lstFa_Stat_FAC)
                {
                    bool bTrouve = false;
                    foreach (VMCFResultStat vmAVO in lstFa_Stat_AVO)
                    {
                        if (bTrouve)
                            break;
                        if (vmFAC.X == vmAVO.X)
                        {
                            lstItem.Add(new VMCFResultStat { X = vmFAC.X, CA_HT = vmFAC.CA_HT.GetDecimalValue() - vmAVO.CA_HT.GetDecimalValue() });
                            bTrouve = true;
                        }
                    }
                    if (bTrouve == false)
                        lstItem.Add(new VMCFResultStat { X = vmFAC.X, CA_HT = vmFAC.CA_HT.GetDecimalValue() });
                }
                return lstItem;
            }

        }

        private string chaineSqlFactureAffaireMoisCommission(VMCFCriteriaStat critereStat, string faco_stat)
        {
            StringBuilder strSql = new StringBuilder("");
            if (SocieteCode == "001")
            {
                strSql.AppendLine(" select DATENAME(m,Faco_date_Edit) as X,sum(ISNULL(Faco_Mont_HT,0)) as CA_HT,  month(Faco_date_Edit) ");
                strSql.AppendLine(" from facture_commission as fc ");
                strSql.AppendLine(" inner join echeance e on e.eche_id = fc.eche_id ");
                strSql.AppendLine(" inner join talent as t on t.tale_id = e.tale_id ");
                strSql.AppendLine($" WHERE Year(Faco_date_Edit) = {critereStat.Annee_Deb_Stat.ToSqlValue()} and fc.soci_code= '{SocieteCode}' and faco_stat IN ('{faco_stat}')");
                if (!String.IsNullOrEmpty(critereStat.Agent_Stat))
                {
                    strSql.AppendLine($" AND t.AGEN_CODE ={critereStat.Agent_Stat.ToSqlValue() } ");
                }
                strSql.AppendLine(" group by DATENAME(m,Faco_date_Edit),month(Faco_date_Edit) ");
                strSql.AppendLine(" order by month(Faco_date_Edit) ");
            }
            else
            {
                DateTime? dateDebExerciceVMA = null;
                DateTime? dateFinExerciceVMA = null;
                dateDebExerciceVMA = new DateTime(critereStat.Annee_Deb_Stat.GetIntValue(), 09, 30, 23, 59, 59);
                dateFinExerciceVMA = new DateTime(critereStat.Annee_Deb_Stat.GetIntValue(), 09, 30, 23, 59, 59);

                strSql.AppendLine(" select DATENAME(m,Faco_date_Edit) as X,sum(Faco_Mont_HT) as CA_HT,  month(Faco_date_Edit), str(year(Faco_date_Edit)) + str(month(Faco_date_Edit)) as moisAnn  ");
                strSql.AppendLine(" from facture_commission as fc   ");
                strSql.AppendLine(" inner join echeance e on e.eche_id = fc.eche_id ");
                strSql.AppendLine(" inner join talent as t on t.tale_id = e.tale_id ");
                strSql.AppendLine($" AND (convert(DATETIME, Faco_date_Edit, 103)) > convert(DATETIME, { dateDebExerciceVMA.ToSqlValue()}, 103) ");
                strSql.AppendLine($" AND (convert(DATETIME, Faco_date_Edit, 103)) < convert(DATETIME, { dateFinExerciceVMA.ToSqlValue()}, 103) ");
                strSql.AppendLine($" AND fc.soci_code= '{SocieteCode}' and faco_stat IN ('{faco_stat}')");
                if (!String.IsNullOrEmpty(critereStat.Agent_Stat))
                {
                    strSql.AppendLine($" AND t.AGEN_CODE ={critereStat.Agent_Stat.ToSqlValue() } ");
                }
                strSql.AppendLine(" group by DATENAME(m,Faco_date_Edit),month(Faco_date_Edit),str(year(Faco_date_Edit)) + str(month(Faco_date_Edit))  ");
                strSql.AppendLine(" order by str(year(Faco_date_Edit)) + str(month(Faco_date_Edit)) ");
            }
            return strSql.ToString();
        }

        private string chaineSqlFactureAffaireMoisRemuneration(VMCFCriteriaStat critereStat, string fare_stat)
        {
            StringBuilder strSql = new StringBuilder("");
            if (SocieteCode == "001")
            {
                strSql.AppendLine(" select DATENAME(m,Fare_date_Edit) as X,sum(FARE_MONT_BRUT_HT) as CA_HT, month(Fare_date_Edit)");
                strSql.AppendLine(" from facture_Remuneration as fr ");
                strSql.AppendLine(" inner join echeance e on e.eche_id = fr.eche_id ");
                strSql.AppendLine(" inner join talent as t on t.tale_id = e.tale_id ");
                strSql.AppendLine($" WHERE Year(Fare_date_Edit) = {critereStat.Annee_Deb_Stat.ToSqlValue()} and fr.soci_code= '{SocieteCode}' and fare_stat IN ('{fare_stat}')");
                if (!String.IsNullOrEmpty(critereStat.Agent_Stat))
                {
                    strSql.AppendLine($" AND t.AGEN_CODE ={critereStat.Agent_Stat.ToSqlValue() } ");
                }
                strSql.AppendLine(" group by DATENAME(m,Fare_date_Edit),month(Fare_date_Edit) ");
                strSql.AppendLine(" order by month(Fare_date_Edit) ");
            }
            else
            {
                DateTime? dateDebExerciceVMA = null;
                DateTime? dateFinExerciceVMA = null;
                dateDebExerciceVMA = new DateTime(critereStat.Annee_Deb_Stat.GetIntValue(), 09, 30, 23, 59, 59);
                dateFinExerciceVMA = new DateTime(critereStat.Annee_Deb_Stat.GetIntValue(), 09, 30, 23, 59, 59);

                strSql.AppendLine(" select DATENAME(m,Fare_date_Edit) as X,sum(FARE_MONT_BRUT_HT) as CA_HT, month(Fare_date_Edit),str(year(Fare_date_Edit)) + str(month(Fare_date_Edit)) as moisAnn   ");
                strSql.AppendLine(" from facture_Remuneration as fr ");
                strSql.AppendLine(" inner join echeance e on e.eche_id = fr.eche_id ");
                strSql.AppendLine(" inner join talent as t on t.tale_id = e.tale_id ");
                strSql.AppendLine($" AND (convert(DATETIME, Fare_date_Edit, 103)) > convert(DATETIME, { dateDebExerciceVMA.ToSqlValue()}, 103) ");
                strSql.AppendLine($" AND (convert(DATETIME, Fare_date_Edit, 103)) < convert(DATETIME, { dateFinExerciceVMA.ToSqlValue()}, 103) ");
                strSql.AppendLine($" AND fr.soci_code= '{SocieteCode}' and fare_stat IN ('{fare_stat}') ");
                if (!String.IsNullOrEmpty(critereStat.Agent_Stat))
                {
                    strSql.AppendLine($" AND t.AGEN_CODE ={critereStat.Agent_Stat.ToSqlValue() } ");
                }
                strSql.AppendLine(" group by DATENAME(m,Fare_date_Edit),month(Fare_date_Edit),str(year(Fare_date_Edit)) + str(month(Fare_date_Edit)) ");
                strSql.AppendLine(" order by str(year(Fare_date_Edit)) + str(month(Fare_date_Edit)) ");
            }
            return strSql.ToString();
        }

        //Annee Commission
        private string chaineSqlFactureAffaireAnneeCommission(VMCFCriteriaStat critereStat, string faco_stat, string listAnnee)
        {
            StringBuilder strSql = new StringBuilder("");
            if (SocieteCode == "001")
            {
                strSql.AppendLine(" select str(year(Faco_date_Edit)) as X, sum(Faco_Mont_HT) as CA_HT, year(Faco_date_Edit) ");
                strSql.AppendLine(" from facture_commission as fc ");
                strSql.AppendLine(" inner join echeance e on e.eche_id = fc.eche_id ");
                strSql.AppendLine(" inner join talent as t on t.tale_id = e.tale_id  ");
                strSql.AppendLine($" where year(Faco_date_Edit) in {listAnnee} ");
                strSql.AppendLine($"and fc.soci_code=  '{SocieteCode}' and faco_stat IN ('{faco_stat}')");
                if (!String.IsNullOrEmpty(critereStat.Agent_Stat))
                {
                    strSql.AppendLine($" AND t.AGEN_CODE ={critereStat.Agent_Stat.ToSqlValue() } ");
                }
                strSql.AppendLine(" group by str(year(Faco_date_Edit)), year(Faco_date_Edit) ");
                strSql.AppendLine(" order by year(Faco_date_Edit) ");
            }
            else
            {
                strSql.AppendLine(" select annee_Compta as X, sum(Faco_Mont_HT) as CA_HT, annee_Compta ");
                strSql.AppendLine(" from facture_commission as fc   ");
                strSql.AppendLine(" inner join echeance e on e.eche_id = fc.eche_id inner join talent as t on t.tale_id = e.tale_id ");
                strSql.AppendLine($" where annee_Compta in '{listAnnee}'");
                strSql.AppendLine($" AND fc.soci_code= '002' and faco_stat IN ('{faco_stat}')");
                if (!String.IsNullOrEmpty(critereStat.Agent_Stat))
                {
                    strSql.AppendLine($" AND t.AGEN_CODE ={critereStat.Agent_Stat.ToSqlValue() } ");
                }
                strSql.AppendLine(" group by annee_Compta  order by annee_Compta ");
            }
            return strSql.ToString();
        }

        //Annee Remuneration
        private string chaineSqlFactureAffaireAnneeRemuneration(VMCFCriteriaStat critereStat, string fare_stat, string listAnnee)
        {
            StringBuilder strSql = new StringBuilder("");
            if (SocieteCode == "001")
            {
                strSql.AppendLine(" select str(year(Fare_date_Edit)) as X ,sum(FARE_MONT_BRUT_HT) as CA_HT, year(Fare_date_Edit) ");
                strSql.AppendLine(" from facture_remuneration as fr ");
                strSql.AppendLine(" inner join echeance e on e.eche_id = fr.eche_id inner join talent as t on t.tale_id = e.tale_id ");
                strSql.AppendLine($"where year(Fare_date_Edit) in {listAnnee} and fr.soci_code= '{SocieteCode}' and fare_stat IN ('{fare_stat}')");
                if (!String.IsNullOrEmpty(critereStat.Agent_Stat))
                {
                    strSql.AppendLine($" AND t.AGEN_CODE ={critereStat.Agent_Stat.ToSqlValue() } ");
                }
                strSql.AppendLine(" group by str(year(Fare_date_Edit)), year(Fare_date_Edit) ");
                strSql.AppendLine(" order by year(Fare_date_Edit) ");
            }
            else
            {
                strSql.AppendLine(" select annee_Compta as X, sum(Fare_Mont_BRUT_HT) as CA_HT, annee_Compta ");
                strSql.AppendLine(" from facture_remuneration as fr ");
                strSql.AppendLine(" inner join echeance e on e.eche_id = fr.eche_id inner join talent as t on t.tale_id = e.tale_id ");
                strSql.AppendLine($" where annee_Compta in '{listAnnee}' ");
                strSql.AppendLine($" and fr.soci_code= '002' and fare_stat IN  ('{fare_stat}') ");
                if (!String.IsNullOrEmpty(critereStat.Agent_Stat))
                {
                    strSql.AppendLine($" AND t.AGEN_CODE ={critereStat.Agent_Stat.ToSqlValue() } ");
                }
                strSql.AppendLine(" group by annee_Compta  order by annee_Compta ");
            }
            return strSql.ToString();
        }
    }
}