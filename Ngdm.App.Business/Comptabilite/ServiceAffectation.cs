using Ngdm.App.Business.Base;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Extensions;
using Ngdm.App.Business.Talents;
using Ngdm.App.Business.AutresObjets;
using System.Web.Script.Serialization;

namespace Ngdm.App.Business.Comptabilite
{
    public class ServiceAffectation : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        MappingContext<AutoMapperComptaConfig> _mappingContext = null;

        public ServiceAffectation(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperComptaConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
        }
        public VMModelStateError ControleSaisie(VMAffectation item)
        {
            VMModelStateError modelStateError = new VMModelStateError();
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            // MCA doc S:\Ngdm\Recette\GDM – Compta – Tests SST 05-2018
            // point 10   
            // test saisi fait que dans le cas de type de affectation OD
            if (item.TypeAffectationMono == CST_Mouvements.STI_AFFECT_OD || item.ENCA_TYPE == CST_Mouvements.STI_AFFECT_OD)
            {
                if (item.TYCO_CODE == CST_Mouvements.STI_BQ)
                {
                    if (string.IsNullOrEmpty(_serviceCommun.RecupJournalParBQ(item.ENCA_COMP_GENE)))
                    {
                        modelStateError.FieldName = "Compte général ";
                        modelStateError.FieldError = "Vous devez saisir un journal pour utiliser ce compte bancaire";
                        return modelStateError;
                    }
                }

                /*frmAffectationOD
                 *    If (TypeCompte = STI_CCA Or TypeCompte = STI_CCO Or TypeCompte = STI_CTA) And bl = True Then
                         If txtLibeCpteAuxiliaireOD = "" And bl Then
                             MessageStatus "801 Compte auxiliaire (" & cService.RecupErreur(801) & ")"
                             bl = False
                             txtAuxiliaire.SetFocus
                         End If
                     End If*/
                if (item.TYMO_CODE == CST_Mouvements.STI_ODD && string.IsNullOrEmpty(item.AuxNom) &&
                      (item.TYCO_CODE == CST_Comptes.STI_CCA
                      || item.TYCO_CODE == CST_Comptes.STI_CCO
                      || item.TYCO_CODE == CST_Comptes.STI_CTA))
                {
                    modelStateError.FieldName = "Compte Auxiliare ";
                    modelStateError.FieldError = "Le Compte auxiliare est obligatoire";
                    return modelStateError;
                }
            }
            return modelStateError;
        }

