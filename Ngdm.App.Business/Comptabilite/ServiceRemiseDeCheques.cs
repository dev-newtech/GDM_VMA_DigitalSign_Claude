using Ngdm.App.Business.Base;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels.Core;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Entities;
using System;
using Ngdm.App.Business.Identifications;
using System;
using Ngdm.App.Enums.Core;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Extensions;

namespace Ngdm.App.Business.Comptabilite
{
    public class ServiceRemiseDeCheques : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        MappingContext<AutoMapperComptaConfig> _mappingContext = null;

        public ServiceRemiseDeCheques(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperComptaConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
        }

        public List<VMBordereau> Liste(VMSearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMBordereau> listViewModel = new List<VMBordereau>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder("where 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();

                strSQLSelect.AppendLine("SELECT BORD_ID , BORD_BANQ, BORD_PLAC, convert(char(10),BORD_DATE,103),");
                strSQLSelect.AppendLine(" BORD_MONT, BORD_NB_CHQ,BORD_COMP_RDC, B.SOCI_CODE, BORD_ETAT_IMP, BORD_ETAT_IMP_DATE, ");
                strSQLSelect.AppendLine(" BORD_ETAT_COMP,BORD_ETAT_COMP_DATE, BORD_OPER_CODE, BORD_DATE_CREA, BORD_DATE_MODI,BORD_DATE,");
                strSQLSelect.AppendLine(" COUT_LIBE");
                strSQLFrom.AppendLine(" FROM Bordereau B ");
                strSQLFrom.AppendLine(" LEFT JOIN Compte_utilisable C on B.BORD_BANQ=C.COUT_GENE AND B.SOCI_CODE = C.SOCI_CODE ");

                //            strSQL = strSQL & " WHERE " & " " & strRecherche & " AND B.SOCI_CODE='" & strSociete & "'"
                //strSQL = strSQL & " ORDER BY " & strTri & " " & strSens & IIf(Trim(strTri) = "BORD_ID" Or Val(Trim(strTri)) = "1", "", " , BORD_ID ASC")
                strSQLWhere.AppendLine($" AND YEAR(BORD_DATE)  = {critere.CritereAnnee} ");
                strSQLWhere.AppendLine($" AND MONTH(BORD_DATE)  = {critere.CritereMois} ");


                strSQLWhere.AppendLine($" AND B.SOCI_CODE='{SocieteCode}'");
                strSQLSort.AppendLine(" ORDER BY BORD_ID ASC");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMBordereau>(sqlDb).ToList();

                return listViewModel;
            }
        }
        public VMBordereau SaveBordereau(VMBordereau item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Bordereau model = null;

                if (item.BORD_ID == 0)
                {
                    decimal newId = ServiceIdentification.IdentifiantBordereau(_context, SocieteCode,
                                                                            Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT)),
                                                                            Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_MONTH_DATE_FORMAT)));

                    item.BORD_ID = newId;
                    item.BORD_COMP_RDC = CST_Common.STI_NON;
                    model = GetModelForInsert<VMBordereau, Bordereau>(_context, item);
                    model.BORD_DATE_CREA = DateTime.Now;
                }
                else
                {
                    //// 04/01/2017 YTR & SST
                    //// Optimisation perf  à cause de
                    //// TModel model = ctx.Set<TModel>().FirstOrDefault(exp);
                    //// dans GetModelForUpdate
                    //// On passe de 42 sec à 2 sec en envoyant directement le model
                    ////MCA : 09/01/2017
                    ////ajout di critere du filtre tymo_code et soci_Code
                    //Bordereau mvtModel = _context.Bordereau.FirstOrDefault(brd => brd.BORD_OPER_CODE == item.BORD_OPER_CODE && brd.BORD_OPER_CODE == MvtfModif.TYMO_CODE && mvt.SOCI_CODE == SocieteCode);
                    //model = GetModelForUpdate<VMBordereau, Bordereau>(_context, item, model);

                }

                model.BORD_DATE_MODI = DateTime.Now;
                model.BORD_OPER_CODE = CurrentUser.UserLogin;
                _context.SaveChanges();
                _mappingContext.SetViewModel<Bordereau, VMBordereau>(model, item);
                return item;
            }
        }

        public bool VerrouillageBordereau(decimal bordID)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                strSQL = "SELECT BORD_FLAG FROM Bordereau WHERE NOT (BORD_FLAG IS NULL) ";
                strSQL += $" and BORD_ID= {bordID} AND SOCI_CODE='{CurrentSociete.SOCI_CODE}'";
                List<VMBordereau> listViewModel = _context.Database.SqlQuery<VMBordereau>(strSQL).ToList();
                /* If .RecordCount > 0 Then
            VerrouillageBordereau = False
        Else
            Call PoseDuVerrou(IdBordereau)
            VerrouillageBordereau = True
        End If*/
                if (listViewModel.Any())
                {
                    return false;
                }
                else
                {
                    PoseDuVerrou(bordID);
                    return true;
                }
            }
        }

        public void PoseDuVerrou(decimal bordID)
        {   /*
               strSQL = "UPDATE Bordereau set BORD_FLAG='" & CodeOperateur & "'" _
                 & " WHERE BORD_ID=" & IdBordereau & " AND SOCI_CODE='" & gCodeSociete & "'"
              */
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                strSQL = $" UPDATE Bordereau set BORD_FLAG ='{CurrentUser.UserLogin}'";
                strSQL += $" WHERE BORD_ID= {bordID} AND SOCI_CODE='{CurrentSociete.SOCI_CODE}'";
                _context.Database.ExecuteSqlCommand(strSQL);
            }
        }

        public int Comptabiliser(decimal bordID)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string strSQL = "";
                        #region
                        /*
                             strSQL = "BEGIN TRANSACTION "
            ' mise à jour de la date des mvt de fonds
            strSQL = strSQL & " UPDATE Mvt_fond Set MVTF_DATE_OPER = BORD_DATE " _
                    & " FROM Mvt_fond INNER JOIN Bordereau ON Mvt_fond.MVTF_NUME_BORD = Bordereau.BORD_ID" _
                    & " And Mvt_fond.SOCI_CODE = Bordereau.SOCI_CODE " _
                    & " WHERE MVTF_NUME_BORD=" & IdBordereau & " and Mvt_fond.SOCI_CODE='" & gCodeSociete & "'"
            ' mise à jour de la date des affectations
            strSQL = strSQL & " UPDATE  Affectation Set ENCA_DATE = MVTF_DATE_OPER " _
                    & " FROM Affectation INNER JOIN Mvt_fond ON Affectation.SOCI_CODE = Mvt_fond.SOCI_CODE AND " _
                    & " Affectation.MVTF_NUME_OPER = Mvt_fond.MVTF_NUME_OPER AND Affectation.TYMO_CODE = Mvt_fond.TYMO_CODE " _
                    & " WHERE MVTF_NUME_BORD=" & IdBordereau & " AND Mvt_fond.SOCI_CODE='" & gCodeSociete & "'"
            ' mise à jour du champ comptabilisé dans Bordereau
            strSQL = strSQL & " UPDATE Bordereau set BORD_COMP_RDC='" & STI_OUI & "'" _
                        & " WHERE BORD_ID=" & IdBordereau & " AND SOCI_CODE='" & gCodeSociete & "'"
            strSQL = strSQL & " COMMIT TRANSACTION "
            cn.Execute strSQL
            Call ListeDetailBordereaux("bordereau=" & IdBordereau, gCodeSociete)
            Call MAJbordereau(IdBordereau)
                         */
                        #endregion
                        //mise à jour de la date des mvt de fonds
                        strSQL = " UPDATE Mvt_fond Set MVTF_DATE_OPER = BORD_DATE "
                                + " FROM Mvt_fond INNER JOIN Bordereau ON Mvt_fond.MVTF_NUME_BORD = Bordereau.BORD_ID"
                                + " And Mvt_fond.SOCI_CODE = Bordereau.SOCI_CODE "
                                + $" WHERE MVTF_NUME_BORD= {bordID} and Mvt_fond.SOCI_CODE='{CurrentSociete.SOCI_CODE}'";
                        _context.Database.ExecuteSqlCommand(strSQL);
                        strSQL = "";
                        // mise à jour de la date des affectations
                        strSQL = " UPDATE  Affectation Set ENCA_DATE = MVTF_DATE_OPER "
                                + " FROM Affectation INNER JOIN Mvt_fond ON Affectation.SOCI_CODE = Mvt_fond.SOCI_CODE AND "
                                + " Affectation.MVTF_NUME_OPER = Mvt_fond.MVTF_NUME_OPER AND Affectation.TYMO_CODE = Mvt_fond.TYMO_CODE "
                                + $" WHERE MVTF_NUME_BORD={bordID} AND Mvt_fond.SOCI_CODE='{CurrentSociete.SOCI_CODE}'";
                        _context.Database.ExecuteSqlCommand(strSQL);
                        strSQL = "";
                        strSQL = $" UPDATE Bordereau set BORD_COMP_RDC='{CST_Common.STI_OUI}' ";
                        strSQL += $" WHERE BORD_ID = {bordID} AND SOCI_CODE='{CurrentSociete.SOCI_CODE}'";
                        int nb = _context.Database.ExecuteSqlCommand(strSQL);
                        //  MAJbordereau(bordID);
                        dbContextTransaction.Commit();

                        return nb;
                    }
                    catch
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public int Decomptabiliser(decimal bordID)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                strSQL = $" UPDATE Bordereau set BORD_COMP_RDC='{CST_Common.STI_NON}'";
                strSQL += $" WHERE BORD_ID= {bordID} AND SOCI_CODE='{CurrentSociete.SOCI_CODE}'";
                int nb = _context.Database.ExecuteSqlCommand(strSQL);
                return nb;
            }
        }

        public List<VMDataRule> ControleSuppression(VMBordereau item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            #region codeVb6
            /*
             Public Function BordereauEstComptabilise(ByVal IdBordereau As String) As Boolean
' indique si le bordereau est remise en compta
    Dim recBord As New ADODB.Recordset
    Dim strSQL As String
    
    On Error GoTo Gestion_Err
    
    strSQL = "SELECT BORD_COMP_RDC FROM Bordereau WHERE BORD_COMP_RDC='" & STI_OUI & "'" _
                & " AND BORD_ID=" & IdBordereau & " AND SOCI_CODE='" & gCodeSociete & "'"
    
    With recBord
        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open strSQL, cn, adOpenStatic, adLockPessimistic, adCmdText
        If .RecordCount > 0 Then
            BordereauEstComptabilise = True
        Else
            BordereauEstComptabilise = False
        End If
    End With
    
Gestion_fin:
            */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                Bordereau model = _context.Bordereau
                    .FirstOrDefault(i => i.BORD_COMP_RDC == CST_Common.STI_OUI && i.BORD_ID == item.BORD_ID && i.SOCI_CODE == CurrentSociete.SOCI_CODE);
                if (model != null)
                {
                    modelStateErrorList.Add(new VMDataRule("Vous ne pouvez pas supprimer un bordereau comptabilisé"));
                }
                return modelStateErrorList;
            }
        }
        public VMBordereau Delete(VMBordereau item)
        {

            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        #region suppression
                        /*
Public Function SupprimerBordereau(ByVal IdBordereau As String)
    Dim strSQL As String
    
    On Error GoTo Gestion_Err
    
    strSQL = "BEGIN TRANSACTION"
    strSQL = strSQL & " UPDATE Mvt_Fond set MVTF_NUME_BORD=Null" _
               & " WHERE MVTF_NUME_BORD= " & IdBordereau & " AND SOCI_CODE='" & gCodeSociete & "'"
    strSQL = strSQL & " DELETE FROM Bordereau " _
               & " WHERE BORD_ID= " & IdBordereau & " AND SOCI_CODE='" & gCodeSociete & "'"
    strSQL = strSQL & " COMMIT TRANSACTION"
    
    cn.Execute strSQL
    
Gestion_fin:
                         */
                        #endregion
                        string strSQL = $" UPDATE Mvt_Fond set MVTF_NUME_BORD=Null";
                        strSQL += $" WHERE MVTF_NUME_BORD= {item.BORD_ID} AND SOCI_CODE='{CurrentSociete.SOCI_CODE}'";
                        _context.Database.ExecuteSqlCommand(strSQL);

                        strSQL = $" DELETE FROM Bordereau ";
                        strSQL += $" WHERE BORD_ID={ item.BORD_ID} AND SOCI_CODE='{CurrentSociete.SOCI_CODE}'";
                        _context.Database.ExecuteSqlCommand(strSQL);
                        dbContextTransaction.Commit();
                        return item;
                    }
                    catch
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }

            }
        }
        public int MAJbordereau(decimal numeroBordereau)
        {
            ServiceMvtFond _serviceMvtFond = new ServiceMvtFond(CurrentUser);
            decimal totalRemise = 0;
            decimal nbChq;
            using (EFDbContext _context = new EFDbContext())
            {
                VMSearchCritere critere = new VMSearchCritere();
                critere.CritereItemId = numeroBordereau;
                List<VMMvt_fond> listDetailBord = _serviceMvtFond.ListeDetailBordereaux(critere);
                nbChq = listDetailBord.Count();
                if (nbChq > 0)
                    foreach (VMMvt_fond detailBord in listDetailBord)
                    {
                        totalRemise += detailBord.MVTF_MONT.GetDecimalValue();
                    };
                string strSQL = $"UPDATE Bordereau set BORD_MONT=Replace('{totalRemise}', ',', '.'), BORD_NB_CHQ={nbChq}"
                               + $",BORD_DATE_MODI ='{DateTime.Now}',BORD_OPER_CODE ='{CurrentUser.UserLogin}'"
                               + $" WHERE BORD_ID = {numeroBordereau} AND SOCI_CODE ='{SocieteCode}'";
                int nbUpdate = _context.Database.ExecuteSqlCommand(strSQL);
                return nbUpdate;
            }
        }
        //EFDbContext _context
        public int MAJbordereau(EFDbContext _context,decimal numeroBordereau)
        {
            ServiceMvtFond _serviceMvtFond = new ServiceMvtFond(CurrentUser);
            decimal totalRemise = 0;
            decimal nbChq;
              VMSearchCritere critere = new VMSearchCritere();
                critere.CritereItemId = numeroBordereau;
                List<VMMvt_fond> listDetailBord = _serviceMvtFond.ListeDetailBordereaux(critere);
                nbChq = listDetailBord.Count();
                if (nbChq > 0)
                    foreach (VMMvt_fond detailBord in listDetailBord)
                    {
                        totalRemise += detailBord.MVTF_MONT.GetDecimalValue();
                    };
                string strSQL = $"UPDATE Bordereau set BORD_MONT=Replace('{totalRemise}', ',', '.'), BORD_NB_CHQ={nbChq}"
                               + $",BORD_DATE_MODI ='{DateTime.Now}',BORD_OPER_CODE ='{CurrentUser.UserLogin}'"
                               + $" WHERE BORD_ID = {numeroBordereau} AND SOCI_CODE ='{SocieteCode}'";
                int nbUpdate = _context.Database.ExecuteSqlCommand(strSQL);
                return nbUpdate;
        }
    }
}
