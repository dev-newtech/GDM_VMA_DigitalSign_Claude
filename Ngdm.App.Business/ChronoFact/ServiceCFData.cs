using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.ChronoFact;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.ChronoFact
{
    public class ServiceCFData : ServiceBase
    {
        public ServiceCFData(VMUserProfile currentUser) : base(currentUser)
        {

        }
        #region vb6
        //        Public Function recListeFacturesRemuneration(CodeSociete As String, _
        //                                Optional strFiltre As String = "", _
        //                                Optional ColonneTri As String = "2", _
        //                                Optional SensTri As String = "ASC") As ADODB.Recordset

        //    Dim strSQL As String

        //    On Error GoTo recListeFacturesRemuneration_Err

        //    strSQL = "select FARE_NUME as NUM_FACTURE, CONVERT(char(10),FARE_DATE_EDIT ,103) as DATE_EDITION, e.AFFA_ID, " & _
        //            " TALE_PSEU_NOM + ' ' + TALE_PSEU_PREN as NOMPREN_TALE, CONVERT(char(10),ECHE_DATE ,103) as DATE_ECHEANCE, ECHE_LIBE, AFFA_LIBE, " & _
        //            " FARE_MONT_BRUT_HT as MONTANT_HT, FARE_MONT_TVA as TVA, FARE_MONT_TTC as MONTANT_TTC, FARE_STAT " & _
        //            " from Facture_Remuneration FR " & _
        //            " inner join echeance e on FR.eche_id = e.eche_id " & _
        //            " inner join affaire aff on aff.AFFA_ID  = e.AFFA_ID " & _
        //            " inner join talent t on aff.tale_id  = t.tale_id " & _
        //            " where FR.soci_code= '" & CodeSociete & "' and aff.soci_code= '" & CodeSociete & "' "

        //            If strFiltre <> "" Then
        //                strSQL = strSQL & " AND " & strFiltre
        //            End If


        //            strSQL = strSQL & " ORDER BY FARE_NUME ASC "
        //            'strSQL = strSQL & " ORDER BY FARE_DATE_EDIT DESC "


        //    If recFactures Is Nothing Then
        //        Set recFactures = New ADODB.Recordset
        //    End If
        //    With recFactures
        //        If Not (.State = adStateClosed) Then
        //            .Close
        //        End If
        //           .CursorLocation = adUseClient
        //           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        //            .Open strSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
        //    End With


        //    Set recListeFacturesRemuneration = recFactures

        //recListeFacturesRemuneration_Fin:
        //    On Error GoTo 0
        //    Err.Clear
        //    Exit Function
        //recListeFacturesRemuneration_Err:
        //    Select Case Err.Number
        //        Case 0
        //            '
        //        Case sti_erreur To sti_erreur_max
        //            Err.Raise Err.Number, Err.Source, Err.Description
        //        Case Else
        //            RaiseError 9999, "STIFactures.recListeFacturesRemuneration" & vbLf & Err.Number & vbLf & Err.Description
        //    End Select
        //    Resume recListeFacturesRemuneration_Fin
        //    Resume
        //End Function
        #endregion

        public List<VMCFResultData> ListeFactures(VMCFCriteriaData critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMCFResultData> lstItem = new List<VMCFResultData>();
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLOrderBY = new StringBuilder();
                switch (critere.Type_Facture_Data)
                {
                    case "Commission":
                        //recListeFacturesCommission
                        strSQLSelect.AppendLine(" select FACO_NUME as NUM_FACTURE, FACO_DATE_EDIT as DATE_EDITION, e.AFFA_ID, ");
                        strSQLSelect.AppendLine(" TALE_PSEU_NOM + ' ' + TALE_PSEU_PREN as NOMPREN_TALE, ECHE_DATE as DATE_ECHEANCE, ECHE_LIBE, AFFA_LIBE, ");
                        strSQLSelect.AppendLine("  CASE FACO_STAT WHEN  'AVO' THEN  FACO_MONT_HT*(-1) ELSE FACO_MONT_HT  END as MONTANT_HT, ");
                        strSQLSelect.AppendLine("  CASE FACO_STAT WHEN  'AVO' THEN  FACO_MONT_TVA*(-1) ELSE FACO_MONT_TVA  END as TVA, ");
                        strSQLSelect.AppendLine("  CASE FACO_STAT WHEN  'AVO' THEN  FACO_MONT_TTC*(-1) ELSE FACO_MONT_TTC  END as MONTANT_TTC, ");
                        strSQLSelect.AppendLine("  FACO_STAT as FA_STAT,facture.COMP_CODE , facture.LOCA_FISC_CODE");

                        strSQLFrom.AppendLine(" From facture_commission facture ");
                        strSQLFrom.AppendLine(" inner join echeance e on facture.eche_id = e.eche_id  ");
                        strSQLFrom.AppendLine(" inner join affaire aff on aff.AFFA_ID  = e.AFFA_ID   ");
                        strSQLFrom.AppendLine(" inner join talent t on aff.tale_id  = t.tale_id ");
                        strSQLWhere.AppendLine($" AND facture.soci_code= '{SocieteCode}' and aff.soci_code='{SocieteCode}' ");
                        strSQLOrderBY.AppendLine(" ORDER BY FACO_NUME ASC");
                        break;

                    case "Talent":
                        //recListeFacturesRemuneration
                        strSQLSelect.AppendLine(" select FARE_NUME as NUM_FACTURE, FARE_DATE_EDIT as DATE_EDITION, e.AFFA_ID, ");
                        strSQLSelect.AppendLine(" TALE_PSEU_NOM + ' ' + TALE_PSEU_PREN as NOMPREN_TALE, ECHE_DATE as DATE_ECHEANCE, ECHE_LIBE, AFFA_LIBE, ");
                        strSQLSelect.AppendLine("  CASE FARE_STAT WHEN  'AVO' THEN  FARE_MONT_BRUT_HT*(-1) ELSE FARE_MONT_BRUT_HT  END as MONTANT_HT, ");
                        strSQLSelect.AppendLine("  CASE FARE_STAT WHEN  'AVO' THEN  FARE_MONT_TVA*(-1) ELSE FARE_MONT_TVA  END as TVA, ");
                        strSQLSelect.AppendLine("  CASE FARE_STAT WHEN  'AVO' THEN  FARE_MONT_TTC*(-1) ELSE FARE_MONT_TTC  END as MONTANT_TTC, ");
                        strSQLSelect.AppendLine("  FARE_STAT as FA_STAT,facture.COMP_CODE");

                        strSQLFrom.AppendLine(" from Facture_Remuneration facture ");
                        strSQLFrom.AppendLine(" inner join echeance e on facture.eche_id = e.eche_id  ");
                        strSQLFrom.AppendLine(" inner join affaire aff on aff.AFFA_ID  = e.AFFA_ID   ");
                        strSQLFrom.AppendLine(" inner join talent t on aff.tale_id  = t.tale_id ");

                        strSQLWhere.AppendLine($" AND facture.soci_code= '{SocieteCode}' and aff.soci_code='{SocieteCode}' ");
                        strSQLOrderBY.AppendLine(" ORDER BY FARE_NUME ASC");
                        break;
                }


                // SST : 11/06/2020
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/844
                // demande de françoise: chrono facture ajouter un combo filtre
                // toutes / reglées / non reglées pour les commissions et talents
                string SQL_FIELD_SOLDE = "";
                switch (critere.Type_Facture_Data)
                {
                    case "Commission":
                        SQL_FIELD_SOLDE = "ECHE_COMM_SOLD";
                        break;

                    case "Talent":
                        SQL_FIELD_SOLDE = "ECHE_TALE_SOLD";
                        break;
                }
                if (!string.IsNullOrEmpty(critere.Reglee) && !string.IsNullOrEmpty(SQL_FIELD_SOLDE))
                {
                    switch (critere.Reglee.ToLower())
                    {
                        case "oui": // On ramène dans ce cas que les factures réglées
                            strSQLWhere.AppendLine($" AND ISNULL(e.{SQL_FIELD_SOLDE}, 0)  = 0  ");
                            break;
                        case "non":// On ramène dans ce cas que les factures non réglées
                            strSQLWhere.AppendLine($" AND ISNULL(e.{SQL_FIELD_SOLDE}, 0)  != 0  ");
                            break;
                    }
                }



                if ((!String.IsNullOrEmpty(critere.Categorie_Data)) && (!String.IsNullOrEmpty(critere.ItemFilter_Data)))
                {
                    switch (critere.Categorie_Data)
                    {
                        case "Par Talent":
                            strSQLWhere.AppendLine($" AND e.Tale_ID ={critere.ItemFilter_Data.GetDecimalValue()} ");
                            break;
                        case "Par Contractant":
                            strSQLWhere.AppendLine($" AND e.CONT_ID ={critere.ItemFilter_Data.GetDecimalValue()} ");
                            break;
                        case "Par Agent":
                            strSQLWhere.AppendLine($" AND ECHE_AGIN_COD1 ={critere.ItemFilter_Data.ToSqlValue()} ");
                            break;
                        case "Par Comptable":
                            strSQLWhere.AppendLine($" AND  facture.COMP_CODE ={critere.ItemFilter_Data.ToSqlValue()} ");
                            break;
                    }
                }
                if (critere.Affa_Id_Data.GetDecimalValue() != 0)
                {
                    strSQLWhere.AppendLine($" AND e.AFFA_ID ={critere.Affa_Id_Data.GetDecimalValue()} ");
                }
                if (!String.IsNullOrEmpty(critere.TypeEch_Data))
                {
                    strSQLWhere.AppendLine($" AND e.ECHE_TYPE ={critere.TypeEch_Data.ToSqlValue()} ");
                }
                if (critere.Prologation_Data)
                {
                    strSQLWhere.AppendLine($" AND e.ECHE_MODE_COMM = 'P' ");
                }
                DateTime? dateDebExerciceVMA = null;
                DateTime? dateFinExerciceVMA = null;
                if (!String.IsNullOrEmpty(critere.Annee_Data) && critere.Annee_Data  != "Choisissez une année")
                {
                    int anneeDebut = Int32.Parse(critere.Annee_Data.Split('-')[0].Trim());
                    int anneeFin = Int32.Parse(critere.Annee_Data.Split('-')[1].Trim());
                    dateDebExerciceVMA = new DateTime(anneeDebut, 10, 01, 00, 00, 00);
                    dateFinExerciceVMA = new DateTime(anneeFin, 09, 30, 23, 59, 59);
                }
                switch (critere.Type_Facture_Data)
                {
                    case "Commission":
                        if (!String.IsNullOrEmpty(critere.Annee_Data) && critere.Annee_Data != "Choisissez une année")
                        {
                            if (SocieteCode == "001")
                            {
                                strSQLWhere.AppendLine($" AND YEAR(FACO_DATE_EDIT)={critere.Annee_Data.ToSqlValue()} ");
                            }
                            else
                            {
                                //strSQLWhere.AppendLine($" AND FACO_DATE_EDIT > {dateDebExerciceVMA} ");
                                //strSQLWhere.AppendLine($" AND FACO_DATE_EDIT < {dateFinExerciceVMA}");
                                strSQLWhere.AppendLine($" AND (convert(DATETIME, FACO_DATE_EDIT, 103)) > convert(DATETIME, { dateDebExerciceVMA.ToSqlValue()}, 103) ");
                                strSQLWhere.AppendLine($" AND (convert(DATETIME, FACO_DATE_EDIT, 103)) < convert(DATETIME, { dateFinExerciceVMA.ToSqlValue()}, 103) ");
                            }
                            if (!String.IsNullOrEmpty(critere.Mois_Data))
                            {
                                strSQLWhere.AppendLine($" AND MONTH(Faco_date_Edit) = {critere.Mois_Data}");
                            }
                        }
                        if ((critere.Date_Debut_Data != null) && (critere.Date_Fin_Data != null))
                        {
                            strSQLWhere.AppendLine($" AND (convert(DATE, FACO_DATE_EDIT, 103)) >= convert(DATE, { critere.Date_Debut_Data.ToSqlValue()}, 103) ");
                            strSQLWhere.AppendLine($" AND (convert(DATE, FACO_DATE_EDIT, 103)) <= convert(DATE, { critere.Date_Fin_Data.ToSqlValue()}, 103) ");
                        }
                        else if (critere.Date_Debut_Data != null)
                        {
                            strSQLWhere.AppendLine($" AND (convert(DATE, FACO_DATE_EDIT, 103)) = convert(DATE, { critere.Date_Debut_Data.ToSqlValue()}, 103) ");
                        }

                        if (!String.IsNullOrEmpty(critere.FACO_NUME_DATA))
                        {
                            strSQLWhere.AppendLine($" FACO_NUME like '{critere.FACO_NUME_DATA}%' ");
                        }
                        break;
                    case "Talent":
                        if (!String.IsNullOrEmpty(critere.Annee_Data))
                        {
                            if (SocieteCode == "001")
                            {
                                strSQLWhere.AppendLine($" AND YEAR(FARE_DATE_EDIT)={critere.Annee_Data.ToSqlValue()} ");
                            }
                            else
                            {
                                //strSQLWhere.AppendLine($" AND FARE_DATE_EDIT > {dateDebExerciceVMA} AND FARE_DATE_EDIT < {dateFinExerciceVMA}");
                                strSQLWhere.AppendLine($" AND (convert(DATETIME, FARE_DATE_EDIT, 103)) > convert(DATETIME, { dateDebExerciceVMA.ToSqlValue()}, 103) ");
                                strSQLWhere.AppendLine($" AND (convert(DATETIME, FARE_DATE_EDIT, 103)) < convert(DATETIME, { dateFinExerciceVMA.ToSqlValue()}, 103) ");
                            }
                            if (!String.IsNullOrEmpty(critere.Mois_Data))
                            {
                                strSQLWhere.AppendLine($" AND MONTH(FARE_DATE_EDIT) = {critere.Mois_Data}");
                            }
                        }
                        if ((critere.Date_Debut_Data != null) && (critere.Date_Fin_Data != null))
                        {
                            strSQLWhere.AppendLine($" AND (convert(DATE, FARE_DATE_EDIT, 103)) > convert(DATE, { critere.Date_Debut_Data.ToSqlValue()}, 103) ");
                            strSQLWhere.AppendLine($" AND (convert(DATE, FARE_DATE_EDIT, 103)) < convert(DATE, { critere.Date_Fin_Data.ToSqlValue()}, 103) ");
                        }
                        else if (critere.Date_Debut_Data != null)
                        {
                            strSQLWhere.AppendLine($" AND (convert(DATE, FACO_DATE_EDIT, 103)) = convert(DATE, { critere.Date_Debut_Data.ToSqlValue()}, 103) ");
                        }

                        if (!String.IsNullOrEmpty(critere.FACO_NUME_DATA))
                        {
                            strSQLWhere.AppendLine($" FARE_NUME like '{critere.FACO_NUME_DATA}%' ");
                        }
                        break;
                }


                //TO DO filtre selon critere
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLOrderBY.ToString()}";
                lstItem = _context.Database.SqlQuery<VMCFResultData>(sqlDb).ToList();
                return lstItem;

            }
        }

        public List<VMSelectItem> GetListAffaireByTalentAgentContrCompta(decimal? idAgent, decimal? idContractant, decimal? idTalent, decimal? idComptable)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMSelectItem> lstItem = null;
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLOrderBy = new StringBuilder();

                strSQLSelect.AppendLine("SELECT CONVERT(VARCHAR,AFFA_ID) AS ItemCode,  AFFA_LIBE AS ItemLabel ");
                strSQLFrom.AppendLine("FROM AFFAIRE");
                strSQLWhere.AppendLine($" AND SOCI_CODE='{SocieteCode}'");
                strSQLOrderBy.AppendLine(" ORDER BY AFFA_LIBE ");
                if (idTalent != 0)
                {
                    strSQLWhere.AppendLine($" AND Tale_ID={idTalent}");
                }
                if (idContractant != 0)
                {
                    strSQLWhere.AppendLine($" AND (AFFA_CONT_ORIG_ID={idContractant} or AFFA_CONT_COUR_ID ={idContractant}) ");
                }
                if (idAgent != 0)
                {
                    strSQLWhere.AppendLine($" AND AFFA_AGIN_ORIG_COD1={idAgent} ");
                }
                if (idComptable != 0)
                {
                    strSQLWhere.AppendLine($" AND COMP_CODE={idComptable} ");
                }

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLOrderBy.ToString()}";
                lstItem = _context.Database.SqlQuery<VMSelectItem>(sqlDb).ToList();
                return lstItem;

            }
        }

        public List<VMContact_compta> ServComptable()
        {
            #region VB6
            //        Dim szSQL As String
            //szSQL = "SELECT COMP_CODE,  COMP_LIBE  " & _
            //        " FROM Contact_compta "
            //If CodeSociete <> "" Then
            //    szSQL = szSQL & " WHERE SOCI_CODE='" & CodeSociete & "' and COMP_SUPP = 'N' "
            //Else
            //    szSQL = szSQL & " WHERE AND SOCI_CODE<> '003'"
            //End If
            //If Not bOperAdmin Then
            //    szSQL = szSQL & " and COMP_CODE in ('" & OperCode & "'"
            //    If OperGroup = "%" Then
            //        If CodeSociete = "001" Then
            //            szSQL = szSQL & " ,'MN' "
            //        Else
            //            If CodeSociete = "002" Then
            //                szSQL = szSQL & " ,'NM' "
            //            End If
            //        End If


            //    End If
            //    szSQL = szSQL & ")"
            //End If
            #endregion
            List<VMContact_compta> listItem = new List<VMContact_compta>();
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = "SELECT COMP_CODE,  COMP_LIBE FROM Contact_compta ";
                if (!String.IsNullOrEmpty(SocieteCode))
                {
                    szSQL += $"WHERE SOCI_CODE={SocieteCode} AND COMP_SUPP = 'N' ";
                }
                else
                {
                    szSQL += $"WHERE SOCI_CODE<>'003' ";
                }
                //Operateur.DroitSoci = "*" Then bOperAdmin = True

                if (CurrentUser.IsHyperviseur == false)
                {
                    szSQL += $" and COMP_CODE in ('{CurrentUser.UserLogin}' ";
                    if (CurrentUser.UserGroup == "%")
                    {
                        if (SocieteCode == "001")
                        {
                            szSQL += " 'MN' ";
                        }
                        else if (SocieteCode == "002")
                        {
                            szSQL += " 'NM' ";
                        }
                    }
                    szSQL += " )";
                }
                szSQL += "ORDER BY COMP_LIBE ";
                listItem = _context.Database.SqlQuery<VMContact_compta>(szSQL).ToList();
            }
            return listItem;
        }
    }
}