        public List<VMAffectation> ListeAffectationMultiple(VMSearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMAffectation> lstAffecta = ListeAffectation(critere.CritereItemId.GetDecimalValue(), critere.CritereItemCode, critere.CritereEtat);
                return lstAffecta;
            }
        }

        public VMAffectation SaveAffectation(VMAffectation itemAffecta, VMMvt_fond itemMvtFond)
        {
            Affectation modelAFF = null;
            VMMvt_fond vmMvtFond = null;
            VMAffectation newAffectaion = null;
            Affectation modelnewAffectaion = null;
            ServiceMvtFond _serviceMvtFond = new ServiceMvtFond(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Récupérer l'échéance 
                        
                        decimal? idTal = null;
                        decimal? idCont = null;
                        decimal? idAytDroit = null;
                        decimal? idTierPayeur = null;

                        decimal? idEche = null;

                        idEche = _context.Echeance.FirstOrDefault(f => f.ECHE_RANG == itemAffecta.ECHE_RANG
                        && f.AFFA_ID == itemAffecta.AFFA_ID && f.SOCI_CODE == itemAffecta.SOCI_CODE)?.ECHE_ID;
                        Echeance modelEcheance = _context.Echeance.FirstOrDefault(e => e.ECHE_ID == idEche);

                        //if (modelEcheance == null)
                        if (modelEcheance == null && !string.IsNullOrEmpty(itemAffecta.FACT_NUME))
                            {
                            string message = $"SaveAffectation : Impossible d'identifier l'échéance de la facture \"{itemAffecta.FACT_NUME}\"\n";
                            var json = new JavaScriptSerializer().Serialize(itemAffecta);
                            message += $"itemAffecta : \"{json}\"";
                            throw new System.Exception(message);
                        }

                        if (modelEcheance != null)
                        {
                            if (itemAffecta.ENCA_TYPE == CST_Common.STI_FACT_TALENT)
                            {
                                // si les factures rému ne matchent pas
                                if (_context.Facture_Remuneration.Any(f => f.FARE_NUME == itemAffecta.FACT_NUME
                                && f.ECHE_ID == idEche) == false)
                                {
                                    itemAffecta.FACT_NUME = modelEcheance.ECHE_FARE_NUME;
                                }
                            }
                            else
                            {   // si les factures comm ne matchent pas
                                if (_context.Facture_Commission.Any(f => f.FACO_NUME == itemAffecta.FACT_NUME
                                && f.ECHE_ID == idEche) == false)
                                {
                                    itemAffecta.FACT_NUME = modelEcheance.ECHE_FACO_NUME;
                                }
                            }
                        }

                        // SST  / MCA : 04/05/2018
                        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/412
                        #region codeVb6
                        /*
                            If FeuilleAppelante.NatureMvtFond = STI_NATURE_DEC And tSociete.MontantSigne = STI_NON Then
                                        .EncaHT = ("-" & txtMontHT)
                                        .EncaTVA = ("-" & TxtMontTVA)
                                        .EncaTTC = txtMontSaisi
                                    Else
                                        .EncaHT = txtMontHT
                                        .EncaTVA = TxtMontTVA
                                        .EncaTTC = txtMontSaisi
                                    End If

                                    If txtSigne = "-" Then
                                        .EncaHT = ("-" & .EncaHT)
                                        .EncaTVA = ("-" & .EncaTVA)
                                        .EncaTTC = ("-" & .EncaTTC)
                                    Else
                                        .EncaHT = .EncaHT
                                        .EncaTVA = .EncaTVA
                                        .EncaTTC = .EncaTTC
                                    End If
                                */
                        #endregion
                        switch (itemAffecta.ENCA_TYPE)
                        {
                            case CST_Common.STI_FACT_COMMISSION:
                                if (CurrentSociete.SOCI_MONT_SIGN == CST_Common.STI_NON
                                    // STI_NATURE_DEC : C'est à dire annulation
                                    && itemMvtFond.MVTF_NATU == CST_Mouvements.STI_NATURE_DEC
                                    )
                                {
                                    itemAffecta.ENCA_HT = -itemAffecta.ENCA_HT.GetDecimalValue();
                                    itemAffecta.ENCA_TVA = -itemAffecta.ENCA_TVA.GetDecimalValue();
                                    //itemAffecta.ENCA_TTC = -itemAffecta.ENCA_TTC.GetDecimalValue();
                                }
                                else
                                {
                                    // Ne rien faire, pas de multiplmication par -1
                                }
                                if (itemAffecta.ENCA_SIGN == "-")
                                {
                                    itemAffecta.ENCA_HT = -1 * itemAffecta.ENCA_HT;
                                    itemAffecta.ENCA_TVA = -1 * itemAffecta.ENCA_TVA;
                                    itemAffecta.ENCA_TTC = -1 * itemAffecta.ENCA_TTC;
                                }
                                else
                                {
                                    // Ne rien faire, pas de multiplmication par -1
                                }
                                break;
                            case CST_Common.STI_FACT_TALENT:
                                #region CodeVb6
                                /*
                                            If FeuilleAppelante.NatureMvtFond = STI_NATURE_DEC And tSociete.MontantSigne = STI_NON Then
                                                .EncaBrut = ("-" & lblPaye)
                                                .Encanet = txtMontNetMvt
                                            Else
                                                .EncaBrut = lblPaye
                                                .Encanet = txtMontNetMvt
                                            End If
            
                                            If txtSigne = "-" Then
                                                .Encanet = ConvertEnMontant("-" & .Encanet)
                                                .EncaBrut = ConvertEnMontant("-" & .EncaBrut)
                                            Else
                                                .EncaBrut = .EncaBrut
                                                .Encanet = .Encanet
                                            End If                                 
                                */
                                #endregion
                                if (CurrentSociete.SOCI_MONT_SIGN == CST_Common.STI_NON
                                    // STI_NATURE_DEC : C'est à dire annulation   
                                    && itemMvtFond.MVTF_NATU == CST_Mouvements.STI_NATURE_DEC)
                                {
                                    itemAffecta.ENCA_BRUT = -itemAffecta.HTPaye.GetDecimalValue();
                                    //itemAffecta.ENCA_NET = itemAffecta.ENCA_NET.GetDecimalValue();
                                }
                                else
                                {
                                    // Ne rien faire, pas de multiplmication par -1
                                }
                                if (itemAffecta.ENCA_SIGN == "-")
                                {
                                    itemAffecta.ENCA_BRUT = -1 * itemAffecta.ENCA_BRUT;
                                    itemAffecta.ENCA_NET = -1 * itemAffecta.ENCA_NET;
                                }
                                else
                                {
                                    // Ne rien faire, pas de multiplmication par -1
                                }
                                break;
                        }

                        // SST : 04/05/2018
                        // Ticket 404	
                        // "Encore une fois 2 mvmts passés en GDM WEB sont non equilibrés 
                        // quand je veux comptabiliser en 
                        // ancienne GDM j'ai à nouveau dû les supprimer et les repasser"

                        // Enlever l'asterix de la révision (*) du numéro de facture
                        if (string.IsNullOrEmpty(itemAffecta.FACT_NUME) == false)
                        {
                            itemAffecta.FACT_NUME = itemAffecta.FACT_NUME.Trim().Replace("*", "");
                        }

                        if (idEche != null)
                        {

                            idTal = modelEcheance?.TALE_ID;
                            idCont = modelEcheance?.CONT_ID;
                            //http://nbconseil-helpdesk.com/cockpit/tickets/edit/390
                            #region
                            /*
                             ********************
                             STI_Facture / RechercheInfoFacture
                             *******************
                             " ECHEANCE.ECHE_TIER_PAYE AS IDTiersPaye,

                            If TypeFacture = "Talent" Then
                                CodeTalent = !IdTalent
                                CodeAyantDroit = TesterNull(!IDTiersPaye, "")
                            Else
                                CodeTalent = ""
                                CodeAyantDroit = ""
                            End If
                               ********************
                             frm_AffectationTalent / EcranversClasse 
                             *******************
                             * If FeuilleAppelante.CodeAyantDroit = "" Then
                                 .CompteGeneral = cService.RecupCompteNonSupprimeParType(tSociete.Code, STI_CTA)
                                 .CompteAuxiliaire = FeuilleAppelante.CodeTalent
                             Else
                                 .CompteGeneral = cService.RecupCompteNonSupprimeParType(tSociete.Code, STI_CCA)
                                 .CompteAuxiliaire = FeuilleAppelante.CodeAyantDroit
                             End If
                             */
                            #endregion
                            idAytDroit = modelEcheance?.ECHE_TIER_PAYE;
                            idTierPayeur = modelEcheance?.ECHE_TIER_PAYR;
                        }


                        if (itemMvtFond.Mono_Affectation)
                        {
                            itemMvtFond.MVTF_SOLD = 0;
                        }
                        else
                        {
                            //MCA : sert dans l'affichage du solde aprés modification ,de la liste des mvt Fond .
                            //Mise à jour du MvtDeFond
                            if (itemAffecta.ENCA_TYPE == CST_Common.STI_FACT_TALENT)
                            {
                                if (itemAffecta.IsNewAffectation)
                                    itemMvtFond.MVTF_SOLD = itemMvtFond.MVTF_SOLD.GetDecimalValue() - itemAffecta.ENCA_NET.GetDecimalValue();
                                else
                                    //http://nbconseil-helpdesk.com/cockpit/tickets/edit/638
                                    itemMvtFond.MVTF_SOLD = itemMvtFond.MVTF_SOLD.GetDecimalValue() + itemAffecta.Mont.GetDecimalValue() - itemAffecta.ENCA_NET.GetDecimalValue();

                            }
                            else
                            {
                                if (itemAffecta.IsNewAffectation)
                                    itemMvtFond.MVTF_SOLD = itemMvtFond.MVTF_SOLD.GetDecimalValue() - itemAffecta.ENCA_TTC.GetDecimalValue();
                                else
                                    //http://nbconseil-helpdesk.com/cockpit/tickets/edit/638
                                    itemMvtFond.MVTF_SOLD = itemMvtFond.MVTF_SOLD.GetDecimalValue() + itemAffecta.Mont.GetDecimalValue() - itemAffecta.ENCA_TTC.GetDecimalValue();

                            }
                        }

                        //to do : ne pas oublier de mettre a jour le montant du itemMvtFond  a 0 after MAJAffectation 
                        vmMvtFond = _serviceMvtFond.AjoutOrModifMvtf(_context, itemMvtFond);

                        itemAffecta.MVTF_NUME_OPER = vmMvtFond.MVTF_NUME_OPER;
                        itemAffecta.TYMO_CODE = vmMvtFond.TYMO_CODE;
                        //itemAffecta.MVTF_SOLD = modelMvtFond.MVTF_SOLD;
                        itemAffecta = MAJAffectation(_context, itemAffecta);

                        // SST / MCA : 05/04/2018
                        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/313
                        // pour les affectation talent renseigner 
                        // ENCA_COMP_GENE et ENCA_COMP_AUXI
                        /*
                                If FeuilleAppelante.CodeAyantDroit = "" Then
                                    .CompteGeneral = cService.RecupCompteNonSupprimeParType(tSociete.Code, STI_CTA)
                                    .CompteAuxiliaire = FeuilleAppelante.CodeTalent
                                Else
                                    .CompteGeneral = cService.RecupCompteNonSupprimeParType(tSociete.Code, STI_CCA)
                                    .CompteAuxiliaire = FeuilleAppelante.CodeAyantDroit 
                                End If                         
                        */
                        switch (itemAffecta.ENCA_TYPE)
                        {
                            case CST_Common.STI_FACT_TALENT:

                                if (idAytDroit == null)
                                {
                                    itemAffecta.ENCA_COMP_GENE = _serviceCommun.RecupCompteNonSupprimeParType(SocieteCode, CST_Comptes.STI_CTA);
                                    itemAffecta.ENCA_COMP_AUXI = idTal.GetStringValue();
                                }
                                else
                                {
                                    itemAffecta.ENCA_COMP_GENE = _serviceCommun.RecupCompteNonSupprimeParType(SocieteCode, CST_Comptes.STI_CCA);
                                    itemAffecta.ENCA_COMP_AUXI = idAytDroit.GetStringValue();
                                }
                                break;
                            //ticket :338
                            case CST_Common.STI_FACT_COMMISSION:
                                itemAffecta.ENCA_COMP_GENE = _serviceCommun.RecupCompteNonSupprimeParType(SocieteCode, CST_Comptes.STI_CCO);
                                if (idTierPayeur == null)
                                {

                                    itemAffecta.ENCA_COMP_AUXI = idCont.GetStringValue();
                                }
                                else
                                {
                                    itemAffecta.ENCA_COMP_AUXI = idTierPayeur.GetStringValue();
                                }
                                break;
                            // ticket 522 : corrction de bug : enc_net = 0 en mode od
                            case CST_Common.STI_OD:
                                itemAffecta.ENCA_COMP_AUXI = itemAffecta.ENCA_COMP_AUXI.GetStringValue();
                                itemAffecta.ENCA_NET = itemAffecta.ENCA_TTC;
                                #region
                                /*     
                                 *       .EncaTTC = txtMontant
                                         .Encanet = txtMontant
                                       If FeuilleAppelante.SensMvtFond <> .EncaSens Then
                                            .EncaTTC = txtMontant
                                            .Encanet = txtMontant
                                      Else
                                            .EncaTTC = ("-" & txtMontant)
                                            .Encanet = ("-" & txtMontant)
                                        End If
                                 */
                                #endregion
                                if (vmMvtFond.MVTF_SENS == itemAffecta.ENCA_SENS)
                                {
                                    itemAffecta.ENCA_NET = -itemAffecta.ENCA_NET.GetDecimalValue();
                                    itemAffecta.ENCA_TTC = -itemAffecta.ENCA_TTC.GetDecimalValue();
                                }
                                #region
                                /*
                                If txtSigne = "-" Then
                                .EncaTTC = ("-" & .EncaTTC)
                                .Encanet = ("-" & .Encanet)
                                Else
                                     .EncaTTC = .EncaTTC
                                     .Encanet = .Encanet
                                 End If*/
                                #endregion
                                if (itemAffecta.ENCA_SIGN == "-")
                                {
                                    itemAffecta.ENCA_NET = -itemAffecta.ENCA_NET.GetDecimalValue();
                                    itemAffecta.ENCA_TTC = -itemAffecta.ENCA_TTC.GetDecimalValue();
                                }

                                break;
                            default:
                                itemAffecta.ENCA_COMP_AUXI = itemAffecta.ENCA_COMP_AUXI.GetStringValue();
                                break;

                        }
                        // Mettre à non EN_ATTENTE suite à la validation
                        _serviceMvtFond.SetMvtfEnAttente(_context, vmMvtFond, false);

                        switch (itemAffecta.ENCA_TYPE)
                        {
                            case "COM":
                                if (itemAffecta.solder_BOOL == true)
                                {
                                    //  itemAffecta.ENCA_COMP_GENE = itemAffecta.COUT_GENE;
                                    itemAffecta.ENCA_TYPE = CST_Common.STI_FACT_COMMISSION;
                                    newAffectaion = MAJAffectationODRegulEche(_context, itemAffecta);
                                    modelnewAffectaion = GetModelForInsert<VMAffectation, Affectation>(_context, newAffectaion);
                                }
                                break;
                        }
                        SyncDateAllAffectation(_context, vmMvtFond);
                        //exception FK_Affectation_Affaire : lorsque affa_id = 0;
                        itemAffecta.AFFA_ID = (itemAffecta.AFFA_ID == 0) ? null : itemAffecta.AFFA_ID;
                        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/452
                        itemAffecta = GetRemuAmount(itemAffecta);
                        modelAFF = GetModelForInsert<VMAffectation, Affectation>(_context, itemAffecta);
                        modelAFF.ENCA_DATE_CREA = DateTime.Now;
                        modelAFF.ENCA_OPER_CODE = CurrentUser.UserLogin;
                        _context.SaveChanges();
                        //_mappingContext.SetViewModel<Mvt_fond, VMMvt_fond>(modelMvtFond, itemMvtFond);
                        _mappingContext.SetViewModel<Affectation, VMAffectation>(modelAFF, itemAffecta);

                        dbContextTransaction.Commit();
                        return itemAffecta;
                    }
                    catch (System.Exception ex)
                    {

                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        throw;

                    }
                }
            }
        }

        private VMAffectation GetRemuAmount(VMAffectation vmAffectation)
        {
            vmAffectation.ENCA_AJT_MONT = vmAffectation.ENCA_AJT_MONT.GetDecimalValue();
            vmAffectation.ENCA_BRU1_MONT = vmAffectation.ENCA_BRU1_MONT.GetDecimalValue();
            vmAffectation.ENCA_BRU2_MONT = vmAffectation.ENCA_BRU2_MONT.GetDecimalValue();
            vmAffectation.ENCA_BRU3_MONT = vmAffectation.ENCA_BRU3_MONT.GetDecimalValue();

            vmAffectation.ENCA_RET1_MONT = vmAffectation.ENCA_RET1_MONT.GetDecimalValue();
            vmAffectation.ENCA_RET2_MONT = vmAffectation.ENCA_RET2_MONT.GetDecimalValue();
            vmAffectation.ENCA_RET3_MONT = vmAffectation.ENCA_RET3_MONT.GetDecimalValue();
            vmAffectation.ENCA_RET4_MONT = vmAffectation.ENCA_RET4_MONT.GetDecimalValue();
            vmAffectation.ENCA_RET5_MONT = vmAffectation.ENCA_RET5_MONT.GetDecimalValue();

            vmAffectation.ENCA_IMP1_MONT = vmAffectation.ENCA_IMP1_MONT.GetDecimalValue();
            vmAffectation.ENCA_IMP2_MONT = vmAffectation.ENCA_IMP2_MONT.GetDecimalValue();

            vmAffectation.ENCA_DIV1_MONT = vmAffectation.ENCA_DIV1_MONT.GetDecimalValue();
            vmAffectation.ENCA_DIV2_MONT = vmAffectation.ENCA_DIV2_MONT.GetDecimalValue();
            vmAffectation.ENCA_DIV3_MONT = vmAffectation.ENCA_DIV3_MONT.GetDecimalValue();
            vmAffectation.ENCA_DIV4_MONT = vmAffectation.ENCA_DIV4_MONT.GetDecimalValue();
            vmAffectation.ENCA_DIV5_MONT = vmAffectation.ENCA_DIV5_MONT.GetDecimalValue();
            vmAffectation.ENCA_DIV6_MONT = vmAffectation.ENCA_DIV6_MONT.GetDecimalValue();
            vmAffectation.ENCA_DIV7_MONT = vmAffectation.ENCA_DIV7_MONT.GetDecimalValue();
            return vmAffectation;
        }

        /// <summary>
        /// LanceTransaction en vb
        /// </summary>
        /// <param name="item"></param>
        public void SyncDateAllAffectation(EFDbContext _context, VMMvt_fond item)
        {
            #region code vb

            /*
Public Function LanceTransaction(cMvtf As STIMvtFonds, IdMVTF As String, TypeMvtf As String) As Boolean
Dim strSQL As String
Dim NumeroErreur As Variant
Dim DescErreur As String

On Error GoTo LanceTransaction_err
    NumeroErreur = 0
    DescErreur = ""
    
    
    Call ActiveLaConnection
    If Not cTalent Is Nothing Then
        Call cTalent.ActiveLaConnectionCompteur
    End If
    
    If Not cAyantDroit Is Nothing Then
        Call cAyantDroit.ActiveLaConnectionCompteur
    End If
    
    ' mise à jour des dates des affections: =date mvtf
    strSQL = " UPDATE Affectation Set ENCA_DATE = MVTF_DATE_OPER " _
            & " FROM Affectation INNER JOIN Mvt_fond ON Affectation.SOCI_CODE = Mvt_fond.SOCI_CODE AND " _
            & " Affectation.MVTF_NUME_OPER = Mvt_fond.MVTF_NUME_OPER AND Affectation.TYMO_CODE = Mvt_fond.TYMO_CODE " _
            & " WHERE Mvt_fond.MVTF_NUME_OPER=" & IdMVTF & " AND Mvt_fond.TYMO_CODE='" & TypeMvtf & "' AND Mvt_fond.SOCI_CODE='" & gCodeSociete & "'"
    cn.Execute strSQL

    If TransactionEnCours = 1 Then
        cn.CommitTrans
    End If
                 */
            #endregion
            StringBuilder strUpdate = new StringBuilder(" ");
            //update all ENCA_DATE affectation en cas de modif mvtfond 
            strUpdate.AppendLine(" update Affectation set  ");
            strUpdate.AppendLine($" ENCA_DATE =  {item.MVTF_DATE_OPER.ToSqlValue()} ");
            strUpdate.AppendLine($" where MVTF_NUME_OPER =  {item.MVTF_NUME_OPER} ");
            strUpdate.AppendLine($" and TYMO_CODE='{item.TYMO_CODE}' and soci_Code='{SocieteCode}'");
            if (string.IsNullOrEmpty(strUpdate.ToString()) == false)
                _context.Database.ExecuteSqlCommand(strUpdate.ToString());
        }

        public void AnnulerAffectationAndMVt(VMMvt_fond item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                // récupérer la liste des affectations liées au MvtFond (item) 
                List<VMAffectation> list = ListeAffectation(item.MVTF_NUME_OPER, item.TYMO_CODE, item.MVTF_NATU);
                StringBuilder deleteStr = new StringBuilder();
                //supprimer les affectation un à un 
                foreach (VMAffectation vmAffectation in list)
                {
                    MAJAffectationForDelete(_context, vmAffectation);
                    deleteStr.AppendLine(" delete from Affectation ");
                    deleteStr.AppendLine($" where SOCI_CODE = '{SocieteCode}' ");
                    deleteStr.AppendLine($" and MVTF_NUME_OPER = '{vmAffectation.MVTF_NUME_OPER}' ");
                    deleteStr.AppendLine($" and TYMO_CODE = '{vmAffectation.TYMO_CODE}'  ;  ");
                }
                if (item.ismodeActionCreation == true)
                {
                    deleteStr.AppendLine(" delete from Mvt_fond ");
                    deleteStr.AppendLine($" where SOCI_CODE = '{SocieteCode}' ");
                    deleteStr.AppendLine($" and MVTF_NUME_OPER = '{item.MVTF_NUME_OPER}' ");
                    deleteStr.AppendLine($" and TYMO_CODE = '{item.TYMO_CODE}' ;");
                }
                else
                {
                    string SOLD = $"{item.MVTF_MONT.GetDecimalValue()}".Replace(",", ".");
                    deleteStr.AppendLine(" update Mvt_fond ");
                    deleteStr.AppendLine($" set  MVTF_SOLD = {SOLD} ");
                    deleteStr.AppendLine($" where SOCI_CODE = '{SocieteCode}' ");
                    deleteStr.AppendLine($" and MVTF_NUME_OPER = '{item.MVTF_NUME_OPER}' ");
                    deleteStr.AppendLine($" and TYMO_CODE = '{item.TYMO_CODE}' ;");

                }

                if (string.IsNullOrEmpty(deleteStr.ToString()) == false)
                    _context.Database.ExecuteSqlCommand(deleteStr.ToString());
            }
        }

        public void AnnulerAffectationAndMVt(EFDbContext _context, VMMvt_fond item)
        {
            // récupérer la liste des affectations liées au MvtFond (item) 
            List<VMAffectation> list = ListeAffectation(item.MVTF_NUME_OPER, item.TYMO_CODE, item.MVTF_NATU);
            StringBuilder deleteStr = new StringBuilder();
            //supprimer les affectation un à un 
            foreach (VMAffectation vmAffectation in list)
            {
                MAJAffectationForDelete(_context, vmAffectation);
                deleteStr.AppendLine(" delete from Affectation ");
                deleteStr.AppendLine($" where SOCI_CODE = '{SocieteCode}' ");
                deleteStr.AppendLine($" and MVTF_NUME_OPER = '{vmAffectation.MVTF_NUME_OPER}' ");
                deleteStr.AppendLine($" and TYMO_CODE = '{vmAffectation.TYMO_CODE}'  ;  ");
            }
            deleteStr.AppendLine(" delete from Mvt_fond ");
            deleteStr.AppendLine($" where SOCI_CODE = '{SocieteCode}' ");
            deleteStr.AppendLine($" and MVTF_NUME_OPER = '{item.MVTF_NUME_OPER}' ");
            deleteStr.AppendLine($" and TYMO_CODE = '{item.TYMO_CODE}' ;");
            _context.Database.ExecuteSqlCommand(deleteStr.ToString());

        }
        public VMAffectation Delete(VMAffectation item)
        {
            


            ServiceMvtFond _serviceMvtFond = new ServiceMvtFond(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {

                        // SST : 24/03/2019
                        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/752
                        // Analyse : c'ets du lors du post du delete affetctation
                        // itemAffecta.ENCA_TYPE remonte null donc dans MAJAffectationForDelete
                        // MAJMontEcheance n'est pas appelée du coup le solde de l'échéance reste 
                        // à zéro et ne se calcule pas
                        // donc relecture depusi la base de données
                        /*
                                Dans mouvements de fonds CHV je voulais modifié une écriture 
                                passée sur un chèque deux minutes auparavant. 
                                Je rentre dans mon mouvement n°20190300064, je tente de modifié l'affectation,
                                j'avais en effet arrondi les 0.01 centime de règlement en OD mais 
                                je voulais les affecter à une autre facture, or, je m'aperçois que
                                la facture principale n'est plus affectable car elle apparait à 0.
                                Cependant le montant à affecter est bien sur cette facture qui n'est
                                aucunement soldée puisque deux minutes avant j'avais pu k'affectuer                          
                         */
                        Affectation model = _context.Affectation.FirstOrDefault(e => e.ENCA_ID == item.ENCA_ID);
                        _mappingContext.SetViewModel<Affectation, VMAffectation>(model, item);

                        item = MAJAffectationForDelete(_context, item);
                        //get mouvement de fond dont l'id est item.MVTF_NUME_OPER
                        // VMMvt_fond vmMvtAjour = _serviceMvtFond.GetMvtFond(item.MVTF_NUME_OPER);
                        //mise a jour du solde su mvt fond
                        //vmMvtAjour.MVTF_SOLD = item.MVTF_SOLD.GetDecimalValue();
                        //_serviceMvtFond.SaveMvtFond(vmMvtAjour);
                        //exception syntaxe incorrecte near '00' : n'accepte pas les virgules


                        string SOLD = $"{item.MVTF_SOLD.GetDecimalValue()}".Replace(",", ".");
                        string Chaineupdate = " update Mvt_fond";
                        Chaineupdate += $" set  MVTF_SOLD = {SOLD}";
                        Chaineupdate += $" WHERE MVTF_NUME_OPER ={item.MVTF_NUME_OPER}";
                        Chaineupdate += $"and SOCI_CODE= '{SocieteCode}'";
                        Chaineupdate += $"and TYMO_CODE= '{item.TYMO_CODE}'";
                        _context.Database.ExecuteSqlCommand(Chaineupdate);
                        string ChaineSQL = " DELETE FROM Affectation ";
                        ChaineSQL += $" WHERE MVTF_NUME_OPER ={item.MVTF_NUME_OPER}";
                        ChaineSQL += $" and SOCI_CODE = '{SocieteCode}' ";
                        ChaineSQL += $" and ENCA_ID = '{item.ENCA_ID}'  ";
                        _context.Database.ExecuteSqlCommand(ChaineSQL);
                        dbContextTransaction.Commit();

                        return item;
                    }

                    catch (System.Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public VMAffectation MAJAffectationForDelete(EFDbContext _context, VMAffectation itemAffecta)
        {
            if (CurrentSociete.SOCI_MONT_SIGN == CST_Common.STI_NON)
            {
                if (itemAffecta.ENCA_SENS == CST_Common.STI_DEBIT)
                {
                    itemAffecta.ENCA_HT = (itemAffecta.ENCA_HT).GetDecimalValue();
                    itemAffecta.ENCA_TTC = -(itemAffecta.ENCA_TTC).GetDecimalValue();
                    itemAffecta.ENCA_NET = -(itemAffecta.ENCA_NET).GetDecimalValue();
                    itemAffecta.ENCA_BRUT = (itemAffecta.ENCA_BRUT).GetDecimalValue();
                }
                else
                {
                    itemAffecta.ENCA_HT = -(itemAffecta.ENCA_HT).GetDecimalValue();
                    itemAffecta.ENCA_TTC = -(itemAffecta.ENCA_TTC).GetDecimalValue();
                    itemAffecta.ENCA_NET = -(itemAffecta.ENCA_NET).GetDecimalValue();
                    itemAffecta.ENCA_BRUT = -(itemAffecta.ENCA_BRUT).GetDecimalValue();

                }
                if (itemAffecta.ENCA_SENS != itemAffecta.MVTF_SENS)
                {


                    itemAffecta.ENCA_HT = (itemAffecta.ENCA_HT).GetDecimalValue();
                    itemAffecta.ENCA_TTC = (itemAffecta.ENCA_TTC).GetDecimalValue();
                    itemAffecta.ENCA_NET = (itemAffecta.ENCA_NET).GetDecimalValue();
                    itemAffecta.ENCA_BRUT = (itemAffecta.ENCA_BRUT).GetDecimalValue();


                }
                else
                {
                    itemAffecta.ENCA_HT = -(itemAffecta.ENCA_HT).GetDecimalValue();
                    itemAffecta.ENCA_TTC = -(itemAffecta.ENCA_TTC).GetDecimalValue();
                    itemAffecta.ENCA_NET = -(itemAffecta.ENCA_NET).GetDecimalValue();
                    itemAffecta.ENCA_BRUT = -(itemAffecta.ENCA_BRUT).GetDecimalValue();
                }
            }
            else
            {
                if (itemAffecta.ENCA_SIGN == "-")
                {

                    itemAffecta.ENCA_HT = (itemAffecta.ENCA_HT).GetDecimalValue();
                    itemAffecta.ENCA_TTC = (itemAffecta.ENCA_TTC).GetDecimalValue();
                    itemAffecta.ENCA_NET = (itemAffecta.ENCA_NET).GetDecimalValue();
                    itemAffecta.ENCA_BRUT = (itemAffecta.ENCA_BRUT).GetDecimalValue();
                }
                else
                {

                    itemAffecta.ENCA_HT = -(itemAffecta.ENCA_HT).GetDecimalValue();
                    itemAffecta.ENCA_TTC = -(itemAffecta.ENCA_TTC).GetDecimalValue();
                    itemAffecta.ENCA_NET = -(itemAffecta.ENCA_NET).GetDecimalValue();
                    itemAffecta.ENCA_BRUT = -(itemAffecta.ENCA_BRUT).GetDecimalValue();
                }

                if (itemAffecta.ENCA_SENS != itemAffecta.MVTF_SENS)
                {
                    itemAffecta.ENCA_HT = (itemAffecta.ENCA_HT).GetDecimalValue();
                    itemAffecta.ENCA_TTC = (itemAffecta.ENCA_TTC).GetDecimalValue();
                    itemAffecta.ENCA_NET = (itemAffecta.ENCA_NET).GetDecimalValue();
                    itemAffecta.ENCA_BRUT = (itemAffecta.ENCA_BRUT).GetDecimalValue();

                }
                else
                {
                    itemAffecta.ENCA_HT = -(itemAffecta.ENCA_HT).GetDecimalValue();
                    itemAffecta.ENCA_TTC = -(itemAffecta.ENCA_TTC).GetDecimalValue();
                    itemAffecta.ENCA_NET = -(itemAffecta.ENCA_NET).GetDecimalValue();
                    itemAffecta.ENCA_BRUT = -(itemAffecta.ENCA_BRUT).GetDecimalValue();
                }
            }
            //Modification de l'échéance
            if (itemAffecta.ENCA_TYPE == CST_Factures.STI_FACTURE_COMMISSION
                || itemAffecta.ENCA_TYPE == CST_Factures.STI_FACTURE_TALENT)
            {
                MAJMontEcheance(_context, itemAffecta);
            }

            //Mise à jour du MvtDeFond
            if (itemAffecta.ENCA_TYPE == CST_Common.STI_FACT_TALENT)
            {
                itemAffecta.MVTF_SOLD -= itemAffecta.ENCA_NET.GetDecimalValue();
            }
            else
            {
                itemAffecta.MVTF_SOLD -= itemAffecta.ENCA_TTC.GetDecimalValue();
            }


            return itemAffecta;
        }
        public VMAffectation GetAffectationFromAffectationMultiple(VMAffectation item)
        {
            item = ListeAffectation(item.MVTF_NUME_OPER, item.TYMO_CODE).Find(t => t.ENCA_ID == item.ENCA_ID);

            if (CurrentSociete.SOCI_MONT_SIGN == "N")
            {
                item.ENCA_BRUT = (item.ENCA_SENS == "D") ? -item.ENCA_BRUT : item.ENCA_BRUT;
            }
            switch (item.ENCA_TYPE)
            {
                case "TAL":
                    item.ENCA_SIGN = (item.MVTF_MONT < 0) ? "-" : "+";
                    item.MVTF_MONT = item.Mont;
                    item.ECHE_TALE_SOLD = item.ENCA_BRUT;

                    switch (item.TYPE_REMU_CODE)
                    {
                        case CST_Remunerations.STI_SALAIRE:
                            item.TYPE_REMU_LIBE = CST_Remunerations.STI_SALAIRE_LIB;
                            break;
                        case CST_Remunerations.STI_REDEVANCE:
                            item.TYPE_REMU_LIBE = CST_Remunerations.STI_REDEVANCE_LIB;
                            break;
                        case CST_Remunerations.STI_REDEVANCE_DISQUE:
                            item.TYPE_REMU_LIBE = CST_Remunerations.STI_REDEVANCE_DISQUE_LIB;
                            break;
                        case CST_Remunerations.STI_REDEVANCE_MANNEQUIN:
                            item.TYPE_REMU_LIBE = CST_Remunerations.STI_REDEVANCE_MANNEQUIN_LIB;
                            break;
                        case CST_Remunerations.STI_PRODUIT_FINANCIER:
                            item.TYPE_REMU_LIBE = CST_Remunerations.STI_PRODUIT_FINANCIER_LIB;
                            break;
                        case CST_Remunerations.STI_INDEMNITE:
                            item.TYPE_REMU_LIBE = CST_Remunerations.STI_INDEMNITE_LIB;
                            break;
                        case CST_Remunerations.STI_DROIT_AUTEUR:
                            item.TYPE_REMU_LIBE = CST_Remunerations.STI_DROIT_AUTEUR_LIB;
                            break;
                    }
                    break;
                case "COM":
                    item.ENCA_SIGN = (item.MVTF_MONT < 0) ? "-" : "+";
                    //item.ENCA_SENS = (item.Mont < 0) ? "C" : "D";
                    item.MVTF_MONT = Math.Abs(item.Mont.GetDecimalValue());

                    item.ENCA_TTC = Math.Abs(item.ENCA_TTC.GetDecimalValue());
                    // MCA : bug : bloc en double (coté client + coté serveur)
                    //if (CurrentSociete.SOCI_MONT_SIGN == "N")
                    //{
                    //    item.ENCA_TTC = (item.ENCA_SENS == "D") ? -item.ENCA_TTC : item.ENCA_TTC;
                    //}
                    //else
                    //{
                    //    item.ENCA_TTC = (item.ENCA_SIGN == "-") ? -item.ENCA_TTC : item.ENCA_TTC;
                    //}

                    //  .txtMontTVA = ConvertEnMontant((ConvertEnMontant(montant) * ConvertEnMontant(TauxTVA)) / (100 + ConvertEnMontant(TauxTVA)))
                    item.ENCA_TVA = item.ENCA_TTC.GetDecimalValue() * item.ECHE_COMM_TAUX_TVA.GetDecimalValue() / (100 + item.ECHE_COMM_TAUX_TVA.GetDecimalValue());
                    // .txtMontHT = ConvertEnMontant(ConvertEnMontant(montant) - ConvertEnMontant(.txtMontTVA))

                    item.ENCA_HT = item.ENCA_TTC.GetDecimalValue() - item.ENCA_TVA.GetDecimalValue();
                    item.HTPaye = item.ENCA_HT;
                    item.soldeHT = item.ECHE_COMM_SOLD + item.ENCA_HT;
                    item.ECHE_COMM_SOLD = item.soldeHT;
                    #region frmAffectationComm
                    /*montant = Abs(ConvertEnMontant(mshGrid.TextMatrix(mshGrid.row, 5)))
            'En Fonction de la société et du sens du MvtFond on signe ou pas le montant
            'de l'affectation
            If tSociete.MontantSigne = "N" Then
                If SensAffectation = STI_DEBIT Then
                    montant = CDbl("-" & montant)
                Else
                    montant = montant
                End If
            Else
                If .txtSigne = "-" Then
                    montant = CDbl("-" & montant)
                Else
                    montant = montant
                End If
            End If
            

            .txtMontSaisi = Abs(ConvertEnMontant(montant))
            .txtMontTVA = ConvertEnMontant((ConvertEnMontant(montant) * ConvertEnMontant(TauxTVA)) / (100 + ConvertEnMontant(TauxTVA)))
            .txtMontHT = ConvertEnMontant(ConvertEnMontant(montant) - ConvertEnMontant(.txtMontTVA))
            
            
            .lblPaye = "0"
            .lblSolde = Abs(ConvertEnMontant(SoldeFacture) + ConvertEnMontant(.txtMontHT))
            .lblSoldeBrutEcheance = Abs(ConvertEnMontant(.lblSolde))
            
            .TxtSoldeDuHT = Abs(ConvertEnMontant(.lblSolde))
            .TxtSoldeDuTVA = Abs(ConvertEnMontant(ConvertEnMontant(.TxtSoldeDuHT) * ConvertEnMontant(TauxTVA) / 100))
            .TxtSoldeDuTTC = Abs(ConvertEnMontant(ConvertEnMontant(.TxtSoldeDuHT) + ConvertEnMontant(.TxtSoldeDuTVA)))
            If .txtSigne = "-" Then
                .txtmontMvt = ConvertEnMontant(ConvertEnMontant(txtSoldeMvt) + ConvertEnMontant(montant))
                .txtResteMvt = ConvertEnMontant(ConvertEnMontant(txtSoldeMvt) + ConvertEnMontant(montant))
            Else
                .txtmontMvt = Abs(ConvertEnMontant(CDbl(txtSoldeMvt))) + Abs(ConvertEnMontant(montant))
                .txtResteMvt = Abs(ConvertEnMontant(CDbl(txtSoldeMvt))) + Abs(ConvertEnMontant(montant))
            End If
                .txtSens = SensAffectation
            
            Call .txtMontSaisi_Validate(False)
        End If
        .lblEcheance = "Echéance : " & LibeEcheance
        .lblAffaire = "Affaire : " & LibeAffaire
        .ChargeControle
        If frmAffectationComm.Modification = True Or frmAffectationComm.Visualisation = True Then
            taffectation = cAffectation.UneAffectation(mshGrid.row - 1)
            .txtCommentaire = taffectation.EncaLibe
        End If*/
                    #endregion
                    break;
                case "OD":
                    item.MVTF_MONT = item.Mont;
                    item.ENCA_TTC = item.Mont;
                    break;

            }
            return item;
        }

        public VMEcheance RecupInfoEcheanceHorsConn(VMEcheance vmEcheance, string typeAffectationMono)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = " SELECT TALE_ID,ECHE_FARE_NUME,ECHE_FACO_NUME,AFFA_ID,ECHE_RANG, ";
                strSQL += " ECHE_COMM_CUMU,ECHE_COMM_SOLD,ECHE_COMM_MONT,ECHE_TALE_CUMU,ECHE_TALE_SOLD,ECHE_TALE_MONT,ECHE_TIER_PAYE ";
                strSQL += $" FROM ECHEANCE WHERE SOCI_CODE = '{SocieteCode}'";
                strSQL += $" and AFFA_ID = '{vmEcheance.AFFA_ID}'";
                strSQL += $" and ECHE_RANG = {vmEcheance.ECHE_RANG}";
                if (typeAffectationMono == CST_Mouvements.STI_AFFECT_TALENT)
                    strSQL += $" and (ECHE_FARE_NUME = '{vmEcheance.ECHE_FARE_NUME}' or ECHE_FARE_NUME = '{vmEcheance.ECHE_FARE_NUME}*' ) ";
                else
                    strSQL += $" and (ECHE_FACO_NUME = '{vmEcheance.ECHE_FACO_NUME}' or ECHE_FACO_NUME = '{vmEcheance.ECHE_FACO_NUME}*' ) ";
                List<VMEcheance> lstEcheance = _context.Database.SqlQuery<VMEcheance>(strSQL).ToList();

                return ((lstEcheance == null) ? null : lstEcheance.FirstOrDefault());
            }
        }

        public List<VMAffectation> CopyAffecatations(EFDbContext _context, List<VMAffectation> lstAffectation, VMMvt_fond vmMvtFond)
        {
            #region
            /*
             Do Until NbreEnreg = Signet
            recAffectation.MoveFirst
            recAffectation.Move Signet
            taffectation = cAffectation.UneAffectation(recAffectation.Bookmark - 1)
            taffectation.NumeMvtFond = MvtfModif.NumeroOperation
            taffectation.EncaDate = MvtfModif.DateOperation ' = date du jour
            taffectation.EncaComptabilise = STI_NON
            Signet = recAffectation.Bookmark

            ' on inverse le signe pour artmédia, on inverse le sens le VMA
            If blSigne Then
                taffectation.Encanet = ConvertEnMontant("-" & taffectation.Encanet)
                taffectation.EncaBrut = ConvertEnMontant("-" & taffectation.EncaBrut)
                taffectation.EncaTTC = ConvertEnMontant("-" & taffectation.EncaTTC)
                taffectation.EncaHT = ConvertEnMontant("-" & taffectation.EncaHT)
                taffectation.EncaTVA = ConvertEnMontant("-" & taffectation.EncaTVA)
                If taffectation.EncaSigne = "+" Then
                    taffectation.EncaSigne = "-"
                Else
                    taffectation.EncaSigne = "-"
                End If
            Else
                taffectation.EncaSens = InverseSens(taffectation.EncaSens)
                If MvtfModif.Nature = STI_NATURE_DEC Then
                    taffectation.Encanet = ConvertEnMontant("-" & taffectation.Encanet)
                    taffectation.EncaBrut = ConvertEnMontant("-" & taffectation.EncaBrut)
                    taffectation.EncaTTC = ConvertEnMontant("-" & taffectation.EncaTTC)
                    taffectation.EncaHT = ConvertEnMontant("-" & taffectation.EncaHT)
                    taffectation.EncaTVA = ConvertEnMontant("-" & taffectation.EncaTVA)
                End If
            End If
            
            Call cAffectation.MAJAffectation("", taffectation, recAffectation.Fields("ENCA_TYPE"), tSociete, "", False, "", "", "", "")
        Loop
    End If
             */
            #endregion
            List<VMAffectation> listAjour = new List<VMAffectation>();
            foreach (VMAffectation item in lstAffectation)
            {
                item.ENCA_DATE = vmMvtFond.MVTF_DATE_OPER;
                item.ENCA_COMP = CST_Common.STI_NON;
                bool blSigne = (CurrentSociete.SOCI_MONT_SIGN == CST_Common.STI_OUI) ? true : false;
                if (blSigne)
                {
                    item.ENCA_NET = -item.ENCA_NET;
                    item.ENCA_BRUT = -item.ENCA_BRUT;
                    item.ENCA_TTC = -item.ENCA_TTC;
                    item.ENCA_HT = -item.ENCA_HT;
                    item.ENCA_TVA = -item.ENCA_TVA;
                    if (item.ENCA_SIGN == "+")
                        item.ENCA_SIGN = "-";
                    else
                        item.ENCA_SIGN = "-";
                }
                else
                {
                    item.ENCA_SENS = (item.ENCA_SENS == "C") ? "D" : "C";
                    if (vmMvtFond.MVTF_NATU == CST_Mouvements.STI_NATURE_DEC)
                    {
                        item.ENCA_NET = -item.ENCA_NET;
                        item.ENCA_BRUT = -item.ENCA_BRUT;
                        item.ENCA_TTC = -item.ENCA_TTC;
                        item.ENCA_HT = -item.ENCA_HT;
                        item.ENCA_TVA = -item.ENCA_TVA;
                    }

                }
                VMAffectation itemAjour = MAJAffectation(_context, item, false);

                listAjour.Add(itemAjour);
                //save chaque affectation 
            }
            return listAjour;
        }

        private VMAffectation MAJAffectationODRegulEche(EFDbContext _context, VMAffectation itemAffecta)
        {
            ServiceMvtFond _serviceMvtFond = new ServiceMvtFond(CurrentUser);
            VMMvt_fond newMvtFond = new VMMvt_fond();

            newMvtFond.MVTF_DATE_OPER = itemAffecta.ENCA_DATE;
            newMvtFond.TYMO_CODE = "ODD";
            newMvtFond.MVTF_NATU = CST_Mouvements.STI_NATURE_ENC;
            newMvtFond.MVTF_LIBE_OPE1 = "Opération de régularisation";
            newMvtFond.MVTF_LIBE_OPE2 = $"Mvt Orig. : {itemAffecta.TYMO_CODE} {itemAffecta.MVTF_NUME_OPER}";
            newMvtFond.MVTF_MONT = itemAffecta.soldeTTCPourODCalcule;
            newMvtFond.MVTF_SOLD = 0;
            newMvtFond.MVTF_EN_ATTENTE = false;
            newMvtFond.MVTF_OPER_CODE = itemAffecta.ENCA_OPER_CODE;
            newMvtFond.SOCI_CODE = itemAffecta.SOCI_CODE;
            if (itemAffecta.ENCA_SENS == CST_Common.STI_CREDIT)
                newMvtFond.MVTF_SENS = CST_Common.STI_DEBIT;
            else
                newMvtFond.MVTF_SENS = CST_Common.STI_CREDIT;
            //MCA : COUT_GENE => ENCA_COMP_GENE
            newMvtFond.COUT_GENE = itemAffecta.ENCA_COMP_GENE;// .CompteContrepartie

            //MCA : 19/06/2018
            // pour corriger le bug cité dans le mail (objet  : RE: Comptabilisation impossible )
            newMvtFond.MVTF_AUXI = itemAffecta.ENCA_COMP_AUXI.GetStringValue();
            //newMvtFond.MVTF_AUXI = "";
            VMMvt_fond vmMVTF = _serviceMvtFond.AjoutOrModifMvtf(_context, newMvtFond);
            VMAffectation newAffectaion = new VMAffectation();

            newAffectaion.AFFA_ID = itemAffecta.AFFA_ID;
            newAffectaion.ECHE_RANG = itemAffecta.ECHE_RANG;
            newAffectaion.FACT_NUME = itemAffecta.FACT_NUME;
            newAffectaion.MVTF_NUME_OPER = vmMVTF.MVTF_NUME_OPER;
            newAffectaion.TYMO_CODE = vmMVTF.TYMO_CODE;
            newAffectaion.ENCA_TYPE = CST_Common.STI_FACT_COMMISSION;
            newAffectaion.ENCA_SENS = itemAffecta.ENCA_SENS;
            newAffectaion.ENCA_SIGN = itemAffecta.ENCA_SIGN;
            newAffectaion.ENCA_HT = Math.Abs(itemAffecta.restDuHTCalcule.GetDecimalValue());
            newAffectaion.ENCA_TVA = itemAffecta.restDuTVACalcule;
            newAffectaion.ENCA_TTC = Math.Abs(itemAffecta.soldeTTCPourODCalcule.GetDecimalValue());
            newAffectaion.ENCA_DATE = itemAffecta.ENCA_DATE;
            newAffectaion.ENCA_COMP = itemAffecta.ENCA_COMP;
            newAffectaion.ENCA_OPER_CODE = itemAffecta.ENCA_OPER_CODE;
            newAffectaion.ENCA_DATE_CREA = DateTime.Now;
            newAffectaion.ENCA_DATE_MODI = DateTime.Now;
            newAffectaion.SOCI_CODE = itemAffecta.SOCI_CODE;
            newAffectaion.ENCA_LIBE = "Affectation de solde automatique de l'échéance.";
            newAffectaion.ENCA_COMP_GENE = itemAffecta.ENCA_COMP_GENE;
            newAffectaion.ENCA_COMP_AUXI = itemAffecta.ENCA_COMP_AUXI;
            MAJMontEcheance(_context, newAffectaion);
            //MCA : 10/07/2018
            // suite au script check all 
            // les ODD créé automatiquement , leurs montants ne doit pas etre null 
            GetRemuAmount(newAffectaion);
            return newAffectaion;
            #region
            /* Call RempliTypeMvtFond(MonAffectation, tMvtFond)
             * 
             * 
        .DateOperation = MonAffectation.EncaDate
        .TypeMvtf = "ODD"
        .Nature = STI_NATURE_ENC
        .LibelleOperation1 = "Opération de régularisation"
        .LibelleOperation2 = "Mvt Orig. : " & MonAffectation.TypeMvtFond & " " & MonAffectation.numeMvtFond
        .Montant = ConvertEnMontant(MonAffectation.EncaTTC)
        .Solde = "0"
        .Operateur = MonAffectation.OperCode
        .societe = MonAffectation.societe
        If MonAffectation.EncaSens = STI_CREDIT Then
            .Sens = STI_DEBIT
        Else
            .Sens = STI_CREDIT
        End If
        .CompteUtil = MonAffectation.CompteContrepartie
        .Auxiliaire = ""
             *
     Set cIdent = New STIgdm.STIIdentifiantNumerique
     NumeMvtFondCree = cIdent.IdentifiantMvtf(tMvtFond.societe, CStr(Format(Date, "yyyy")), CStr(Format(Date, "mm")), CStr(tMvtFond.TypeMvtf))
     MonAffectation.numeMvtFond = NumeMvtFondCree
     tMvtFond.NumeroOperation = NumeMvtFondCree
     Call cMvtFond.AjoutMvtf(tMvtFond)

     AncienNumeMvtFond = MonAffectation.numeMvtFond
     AncienTypeMvtFond = MonAffectation.TypeMvtFond

     MonAffectation.numeMvtFond = NumeMvtFondCree
     MonAffectation.TypeMvtFond = "ODD"
     With MonAffectation

         Call MAJMontEcheance(.idAffaire, .RangEcheance, .EncaHT, TypeAffectation, "")

         'Mise à jour de de l'affectation
         recAffectation.AddNew
         recAffectation.Fields("AFFA_ID") = .idAffaire
         recAffectation.Fields("ECHE_RANG") = .RangEcheance
         recAffectation.Fields("FACT_NUME") = .NumeFacture
         recAffectation.Fields("MVTF_NUME_OPER") = .numeMvtFond
         recAffectation.Fields("TYMO_CODE") = .TypeMvtFond
         recAffectation.Fields("ENCA_TYPE") = STI_FACT_COMMISSION
         recAffectation.Fields("ENCA_SENS") = .EncaSens
         recAffectation.Fields("ENCA_SIGN") = .EncaSigne
         recAffectation.Fields("ENCA_HT") = Abs(ConvertEnMontant(.EncaHT))
         recAffectation.Fields("ENCA_TVA") = ConvertEnMontant(.EncaTVA)
         recAffectation.Fields("ENCA_TTC") = Abs(ConvertEnMontant(.EncaTTC))
         recAffectation.Fields("ENCA_DATE") = .EncaDate
         recAffectation.Fields("ENCA_COMP") = .EncaComptabilise
         recAffectation.Fields("ENCA_OPER_CODE") = .OperCode
         recAffectation.Fields("ENCA_DATE_CREA") = Date
         recAffectation.Fields("ENCA_DATE_MODI") = Date
         recAffectation.Fields("SOCI_CODE") = .societe
         recAffectation.Fields("ENCA_LIBE") = "Affectation de solde automatique de l'échéance."
         recAffectation.Fields("ENCA_COMP_GENE") = .CompteGeneral
         recAffectation.Fields("ENCA_COMP_AUXI") = .CompteAuxiliaire
         recAffectation.Update

         MonAffectation.numeMvtFond = AncienNumeMvtFond
         MonAffectation.TypeMvtFond = AncienTypeMvtFond

     End With
 */
            #endregion
        }

        public VMAffectation GetAffectationFromMvtFond(VMMvt_fond vmMvtFond)
        {
            ServiceMvtFond _serviceMvtFond = new ServiceMvtFond(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                VMAffectation vmAffectation = new VMAffectation();

                //vmAffectation.MVTF_NUME_OPER = newMvtFond.MVTF_NUME_OPER;
                vmAffectation.TALENT_FULL_NAME = vmMvtFond.TALENT_FULL_NAME;
                vmAffectation.CONT_NOM = vmMvtFond.CONT_NOM;
                vmAffectation.PAYEUR_NOM = vmMvtFond.PAYEUR_NOM;
                vmAffectation.AYANT_FULL_NAME = vmMvtFond.AYANT_FULL_NAME;
                vmAffectation.FACT_NUME = ((vmMvtFond.TypeAffectationMono == CST_Factures.STI_FACTURE_COMMISSION) ? vmMvtFond.ECHE_FACO_NUME : vmMvtFond.ECHE_FARE_NUME);
                vmAffectation.ECHE_TALE_MONT = vmMvtFond.ECHE_TALE_MONT;
                vmAffectation.MVTF_MONT = vmMvtFond.MVTF_MONT;
                vmAffectation.ENCA_SIGN = (vmMvtFond.MVTF_MONT < 0) ? "-" : "+";
                vmAffectation.ENCA_SENS = (vmMvtFond.MVTF_SENS == CST_Common.STI_CREDIT) ? CST_Common.STI_DEBIT : CST_Common.STI_CREDIT;
                switch (vmMvtFond.TYPE_REMU_CODE)
                {
                    case CST_Remunerations.STI_SALAIRE:
                        vmAffectation.TYPE_REMU_LIBE = CST_Remunerations.STI_SALAIRE_LIB;
                        break;
                    case CST_Remunerations.STI_REDEVANCE:
                        vmAffectation.TYPE_REMU_LIBE = CST_Remunerations.STI_REDEVANCE_LIB;
                        break;
                    case CST_Remunerations.STI_REDEVANCE_DISQUE:
                        vmAffectation.TYPE_REMU_LIBE = CST_Remunerations.STI_REDEVANCE_DISQUE_LIB;
                        break;
                    case CST_Remunerations.STI_REDEVANCE_MANNEQUIN:
                        vmAffectation.TYPE_REMU_LIBE = CST_Remunerations.STI_REDEVANCE_MANNEQUIN_LIB;
                        break;
                    case CST_Remunerations.STI_PRODUIT_FINANCIER:
                        vmAffectation.TYPE_REMU_LIBE = CST_Remunerations.STI_PRODUIT_FINANCIER_LIB;
                        break;
                    case CST_Remunerations.STI_INDEMNITE:
                        vmAffectation.TYPE_REMU_LIBE = CST_Remunerations.STI_INDEMNITE_LIB;
                        break;
                    case CST_Remunerations.STI_DROIT_AUTEUR:
                        vmAffectation.TYPE_REMU_LIBE = CST_Remunerations.STI_DROIT_AUTEUR_LIB;
                        break;
                }
                // faite coté viewmodelaffectationtalent.Js
                //vmAffectation.txtBrutDeBase.Text = .txtBrutDeBase.Text & " " & TypeRemu
                vmAffectation.TYPE_REMU_CODE = vmMvtFond.TYPE_REMU_CODE;
                vmAffectation.ENCA_BRUT = 0; //voir avec sst item.ECHE_TALE_MONT.GetDecimalValue();
                vmAffectation.ENCA_NET = 0;
                vmAffectation.ENCA_AJT_MONT = 0;
                vmAffectation.ENCA_BRU1_MONT = 0;
                vmAffectation.ENCA_BRU2_MONT = 0;
                vmAffectation.ENCA_BRU3_MONT = 0;

                vmAffectation.ENCA_RET1_MONT = 0;
                vmAffectation.ENCA_RET2_MONT = 0;
                vmAffectation.ENCA_RET3_MONT = 0;
                vmAffectation.ENCA_RET4_MONT = 0;
                vmAffectation.ENCA_RET5_MONT = 0;

                vmAffectation.ENCA_IMP1_MONT = 0;
                vmAffectation.ENCA_IMP2_MONT = 0;

                vmAffectation.ENCA_DIV1_MONT = 0;
                vmAffectation.ENCA_DIV2_MONT = 0;
                vmAffectation.ENCA_DIV3_MONT = 0;
                vmAffectation.ENCA_DIV4_MONT = 0;
                vmAffectation.ENCA_DIV5_MONT = 0;
                vmAffectation.ENCA_DIV6_MONT = 0;
                vmAffectation.ENCA_DIV7_MONT = 0;

                vmAffectation.MVTF_MONT = Math.Abs(vmMvtFond.MVTF_MONT.GetDecimalValue());
                //vmAffectation.ResteMvt = Math.Abs(item.MVTF_MONT.GetDecimalValue());
                vmAffectation.ECHE_LIBE = vmMvtFond.ECHE_LIBE;
                vmAffectation.AFFA_LIBE = vmMvtFond.AFFA_LIBE;
                vmAffectation.HTPaye = 0;
                vmAffectation.soldeHT = (vmMvtFond.TypeAffectationMono == CST_Mouvements.STI_AFFECT_TALENT) ? vmMvtFond.ECHE_TALE_SOLD : vmMvtFond.ECHE_COMM_SOLD;//lblSolde//
                vmAffectation.ENCA_TYPE = (vmMvtFond.TypeAffectationMono == CST_Mouvements.STI_AFFECT_TALENT) ? CST_Factures.STI_FACTURE_TALENT : ((vmMvtFond.TypeAffectationMono == CST_Mouvements.STI_AFFECT_COMM) ? CST_Factures.STI_FACTURE_COMMISSION : CST_Mouvements.STI_AFFECT_OD);
                vmAffectation.AFFA_ID = vmMvtFond.AFFA_ID;
                vmAffectation.ECHE_RANG = vmMvtFond.ECHE_RANG;
                vmAffectation.ECHE_COMM_SOLD = vmMvtFond.ECHE_COMM_SOLD;
                vmAffectation.ECHE_COMM_MONT = vmMvtFond.ECHE_COMM_MONT;
                vmAffectation.ECHE_COMM_TAUX_TVA = vmMvtFond.ECHE_COMM_TAUX_TVA;
                vmAffectation.ECHE_TALE_SOLD = vmMvtFond.ECHE_TALE_SOLD;

                vmAffectation.ENCA_LIBE = "";
                vmAffectation.ENCA_DATE = vmMvtFond.MVTF_DATE_OPER;
                vmAffectation.ENCA_COMP = CST_Common.STI_NON;
                vmAffectation.ENCA_OPER_CODE = CurrentUser.UserLogin;
                vmAffectation.SOCI_CODE = SocieteCode;
                #region
                /*
                        // Prop Affectaion
                        /*
                           With taffectation
                                .CompteGeneral = cService.RecupCompteNonSupprimeParType(tSociete.Code, STI_CCO)

            ' SST  / MCA 12/03/2008
            ' Commentaire VB essentiel pour l'analyse de l'incident
            ' http://nbconseil-helpdesk.com/cockpit/tickets/edit/240
            'tiers payeur ou pas
            If FeuilleAppelante.TierPayeurComm = "" Then
                .CompteAuxiliaire = FeuilleAppelante.CodeContractant
            Else
                .CompteAuxiliaire = FeuilleAppelante.TierPayeurComm
            End If



                            End With                         
                         */
                #endregion
                vmAffectation.ECHE_FACO_TIER_PAYR = vmMvtFond.ECHE_FACO_TIER_PAYR;
                vmAffectation.ENCA_COMP_GENE = (vmAffectation.ENCA_TYPE == "OD") ? null : _serviceCommun.RecupCompteNonSupprimeParType(SocieteCode, CST_Comptes.STI_CCO);
                vmAffectation.ENCA_COMP_AUXI = ((vmAffectation.ECHE_FACO_TIER_PAYR == null) ? vmMvtFond.CONT_ID : vmMvtFond.ECHE_FACO_TIER_PAYR)?.ToString();
                vmAffectation.TYMO_CODE = vmMvtFond.TYMO_CODE;
                vmAffectation.TYCO_CODE = vmMvtFond.TYCO_CODE;
                vmAffectation.MVTF_LIBE_OPE1 = vmMvtFond.MVTF_LIBE_OPE1;
                vmAffectation.MVTF_SOLD = vmMvtFond.MVTF_SOLD;
                vmAffectation.TypeAffectationMono = vmMvtFond.TypeAffectationMono;

                return vmAffectation;

            }
        }
        public VMAffectation CumulRubr(VMAffectation item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = $"select SUM(CASE enca_rubr_ret1_code WHEN '{item.RUBR_CODE}' THEN ENCA_RET1_MONT  ELSE 0 END";
                strSQL += $" + CASE enca_rubr_ret2_code WHEN '{item.RUBR_CODE}' THEN ENCA_RET2_MONT  ELSE 0 END";
                strSQL += $" + CASE enca_rubr_ret3_code WHEN '{item.RUBR_CODE}' THEN ENCA_RET3_MONT  ELSE 0 END";
                strSQL += $" + CASE enca_rubr_ret4_code WHEN '{item.RUBR_CODE}' THEN ENCA_RET4_MONT  ELSE 0 END";
                strSQL += $" + CASE enca_rubr_ret5_code WHEN '{item.RUBR_CODE}' THEN ENCA_RET5_MONT  ELSE 0 END) as SumRETMontant";
                strSQL += " FROM AFFECTATION";
                strSQL += $" WHERE AFFA_ID = {item.AFFA_ID.GetDecimalValue()}";
                strSQL += $" AND SOCI_CODE = '{SocieteCode}'";
                if (item.echeDeb != null && item.echeFin != null)
                {
                    strSQL += $" AND ECHE_RANG >= {item.echeDeb}";
                    strSQL += $"  AND ECHE_RANG <= {item.echeFin}";
                }

                VMAffectation itemResult = _context.Database.SqlQuery<VMAffectation>(strSQL).FirstOrDefault();
                return itemResult;
            }
        }
        /// <summary>
        /// voir avec sst  MAJMontEcheance()
        /// </summary>
        /// <param name="itemAffecta"></param>
        /// <returns></returns>
        public VMAffectation MAJAffectation(EFDbContext _context, VMAffectation itemAffecta, bool supp = true)
        {
            /*Call FeuilleAppelante.cAffectation.MAJAffectation(SoldeMvtf, taffectation, STI_FACT_TALENT, tSociete, txtSigne, Modification, IdAffectation, RangAffectation, TypeRemu, FeuilleAppelante.NatureMvtFond)
                */
            #region voir avec SST
            //voir avec SST
            if (itemAffecta.IsNewAffectation == false && supp)
                itemAffecta = SuppressionAffectation(_context, itemAffecta);

            #endregion
            //Modification de l'échéance
            if (itemAffecta.ENCA_TYPE == CST_Factures.STI_FACTURE_COMMISSION
                || itemAffecta.ENCA_TYPE == CST_Factures.STI_FACTURE_TALENT)
            {
                MAJMontEcheance(_context, itemAffecta);
            }
            #region Mise à jour du MvtDeFond
            /* If TypeAffectation <> "" Then
            If TypeAffectation = STI_FACT_COMMISSION Then
                SoldeMvtf = ConvertEnMontant(ConvertEnMontant(SoldeMvtf) - ConvertEnMontant(.EncaTTC))
            ElseIf TypeAffectation = STI_FACT_TALENT Then
                SoldeMvtf = ConvertEnMontant(ConvertEnMontant(SoldeMvtf) - ConvertEnMontant(.EncaNet))
            Else
                SoldeMvtf = ConvertEnMontant(ConvertEnMontant(SoldeMvtf) - ConvertEnMontant(.EncaTTC))
            End If
        End If
             */
            #endregion
            //Mise à jour du MvtDeFond
            if (itemAffecta.ENCA_TYPE == CST_Common.STI_FACT_TALENT)
            {
                itemAffecta.MVTF_SOLD -= itemAffecta.ENCA_NET.GetDecimalValue();
            }
            else
            {
                itemAffecta.MVTF_SOLD -= itemAffecta.ENCA_TTC.GetDecimalValue();
            }
            #region Mise à jour de de l'affectation
            /*
              If MaSociete.MontantSigne = STI_NON Then
        'Société avec montant non signé
        recAffectation.Fields("ENCA_HT") = Abs(ConvertEnMontant(.EncaHT))
        recAffectation.Fields("ENCA_TVA") = Abs(ConvertEnMontant(.EncaTVA))
        recAffectation.Fields("ENCA_TTC") = Abs(ConvertEnMontant(.EncaTTC))
    Else
        'Société avec montant signé
        If .EncaSens <> .MvtFondSens Then
            'Cas normal
            recAffectation.Fields("ENCA_HT") = ConvertEnMontant(.EncaHT)
            recAffectation.Fields("ENCA_TVA") = ConvertEnMontant(.EncaTVA)
            recAffectation.Fields("ENCA_TTC") = ConvertEnMontant(.EncaTTC)
        Else
            'Cas particulier OD Sens aff  = sens Mvt fond
            If .EncaSigne = "+" Then
                recAffectation.Fields("ENCA_HT") = Abs(ConvertEnMontant(.EncaHT))
                recAffectation.Fields("ENCA_TVA") = Abs(ConvertEnMontant(.EncaTVA))
                recAffectation.Fields("ENCA_TTC") = Abs(ConvertEnMontant(.EncaTTC))
            Else
                recAffectation.Fields("ENCA_HT") = ConvertEnMontant("-" & ConvertEnMontant(.EncaHT))
                recAffectation.Fields("ENCA_TVA") = ConvertEnMontant("-" & ConvertEnMontant(.EncaTVA))
                recAffectation.Fields("ENCA_TTC") = ConvertEnMontant("-" & ConvertEnMontant(.EncaTTC))
            End If
        End If
    End If*/
            #endregion
            if (CurrentSociete.SOCI_MONT_SIGN == CST_Common.STI_NON)
            {
                itemAffecta.ENCA_HT = Math.Abs(itemAffecta.ENCA_HT.GetDecimalValue());
                itemAffecta.ENCA_TVA = Math.Abs(itemAffecta.ENCA_TVA.GetDecimalValue());
                itemAffecta.ENCA_TTC = Math.Abs(itemAffecta.ENCA_TTC.GetDecimalValue());
                itemAffecta.ENCA_BRUT = Math.Abs(itemAffecta.ENCA_BRUT.GetDecimalValue());
                itemAffecta.ENCA_NET = Math.Abs(itemAffecta.ENCA_NET.GetDecimalValue());

            }
            else
            {
                itemAffecta.ENCA_BRUT = itemAffecta.ENCA_BRUT.GetDecimalValue();
                itemAffecta.ENCA_NET = itemAffecta.ENCA_NET.GetDecimalValue();
                //Cas particulier OD Sens aff  = sens Mvt fond
                if (itemAffecta.ENCA_SIGN == "+")
                {
                    itemAffecta.ENCA_HT = Math.Abs(itemAffecta.ENCA_HT.GetDecimalValue());
                    itemAffecta.ENCA_TVA = Math.Abs(itemAffecta.ENCA_TVA.GetDecimalValue());
                    itemAffecta.ENCA_TTC = Math.Abs(itemAffecta.ENCA_TTC.GetDecimalValue());
                }
                else
                {
                    itemAffecta.ENCA_HT = -itemAffecta.ENCA_HT.GetDecimalValue();
                    itemAffecta.ENCA_TVA = -itemAffecta.ENCA_TVA.GetDecimalValue();
                    itemAffecta.ENCA_TTC = -itemAffecta.ENCA_TTC.GetDecimalValue();

                }
            }
            return itemAffecta;
        }
        /// <summary>
        /// voir avec sstS
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="itemAffecta"></param>
        /// <param name="AnneeSupp"> year (ENCA_DATE)</param>
        private void MAJMontEcheance(EFDbContext _context, VMAffectation itemAffecta)
        {
            #region MAJMontEcheance voir avec sst "recEcheance"
            /*
             *Public Function MAJMontEcheance(ByVal NumeAffaire As String, _
                                ByVal RangEche As String, _
                                ByVal Montant As Double, _
                                TypeAffectation As String, TypeRemu As String, Optional bErreur As Boolean, Optional AnneeSupp As String = "") As Boolean

        If recEcheance Is Nothing Then
        strSQL = " SELECT TALE_ID,ECHE_FARE_NUME,ECHE_FACO_NUME,AFFA_ID,ECHE_RANG, " & _
                " ECHE_COMM_CUMU,ECHE_COMM_SOLD,ECHE_COMM_MONT,ECHE_TALE_CUMU,ECHE_TALE_SOLD,ECHE_TALE_MONT,ECHE_TIER_PAYE " & _
                " FROM ECHEANCE WHERE SOCI_CODE = '" & gCodeSociete & "'"

        Set recEcheance = New ADODB.Recordset
        With recEcheance
            'PAD 22102010
               .CursorLocation = adUseClient
               .Properties("Update Criteria").Value = adCriteriaTimeStamp
            'PAD 22102010
            .Open strSQL, cn, adOpenStatic, adLockBatchOptimistic, adCmdText
            Set recEcheance.ActiveConnection = Nothing
        End With
        End If
        With recEcheance
        If StiFindDeuxChamps(recEcheance, "AFFA_ID", NumeAffaire, "ECHE_RANG", RangEche) = True Then
            If TypeAffectation = STI_FACT_COMMISSION Then
                .Fields("ECHE_COMM_CUMU") = ConvertEnMontant(ConvertEnMontant(.Fields("ECHE_COMM_CUMU")) + ConvertEnMontant(Montant))
                .Fields("ECHE_COMM_SOLD") = ConvertEnMontant(ConvertEnMontant(.Fields("ECHE_COMM_SOLD")) - ConvertEnMontant(Montant))
                If .Fields("ECHE_COMM_SOLD") > .Fields("ECHE_COMM_MONT") Then
                  MAJMontEcheance = False
                 End If
                .Update
            Else
                If TypeRemu = STI_DROIT_AUTEUR Or TypeRemu = STI_REDEVANCE Or _
                   TypeRemu = STI_REDEVANCE_DISQUE Or TypeRemu = STI_REDEVANCE_MANNEQUIN Then
                    szEspion = .Fields("AFFA_ID") & "_" & .Fields("ECHE_RANG") & "_" & Date
        '*****************************
        Call CreeIncidentMod("", szEspion)
        '*****************************
                    If TesterNull(.Fields("ECHE_TIER_PAYE"), "") = "" Then
                        Call IncComptTVATalent(.Fields("TALE_ID"), Montant, 0, AnneeSupp)
                    Else
                        Call IncComptTVAAyantDroit(.Fields("ECHE_TIER_PAYE"), Montant, 0)
                    End If
                End If
                .Fields("ECHE_TALE_CUMU") = ConvertEnMontant(ConvertEnMontant(.Fields("ECHE_TALE_CUMU")) + ConvertEnMontant(Montant))
                .Fields("ECHE_TALE_SOLD") = ConvertEnMontant(ConvertEnMontant(.Fields("ECHE_TALE_SOLD")) - ConvertEnMontant(Montant))
                .Update
                If .Fields("ECHE_TALE_SOLD") > .Fields("ECHE_TALE_MONT") Then
                    MAJMontEcheance = False
                End If
            End If
        End With

             */
            #endregion
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            ServiceIncident _serviceIncident = new ServiceIncident(CurrentUser);
            string sqlUpdate = "";
            string szEspion = "";
            string strSQL = " SELECT TALE_ID,ECHE_FARE_NUME,ECHE_FACO_NUME,AFFA_ID,ECHE_RANG, ";
            strSQL += " ECHE_COMM_CUMU,ECHE_COMM_SOLD,ECHE_COMM_MONT,ECHE_TALE_CUMU,ECHE_TALE_SOLD,ECHE_TALE_MONT,ECHE_TIER_PAYE ";
            strSQL += $" FROM ECHEANCE WHERE SOCI_CODE = '{SocieteCode}'";
            strSQL += $" and AFFA_ID = '{itemAffecta.AFFA_ID}'";
            strSQL += $" and ECHE_RANG = {itemAffecta.ECHE_RANG}";
            List<VMEcheance> lstEcheance = _context.Database.SqlQuery<VMEcheance>(strSQL).ToList();
            //voir avec sst 
            VMEcheance firstEche = lstEcheance.FirstOrDefault();
            if (lstEcheance != null)
            {
                if (itemAffecta.ENCA_TYPE == CST_Factures.STI_FACTURE_COMMISSION)
                {
                    firstEche.ECHE_COMM_CUMU = firstEche.ECHE_COMM_CUMU.GetDecimalValue()
                        + itemAffecta.ENCA_HT.GetDecimalValue();

                    firstEche.ECHE_COMM_SOLD = firstEche.ECHE_COMM_SOLD.GetDecimalValue()
                        - itemAffecta.ENCA_HT.GetDecimalValue();

                    //MCA 08/11/2017 : voir avec sst 
                    // _serviceEcheance.SaveEcheance(firstEche);
                    //.update
                    //exception syntaxe incorrecte near '00' : n'accepte pas les virgules
                    string ECHE_COMM_CUMU = firstEche.ECHE_COMM_CUMU.ToSqlValue();
                    string ECHE_COMM_SOLD = firstEche.ECHE_COMM_SOLD.ToSqlValue();
                    string ECHE_RANG = firstEche.ECHE_RANG.ToSqlValue();
                    sqlUpdate = "update echeance ";
                    sqlUpdate += $" set  ECHE_COMM_CUMU= {ECHE_COMM_CUMU} ";
                    sqlUpdate += $" , ECHE_COMM_SOLD= {ECHE_COMM_SOLD} ";
                    sqlUpdate += $" where ECHE_RANG = {ECHE_RANG} ";
                    sqlUpdate += $" and AFFA_ID = {firstEche.AFFA_ID} ";
                    sqlUpdate += $" and SOCI_CODE = '{SocieteCode}' ";
                }
                else
                {
                    if (itemAffecta.TYPE_REMU_CODE == CST_Remunerations.STI_DROIT_AUTEUR
                        || itemAffecta.TYPE_REMU_CODE == CST_Remunerations.STI_REDEVANCE
                        || itemAffecta.TYPE_REMU_CODE == CST_Remunerations.STI_REDEVANCE_DISQUE
                        || itemAffecta.TYPE_REMU_CODE == CST_Remunerations.STI_REDEVANCE_MANNEQUIN)

                        //    szEspion = firstEche.AFFA_ID + "_" + firstEche.ECHE_RANG + "_" + DateTime.Now;
                        //_serviceIncident.CreeIncidentMod(_context, "", szEspion);
                        if (firstEche.ECHE_TIER_PAYE == null)
                        {
                            IncComptTVATalent(_context, firstEche.TALE_ID, itemAffecta.ENCA_BRUT, 0, itemAffecta.ENCA_DATE.Year().GetNullableIntValue());
                        }
                        else
                        {
                            IncComptTVAAyantDroit(_context, firstEche.ECHE_TIER_PAYE, itemAffecta.ENCA_BRUT, 0);
                        }
                    firstEche.ECHE_TALE_CUMU = firstEche.ECHE_TALE_CUMU.GetDecimalValue()
                        + itemAffecta.ENCA_BRUT.GetDecimalValue();
                    firstEche.ECHE_TALE_SOLD = firstEche.ECHE_TALE_SOLD
                        - itemAffecta.ENCA_BRUT.GetDecimalValue();

                    //exception syntaxe incorrecte near '00' : n'accepte pas les virgules
                    string ECHE_TALE_CUMU = firstEche.ECHE_TALE_CUMU.ToSqlValue();
                    string ECHE_TALE_SOLD = firstEche.ECHE_TALE_SOLD.ToSqlValue();
                    string ECHE_RANG = firstEche.ECHE_RANG.ToSqlValue();
                    sqlUpdate = "update echeance ";
                    sqlUpdate += $" set  ECHE_TALE_CUMU= {ECHE_TALE_CUMU} ";
                    sqlUpdate += $" , ECHE_TALE_SOLD= {ECHE_TALE_SOLD} ";
                    sqlUpdate += $" where ECHE_RANG = {ECHE_RANG} ";
                    sqlUpdate += $" and AFFA_ID = {firstEche.AFFA_ID} ";
                    sqlUpdate += $" and SOCI_CODE = '{SocieteCode}' ";
                }
                _context.Database.ExecuteSqlCommand(sqlUpdate);
            }
        }
        public VMAffectation SuppressionAffectation(EFDbContext _context, VMAffectation item)
        {
            //extraire l'affectation avec les valeur non modifié
            Affectation itemAffectation = _context.Affectation.FirstOrDefault(a => a.ENCA_ID == item.ENCA_ID);
            decimal MontantHT = Math.Abs(itemAffectation.ENCA_HT.GetDecimalValue());
            decimal MontantTTC = Math.Abs(itemAffectation.ENCA_TTC.GetDecimalValue());
            decimal MontantNet = Math.Abs(itemAffectation.ENCA_NET.GetDecimalValue());
            decimal MontantBrut = Math.Abs(itemAffectation.ENCA_BRUT.GetDecimalValue());

            if (CurrentSociete.SOCI_MONT_SIGN == CST_Common.STI_NON)
            {
                if (item.ENCA_SENS == CST_Common.STI_DEBIT)
                {
                    MontantTTC = -MontantTTC;
                    MontantNet = -MontantNet;
                }
                else
                {
                    MontantHT = -MontantHT;
                    MontantTTC = -MontantTTC;
                    MontantNet = -MontantNet;
                    MontantBrut = -MontantBrut;

                }
                if (item.ENCA_SENS == item.MVTF_SENS)
                {
                    MontantHT = -MontantHT;
                    MontantTTC = -MontantTTC;
                    MontantNet = -MontantNet;
                    MontantBrut = -MontantBrut;
                }
            }
            else
            {
                if (item.ENCA_SIGN != "-")
                {
                    MontantHT = -MontantHT;
                    MontantTTC = -MontantTTC;
                    MontantNet = -MontantNet;
                    MontantBrut = -MontantBrut;
                }

                if (item.ENCA_SENS == item.MVTF_SENS)
                {
                    MontantHT = -MontantHT;
                    MontantTTC = -MontantTTC;
                    MontantNet = -MontantNet;
                    MontantBrut = -MontantBrut;
                }
            }
            //MCA : affectationAuxiliare : pour pouvoir passer l' affecation
            // dans MAJMontEcheance: just c'est un^porteur de donnée
            // car il ne faut pas modifier "item"
            VMAffectation affectationAuxiliare = new VMAffectation
            {
                AFFA_ID = itemAffectation.AFFA_ID,
                ECHE_RANG = itemAffectation.ECHE_RANG,
                ENCA_TYPE = itemAffectation.ENCA_TYPE,
                ENCA_HT = MontantHT,
                TYPE_REMU_CODE = item.TYPE_REMU_CODE,
                ENCA_BRUT = MontantBrut,
                ENCA_DATE = itemAffectation.ENCA_DATE

            };
            //'Modification de l'échéance
            if (item.ENCA_TYPE == CST_Common.STI_FACT_COMMISSION
                || item.ENCA_TYPE == CST_Common.STI_FACT_TALENT)
                MAJMontEcheance(_context, affectationAuxiliare);
            if (item.ENCA_TYPE == CST_Common.STI_FACT_TALENT)
            {
                item.MVTF_SOLD = item.MVTF_SOLD.GetDecimalValue() - MontantNet.GetDecimalValue();
            }
            else
            {
                item.MVTF_SOLD = item.MVTF_SOLD.GetDecimalValue() - MontantTTC.GetDecimalValue();
            }

            StringBuilder deleteStr = new StringBuilder();

            deleteStr.AppendLine(" delete from Affectation ");
            deleteStr.AppendLine($" where ENCA_ID = {item.ENCA_ID}  ");
            _context.Database.ExecuteSqlCommand(deleteStr.ToString());
            return item;

        }
        private void IncComptTVAAyantDroit(EFDbContext _context, decimal? id, decimal? strTVA_N, int strTVA_N1)
        {
            ServiceAyantDroit _serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
            _serviceAyantDroit.IncComptTVA(_context, id, strTVA_N, strTVA_N1);
        }

        private void IncComptTVATalent(EFDbContext _context, decimal? id, decimal? strTVA_N, int strTVA_N1, int? anneeSupp = null)
        {
            ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
            _serviceTalent.IncComptTVA(_context, id, strTVA_N, strTVA_N1, anneeSupp);
        }

        /// <summary>
        /// voir avec sst
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="mVTF_NUME_OPER"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public List<VMAffectation> ListeAffectation(decimal MvtNumOper, string typeMvt, string natureMvt = null)
        {
            StringBuilder srtSQL = new StringBuilder();
            using (EFDbContext _context = new EFDbContext())
            {
                srtSQL.AppendLine(" SELECT Compte_Utilisable.COUT_LIBE,Compte_Utilisable.TYCO_CODE ,Mvt_fond.MVTF_NATU,ECHE_TALE_SOLD, ECHE_COMM_SOLD,ECHE_TALE_MONT,TYPE_REMU_CODE,affaire.AFFA_LIBE, ECHE.ECHE_LIBE, ");
                srtSQL.AppendLine(" MVTF_MONT, ECHE_COMM_MONT, ECHE_COMM_TAUX_TVA, ECHE_FACO_TIER_PAYR, ");
                srtSQL.AppendLine(" ECHE_TIER_PAYE, AYAN_NOM + ' ' + AYAN_PREN AS AYANT_FULL_NAME, ECHE_TIER_PAYR, PAYEUR.CONT_NOM AS PAYEUR_NOM ");
                srtSQL.AppendLine(" ,MVTF_SOLD ");
                srtSQL.AppendLine(" ,ENCA_ID , ENCA_TYPE, AFFECTATION.AFFA_ID,AFFECTATION.ECHE_RANG,");
                srtSQL.AppendLine($" ENCA_SENS,CASE ENCA_TYPE WHEN '{CST_Common.STI_FACT_COMMISSION}' THEN ENCA_TTC");
                srtSQL.AppendLine($"  WHEN '{CST_Common.STI_FACT_TALENT}' THEN ENCA_NET");
                srtSQL.AppendLine(" ELSE ENCA_TTC END as Mont,");
                srtSQL.AppendLine(" FACT_NUME,AFFECTATION.MVTF_NUME_OPER,AFFECTATION.TYMO_CODE,ENCA_HT,ENCA_TVA,  ");
                srtSQL.AppendLine(" ENCA_LIBE,ENCA_DATE,ENCA_COMP,ENCA_OPER_CODE,ENCA_DATE_CREA,ENCA_DATE_MODI,AFFECTATION.*");
                srtSQL.AppendLine(" ,CONTRACTANT.CONT_NOM as CONT_NOM ,  ");
                srtSQL.AppendLine(" TALENT.TALE_PSEU_NOM + ' ' + TALENT.TALE_PSEU_PREN AS TALENT_FULL_NAME ");
                srtSQL.AppendLine(" FROM AFFECTATION");
                srtSQL.AppendLine(" LEFT JOIN ECHEANCE ECHE ON ECHE.ECHE_RANG = AFFECTATION.ECHE_RANG ");
                srtSQL.AppendLine(" AND ECHE.AFFA_ID = AFFECTATION.AFFA_ID and  ECHE.SOCI_CODE= AFFECTATION.SOCI_CODE");
                srtSQL.AppendLine(" LEFT JOIN affaire ON affaire.AFFA_ID = AFFECTATION.AFFA_ID and  affaire.SOCI_CODE= AFFECTATION.SOCI_CODE");
                srtSQL.AppendLine(" LEFT JOIN Mvt_fond ON Mvt_fond.MVTF_NUME_OPER = AFFECTATION.MVTF_NUME_OPER ");
                srtSQL.AppendLine(" and Mvt_fond.SOCI_CODE = AFFECTATION.SOCI_CODE and Mvt_fond.TYMO_CODE = AFFECTATION.TYMO_CODE ");

                srtSQL.AppendLine(" LEFT JOIN CONTRACTANT as PAYEUR ON ECHE.ECHE_TIER_PAYR = PAYEUR.CONT_ID ");
                srtSQL.AppendLine(" LEFT JOIN CONTRACTANT  ON ECHE.CONT_ID = CONTRACTANT.CONT_ID  ");
                srtSQL.AppendLine(" LEFT JOIN TALENT ON ECHE.TALE_ID = TALENT.TALE_ID and  ECHE.SOCI_CODE = TALENT.SOCI_CODE  ");
                srtSQL.AppendLine(" LEFT JOIN AYANT_DROIT ON ECHE.ECHE_TIER_PAYE = AYANT_DROIT.AYAN_ID ");
                srtSQL.AppendLine(" and AYANT_DROIT.SOCI_CODE = AFFECTATION.SOCI_CODE ");
                srtSQL.AppendLine(" LEFT JOIN Compte_Utilisable ON Compte_Utilisable.COUT_GENE = AFFECTATION.ENCA_COMP_GENE and  Compte_Utilisable.SOCI_CODE = AFFECTATION.SOCI_CODE ");

                srtSQL.AppendLine($"  WHERE AFFECTATION.MVTF_NUME_OPER = {MvtNumOper}");
                srtSQL.AppendLine($"  AND  AFFECTATION.SOCI_CODE = '{SocieteCode}'");
                srtSQL.AppendLine($"  AND AFFECTATION.TYMO_CODE = '{typeMvt}'");
                if (string.IsNullOrEmpty(natureMvt) == false)
                {
                    srtSQL.AppendLine($"  AND Mvt_fond.MVTF_NATU = '{natureMvt}'");
                }
                string sqlDb = $"{srtSQL.ToString()} ";
                List<VMAffectation> lstAffectation = _context.Database.SqlQuery<VMAffectation>(sqlDb).ToList();
                return lstAffectation;
            }
        }

        public VMRubrique GetRubrique(string code)
        {
            //tester que pour les ajustement
            using (EFDbContext _context = new EFDbContext())
            {
                VMRubrique viewModelRubri;
                List<Rubrique> lstModel = _context?.Rubrique.ToList();
                viewModelRubri = _mappingContext.GetListViewModel<Rubrique, VMRubrique>(lstModel).FirstOrDefault(c => c.RUBR_CODE == code);

                return viewModelRubri;
            }
        }
        public VMAffectation InitialiserRubriqueCode(VMAffectation item)
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMRubriques_Modele> lstItem = RubriqueModele(item.ENCA_MODL_CODE);

                // SST & YTR : 17/01/2019
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/701
                if (item.ENCA_DATE.HasValue && item.ENCA_DATE.Value.Year >= 2019)
                {
                    if (item.ENCA_MODL_CODE == "SAL")
                    {
                        lstItem = lstItem.Where(r => r.RUBR_CODE != "RAS").ToList();
                    }
                    else
                    {
                        lstItem = lstItem.Where(r => r.RUBR_CODE != "PAS").ToList();
                    }
                }
                //NBA : 04/03/2019
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/738
                else
                {
                    if (item.ENCA_MODL_CODE == "SAL")
                    {
                        lstItem = lstItem.Where(r => r.RUBR_CODE != "PAS").ToList();
                    }
                    
                }

                string modelCode = null;
                //int iAJT = 1;
                int iBRT = 1;
                int iIMP = 1;
                int iNET = 1;
                int iRET = 1;

                int maxRet = lstItem.Count(r => r.CLAS_CODE == "RET");
                //NBA fiche 707 le 04/02/2018
                if (item.ENCA_MODL_CODE == "DAF")
                {
                    VMRubriques_Modele itemRubriqueCFP = new VMRubriques_Modele();
                    itemRubriqueCFP.CLAS_CODE = "RET";
                    itemRubriqueCFP.MODL_CODE = "DAF";
                    itemRubriqueCFP.RUBR_CODE = "CFP";
                    itemRubriqueCFP.TYPE_REMU_CODE = "DA";
                    if (maxRet < 5)
                    {
                        lstItem.Add(itemRubriqueCFP);
                        maxRet = lstItem.Count(r => r.CLAS_CODE == "RET");
                    }
                }


                foreach (VMRubriques_Modele itemRubrique in lstItem)
                {
                    switch (itemRubrique.CLAS_CODE)
                    {
                        case "AJT":
                            item.ENCA_RUBR_AJT_CODE = itemRubrique.RUBR_CODE;
                            break;
                        case "BRT":
                            item.GetType().GetProperty($"ENCA_RUBR_BRU{iBRT}_CODE").SetValue(item, itemRubrique.RUBR_CODE);
                            iBRT++;
                            break;
                        case "IMP":
                            //item.ENCA_RUBR_IMP1_CODE
                            item.GetType().GetProperty($"ENCA_RUBR_IMP{iIMP}_CODE").SetValue(item, itemRubrique.RUBR_CODE);
                            iIMP++;
                            break;
                        case "NET":
                            //item.ENCA_RUBR_DIV1_CODE
                            item.GetType().GetProperty($"ENCA_RUBR_DIV{iNET}_CODE").SetValue(item, itemRubrique.RUBR_CODE);
                            iNET++;
                            break;
                        case "RET":
                            // recuperer le model_Code du 1er ret
                            if (iRET == 1)
                                modelCode = item.ENCA_MODL_CODE;
                            //item.ENCA_RUBR_RET1_CODE
                            if (iRET < maxRet)
                            {
                                item.GetType().GetProperty($"ENCA_RUBR_RET{iRET}_CODE").SetValue(item, itemRubrique.RUBR_CODE);
                            }
                            else
                            {
                                if (modelCode == "DAF" && iRET <= 5)
                                {
                                    item.GetType().GetProperty($"ENCA_RUBR_RET{iRET}_CODE").SetValue(item, "CFP");
                                }
                                else if (iRET <= 5)
                                {
                                    item.GetType().GetProperty($"ENCA_RUBR_RET{iRET}_CODE").SetValue(item, itemRubrique.RUBR_CODE);
                                }
                            }

                            iRET++;
                            break;
                    }

                }


            }
            return item;
        }

        private List<VMRubriques_Modele> RubriqueModele(string modeleCode)
        {
            string szSQL = " SELECT RUBRIQUE.CLAS_CODE,* FROM RUBRIQUES_MODELE ";
            szSQL += " LEFT JOIN RUBRIQUE ON RUBRIQUE.RUBR_CODE = RUBRIQUES_MODELE.RUBR_CODE ";
            szSQL += $" WHERE MODL_CODE = '{modeleCode}' ORDER BY RUBRIQUE.CLAS_CODE,RUBRIQUE.RUBR_CODE ";
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMRubriques_Modele> lstRubriqueModele = _context.Database.SqlQuery<VMRubriques_Modele>(szSQL).ToList();
                return lstRubriqueModele;
            }
        }
    }

}
