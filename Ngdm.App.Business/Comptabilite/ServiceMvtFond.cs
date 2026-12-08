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
using Ngdm.App.Business.Identifications;
using Ngdm.App.Tools;
using Ngdm.App.Business.AutresObjets;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Talents;

namespace Ngdm.App.Business.Comptabilite
{
    public class ServiceMvtFond : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        MappingContext<AutoMapperComptaConfig> _mappingContext = null;

        public ServiceMvtFond(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperComptaConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
        }

        public List<VMMvt_fond> Liste(VMSearchCritere critere, bool blNonAffectes = false)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMMvt_fond> listViewModel = new List<VMMvt_fond>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder("where 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();
                strSQLSelect.AppendLine(" SELECT MVTF_LIBELLE_IMPORT ,TYMO_CODE, MVTF_NUME_OPER ,MVTF_DATE_OPER, ");
                strSQLSelect.AppendLine(" MVTF_NATU,MVTF_MONT, MVTF_LIBE_OPE2, MVTF_NUME_PIEC, MVTF_COMP_BANQ, MVTF_NOM_BANQ, ");
                strSQLSelect.AppendLine(" MVTF_VILL_BANQ, MVTF_PLAC_BANQ, MVTF_REFE_TIRE, MVTF_NUME_CHQ,MVTF_DATE_CHQ,");
                strSQLSelect.AppendLine(" MVTF_ETAT_CPTA,MVTF_ETAT_CPTA_DATE,MVTF_ETAT_REMI,");
                strSQLSelect.AppendLine(" MVTF_ETAT_REVE, MVTF_ETAT_REVE_DATE,MVTF_SENS, MVTF_CHA, MVTF_AUXI,JNAL_CODE,");
                strSQLSelect.AppendLine(" Mvt_fond.COUT_GENE,Mvt_fond.SOCI_CODE, MVTF_OPER_CODE,MVTF_DATE_CREA, MVTF_DATE_MODI,COMP_CODE,");
                strSQLSelect.AppendLine(" MVTF_ETAT_IMPR, MVTF_ETAT_IMPR_DATE, ");
                strSQLSelect.AppendLine(" MVTF_ETAT_REMI_DATE,MVTF_LIBE_OPE1, ");
                strSQLSelect.AppendLine(" MVTF_SOLD,MVTF_REV_SENS,MVTF_REV_COUT_GENE,MVTF_REV_AUXI,MVTF_REV_COMM,MVTF_REV_MODE_REGL,");
                strSQLSelect.AppendLine(" MVTF_REV_NUME_CHQ,MVTF_REV_RIB,MVTF_REV_VIRT,MVTF_REV_SIG1,MVTF_REV_SIG2,MVTF_REV_DATE_VALE,MVTF_ODA,");
                strSQLSelect.AppendLine(" MVTF_REMI_CHQ,MVTF_REV_NOM_BANQ,MVTF_NUME_BORD,MVTF_TS, MVTF_REV_IBAN, MVTF_REV_BIC ");
                strSQLSelect.AppendLine(" , Compte_Utilisable.COUT_LIBE, Compte_Utilisable.COUT_BANC_NOM,Compte_Utilisable.TYCO_CODE ");
                strSQLSelect.AppendLine(" , Compte_Utilisable.COUT_BANC_RIB ");
                strSQLSelect.AppendLine(" , CASE WHEN MVTF_NATU = 'N' THEN 'Normale' Else 'Annulation' END as MVTF_NATU_LIBE ");
                strSQLSelect.AppendLine(" ,MVTF_IMPORTED ");
                strSQLFrom.AppendLine(" FROM Mvt_fond ");
                strSQLFrom.AppendLine(" LEFT JOIN Compte_Utilisable ON Mvt_fond.COUT_GENE = Compte_Utilisable.COUT_GENE and Compte_Utilisable.SOCI_CODE = Mvt_fond.SOCI_CODE");
                if (string.IsNullOrEmpty(critere.CritereType) == false)
                {
                    // Type de compteur
                    strSQLWhere.AppendLine($" AND Mvt_fond.TYMO_CODE  = '{critere.CritereType}' ");
                }
                if (string.IsNullOrEmpty(critere.CritereFiltre) == false)
                {
                    #region selon filtre
                    /*
                         Select Case cbFiltre.ListIndex
            Case 0 ' standard
                lgSelectionFiltre = cbFiltre.ListIndex
                strFiltre = "debut=01/" & Month(Date) & "/" & Year(Date) & ";fin=" & Date
                Call ChargeListeMvtf
            Case 1 ' jour
                lgSelectionFiltre = cbFiltre.ListIndex
                strFiltre = "debut=" & Date & ";fin=" & Date
                Call ChargeListeMvtf
            Case 2 ' période
                VOIR 
            Case 3 ' annulation
                lgSelectionFiltre = cbFiltre.ListIndex
                strFiltre = "nature=" & STI_NATURE_DEC
                Call ChargeListeMvtf
            Case 4 ' non imprimés
                lgSelectionFiltre = cbFiltre.ListIndex
                strFiltre = "imprime=" & STI_NON
                Call ChargeListeMvtf
            Case 4 ' non comptabilisé
                lgSelectionFiltre = cbFiltre.ListIndex
                strFiltre = "comptabilise=" & STI_NON
                Call ChargeListeMvtf
        End Select

                test sur order by (MVTF_DATE_CHQ,MVTF_ETAT_CPTA_DATE,MVTF_ETAT_REMI_DATE,MVTF_ETAT_REVE_DATE,MVTF_DATE_CREA,MVTF_DATE_MODI,MVTF_ETAT_IMPR_DATE )
    
                 */
                    #endregion
                    DateTime today = DateTime.Today;
                    DateTime debut = new DateTime(today.Year, today.Month, 01);
                    switch (critere.CritereFiltre)
                    {

                        case CST_Mouvements.STI_MVT_FILTRE_STD:
                            strSQLWhere.AppendLine($" AND MVTF_DATE_OPER >= '{debut.ToSqlDate()}' ");

                            strSQLWhere.AppendLine($" AND MVTF_DATE_OPER <= '{today.ToSqlDate()}' ");
                            break;
                        case CST_Mouvements.STI_MVT_FILTRE_JOUR:
                            strSQLWhere.AppendLine($" AND YEAR(MVTF_DATE_OPER)  = {today.Year} ");
                            strSQLWhere.AppendLine($" AND MONTH(MVTF_DATE_OPER)  = {today.Month} ");
                            strSQLWhere.AppendLine($" AND DAY(MVTF_DATE_OPER)  = {today.Day} ");
                            break;
                        case CST_Mouvements.STI_MVT_FILTRE_ANNUL:
                            strSQLWhere.AppendLine($" AND MVTF_NATU ='{CST_Mouvements.STI_NATURE_DEC}' ");
                            break;
                        case CST_Mouvements.STI_MVT_FILTRE_NON_IMP:
                            strSQLWhere.AppendLine($" AND MVTF_ETAT_IMPR ='{CST_Common.STI_NON}' ");
                            break;
                        case CST_Mouvements.STI_MVT_FILTRE_NON_COMP:
                            strSQLWhere.AppendLine($" AND MVTF_ETAT_CPTA ='{CST_Common.STI_NON}' ");
                            break;
                        case CST_Mouvements.STI_MVT_FILTRE_Importes:
                            strSQLWhere.AppendLine($" AND MVTF_IMPORTED = 1 ");
                            break;
                        case CST_Mouvements.STI_MVT_FILTRE_Importes_Du_Jour:
                            strSQLWhere.AppendLine($" AND MVTF_IMPORTED = 1 ");
                            strSQLWhere.AppendLine($" AND YEAR(MVTF_DATE_CREA)  = {today.Year} ");
                            strSQLWhere.AppendLine($" AND MONTH(MVTF_DATE_CREA)  = {today.Month} ");
                            strSQLWhere.AppendLine($" AND DAY(MVTF_DATE_CREA)  = {today.Day} ");
                            break;
                        case CST_Mouvements.STI_MVT_FILTRE_EN_ATTENTE:
                            strSQLWhere.AppendLine($" AND MVTF_EN_ATTENTE = 1 ");
                            break;
                    }
                }
                switch (critere.ListMode)
                {
                    //case EnumListMode.MvvmSelector_MvtFondCHA:
                    //    strSQLWhere.AppendLine($" AND Mvt_fond.TYMO_CODE  = '{critere.CritereType}' ");
                    //    break;
                    //case EnumListMode.ListModeMvtFond:
                    case EnumListMode.ListModeContractant:
                    case EnumListMode.ListModeTalent:
                    case EnumListMode.ListModeOeuvre:
                    case EnumListMode.ListModeAffaire:
                    case EnumListMode.ListModeBordereau:
                        break;
                    case EnumListMode.MvvmSelector_MvtFondCHV:
                    case EnumListMode.MvvmSelector_MvtFondCHA:
                        if (string.IsNullOrEmpty(critere.CritereSelection) == false)
                            strSQLWhere.AppendLine($" {critere.CritereSelection} ");
                        break;

                }
                if (blNonAffectes)
                {
                    #region code vb
                    /*
                 strSQL = strSQL & " AND  mvtf_nume_oper not in " _
        & " (SELECT MVTF_CHA FROM mvt_fond where MVTF_CHA is not null and TYMO_CODE='" & STI_ODA _
        & "' and soci_code='" & strSociete & " ')"    
                 */
                    #endregion

                    strSQLWhere.AppendLine(" AND MVTF_NUME_OPER not in ");
                    strSQLWhere.AppendLine($" (SELECT MVTF_CHA FROM Mvt_fond where MVTF_CHA is not null and TYMO_CODE='{CST_Mouvements.STI_ODA}' ");
                    strSQLWhere.AppendLine($" AND Mvt_fond.SOCI_CODE='{SocieteCode}' ) ");

                }
                strSQLWhere.AppendLine($" AND Mvt_fond.SOCI_CODE='{SocieteCode}'");
                strSQLSort.AppendLine(" ORDER BY MVTF_NUME_OPER, MVTF_DATE_OPER ASC");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMMvt_fond>(sqlDb).ToList();

                return listViewModel;
            }
        }

        public int InclureMvtf(VMMvt_fond item)
        {
            ServiceRemiseDeCheques _serviceRemiseDeCheques = new ServiceRemiseDeCheques(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                strSQL = $" UPDATE Mvt_Fond set MVTF_NUME_BORD = {item.MVTF_NUME_BORD}"
               + $" WHERE MVTF_NUME_OPER={item.MVTF_NUME_OPER} AND TYMO_CODE='{item.TYMO_CODE}'"
               + $" AND SOCI_CODE='{SocieteCode}'";
                int nbUpdate = _context.Database.ExecuteSqlCommand(strSQL);
                return nbUpdate;
            }
        }

        public int InclureTousMVTF(VMBordereau item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                strSQL = $" UPDATE Mvt_Fond set MVTF_NUME_BORD={item.BORD_ID} "
               + $"  WHERE (TYMO_CODE='{ CST_Mouvements.STI_CHA}' OR TYMO_CODE='{CST_Mouvements.STI_CHV}') "
               + $"  AND SOCI_CODE='{SocieteCode}'";


                strSQL += $" AND ( Mvt_Fond.MVTF_ETAT_CPTA like '{CST_Common.STI_NON}' ) ";
                strSQL += $" AND ( Mvt_Fond.MVTF_NUME_BORD IS NULL ) ";
                strSQL += $" AND ( Mvt_Fond.MVTF_DATE_OPER <= {item.BORD_DATE.ToSqlValue()} ) ";
                strSQL += $" AND ( Mvt_Fond.MVTF_NATU = '{CST_Mouvements.STI_NATURE_ENC}' ) ";
                strSQL += $" AND ( Mvt_Fond.COUT_GENE = {item.BORD_BANQ} ) ";
                //strSQL += $"AND ( Mvt_Fond.MVTF_PLAC_BANQ = '{item.BORD_PLAC}' ) ";
                strSQL += $"AND ( Mvt_Fond.MVTF_REMI_CHQ = '{CST_Common.STI_NON}' ) ";

                //string strRecherche = FiltreMvtf("comptabilise=N;bordereau=Null;fin=" & DateSelection & _
                //";nature=" & STI_NATURE_ENC & ";compte=" & Compte & ";place=" & Place & ";nonremettable=" & STI_NON & "");

                int nbUpdate = _context.Database.ExecuteSqlCommand(strSQL);
                return nbUpdate;
            }
        }

        public int ExclureMvtf(VMMvt_fond item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "";
                strSQL = "UPDATE Mvt_Fond set MVTF_NUME_BORD=Null"
               + $" WHERE MVTF_NUME_OPER={item.MVTF_NUME_OPER} AND TYMO_CODE='{item.TYMO_CODE}'"
               + $" AND SOCI_CODE='{SocieteCode}'";
                int nbUpdate = _context.Database.ExecuteSqlCommand(strSQL);
                return nbUpdate;
            }
        }

        public List<VMMvt_fond> ListeDetailBordereaux(VMSearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMMvt_fond> listViewModel = new List<VMMvt_fond>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder("where 1=1 ");
                StringBuilder strSQLSort = new StringBuilder();

                // strRecherche = FiltreMvtf(strFiltre)
                strSQLSelect.AppendLine(" SELECT TYMO_CODE, MVTF_NUME_OPER, MVTF_MONT, MVTF_NUME_CHQ, MVTF_NOM_BANQ,");
                strSQLSelect.AppendLine(" MVTF_VILL_BANQ, MVTF_REFE_TIRE");
                strSQLFrom.AppendLine(" FROM Mvt_Fond ");
                if (critere.CritereItemId != null)
                {
                    strSQLWhere.AppendLine($" AND Mvt_Fond.MVTF_NUME_BORD ='{critere.CritereItemId}' ");
                }
                else
                {
                    strSQLWhere.AppendLine($" AND Mvt_Fond.MVTF_NUME_BORD IS NULL ");
                }
                strSQLWhere.AppendLine($"  AND SOCI_CODE='{SocieteCode}' ");
                strSQLSort.AppendLine(" ORDER BY TYMO_CODE ASC");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMMvt_fond>(sqlDb).ToList();

                return listViewModel;
            }
        }

        public VMMvt_fond SetAuxiliaireInfo(VMMvt_fond item, string revAuxi)
        {
            ServiceAyantDroit _serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
            ServiceContractant _serviceContractant = new ServiceContractant(CurrentUser);
            ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
            string nomAuxi = "";
            switch (item.TYCO_CODE)
            {
                //ayan droit 
                case CST_Comptes.STI_CCA:
                    VMAyant_droit vmAyanDroit = _serviceAyantDroit.GetAyantDroit(revAuxi.GetDecimalValue());
                    item.nomAuxiliare = vmAyanDroit.AYANT_FULL_NAME;
                    item.MVTF_REV_IBAN = vmAyanDroit.AYAN_BANC_IBAN;
                    item.MVTF_REV_NOM_BANQ = vmAyanDroit.AYAN_BANC_NOM;

                    item.consign = vmAyanDroit.AYAN_CONS;

                    break;
                //contractant
                case CST_Comptes.STI_CCO:
                    item.nomAuxiliare = _serviceContractant.GetContractant(revAuxi.GetDecimalValue(), loadExtraData: false).CONT_NOM;
                    item.consign = null;
                    break;
                //talent
                case CST_Comptes.STI_CTA:
                    VMTalent vmTalent = _serviceTalent.GetTalent(revAuxi.GetDecimalValue());
                    item.nomAuxiliare = vmTalent.TalentFullName;
                    item.MVTF_REV_IBAN = vmTalent.TALE_BANC_IBAN;
                    item.MVTF_REV_NOM_BANQ = vmTalent.TALE_BANC_NOM;
                    item.consign = vmTalent.TALE_CONS;
                    break;
            }
            return item;
        }

        public List<VMDataRule> ControleSaisieAvecForcage(VMMvt_fond item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();

            using (EFDbContext _context = new EFDbContext())
            {
                VMItemDeleted itemDeleted = null;
                switch (item.TYMO_CODE)
                {
                    case "CHA":
                    case "CHV":
                    case "VIR":
                    case "ODA":
                    case "REV":
                    case "ODD":
                        itemDeleted = _serviceTabRef.TestSuppressionLogique<VMCompte_utilisable>(item.COUT_GENE);
                        if (itemDeleted.IsDeleted)
                        {
                            modelStateErrorList.Add(new VMDataRule($"Le comptable sélectionné est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                        }
                        break;
                }

            }
            return modelStateErrorList;
        }

        public List<VMDataRule> ControleSuppression(VMMvt_fond item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();

            using (EFDbContext _context = new EFDbContext())
            {
                if (EtatRemis(item))
                {
                    modelStateErrorList.Add(new VMDataRule($"Ce mouvement de fonds n'est pas supprimable car il est inclus dans la remise de chèque n° {item.MVTF_NUME_BORD}"));
                }
                else if (item.TYMO_CODE == CST_Mouvements.STI_CHA && EstLettres(item))
                {


                    modelStateErrorList.Add(new VMDataRule("Ce mouvement de fond est déjà lettré !"));
                }
                else
                {
                    /*        SensMvtFond = MvtfEnCours.Sens   */
                    if (EtatComptabilise(item))
                    {
                        modelStateErrorList.Add(new VMDataRule("Ce mouvement ne peut pas être supprimé car il a été comptabilisé !"));

                    }
                }
                return modelStateErrorList;
            }
        }

        private bool EtatComptabilise(VMMvt_fond item)
        {
            #region  EtatComptabilise
            /*
            SePlacerDansMVTF Id
    If recMvtfs!MVTF_ETAT_CPTA = STI_OUI Then EtatComptabilise = True Else EtatComptabilise = False
 */
            #endregion

            // SST:12/03/2020
            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/833

            if (string.IsNullOrEmpty(item.TYMO_CODE))
                return false;

            if (item.TYMO_CODE == CST_Mouvements.STI_VDC)
                return false;

            if (item.TYMO_CODE == CST_Mouvements.STI_CNE)
                return false;

            if (item.MVTF_ETAT_CPTA == CST_Common.STI_NON)
                return false;

            return true;    
        }

        private bool EstLettres(VMMvt_fond item)
        {
            #region EstLettres
            /*
             Dim szSQL As String
    Dim recLettrage As New ADODB.Recordset
    
    On Error GoTo Gestion_Err
    
    szSQL = "SELECT MVTF_ODA FROM Mvt_Fond WHERE MVTF_NUME_OPER=" & Id _
            & " AND TYMO_CODE='" & STI_CHA & "' AND SOCI_CODE='" & gCodeSociete & "'"
    
    With recLettrage
        .Open szSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
        If .RecordCount > 0 Then
            .MoveFirst
            If IsNumeric(.Fields("MVTF_ODA")) Then EstLettree = True Else EstLettree = False
        Else
            EstLettree = False
        End If
    End With */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = $"SELECT MVTF_ODA FROM Mvt_Fond WHERE MVTF_NUME_OPER= {item.MVTF_NUME_OPER} AND TYMO_CODE='{CST_Mouvements.STI_CHA}' AND SOCI_CODE='{SocieteCode}'";
                VMMvt_fond vmMvtFond = _context.Database.SqlQuery<VMMvt_fond>(szSQL).ToList().FirstOrDefault();
                return (vmMvtFond != null && vmMvtFond.MVTF_ODA != null);
            }
        }
        private bool EtatRemis(VMMvt_fond item)
        {
            //voir avec sst SePlacerDansMVTF Id
            #region EtatRemis
            /*  On Error GoTo Gestion_Err
    
    SePlacerDansMVTF Id
    If IsNull(recMvtfs!MVTF_NUME_BORD) Then
        EtatRemis = False
        NumBordereau = ""
    Else
        EtatRemis = True
        NumBordereau = recMvtfs!MVTF_NUME_BORD
    End If     */
            #endregion
            return !(item.MVTF_NUME_BORD == null || item.MVTF_NUME_BORD == 0);
        }
        public VMMvt_fond CreerMvtFondAndAffectation(VMMvt_fond item)
        {
            Mvt_fond MvtFondCopy = null;
            Affectation modelAffectaionCopy;
            List<VMAffectation> listAffectationCopied = null;
            #region  Public Function CreerMvtFond()
            /*
             Public Function CreerMvtFond() As String
    
    ' sert à créer des mvtf de contrepassation
    On Error GoTo Gestion_err
    MvtfModif = MvtfEnCours
    If MvtfModif.Nature = STI_NATURE_DEC Then
        MvtfModif.Nature = STI_NATURE_ENC
    Else
        MvtfModif.Nature = STI_NATURE_DEC
    End If
    
    ' si on a une compta signée, on change le signe des montants
    ' sinon on change le sens du mouvement de fonds
    If blSigne Then
        MvtfModif.montant = -MvtfModif.montant
        MvtfModif.solde = -MvtfModif.solde
    Else
        MvtfModif.Sens = InverseSens(CStr(MvtfModif.Sens))
    End If
    
    ' dans le cas d'un reversement, il faut aussi penser à changer la contrepartie
    ' qui est sur le même enregistrement
    ' on ne le fait que dans le cas de la compta non signée car l'inversion de signe
    ' du montant est valable pour le REV et sa contrepartie (un seul montant conserve)
    ' alors qu'on conserve a la fois le sens du REV et de sa contrpartie
    If MvtfModif.TypeMvtf = STI_REV Then
        If Not blSigne Then
            MvtfModif.sensREV = InverseSens(CStr(MvtfModif.sensREV))
        End If
    End If
    
    MvtfModif.NumeroOperation = cMvtf.DemandeNumeMvtf(MvtfModif)
    CreerMvtFond = MvtfModif.NumeroOperation
    MvtfModif.Operateur = Operateur.Code
    MvtfModif.ChqARemettre = STI_OUI
    Call cMvtf.AjoutMvtf(MvtfModif)

             */
            #endregion
            ServiceAffectation _serviceAffectation = new ServiceAffectation(CurrentUser);
            if (item.MVTF_NATU == CST_Mouvements.STI_NATURE_DEC)
                item.MVTF_NATU = CST_Mouvements.STI_NATURE_ENC;
            else
                item.MVTF_NATU = CST_Mouvements.STI_NATURE_DEC;

            bool blSigne = (CurrentSociete.SOCI_MONT_SIGN == CST_Common.STI_OUI) ? true : false;

            if (blSigne)
            {
                item.MVTF_MONT = -(item.MVTF_MONT);
                item.MVTF_SOLD = -(item.MVTF_SOLD);
            }
            else
            {
                item.MVTF_SENS = (item.MVTF_SENS == "D") ? "C" : "D";
            }

            if (item.TYMO_CODE == CST_Mouvements.STI_REV)
            {
                if (!blSigne) {
                    item.MVTF_REV_SENS = (item.MVTF_REV_SENS == "D") ? "C" : "D";
                }
            }

            //get les affectation du mvt en cours 
            List<VMAffectation> lstAffectation = _serviceAffectation.ListeAffectation(item.MVTF_NUME_OPER, item.TYMO_CODE);
            //MCA 16/10/2017 : cMvtf.DemandeNumeMvtf(MvtfModif)
            // MvtfModif.MVTF_NUME_OPER = cMvtf.DemandeNumeMvtf(MvtfModif)
            //CreerMvtFond = MvtfModif.NumeroOperation
            //mettre a 0 le MVTF_NUME_OPER pour ajouter une coupie de la mvt en cours 

            item.MVTF_OPER_CODE = CurrentUser.UserLogin;
            item.MVTF_REMI_CHQ = CST_Common.STI_OUI;
            //initiliser quelque champs 
            #region
            /*Public Function AjoutMvtf(ByRef tMvtf As Mvtf) As String
    Dim assist As String, compta As String, presse As String, NomTalent As String, prenomTalent As String, TalentDCD As String
    
    On Error GoTo Gestion_Err
    
    Dim cIdent As New STIIdentifiantNumerique
    Set recMvtfs.ActiveConnection = Nothing
    With recMvtfs
        .AddNew
        
        !Soci_Code = tMvtf.societe
        !JNAL_CODE = TesterChaineVide(tMvtf.Journal)
        !TYMO_CODE = TesterChaineVide(tMvtf.TypeMvtf)
        !COUT_GENE = TesterChaineVide(tMvtf.CompteUtil)
        !COMP_CODE = TesterChaineVide(tMvtf.Comptable)
        !MVTF_NATU = tMvtf.Nature
        !MVTF_ETAT_CPTA = Null
        !MVTF_ETAT_CPTA_DATE = Null
        !MVTF_REMI_CHQ = TesterNull(tMvtf.ChqARemettre, STI_NON)
        !MVTF_ETAT_REMI = Null
        !MVTF_ETAT_REMI_DATE = Null
        !MVTF_ETAT_REVE = Null
        !MVTF_ETAT_REVE_DATE = Null
        !MVTF_DATE_OPER = tMvtf.DateOperation
        !MVTF_LIBE_OPE1 = tMvtf.LibelleOperation1
        !MVTF_LIBE_OPE2 = tMvtf.LibelleOperation2
        !MVTF_MONT = tMvtf.Montant
        !mvtf_sens = tMvtf.Sens
        !MVTF_CHA = tMvtf.MvtCHA
        !MVTF_AUXI = tMvtf.Auxiliaire
        !MVTF_NUME_PIEC = tMvtf.NumeroPiece
        !MVTF_COMP_BANQ = tMvtf.Compte
        !MVTF_NOM_BANQ = tMvtf.NomBanque
        !MVTF_VILL_BANQ = tMvtf.VilleBanque
        !MVTF_PLAC_BANQ = tMvtf.Place
        !MVTF_REFE_TIRE = tMvtf.ReferenceTire
        !MVTF_NUME_CHQ = tMvtf.NumeroCheque
        !MVTF_DATE_CHQ = tMvtf.DateCheque
        !MVTF_SOLD = tMvtf.Solde
        !MVTF_REV_SENS = tMvtf.SensREV
        !MVTF_REV_COUT_GENE = tMvtf.CompteREV
        !MVTF_REV_AUXI = tMvtf.AuxiliaireREV
        !MVTF_REV_COMM = tMvtf.CommentaireREV
        !MVTF_REV_MODE_REGL = tMvtf.ModeREV
        !MVTF_REV_NUME_CHQ = tMvtf.NumChqREV
        !MVTF_REV_NOM_BANQ = tMvtf.NomBanqueRev
        !MVTF_REV_RIB = tMvtf.RibREV
        
        !MVTF_REV_IBAN = tMvtf.Iban
        'NBA Le 16/09/2015 Fiche 1879 ajour du champ BIC
        !MVTF_REV_BIC = tMvtf.Bic
        
        !MVTF_REV_VIRT = tMvtf.VirtEtranger
        !MVTF_REV_SIG1 = tMvtf.Signataire1REV
        !MVTF_REV_SIG2 = tMvtf.Signataire2REV
        If TesterChaineVide(tMvtf.DateValeur, "") <> "" Then
            !MVTF_REV_DATE_VALE = STIFormatDate(tMvtf.DateValeur)
        Else
            !MVTF_REV_DATE_VALE = Null
        End If
        !MVTF_REMI_CHQ = TesterNull(tMvtf.ChqARemettre, STI_OUI)
        !MVTF_ETAT_CPTA = STI_NON
        !MVTF_ETAT_REMI = STI_NON
        !MVTF_ETAT_REVE = STI_NON
        !MVTF_ETAT_IMPR = STI_NON
        !MVTF_OPER_CODE = tMvtf.Operateur
        !MVTF_DATE_CREA = Now
        !MVTF_DATE_MODI = Now
        !Id = tMvtf.NumeroOperation
        .Update
    End With*/
            #endregion
            item = PrepareMVTFForContrepasser(item);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        item.MVTF_NUME_OPER = ServiceIdentification.IdentifiantMvtf(_context, SocieteCode,
                                                                          Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT)),
                                                                          Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_MONTH_DATE_FORMAT)),
                                                                          item.TYMO_CODE);
                        MvtFondCopy = GetModelForInsert<VMMvt_fond, Mvt_fond>(_context, item);
                        MvtFondCopy.MVTF_DATE_CREA = DateTime.Now;
                        MvtFondCopy.MVTF_DATE_MODI = DateTime.Now;
                        MvtFondCopy.MVTF_EN_ATTENTE = false;
                        if (lstAffectation.Any())
                            listAffectationCopied = _serviceAffectation.CopyAffecatations(_context, lstAffectation, item);

                        if (listAffectationCopied.Any())
                        {
                            foreach (VMAffectation itemCopied in listAffectationCopied)
                            {
                                itemCopied.MVTF_NUME_OPER = MvtFondCopy.MVTF_NUME_OPER;
                                modelAffectaionCopy = GetModelForInsert<VMAffectation, Affectation>(_context, itemCopied);
                            }
                        }


                        _serviceAffectation.SyncDateAllAffectation(_context,item);
                        //save MvtFond and les affectation yCorrespondte
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        throw;
                    }

                }
            }
            return item;
        }

        private VMMvt_fond PrepareMVTFForContrepasser(VMMvt_fond item)
        {
            item.MVTF_ETAT_CPTA = null;
            item.MVTF_ETAT_CPTA_DATE = null;
            item.MVTF_ETAT_REMI = null;
            item.MVTF_ETAT_REMI_DATE = null;
            item.MVTF_ETAT_REVE = null;
            item.MVTF_ETAT_REVE_DATE = null;
            //voir avec sst
            //      !MVTF_REMI_CHQ = TesterNull(tMvtf.ChqARemettre, STI_OUI)
            item.MVTF_REMI_CHQ = CST_Common.STI_OUI;

            item.MVTF_ETAT_CPTA = CST_Common.STI_NON;
            item.MVTF_ETAT_REMI = CST_Common.STI_NON;
            item.MVTF_ETAT_REVE = CST_Common.STI_NON;
            item.MVTF_ETAT_IMPR = CST_Common.STI_NON;
            return item;
        }

        public void UpdateCHARemi(bool etatRemi, decimal numCha)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                etatRemi = (etatRemi == true) ? false : true;

                string szSQL = $"UPDATE MVT_FOND SET MVTF_REMI_CHQ = '{etatRemi.ToStrBool()}' WHERE MVTF_NUME_OPER= {numCha} and tymo_Code='CHA' and soci_code='{SocieteCode}'";

                int nbrUpdate = _context.Database.ExecuteSqlCommand(szSQL);
            }
        }
        public VMMvt_fond SetCOUT_LIBE(string coutGene)
        {
            VMMvt_fond item = new VMMvt_fond();
            using (EFDbContext _context = new EFDbContext())
            {
                if (string.IsNullOrEmpty(coutGene))
                {
                    item.COUT_LIBE = null;
                    item.COUT_BANC_NOM = null;
                }
                else
                {
                    string strSQL = " select distinct(Compte_Utilisable.COUT_GENE), Compte_Utilisable.COUT_LIBE, Compte_Utilisable.COUT_BANC_NOM,Compte_Utilisable.TYCO_CODE ";
                    strSQL += " , Compte_Utilisable.COUT_BANC_RIB from Mvt_fond ";
                    strSQL += " LEFT JOIN Compte_Utilisable ON Mvt_fond.SOCI_CODE = Compte_Utilisable.SOCI_CODE";
                    strSQL += $" where Compte_Utilisable.SOCI_CODE = '{SocieteCode}'";
                    strSQL += $" and Compte_Utilisable.COUT_GENE = {coutGene}";
                    item = _context.Database.SqlQuery<VMMvt_fond>(strSQL).FirstOrDefault();
                }
                return item;
            }
        }

        public VMModelStateError ControleSaisie(VMMvt_fond item)
        {
            VMModelStateError modelStateError = new VMModelStateError();
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            #region date comptable si le type mvt est STI_CHA
            /*
             If bl Then
    If cboTypeMvtFond.BoundText = STI_CHA Then
        If Not (CDate(STIFormatDate(txtDate)) >= CDate(Date) And CDate(STIFormatDate(txtDate)) <= DateAdd("d", 7, CDate(Date))) Then

            MessageStatus "La date doit etre egale à la date du jour ou superieure (J+7 max)"
            bl = False
            txtDate.SetFocus
        End If
    Else
        If STIFormatDate(txtDate) > CDate(Date) Then
            MessageStatus "La date doit être inférieure ou égale à la date du jour."
            bl = False
            txtDate.SetFocus
        End If
    End If

             */
            #endregion
            #region si le type != CHA
            /*
             If cboTypeMvtFond.BoundText <> STI_CHA Then
    If Not VerifDateComptable(STIFormatDate(txtDate)) And bl Then
        MessageStatus "834 (" & cServiceMvtf.RecupErreur(834) & ")"
834=La date indiquée n'est pas ouverte en comptabilité
        bl = False
        txtDate.SetFocus
    End If
End If

         */
            #endregion
            DateTime today = DateTime.Now;
            if (item.TYMO_CODE == CST_Mouvements.STI_CHA)
            {
                if (!((item.MVTF_DATE_OPER.Value.Date >= today.Date) && (item.MVTF_DATE_OPER.Value.Date <= today.AddDays(7).Date)))
                {
                    modelStateError.FieldName = "La Date Comptable ";
                    modelStateError.FieldError = $"La date doit etre egale à la date du jour ou superieure (J+7 max)";
                    return modelStateError;
                }
                #region         Case STI_CHA
                /*
             If cService.RecupJournalParBQ(CodeSociete, cboCompteGeneralCHA.Text) = "" Then
                MessageStatus "2134 (" & cServiceMvtf.RecupErreur(2134) & ")"
                bl = False
                cboCompteGeneralCHA.SetFocus
            End If

             */
                #endregion

            }
            else
            {
                if (item.MVTF_DATE_OPER > today)
                {
                    modelStateError.FieldName = "La Date Comptable ";
                    modelStateError.FieldError = $"La date doit être inférieure ou égale à la date du jour.";
                    return modelStateError;
                }
                if (VerifDateComptable(item.MVTF_DATE_OPER))
                {
                    modelStateError.FieldName = "La Date Comptable ";
                    modelStateError.FieldError = $"La date indiquée n'est pas ouverte en comptabilité";
                    return modelStateError;
                }

            }
            #region vb code 
            /*
              If bl Then
    If CDate(STIFormatDate(txtDate.Text)) < CDate(STI_DATE_REPRISE) Then
        MessageStatus "834 (" & cServiceMvtf.RecupErreur(834) & ")"
834 = La date indiquée n'est pas ouverte en comptabilité       
 bl = False
        txtDate.SetFocus
    End If
End If

             */
            #endregion
            if (item.MVTF_DATE_OPER < Convert.ToDateTime(CST_Reprises.STI_DATE_REPRISE))
            {
                modelStateError.FieldName = "La Date Comptable ";
                modelStateError.FieldError = $"La date indiquée n'est pas ouverte en comptabilité";
                return modelStateError;
            }
            if (CurrentSociete.SOCI_MONT_SIGN_BOOL == true)
            {
                if (item.MVTF_NATU == CST_Mouvements.STI_NATURE_DEC && item.MVTF_MONT >= 0)
                {
                    modelStateError.FieldName = "Le montant ";
                    modelStateError.FieldError = "Ce montant doit être négatif";
                    return modelStateError;
                }
            }
            if (item.MVTF_NATU == CST_Mouvements.STI_NATURE_ENC && item.MVTF_MONT <= 0)
            {
                modelStateError.FieldName = "Le montant ";
                modelStateError.FieldError = "Ce montant doit être positif";
                return modelStateError;
            }
            switch (item.TYMO_CODE)
            {
                case CST_Mouvements.STI_CHA:
                case CST_Mouvements.STI_CHV:
                case CST_Mouvements.STI_VIR:
                case CST_Mouvements.STI_REV:
                    if (string.IsNullOrEmpty(_serviceCommun.RecupJournalParBQ(item.COUT_GENE)))
                    {
                        modelStateError.FieldName = "Compte général ";
                        modelStateError.FieldError = "Vous devez saisir un journal pour utiliser ce compte bancaire";
                        return modelStateError;
                    }
                    break;
                case CST_Mouvements.STI_ODD:
                    if (item.TYCO_CODE == CST_Comptes.STI_BQ)
                    {
                        if (string.IsNullOrEmpty(_serviceCommun.RecupJournalParBQ(item.COUT_GENE)))
                        {
                            modelStateError.FieldName = "Compte général ";
                            modelStateError.FieldError = "Vous devez saisir un journal pour utiliser ce compte bancaire";
                            return modelStateError;
                        }
                    }
                    if (string.IsNullOrEmpty(item.MVTF_AUXI) &&
                        (item.TYCO_CODE == CST_Comptes.STI_CCA
                        || item.TYCO_CODE == CST_Comptes.STI_CCO
                        || item.TYCO_CODE == CST_Comptes.STI_CTA))
                    {
                        modelStateError.FieldName = "Compte Auxiliare ";
                        modelStateError.FieldError = "Le Compte auxiliare est obligatoire";
                        return modelStateError;
                    }
                    break;
                case CST_Mouvements.STI_ODA:
                    break;
            }

            return modelStateError;
        }

        private bool VerifDateComptable(DateTime? dateComptable)
        {
            #region code vb
            /*
             Public Function VerifDateComptable(strDate As String) As Boolean  
    If IsDate(strDate) Then
        dtCompta = CDate(strDate)
        dtJour = Date
        dtMinDate = cSte.RecupDateArrete
        ' on calcule la date max qui est le dernier jour dur mois de la date du jour
        dtMaxDate = CDate(DernierJourDuMois(Month(dtJour), Year(dtJour)) & "/" & Month(dtJour) & "/" & Year(dtJour))
        If dtCompta > dtMaxDate Or dtCompta <= dtMinDate Then
            VerifDateComptable = False
        Else
            VerifDateComptable = True
        End If
    End If]


             */
            #endregion

            ServiceSociete cSte = new ServiceSociete(CurrentUser);
            DateTime now = DateTime.Now;
            DateTime? dtMinDate = cSte.GetSociete(SocieteCode).SOCI_DATE_ARRE;
            int lastDayinCurrentMonth = DateTime.DaysInMonth(now.Year, now.Month);
            DateTime? dtMaxDate = new DateTime(now.Year, now.Month, lastDayinCurrentMonth);

            //if (dateComptable > dtMaxDate || dateComptable <= dtMinDate)
            //    return true;
            //else
            //    return false;
            return (dateComptable > dtMaxDate || dateComptable <= dtMinDate);
        }

        public void SetMvtfEnAttente(EFDbContext _context, VMMvt_fond MvtfModif, bool enAttente)
        {

            string sqlOrder = $" UPDATE Mvt_Fond SET MVTF_EN_ATTENTE = '{enAttente}' ";
            sqlOrder += $" WHERE Mvt_Fond.MVTF_NUME_OPER = {MvtfModif.MVTF_NUME_OPER}  ";
            sqlOrder += $" AND Mvt_Fond.TYMO_CODE = '{MvtfModif.TYMO_CODE}'  ";
            sqlOrder += $" AND Mvt_Fond.SOCI_CODE = '{MvtfModif.SOCI_CODE}'  ";

            // Exécuter le Sql d'import des MvtFond
            _context.Database.ExecuteSqlCommand(sqlOrder);
        }

        public VMMvt_fond AjoutOrModifMvtf(EFDbContext _context, VMMvt_fond MvtfModif)
        {
            ServiceAffectation _serviceAffectation = new ServiceAffectation(CurrentUser);
            Mvt_fond model = null;

            // Set Char(1) Boolean Fields
            //MCA : 04/01/2018
            //outofmemory en cas d'update
            MvtfModif.MVTF_REMI_CHQ = MvtfModif.MVTF_REMI_CHQ_BOOL.ToStrBool();
            // Voir avec sst 18/05/2018
            // le rib et le iban ne sont pas enregistré dans VB6
            // rib
            //tester si la banque est vide 
            // pas de rib 
            if (!string.IsNullOrEmpty(MvtfModif.banque_Num))
                MvtfModif.MVTF_REV_RIB = MvtfModif.banque_Num.CompleteSaisie(5) + " " +
                            MvtfModif.guichet_Num.CompleteSaisie(5) + " " +
                            MvtfModif.cpte_Num.CompleteSaisie(11) + " " + MvtfModif.cle_Num;
            // iban
            MvtfModif.MVTF_REV_IBAN = MvtfModif.iban1.CompleteSaisie(4, ConstantesCoteCompletion.cocDroite, " ")
                                     + MvtfModif.iban2.CompleteSaisie(4, ConstantesCoteCompletion.cocDroite, " ")
                                     + MvtfModif.iban3.CompleteSaisie(4, ConstantesCoteCompletion.cocDroite, " ")
                                     + MvtfModif.iban4.CompleteSaisie(4, ConstantesCoteCompletion.cocDroite, " ")
                                     + MvtfModif.iban5.CompleteSaisie(4, ConstantesCoteCompletion.cocDroite, " ")
                                     + MvtfModif.iban6.CompleteSaisie(4, ConstantesCoteCompletion.cocDroite, " ")
                                     + MvtfModif.iban7.CompleteSaisie(3, ConstantesCoteCompletion.cocDroite, " ");
            if (MvtfModif.MVTF_NUME_OPER == 0)
            {
                decimal newId = ServiceIdentification.IdentifiantMvtf(_context, SocieteCode,
                                                                        Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT)),
                                                                        Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_MONTH_DATE_FORMAT)),
                                                                        MvtfModif.TYMO_CODE);
                MvtfModif.MVTF_NUME_OPER = newId;
                model = GetModelForInsert<VMMvt_fond, Mvt_fond>(_context, MvtfModif);
                model.MVTF_DATE_CREA = DateTime.Now;

            }
            else
            {

                // 04/01/2017 YTR & SST
                // Optimisation perf  à cause de
                // TModel model = ctx.Set<TModel>().FirstOrDefault(exp);
                // dans GetModelForUpdate
                // On passe de 42 sec à 2 sec en envoyant directement le model
                //MCA : 09/01/2017
                //ajout di critere du filtre tymo_code et soci_Code
                Mvt_fond mvtModel = _context.Mvt_fond.FirstOrDefault(mvt => mvt.MVTF_NUME_OPER == MvtfModif.MVTF_NUME_OPER && mvt.TYMO_CODE == MvtfModif.TYMO_CODE && mvt.SOCI_CODE == SocieteCode);
                model = GetModelForUpdate<VMMvt_fond, Mvt_fond>(_context, MvtfModif, mvtModel);

            }

            model.MVTF_DATE_MODI = DateTime.Now;
            model.MVTF_OPER_CODE = CurrentUser.UserLogin;
            _serviceAffectation.SyncDateAllAffectation(_context, MvtfModif);
            _context.SaveChanges();
            _mappingContext.SetViewModel<Mvt_fond, VMMvt_fond>(model, MvtfModif);
            return MvtfModif;
        }
        public VMMvt_fond SaveMvtFond(VMMvt_fond item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                item.MVTF_REV_SIG1 = (item.MVTF_REV_SIG1 == null) ? null : item.MVTF_REV_SIG1.Trim();
                item.MVTF_EN_ATTENTE = false;   
                //item.MVTF_ETAT_REMI = item.MVTF_ETAT_REMI_BOOL.ToStrBool();
                item = AjoutOrModifMvtf(_context, item);

                return item;
            }
        }
        public VMMvt_fond GetMvtFond(decimal idMvtFond)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Mvt_fond model = _context.Mvt_fond.FirstOrDefault(c => c.MVTF_NUME_OPER == idMvtFond);
                VMMvt_fond viewModel = _mappingContext.GetViewModel<Mvt_fond, VMMvt_fond>(model);
                return viewModel;
            }
        }
        public void Delete(VMMvt_fond item)
        {
            ServiceAffectation _serviceAffectation = new ServiceAffectation(CurrentUser);
            #region codevb 
            /*
            If Id <> "" Then
        strSQL = "DELETE FROM Mvt_fond WHERE MVTF_NUME_OPER=" & Id & " AND SOCI_CODE='" & societe & "' AND TYMO_CODE='" & TypeMvtf & "'"
        cn.Execute strSQL
        strSQL = "UPDATE Mvt_fond SET MVTF_ODA = Null WHERE MVTF_ODA=" & Id & " AND SOCI_CODE='" & societe & "'"
        cn.Execute strSQL
    End If */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        _serviceAffectation.AnnulerAffectationAndMVt(_context, item);
                        string strSQLUpdate = $"UPDATE Mvt_fond SET MVTF_ODA = Null WHERE MVTF_ODA={item.MVTF_NUME_OPER} AND SOCI_CODE='{SocieteCode}' ";
                        _context.Database.ExecuteSqlCommand(strSQLUpdate);
                        _context.SaveChanges();
                        dbContextTransaction.Commit();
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
    }
}
