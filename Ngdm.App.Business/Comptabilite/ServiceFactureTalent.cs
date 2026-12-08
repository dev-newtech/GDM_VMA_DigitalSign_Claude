using Ngdm.App.Business.Base;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Talents;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ngdm.App.Business.Compteurs
{
    public class ServiceFactureTalent : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        private ServiceEcheance _serviceEcheance = null;
        private ServiceCommun _serviceCommun = null;

        MappingContext<AutoMapperComptaConfig> _mappingContext = null;

        public ServiceFactureTalent(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperComptaConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
            _serviceEcheance = new ServiceEcheance(CurrentUser);
            _serviceCommun = new ServiceCommun(CurrentUser);
        }

        public List<VMFacture_Remuneration> Liste(ISearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMFacture_Remuneration> listViewModel = new List<VMFacture_Remuneration>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLOrderBy = new StringBuilder();

                strSQLSelect.AppendLine(" SELECT FARE_ID, FARE_RANG, FARE_STAT, FARE_MONT_BRUT_HT, FARE_CSG_DEDU, ");
                strSQLSelect.AppendLine(" FARE_CSG_NON_DEDU, FARE_RDS_NON_DEDU, FARE_RETE_SOUR, ");
                strSQLSelect.AppendLine(" Facture_Remuneration.TTVA_CODE, FARE_TVA_TAUX, FARE_MONT_TVA, FARE_MONT_TTC, FARE_MODE_REGL, FARE_DATE_EXIG, FARE_NUME, ");
                strSQLSelect.AppendLine(" FARE_TIER_PAYR, FARE_TIER_PAYE, Facture_Remuneration.COMP_CODE, FARE_COMM, ");
                strSQLSelect.AppendLine(" FARE_REFE, FARE_DATE_EDIT, FARE_DATE_MODI, FARE_DATE_CREA, FARE_OPER_CODE, ");
                strSQLSelect.AppendLine(" FARE_DATE_RAPP, FARE_NOMB_RAPP, Facture_Remuneration.ECHE_ID, Facture_Remuneration.SOCI_CODE, ");
                strSQLSelect.AppendLine(" FARE_ASSU_TVA, ANNEE_COMPTA, ");
                strSQLSelect.AppendLine(" Echeance.TYPE_REMU_CODE, Echeance.LOCA_FISC_CODE, Echeance.ECHE_TALE_TYPE_FACT, ");
                strSQLSelect.AppendLine(" TALENT.TALE_DCD, TALENT.TALE_RESI_FRAN, ISNULL(AYANT_DROIT.AYAN_RESI_FRAN, 'N') AS AYAN_RESI_FRAN,  ");
                strSQLSelect.AppendLine(" TALENT.TALE_PSEU_NOM + ' ' + TALENT.TALE_PSEU_PREN AS TALENT_FULL_NAME, ");
                strSQLSelect.AppendLine(" PAYEUR.CONT_NOM +' '+ PAYEUR.CONT_PREN AS PAYEUR_FULL_NAME, ");
                strSQLSelect.AppendLine(" TALENT.TALE_ID, Echeance.CONT_ID, AYANT_DROIT.AYAN_NOM + ' ' + AYANT_DROIT.AYAN_PREN AS AYANT_FULL_NAME  ");


                //strSQLSelect.AppendLine(" (select max(FARE_nume) from FACTURE_COMMISSION as Fact2" );
                //strSQLSelect.AppendLine($" where Fact1.FARE_rang=Fact2.FARE_rang and Fact1.FARE_nume<>Fact2.FARE_nume and ECHE_ID ='{critere.CritereItemId}' ) as FactPrec , ");
                //strSQLSelect.AppendLine(" FARE_PLLT_SOCI_CONT_ADDI , FARE_COTI_MALA_MAJO, (SELECT MAX(FARE_ID)  FROM Facture_remuneration WHERE ECHE_ID ='{critere.CritereItemId}' GROUP BY ECHE_ID) as maxi_id ");

                /*
                     If Not recFacturesTalent.EOF And Not recFacturesTalent.BOF Then
        recFacturesTalent.MoveFirst
        recFacturesTalent.Find ("FARE_ID='" & recFacturesTalent("MAXI_ID") & "'")
        MaxiRang = recFacturesTalent("FARE_RANG")
        DernStatutFact = recFacturesTalent("FARE_STAT")
        MaxiID = recFacturesTalent("MAXI_ID")
    Else
        MaxiRang = "0"
        DernStatutFact = ""
    End If
    Set ListeFacturesTalentPourUneEcheance = recFacturesTalent
 
                 */

                strSQLFrom.AppendLine(" FROM Facture_Remuneration  ");
                strSQLFrom.AppendLine(" LEFT JOIN Echeance ON Echeance.ECHE_ID = Facture_Remuneration.ECHE_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID and  ECHEANCE.SOCI_CODE = TALENT.SOCI_CODE  ");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT as PAYEUR ON Facture_Remuneration.FARE_TIER_PAYR = PAYEUR.CONT_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN AYANT_DROIT ON Facture_Remuneration.FARE_TIER_PAYE = AYANT_DROIT.AYAN_ID  ");
                //http://nbconseil-helpdesk.com/cockpit/tickets/edit/446
                strSQLFrom.AppendLine(" and Facture_Remuneration.SOCI_CODE = AYANT_DROIT.SOCI_CODE ");


                strSQLWhere.AppendLine($" AND Facture_Remuneration.ECHE_ID = '{critere.CritereItemId}'");

                strSQLOrderBy.AppendLine($" ORDER BY FARE_RANG ");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMFacture_Remuneration>(sqlDb).ToList();

                return listViewModel;
            }
        }
        public VMFacture_Remuneration GetFactureTalentById(string numFacture)
        {
            VMFacture_Remuneration vMFactureTalent = null;
            using (EFDbContext _context = new EFDbContext())
            {
                Facture_Remuneration model = _context.Facture_Remuneration.FirstOrDefault(e => (e.FARE_NUME == numFacture
                 || e.FARE_NUME == numFacture + "*") && e.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    vMFactureTalent = _mappingContext.GetViewModel<Facture_Remuneration, VMFacture_Remuneration>(model);
                }
            }
            return vMFactureTalent;
        }
        public VMFacture_Remuneration GetFactureTalentByIdFacture(decimal idFacture)
        {
            VMFacture_Remuneration vMFactureTalent = null;
            using (EFDbContext _context = new EFDbContext())
            {
                Facture_Remuneration model = _context.Facture_Remuneration.FirstOrDefault(e => e.FARE_ID == idFacture);
                if (model != null)
                {
                    vMFactureTalent = _mappingContext.GetViewModel<Facture_Remuneration, VMFacture_Remuneration>(model);
                }
            }
            return vMFactureTalent;
        }


        public List<VMDataRule> ControleSuppression(VMFacture_Remuneration item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            #region codeVb6
            /*
               If mshfFacture.TextMatrix(mshfFacture.RowSel, 3) = STI_AVOIR Or mshfFacture.TextMatrix(mshfFacture.RowSel, 3) = STI_FACTURE Then
        MsgBox "Impossible de supprimer une facture ou un avoir."
    Else
        If MsgBox("Voulez vous vraiment supprimer cette facture ?", vbYesNo + vbQuestion) = vbYes Then
            mshfFacture.ReDraw = False
            Call cFacture.SuppressionFactureTalent(mshfFacture.TextMatrix(mshfFacture.RowSel, 0), CStr(FactureTalentEncours.IdEcheance), CodeSociete, FeuilleAppelante.FeuilleAppelante.cEcheance)
            mshfFacture.ReDraw = False
            Call ChargerListeFactures
            mshfFacture.row = mshfFacture.Rows - 1
    
            With mshfFacture
                .col = 0
                .ColSel = mshfFacture.Cols - 1
                .TopRow = mshfFacture.Rows - 1
            End With

             */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                if (item.FARE_STAT == CST_Factures.STI_AVOIR ||
                    item.FARE_STAT == CST_Factures.STI_FACTURE)
                {
                    modelStateErrorList.Add(new VMDataRule("Impossible de supprimer une facture ou un avoir."));
                }
                return modelStateErrorList;
            }
        }

        public decimal? UneFactureParNumeFact(string numeroFacture, string typeFacture)
        {
            string strSQL = "";
            if (typeFacture == CST_Factures.STI_FACTURE_COMMISSION)
            {
                strSQL = $"SELECT FACO_ID FROM FACTURE_COMMISSION WHERE (FACO_NUME='{numeroFacture}' ";
                strSQL += $" OR FACO_NUME='{numeroFacture}*')  AND SOCI_CODE='{SocieteCode}'";
            }
            else
            {
                strSQL = $"SELECT FARE_ID FROM FACTURE_REMUNERATION WHERE (FARE_NUME='{numeroFacture}'  ";
                strSQL += $" OR FARE_NUME='{numeroFacture}*') AND SOCI_CODE='{SocieteCode}'";

            }
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.SqlQuery<decimal>(strSQL)?.ToList().FirstOrDefault();
            }

        }

        public decimal? ModRangFactureTalent(decimal? ECHE_ID, EFDbContext _context)
        {
            string strSQL = " SELECT SOCI_CODE, ECHE_ID, RAFA_TALE_COMP FROM RANG_FACTURE_TALENT "
                + $" WHERE SOCI_CODE='{SocieteCode}' AND ECHE_ID = {ECHE_ID} ";
            VMRang_Facture_talent vmRang_Facture_talent;
            using (_context)
            {
                vmRang_Facture_talent = _context.Database.SqlQuery<VMRang_Facture_talent>(strSQL).ToList().FirstOrDefault();
                if (vmRang_Facture_talent == null)
                {
                    vmRang_Facture_talent = new VMRang_Facture_talent();
                    vmRang_Facture_talent.SOCI_CODE = SocieteCode;
                    vmRang_Facture_talent.ECHE_ID = ECHE_ID.GetDecimalValue();
                    vmRang_Facture_talent.RAFA_TALE_COMP = CST_Common.C_COMPTEUR_VALINIT_DEFAUT;
                    Rang_Facture_talent model = GetModelForInsert<VMRang_Facture_talent, Rang_Facture_talent>(_context, vmRang_Facture_talent);
                    _context.SaveChanges();
                    return CST_Common.C_COMPTEUR_VALINIT_DEFAUT;
                }
                else
                {
                    decimal? RAFA_TALE_COMP = vmRang_Facture_talent.RAFA_TALE_COMP + 1;
                    strSQL = "UPDATE Rang_Facture_talent "
                       + $" SET RAFA_TALE_COMP={RAFA_TALE_COMP} "
                       + $" WHERE SOCI_CODE='{SocieteCode}' AND ECHE_ID = {ECHE_ID} ";
                    _context.Database.ExecuteSqlCommand(strSQL);
                    return RAFA_TALE_COMP;
                }
            }
        }


        public void SaveComment(decimal idFact, string comment)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "UPDATE FACTURE_REMUNERATION "
                  + $" SET FARE_COMM={comment.ToSqlValue()} "
                  + $" WHERE FARE_ID= {idFact} ";
                _context.Database.ExecuteSqlCommand(strSQL);
            }
        }

        public VMModelStateError ControleReprise(decimal? idEcheance)
        {
            VMModelStateError modelStateError = new VMModelStateError();
            ServiceEcheance serviceEcheance = new ServiceEcheance(CurrentUser);

            VMEcheance echeanceItem = serviceEcheance.GetEcheanceById(idEcheance);
            int affaireYear = Convert.ToInt32(echeanceItem.AFFA_ID.ToString().Substring(0, 4));
            int repriseYear = CST_Reprises.STI_YEAR_REPRISE;

            if (affaireYear >= repriseYear)
            {
                modelStateError.FieldName = "Affaire";
                modelStateError.FieldError = $"Impossible de reprendre une facture sur une affaire créée aprés le {CST_Reprises.STI_DATE_REPRISE}";
                return modelStateError;
            }
            return modelStateError;

        }

        public VMFacture_Remuneration Reprise(decimal? idEcheance)
        {
            ServiceEcheance serviceEcheance = new ServiceEcheance(CurrentUser);
            ServiceFactureTalent serviceFactureTalent = new ServiceFactureTalent(CurrentUser);
            VMEcheance viewModelEcheance = serviceEcheance.GetEcheanceById(idEcheance);
            VMFacture_Remuneration viewModel = new VMFacture_Remuneration();
            viewModel.TYPE_REMU_CODE = viewModelEcheance.TYPE_REMU_CODE;
            viewModel.ECHE_ID = idEcheance;
            viewModel = serviceFactureTalent.RecupInfoEcheance(viewModel, viewModelEcheance);
            viewModel.FactureAction = EnumFactureTalentAction.Reprise;
            return viewModel;
        }


        public VMFacture_Remuneration RecupInfoEcheance(VMFacture_Remuneration viewModelFacture, VMEcheance viewModelEcheance)
        {
            switch (viewModelEcheance.TYPE_REMU_CODE)
            {
                case CST_Remunerations.STI_REDEVANCE_DISQUE:
                case CST_Remunerations.STI_REDEVANCE:
                case CST_Remunerations.STI_REDEVANCE_MANNEQUIN:
                    //  if (viewModelEcheance.LOCA_FISC_CODE == "FRA" && 
                    // txtCotMaladieMajorée = 0 'Blocage, attente decision Hugue, Christine
                    viewModelFacture.FARE_COTI_MALA_MAJO = 0;
                    break;
                default:
                    viewModelFacture.FARE_COTI_MALA_MAJO = 0;
                    break;
            }
            viewModelFacture.FARE_MONT_BRUT_HT = viewModelEcheance.ECHE_TALE_MONT;
            viewModelFacture.FARE_TVA_TAUX = viewModelEcheance.ECHE_TALE_TAUX_TVA;
            viewModelFacture.FARE_TIER_PAYR = viewModelEcheance.ECHE_TIER_PAYR;
            viewModelFacture.FARE_TIER_PAYE = viewModelEcheance.ECHE_TIER_PAYE;
            viewModelFacture.FARE_DATE_EXIG = viewModelEcheance.ECHE_DATE;
            viewModelFacture.FARE_ASSU_TVA = viewModelEcheance.ECHE_TALE_ASSU_TVA;
            viewModelFacture.TTVA_CODE = viewModelEcheance.TTVA_CODE;
            viewModelFacture.COMP_CODE = viewModelEcheance.COMP_CODE;

            viewModelFacture.LOCA_FISC_CODE = viewModelEcheance.LOCA_FISC_CODE;
            viewModelFacture.ECHE_TALE_TYPE_FACT = viewModelEcheance.ECHE_TALE_TYPE_FACT;
            viewModelFacture.TALE_DCD = viewModelEcheance.TALE_DCD;
            viewModelFacture.TALE_RESI_FRAN = viewModelEcheance.TALE_RESI_FRAN;
            viewModelFacture.AYAN_RESI_FRAN = viewModelEcheance.AYAN_RESI_FRAN;


            viewModelFacture.CONT_ID = viewModelEcheance.CONT_ID;
            viewModelFacture.TALE_ID = viewModelEcheance.TALE_ID;
            viewModelFacture.AYANT_FULL_NAME = viewModelEcheance.AYANT_FULL_NAME;
            viewModelFacture.PAYEUR_FULL_NAME = viewModelEcheance.PAYEUR_NOM;
            //  viewModelFacture.FARE_TIER_PAYR = viewModelEcheance.ECHE_FARE_TIER_PAYR;
            if (viewModelFacture.FARE_TIER_PAYR == null)
                viewModelFacture.FARE_REFE = $"{viewModelEcheance.AFFA_ID}/{viewModelEcheance.ECHE_RANG}/{viewModelEcheance.CONT_ID}";
            else
                viewModelFacture.FARE_REFE = $"{viewModelEcheance.AFFA_ID}/{viewModelEcheance.ECHE_RANG}/{viewModelFacture.FARE_TIER_PAYR}";

            return viewModelFacture;
        }

        private string DernierStatutFacturation(VMEcheance viewModelEcheance)
        {
            string dernierStatutFac = "";

            using (EFDbContext _context = new EFDbContext())
            {
                List<Facture_Remuneration> listModel = _context.Facture_Remuneration.Where(t => t.ECHE_ID == viewModelEcheance.ECHE_ID).ToList();
                if (listModel.Any() == false)
                {
                    return "";
                }
                dernierStatutFac = listModel.OrderByDescending(t => t.FARE_ID).FirstOrDefault()?.FARE_STAT;
                return dernierStatutFac;
            }
        }

        internal List<VMFacture_Remuneration> ListeDemandeFactAvoirTalent(string aFFA_LIBE, string comptable, string debutDate, string finDate, bool aFFA_SACD)
        {
            string szSQL = "";
            szSQL = "Select FACTURE_REMUNERATION.* from FACTURE_REMUNERATION "
               + " LEFT JOIN ECHEANCE ON FACTURE_REMUNERATION.ECHE_ID = ECHEANCE.ECHE_ID ";
            if (aFFA_SACD == true || string.IsNullOrEmpty(aFFA_LIBE) == false)
            {
                szSQL = szSQL + " LEFT JOIN AFFAIRE ON Echeance.AFFA_ID = AFFAIRE.AFFA_ID AND Echeance.SOCI_CODE = AFFAIRE.SOCI_CODE ";
            }
            szSQL = szSQL + $" where (FARE_STAT='{CST_Factures.STI_DEMANDE_FACTURE}' "
                + $" OR FARE_STAT='{CST_Factures.STI_DEMANDE_AVOIR}') AND FACTURE_REMUNERATION.SOCI_CODE ='{SocieteCode}'";
            if (string.IsNullOrEmpty(aFFA_LIBE) == false)
            {
                szSQL = szSQL + $" AND AFFAIRE.AFFA_ID = '{aFFA_LIBE}' ";
            }
            if (string.IsNullOrEmpty(comptable) == false)
            {
                szSQL = szSQL + $" AND ECHEANCE.COMP_CODE ='{comptable}'";
            }
            if (string.IsNullOrEmpty(debutDate) == false && string.IsNullOrEmpty(finDate) == false)
            {
                szSQL = szSQL + $" AND ECHE_DATE >='{debutDate}'";
                szSQL = szSQL + $" AND ECHE_DATE <='{finDate}'";
            }
            if (aFFA_SACD == true)
            {
                szSQL = szSQL + " AND AFFAIRE.CATE_OEUV_CODE ='SCD'  ORDER BY AFFA_TALE_NOM";
            }
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.SqlQuery<VMFacture_Remuneration>(szSQL)?.ToList();
            }
        }

        public VMModelStateError ControleCreate_FactureTalent(VMEcheance viewModelEcheance)
        {
            VMModelStateError modelStateError = new VMModelStateError();
            string dernierStatutFac = DernierStatutFacturation(viewModelEcheance);

            if (_serviceEcheance.NbrTotalFactureTalent(viewModelEcheance) == 19)
            {
                modelStateError.FieldName = "Echéance";
                modelStateError.FieldError = "Le nombre maximum de facture est atteint, vous devez créer une nouvelle échéance.";
                return modelStateError;
            }
            if (dernierStatutFac == "FAC" || dernierStatutFac == "AE")
            {
                if (viewModelEcheance.ECHE_TALE_CUMU != null
                    && viewModelEcheance.ECHE_TALE_CUMU != 0)
                {
                    modelStateError.FieldName = "Echéance";
                    modelStateError.FieldError = "Impossible de créer un avoir / Annulation d'appel d'échéance car des réglements ont été effectués.";
                    return modelStateError;
                }
            }

            return modelStateError;
        }

        public VMFacture_Remuneration Create_FactureTalent(VMEcheance viewModelEcheance)
        {
            //MCA 27/06/2018 : 521
            // scénarion : affaire 20080900737
            // AE : modifier l tier payer
            // Puis DAE : et là on va avoir l'ancienne valeur de tier payer de l'echeance
            // end  scénarion
            // lorsqu'on modifie le tier payer du AE puis on demande DAE , 
            // le tier payr est remplie par l'ancienne valeur stocké dans l'écheance
            // car viewModelEcheance n'est pas a jour coté client de ce fait on a besoin du 
            //_serviceEcheance.GetEcheanceById(viewModelEcheance.ECHE_ID); pour 
            // avoir l'échéance à jour .
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            viewModelEcheance = _serviceEcheance.GetEcheanceById(viewModelEcheance.ECHE_ID);
            //end 
            VMFacture_Remuneration viewModelFacture = new VMFacture_Remuneration
            {
                FARE_ID = 0,
                ECHE_ID = viewModelEcheance.ECHE_ID,

                COMP_CODE = null,
                TTVA_CODE = 0,
                FARE_RANG = 0,
                FARE_STAT = "",
                FARE_MONT_BRUT_HT = 0,
                FARE_TVA_TAUX = 0,
                FARE_MONT_TVA = 0,
                FARE_MONT_TTC = 0,
                FARE_CSG_DEDU = 0,
                FARE_CSG_NON_DEDU = 0,
                FARE_RDS_NON_DEDU = 0,
                FARE_RETE_SOUR = 0,
                FARE_PLLT_SOCI_CONT_ADDI = 0,
                FARE_COTI_MALA_MAJO = 0,
                FARE_ASSU_TVA = "N",
                FARE_ASSU_TVA_BOOL = false,
                FARE_MODE_REGL = "",
                FARE_DATE_EXIG = null,
                FARE_NUME = "",
                FARE_MONN_CODE = "",
                FARE_TIER_PAYE = null,
                FARE_TIER_PAYR = null,
                FARE_COMM = "",
                FARE_REFE = "",
                FARE_DATE_EDIT = null,
                FARE_COMP = "",
                FARE_DATE_COMP = null,
                FARE_COMM_RAPP = "",
                FARE_DATE_RAPP = null,
                FARE_NOMB_RAPP = 0,
                AGEN_CODE = null,
                FARE_CLASS_ID = null,
                ANNEE_COMPTA = "",

                SOCI_CODE = SocieteCode,
                FARE_DATE_CREA = DateTime.Now,
                FARE_DATE_MODI = DateTime.Now,
                FARE_OPER_CODE = CurrentUser.UserLogin
            };
            // Fabriquer la référence
            // .Reference = FeuilleAppelante.IdAffaire & "/" & tEcheance.Rang & "/" & tEcheance.ContractantId
            viewModelFacture.FARE_REFE = $"{viewModelEcheance.AFFA_ID}/{viewModelEcheance.ECHE_RANG}/{viewModelEcheance.CONT_ID}";

            string dernierStatutFac = DernierStatutFacturation(viewModelEcheance);

            #region codeVB6
            /*
private Sub cmdFactAvoir_Click()
On Error GoTo cmdFactAvoir_Click_Err
Call LabelStatus("", Me)
 If mshfFacture.Rows = 19 Then
     Call LabelStatus(1506 + sti_erreur & " " & cService.RecupErreur(1506), Me)
 Else
     Select Case DernStatut
         Case "AVO", "AAE"
             RecupInfoEcheance
             If DernStatut = "AVO" Then
                 MonAction = CreationDemandeFact
             Else
                 MonAction = CreationDemandeAppEche
             End If
             fraDonnees.Caption = fraDonnees.Tag & " - Modification"
             taModeIntervention = tacModification
             txtRang = ""
             txtStat = ""
             txtModeReg = ""
             txtDateEXig = FeuilleAppelante.txtDateEche
             txtComm = ""
             txtDateImpression = ""
             txtNume = ""
             txtCSG = ""
             txtCSGNon = ""
             txtRDSNon = ""
             txtRetenueSource = ""
             txtCotMaladieMajorée = ""
             txtPlltSocialContAdd = ""
             cmdTiersPayeur.Enabled = True
             txtTiersPayeur.Enabled = True
             cmdAyantDroit.Enabled = True
             txtTiersPaye.Enabled = True

             Call GestionEcran(True)
         Case "FAC", "AE"
             If Me.EncaissementTalent = 0 Then
                 If DernStatut = STI_FACTURE Then
                     MonAction = CreationDemandeAvoir
                 Else
                     MonAction = CreationDemandeAnnulationAppEche
                 End If
                 txtDateImpression = ""
                 txtNume = ""
                 Call cmdValider_Click
                 If DernStatut = STI_DEMANDE_AVOIR Then
                     MsgBox "Demande d'avoir effectuée."
                 Else
                     MsgBox "Demande d'annulation d'échéance effectuée."
                 End If


             Else
                 lblMessage = "1403 " & cService.RecupErreur(1403)
             End If
         Case ""
             If FeuilleAppelante.txtTypeRemu = STI_FACTURE Then
                 MonAction = CreationDemandeFact
             Else
                MonAction = CreationDemandeAppEche
             End If
             RecupInfoEcheance

             GestionEcran (True)
     End Select
 End If

 */
            #endregion
            switch (dernierStatutFac)
            {
                case CST_Factures.STI_AVOIR:
                    viewModelFacture = RecupInfoEcheance(viewModelFacture, viewModelEcheance);
                    viewModelFacture.FactureAction = EnumFactureTalentAction.CreationDemandeFact;
                    viewModelFacture.FARE_DATE_EXIG = viewModelEcheance.ECHE_DATE;
                    break;

                case CST_Factures.STI_ANNULATION_APPEL_ECHEANCE:
                    viewModelFacture = RecupInfoEcheance(viewModelFacture, viewModelEcheance);
                    viewModelFacture.FactureAction = EnumFactureTalentAction.CreationDemandeAppEche;
                    viewModelFacture.FARE_DATE_EXIG = viewModelEcheance.ECHE_DATE;
                    break;
                case "FAC":
                case "AE":
                    //SST & MCA : 22/03/2018
                    viewModelFacture = RecupInfoEcheance(viewModelFacture, viewModelEcheance);
                    if (viewModelEcheance.ECHE_TALE_CUMU.GetDecimalValue() == 0)
                    {
                        if (dernierStatutFac == CST_Factures.STI_FACTURE)
                            viewModelFacture.FactureAction = EnumFactureTalentAction.CreationDemandeAvoir;
                        else
                            viewModelFacture.FactureAction = EnumFactureTalentAction.CreationDemandeAnnulationAppEche;
                    }
                    if (dernierStatutFac == CST_Factures.STI_FACTURE)
                    {
                        viewModelFacture.FARE_DATE_EDIT = null;
                        viewModelFacture.FARE_NUME = "";
                    }
                    // SST : Car dans l'anciene app, on sauvegarde dans la base directement
                    viewModelFacture = SaveFactureTalent(viewModelFacture);
                    // Mettre en non editable
                    viewModelFacture.isEditable = false;
                    break;

                case "":
                default:
                    //http://nbconseil-helpdesk.com/cockpit/tickets/edit/445
                    // If FeuilleAppelante.txtTypeRemu = STI_FACTURE Then
                    // vb : txtTypeRemu --> web ECHE_TALE_TYPE_FACT (cshtml) 
                    if (viewModelEcheance.ECHE_TALE_TYPE_FACT == CST_Factures.STI_FACTURE)
                        viewModelFacture.FactureAction = EnumFactureTalentAction.CreationDemandeFact;
                    else
                        viewModelFacture.FactureAction = EnumFactureTalentAction.CreationDemandeAppEche;
                    viewModelFacture = RecupInfoEcheance(viewModelFacture, viewModelEcheance);
                    break;
            }

            return viewModelFacture;

        }
        public VMModelStateError ControleSaisie(VMFacture_Remuneration item)
        {
            VMModelStateError modelStateError = new VMModelStateError();
            VMItemDeleted itemDeleted = null;


            if (item.ECHE_ID == null)
            {
                modelStateError.FieldName = "Echéance";
                modelStateError.FieldError = "Impossible de créer / modifier une facture en dehors d'un contexte d'échéance.";
                return modelStateError;
            }

            switch (item.FactureAction)
            {
                case EnumFactureTalentAction.CreationDemandeAnnulationAppEche:
                case EnumFactureTalentAction.CreationDemandeAvoir:
                case EnumFactureTalentAction.EditionAvoirTalent:
                case EnumFactureTalentAction.EditionAnnulationAppelEcheTalent:
                    return modelStateError;
                default:
                    break;
            }

            if (item.FARE_DATE_EXIG == null)
            {
                modelStateError.FieldName = "Date exigibilité";
                modelStateError.FieldError = "Ce champs est obligatoire";
                return modelStateError;
            }
            if (string.IsNullOrEmpty(item.COMP_CODE))
            {
                modelStateError.FieldName = "Comptable";
                modelStateError.FieldError = "Ce champs est obligatoire";
                return modelStateError;
            }

            // Reprise
            if (item.FactureAction == EnumFactureTalentAction.Reprise)
            {

                if (item.FARE_DATE_EDIT == null)
                {
                    modelStateError.FieldName = "Date de la facture";
                    modelStateError.FieldError = "Ce champs est obligatoire";
                    return modelStateError;

                }
                else if (item.FARE_DATE_EDIT >= DateTime.Parse(CST_Reprises.STI_DATE_REPRISE))
                {
                    modelStateError.FieldName = "Date de la facture";
                    modelStateError.FieldError = $"La date de la facture doit être antérieure au {CST_Reprises.STI_DATE_REPRISE}";
                    return modelStateError;

                }
                else if (string.IsNullOrEmpty(item.FARE_NUME))
                {
                    modelStateError.FieldName = "Numéro de facture";
                    modelStateError.FieldError = "Ce champs est obligatoire";
                    return modelStateError;
                }
                else if (item.FARE_NUME.Length < 6)
                {
                    modelStateError.FieldName = "Numéro de facture";
                    modelStateError.FieldError = "Numéro de facture non valide.";
                    return modelStateError;
                }
                else if (long.Parse(item.FARE_NUME.Substring(0, 4)) >= CST_Reprises.STI_YEAR_REPRISE)
                {
                    modelStateError.FieldName = "Numéro de facture";
                    modelStateError.FieldError = $"L'année du numéro de facture doit être inférieure à {CST_Reprises.STI_YEAR_REPRISE}";
                    return modelStateError;
                }
            }

            // Récupérer l'échéance 
            VMEcheance echeanceViewModel = _serviceEcheance.GetEcheanceById(item.ECHE_ID);
            if (echeanceViewModel.TALE_DCD == "O")
            {
                if (echeanceViewModel.ECHE_TIER_PAYE == null)
                {
                    modelStateError.FieldName = "Ayant droit";
                    switch (item.FactureAction)
                    {
                        case EnumFactureTalentAction.CreationDemandeAppEche:
                        case EnumFactureTalentAction.CreationDemandeFact:
                        case EnumFactureTalentAction.ModificationDemandeAppEche:
                        case EnumFactureTalentAction.ModificationDemandeFacture:
                        case EnumFactureTalentAction.Reprise:
                            // 818
                            modelStateError.FieldError = "Le talent est décédé, veuillez saisir un ayant droit.";
                            break;
                        case EnumFactureTalentAction.EditionAppelEcheTalent:
                        case EnumFactureTalentAction.EditionFactureTalent:
                            modelStateError.FieldError = "Le talent est décédé, modifier la demande de pour saisir un ayant droit.";
                            break;
                        case EnumFactureTalentAction.RevisionFacture:
                        case EnumFactureTalentAction.RevisionAvoirTalent:
                        case EnumFactureTalentAction.RevisionAnnuAppelEche:
                            modelStateError.FieldError = "Le talent est décédé, révision impossible.";
                            break;
                    }
                    return modelStateError;
                }
            }

            //AFA
            if (echeanceViewModel.ECHE_FACO_TIER_PAYR != item.FARE_TIER_PAYR
                && echeanceViewModel.ECHE_FACO_TIER_PAYR != null
                && item.FARE_TIER_PAYR != null)
            {
                modelStateError.FieldName = "Tiers payeur";
                modelStateError.FieldError = "Choix du tiers payeur impossible car il est différent de celui de la  facture commission";
                return modelStateError;
            }

            ServiceContractant _serviceContractant = new ServiceContractant(CurrentUser);

            //contractant N'existe pas ?
            decimal? tierPayeur = item.FARE_TIER_PAYR != null ? item.FARE_TIER_PAYR : echeanceViewModel.CONT_ID;
            if (_serviceContractant.ContractantExiste(tierPayeur) == false)
            {

                modelStateError.FieldName = "Tiers payeur";
                switch (item.FactureAction)
                {
                    case EnumFactureTalentAction.CreationDemandeAppEche:
                    case EnumFactureTalentAction.CreationDemandeFact:
                    case EnumFactureTalentAction.ModificationDemandeAppEche:
                    case EnumFactureTalentAction.ModificationDemandeFacture:
                    case EnumFactureTalentAction.Reprise:
                        // 821
                        modelStateError.FieldError = "Ce contractant n'existe pas.";
                        break;
                    case EnumFactureTalentAction.EditionAppelEcheTalent:
                    case EnumFactureTalentAction.EditionFactureTalent:
                        modelStateError.FieldError = "Le contractant n'existe pas, modifier la demande de pour saisir un contractant valide.";
                        break;
                    case EnumFactureTalentAction.RevisionFacture:
                    case EnumFactureTalentAction.RevisionAvoirTalent:
                    case EnumFactureTalentAction.RevisionAnnuAppelEche:
                        modelStateError.FieldError = "Le contractant n'existe pas, révision impossible.";
                        break;
                }
                return modelStateError;
            }


            if (item.FARE_TIER_PAYE != null)
            {
                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMAyant_droit>(item.FARE_TIER_PAYE.ToString());
                if (itemDeleted.IsDeleted)
                {
                    modelStateError.FieldName = "Tiers payé";
                    modelStateError.FieldError = $"Impossible de choisir cet ayant droit car il a été supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}";
                    return modelStateError;
                }
            }

            /*



                Select Case MonAction
                   Case CreationDemandeAppEche, CreationDemandeFact, ModificationDemandeAppEche, ModificationDemandeFacture, Reprise
                       VerifieSaisie = bContinuer
                   Case EditionAppelEcheTalent, EditionFactureTalent
                       VerifieSaisie = bContinuer
                       If bContinuer = False Then
                           Select Case Val(lblMessage.Caption)
                               Case 818
                                   LabelStatus 822 + sti_erreur & " " & cService.RecupErreur(822), Me
                               Case 819
                                   LabelStatus 823 + sti_erreur & " " & cService.RecupErreur(823), Me
                               Case 821
                                   LabelStatus 824 + sti_erreur & " " & cService.RecupErreur(824), Me
                           End Select
                       End If
                   Case RevisionAppEche, RevisionFacture, RevisionAvoirTalent, RevisionAnnuAppelEche
                       VerifieSaisie = bContinuer
                       If bContinuer = False Then
                           Select Case Val(lblMessage.Caption)
                               Case 818
                                   LabelStatus 825 + sti_erreur & " " & cService.RecupErreur(825), Me
                               Case 819
                                   LabelStatus 826 + sti_erreur & " " & cService.RecupErreur(826), Me
                               Case 821
                                   LabelStatus 827 + sti_erreur & " " & cService.RecupErreur(827), Me
                           End Select
                       End If


                   Case CreationDemandeAnnulationAppEche, CreationDemandeAvoir, EditionAvoirTalent, EditionAnnulationAppelEcheTalent
                       VerifieSaisie = True
                       LabelStatus "", Me
                   Case Else
                       MsgBox "ATTENTION!!!!!!!!!!!!!!!!!!!!!!!!!!!!"
               End Select
               If bContinuer = True Then
                   If txtTiersPayeur = "" Then
                       txtRef = frmEcheances.IdAffaire & "/" & frmEcheances.RangEche & "/" & tEcheance.ContractantId
                   Else
                       txtRef = frmEcheances.IdAffaire & "/" & frmEcheances.RangEche & "/" & txtTiersPayeur.Text
                   End If
               End If
           End If

           VerifieSaisie = bContinuer


                    */
            using (EFDbContext _context = new EFDbContext())
            {


                return modelStateError;

            }
        }

        public List<VMDataRule> ControleSaisieAvecForcage(VMFacture_Remuneration item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();

            using (EFDbContext _context = new EFDbContext())
            {
                VMItemDeleted itemDeleted = null;

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContact_compta>(item.COMP_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le comptable sélectionné est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                // Récupérer l'échéance 
                VMEcheance echeanceViewModel = _serviceEcheance.GetEcheanceById(item.ECHE_ID);

                // test supp logique --> avecForçage
                decimal? tierPayeur = item.FARE_TIER_PAYR != null ? item.FARE_TIER_PAYR : echeanceViewModel.CONT_ID;
                if (tierPayeur != null)
                {
                    itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContractant>(tierPayeur.Value.ToString());
                    if (itemDeleted.IsDeleted)
                    {
                        modelStateErrorList.Add(new VMDataRule($"Le contractant courant est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                    }
                }
                //
                if (item.FARE_TIER_PAYR != null
                && item.FARE_TIER_PAYR != echeanceViewModel.CONT_ID
                && item.FARE_TIER_PAYR != echeanceViewModel.AFFA_CONT_SUB_ID)
                {
                    modelStateErrorList.Add(new VMDataRule("Le tiers payeur saisie est différent du contractant de l'affaire et de son subrogé."));
                }

                if (item.TTVA_CODE != null)
                {
                    itemDeleted = _serviceTabRef.TestSuppressionLogique<VMTVA_Talent>(item.TTVA_CODE?.ToString());
                    if (itemDeleted.IsDeleted)
                    {
                        modelStateErrorList.Add(new VMDataRule($"Le code tva talent est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                    }
                }
            }
            return modelStateErrorList;
        }

        public VMFacture_Remuneration SaveFactureTalent(VMFacture_Remuneration viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Récupérer l'échéance 
                        VMEcheance echeanceViewModel = _serviceEcheance.GetEcheanceById(viewModel.ECHE_ID);

                        // Set Char(1) Boolean Fields
                        viewModel.FARE_ASSU_TVA = viewModel.FARE_ASSU_TVA_BOOL.ToStrBool();

                        #region vb6Code
                        /*
                                Select Case MonAction
                                    'Création d'une demande de facture
                                    Case CreationDemandeFact
                                        FactureTalentEncours.Statut = STI_DEMANDE_FACTURE
                                        lResult = cFacture.AjouterFactureTalent(FactureTalentEncours, Incident, MaxiRang, CodeSociete, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    'Création d'une demande de d'appel d'échéance
                                    Case CreationDemandeAppEche
                                        FactureTalentEncours.Statut = STI_DEMANDE_APPEL_ECHEANCE
                                        lResult = cFacture.AjouterFactureTalent(FactureTalentEncours, Incident, MaxiRang, CodeSociete, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    'Création d'une demande de d'avoir
                                    Case CreationDemandeAvoir
                                        FactureTalentEncours.Statut = STI_DEMANDE_AVOIR
                                        lResult = cFacture.AjouterFactureTalent(FactureTalentEncours, Incident, MaxiRang, CodeSociete, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    'Création d'une demande d'annulation d'appel d'échéance
                                    Case CreationDemandeAnnulationAppEche
                                        FactureTalentEncours.Statut = STI_DEMANDE_ANNULATION_APPEL_ECHEANCE
                                        lResult = cFacture.AjouterFactureTalent(FactureTalentEncours, Incident, MaxiRang, CodeSociete, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    'Modification
                                    Case ModificationDemandeAvoir, ModificationDemandeFacture, ModificationDemandeAppEche, ModificationDemandeAnnulationAppEche, EditionAppelEcheTalent, EditionAnnulationAppelEcheTalent, EditionAvoirTalent, EditionFactureTalent, EditionAppelEcheTalent, EditionAnnulationAppelEcheTalent
                                        If MonAction = ModificationDemandeAvoir Then
                                            FactureTalentEncours.Statut = STI_DEMANDE_AVOIR
                                        ElseIf MonAction = ModificationDemandeFacture Then
                                            FactureTalentEncours.Statut = STI_DEMANDE_FACTURE
                                        ElseIf MonAction = ModificationDemandeAppEche Then
                                            FactureTalentEncours.Statut = STI_DEMANDE_APPEL_ECHEANCE
                                        ElseIf MonAction = ModificationDemandeAnnulationAppEche Then
                                            FactureTalentEncours.Statut = STI_DEMANDE_ANNULATION_APPEL_ECHEANCE
                                        End If


                                        If MonAction = EditionAvoirTalent Or MonAction = EditionAnnulationAppelEcheTalent Then
                                            FactureTalentEncours.NombRapp = "0"
                                            FactureTalentEncours.DateRappel = ""
                                        End If
                                        lResult = cFacture.ModifierFactureTalent(FactureTalentEncours, Incident, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    'Revision
                                    Case RevisionFacture
                                        FactureTalentEncours.Statut = STI_FACTURE
                                        FactureTalentEncours.Numero = Replace(FactureTalentEncours.Numero, "*", "") & "*"
                                        lResult = cFacture.ModifierFactureTalent(FactureTalentEncours, Incident, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    Case RevisionAppEche
                                        FactureTalentEncours.Statut = STI_APPEL_ECHEANCE
                                        FactureTalentEncours.Numero = Replace(FactureTalentEncours.Numero, "*", "") & "*"
                                        lResult = cFacture.ModifierFactureTalent(FactureTalentEncours, Incident, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    Case RevisionAvoirTalent
                                        FactureTalentEncours.Statut = STI_AVOIR
                                        FactureTalentEncours.Numero = Replace(FactureTalentEncours.Numero, "*", "") & "*"
                                        lResult = cFacture.ModifierFactureTalent(FactureTalentEncours, Incident, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    Case RevisionAnnuAppelEche
                                        FactureTalentEncours.Statut = STI_ANNULATION_APPEL_ECHEANCE
                                        FactureTalentEncours.Numero = Replace(FactureTalentEncours.Numero, "*", "") & "*"
                                        lResult = cFacture.ModifierFactureTalent(FactureTalentEncours, Incident, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    Case Reprise
                                        If FeuilleAppelante.txtTypeRemu = STI_FACTURE Then
                                            FactureTalentEncours.Statut = STI_FACTURE
                                        Else
                                            FactureTalentEncours.Statut = STI_APPEL_ECHEANCE
                                        End If
                                        lResult = cFacture.AjouterFactureTalent(FactureTalentEncours, Incident, MaxiRang, CodeSociete, FeuilleAppelante.FeuilleAppelante.cEcheance)
                                    Case Else
                                    MsgBox "ATTENTION!!!!!!!!"
                                End Select
                        */
                        #endregion
                        EnumFactureTalentDbSave factureTalentDbSave = EnumFactureTalentDbSave.READ;
                        switch (viewModel.FactureAction)
                        {
                            // Création d'une demande de facture
                            case EnumFactureTalentAction.CreationDemandeFact:
                                factureTalentDbSave = EnumFactureTalentDbSave.ADD;
                                viewModel.FARE_STAT = CST_Factures.STI_DEMANDE_FACTURE;
                                break;

                            // Création d'une demande de d'appel d'échéance
                            case EnumFactureTalentAction.CreationDemandeAppEche:
                                factureTalentDbSave = EnumFactureTalentDbSave.ADD;
                                viewModel.FARE_STAT = CST_Factures.STI_DEMANDE_APPEL_ECHEANCE;
                                break;

                            // Création d'une demande de d'avoir
                            case EnumFactureTalentAction.CreationDemandeAvoir:
                                factureTalentDbSave = EnumFactureTalentDbSave.ADD;
                                viewModel.FARE_STAT = CST_Factures.STI_DEMANDE_AVOIR;
                                break;

                            // Création d'une demande d'annulation d'appel d'échéance
                            case EnumFactureTalentAction.CreationDemandeAnnulationAppEche:
                                factureTalentDbSave = EnumFactureTalentDbSave.ADD;
                                viewModel.FARE_STAT = CST_Factures.STI_DEMANDE_ANNULATION_APPEL_ECHEANCE;
                                break;

                            // Modification
                            case EnumFactureTalentAction.ModificationDemandeAvoir:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_STAT = CST_Factures.STI_DEMANDE_AVOIR;
                                break;
                            case EnumFactureTalentAction.ModificationDemandeFacture:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_STAT = CST_Factures.STI_DEMANDE_FACTURE;
                                break;
                            case EnumFactureTalentAction.ModificationDemandeAppEche:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_STAT = CST_Factures.STI_DEMANDE_APPEL_ECHEANCE;
                                break;
                            case EnumFactureTalentAction.ModificationDemandeAnnulationAppEche:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_STAT = CST_Factures.STI_DEMANDE_ANNULATION_APPEL_ECHEANCE;
                                break;

                            case EnumFactureTalentAction.EditionAnnulationAppelEcheTalent:
                            case EnumFactureTalentAction.EditionAvoirTalent:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_NOMB_RAPP = 0;
                                viewModel.FARE_DATE_RAPP = null;
                                break;

                            case EnumFactureTalentAction.EditionFactureTalent:
                            case EnumFactureTalentAction.EditionAppelEcheTalent:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                break;

                            // Revision
                            case EnumFactureTalentAction.RevisionFacture:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_STAT = CST_Factures.STI_FACTURE;
                                viewModel.FARE_NUME = MarkReference(viewModel.FARE_NUME);
                                break;
                            case EnumFactureTalentAction.RevisionAppEche:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_STAT = CST_Factures.STI_APPEL_ECHEANCE;
                                viewModel.FARE_NUME = MarkReference(viewModel.FARE_NUME);
                                break;
                            case EnumFactureTalentAction.RevisionAvoirTalent:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_STAT = CST_Factures.STI_AVOIR;
                                viewModel.FARE_NUME = MarkReference(viewModel.FARE_NUME);
                                break;
                            case EnumFactureTalentAction.RevisionAnnuAppelEche:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                viewModel.FARE_STAT = CST_Factures.STI_ANNULATION_APPEL_ECHEANCE;
                                viewModel.FARE_NUME = MarkReference(viewModel.FARE_NUME);
                                break;

                            case EnumFactureTalentAction.Reprise:
                                if (echeanceViewModel.TYPE_REMU_CODE == CST_Factures.STI_FACTURE)
                                    viewModel.FARE_STAT = CST_Factures.STI_FACTURE;
                                else
                                    viewModel.FARE_STAT = CST_Factures.STI_APPEL_ECHEANCE;
                                // SST : TRES  IMPORTANT DANS LE CAS DE R2vision, on CREE un nouvel enregistrement
                                factureTalentDbSave = EnumFactureTalentDbSave.ADD;
                                break;

                            case EnumFactureTalentAction.CorrectionEcheance:
                                factureTalentDbSave = EnumFactureTalentDbSave.UPDATE;
                                break;

                            default:
                                throw new System.Exception("SaveFactureTalent : Mode non supporté.");

                        }

                        // SST : 27/06/2018
                        // Fiches 539 et 540
                        viewModel = CalculMontantFact(echeanceViewModel, viewModel);


                        Facture_Remuneration model = null;
                        switch (factureTalentDbSave)
                        {
                            case EnumFactureTalentDbSave.ADD:
                                viewModel.FARE_ID = 0;
                                /*
                                    'NBA Fiche Chrono Facture le 04/02/2016 année comptable
                                    If CodeSociete = "002" Then
                                        If tFacture.DateImpression <> "" Then
                                            If Month(tFacture.DateImpression) < 10 Then
                                                .Fields("ANNEE_COMPTA") = CStr(Year(tFacture.DateImpression) - 1) & "-" & Year(tFacture.DateImpression)
                                            Else
                                                .Fields("ANNEE_COMPTA") = CStr(Year(tFacture.DateImpression)) & "-" & CStr(Year(tFacture.DateImpression) + 1)
                                            End If
                                        End If
                                    End If
                                */
                                if (SocieteCode == "002" && viewModel.FARE_DATE_EDIT != null)
                                {
                                    if (viewModel.FARE_DATE_EDIT.Value.Month < 10)
                                        viewModel.ANNEE_COMPTA = $"{viewModel.FARE_DATE_EDIT.Value.Year - 1}-{viewModel.FARE_DATE_EDIT.Value.Year}";

                                    else
                                        viewModel.ANNEE_COMPTA = $"{viewModel.FARE_DATE_EDIT.Value.Year}-{viewModel.FARE_DATE_EDIT.Value.Year + 1}";
                                }
                                // Gestion du rang
                                /*
                                If tFacture.Statut = STI_DEMANDE_FACTURE            Or _
                                   tFacture.Statut = STI_DEMANDE_APPEL_ECHEANCE     Or _
                                   tFacture.Statut = STI_FACTURE                    Or _
                                   tFacture.Statut = STI_APPEL_ECHEANCE             Then
                                   tFacture.Rang = modRangFactureTalent(CodeSociete, tFacture.IdEcheance)
                                Else
                                    tFacture.Rang = MaxiRang
                                End If                                  
                                */
                                switch (viewModel.FARE_STAT)
                                {
                                    case CST_Factures.STI_DEMANDE_FACTURE:
                                    case CST_Factures.STI_DEMANDE_APPEL_ECHEANCE:
                                    case CST_Factures.STI_FACTURE:
                                    case CST_Factures.STI_APPEL_ECHEANCE:
                                        //viewModel.FARE_RANG = _serviceCommun.GetNewEntityRank<VMFacture_Remuneration>(_context, viewModel);
                                        viewModel.FARE_RANG = GetNewRank(_context, viewModel.ECHE_ID.GetDecimalValue());
                                        break;
                                    default:
                                        // Dans tous les autres cas
                                        // SST 03/08/2017 : On ne change pas le rang, c'et celui de la dernière facture créé
                                        // sur cette échéance
                                        /* Exemple    AFFA_ID   | ECHE_RANG |    ECHE_ID    |FARE_RANG  |Nbr de fact. talent distinctes (même éché.)  ayant ce même rang
                                                    20070200089	|     2	    |      68764	|   1	     |              4
                                                    20150900941	|     2	    |      178069	|   2	     |              3
                                                    20150500503	|     1	    |      175175	|   1	     |              3
                                                    19990123801	|     1	    |      11429	|   1	     |              3
                                                    19990129507	|     2	    |      120333	|   2	     |              3
                                                    20130200185	|     4	    |      156164	|   1	     |              3
                                                    20041101053	|     1	    |      37920	|   2	     |              4
                                                    20080900737	|     7	    |      151741	|   1	     |              3
                                                    20090400335	|     5	    |      98162	|   1	     |              3
                                                    20030700642	|     1	    |      19689	|   1	     |              3                                          
                                         */
                                        decimal rangLastFacture = getCurrentEcheance_FactureTalent_MaxRang(echeanceViewModel.ECHE_ID);
                                        viewModel.FARE_RANG = rangLastFacture;
                                        break;
                                }

                                model = GetModelForInsert<VMFacture_Remuneration, Facture_Remuneration>(_context, viewModel);
                                model.FARE_DATE_CREA = DateTime.Now;
                                break;

                            case EnumFactureTalentDbSave.UPDATE:
                                //bug out of memory
                                Facture_Remuneration factModel = _context.Facture_Remuneration.FirstOrDefault(item => item.FARE_ID == viewModel.FARE_ID);
                                model = GetModelForUpdate<VMFacture_Remuneration, Facture_Remuneration>(_context, viewModel, factModel);
                                //viewModel = updateFactureTalent(_context, viewModel);

                                break;
                        }

                        model.FARE_DATE_MODI = DateTime.Now;
                        model.FARE_OPER_CODE = CurrentUser.UserLogin;

                        // La mise à jour de l'échéance va se faire en même temps que la sauvegarde de la facture
                        echeanceViewModel = _serviceEcheance.MajEcheanceFromFactureTalent(viewModel);


                        // sst 20180627


                        // Mettre à jour l'échéance
                        echeanceViewModel = _serviceEcheance.UpdateEcheance(_context, echeanceViewModel);

                        // Save Incident
                        // TO AFA - Insérer une à une les incident
                        if (viewModel.DataRules != null)
                        {
                            ServiceIncident serviceIncident = new ServiceIncident(CurrentUser);
                            viewModel.DataRules.ForEach(r => { serviceIncident.AddIncident(r); });
                        }

                        // Sauvegarde finale dans la base de données
                        _context.SaveChanges();

                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de CPTR_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Facture_Remuneration, VMFacture_Remuneration>(model, viewModel);

                        //Commit de la transaction
                        dbContextTransaction.Commit();

                        return viewModel;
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

        private VMFacture_Remuneration CalculMontantFact(VMEcheance echeanceViewModel,
            VMFacture_Remuneration viewModel)
        {

            // Assujetti TVA
            if (viewModel.FARE_TVA_TAUX.GetDecimalValue() != 0)
            {
                viewModel.FARE_MONT_TVA = getDecimalRound2(viewModel.FARE_MONT_BRUT_HT.GetDecimalValue()
                    * viewModel.FARE_TVA_TAUX.GetDecimalValue() / 100);
            }
            viewModel.FARE_MONT_TTC = getDecimalRound2(
                viewModel.FARE_MONT_TVA.GetDecimalValue() +
                viewModel.FARE_MONT_BRUT_HT.GetDecimalValue() -
             viewModel.FARE_CSG_DEDU.GetDecimalValue() - viewModel.FARE_CSG_NON_DEDU.GetDecimalValue()
             - viewModel.FARE_RDS_NON_DEDU.GetDecimalValue() - viewModel.FARE_PLLT_SOCI_CONT_ADDI.GetDecimalValue()
             - viewModel.FARE_COTI_MALA_MAJO.GetDecimalValue());

            return viewModel;
        }

        public decimal getCurrentEcheance_FactureTalent_MaxRang(decimal idEcheance)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Facture_Remuneration> listModel = _context.Facture_Remuneration.Where(t => t.ECHE_ID == idEcheance).ToList();
                if (listModel.Any() == false)
                {
                    return 1;
                }
                decimal? returnValue = listModel.OrderByDescending(t => t.FARE_RANG).FirstOrDefault()?.FARE_RANG;
                if (returnValue == null)
                {
                    return 1;
                }
                else
                {
                    return returnValue.Value;
                }
            }
        }
        private string MarkReference(string input)
        {
            char[] marker = new char[] { CST_Factures.STI_FACTURE_REF_ASTERIX };
            string returnValue = input.TrimEnd(marker);
            return String.Concat(returnValue, new string(marker));
        }

        public VMFacture_Remuneration Delete(VMFacture_Remuneration item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string ChaineSQL = " DELETE FROM Facture_Remuneration ";
                        ChaineSQL += $" WHERE FARE_ID = {item.FARE_ID}";
                        _context.Database.ExecuteSqlCommand(ChaineSQL);

                        //decrémente le compteur de rang facture
                        _serviceCommun.ReduceEntityRank<VMFacture_Remuneration>(_context, item);

                        Echeance echeanceItem = _context.Echeance.Where(e => e.ECHE_ID == item.ECHE_ID).FirstOrDefault();
                        VMEcheance echeance = _mappingContext.GetViewModel<Echeance, VMEcheance>(echeanceItem);
                        if (echeance == null)
                            return item;

                        Facture_Remuneration factureItem = _context.Facture_Remuneration.OrderByDescending(f => f.FARE_ID).FirstOrDefault();
                        VMFacture_Remuneration vmFactureItem = _mappingContext.GetViewModel<Facture_Remuneration, VMFacture_Remuneration>(factureItem);

                        //Mise à jour de l'échéance avec l'enregistrement précédents
                        if (vmFactureItem == null)
                        {
                            // aucune facture
                            echeance.ECHE_FARE_RANG = null;
                            echeance.ECHE_FARE_STAT = null;
                            echeance.ECHE_FARE_MODE_REGL = null;
                            echeance.ECHE_FARE_DATE_EXIG = null;
                            echeance.ECHE_FARE_NUME = null;
                            echeance.ECHE_FARE_MONN = null;
                            echeance.ECHE_FARE_COMM = null;
                            echeance.ECHE_FARE_REFE = null;
                            echeance.ECHE_FARE_DATE_EDIT = null;
                            echeance.ECHE_TIER_PAYR = null;
                            echeance.ECHE_TIER_PAYE = null;
                            echeance.ECHE_FARE_COMP_CODE = null;
                            echeance.ECHE_FARE_MONT_TVA = null;
                            echeance.ECHE_FARE_MONT_TTC = null;
                            echeance.ECHE_FARE_DATE_RAPP = null;
                            echeance.ECHE_FARE_NOMB_RAPP = null;
                            echeance.ECHE_FARE_CSG_DEDU = null;
                            echeance.ECHE_FARE_CSG_NON_DEDU = null;
                            echeance.ECHE_FARE_RDS_NON_DEDU = null;
                            echeance.ECHE_FARE_RETE_SOUR = null;
                            echeance.ECHE_FARE_COTI_MALA_MAJO = null;
                        }
                        else
                        {
                            echeance = _serviceEcheance.MajEcheanceFromFactureTalent(vmFactureItem);
                        }

                        // Mettre à jour l'échéance
                        echeance = _serviceEcheance.UpdateEcheance(_context, echeance);


                        //Commit de la transaction
                        dbContextTransaction.Commit();

                        return item;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
                /*
   'decrémente le compteur de rang facture
    Call DecrementeRangFactureTalent(CodeSociete, IdEche)

    strSQL = "SELECT * FROM ECHEANCE WHERE ECHE_ID ='" & IdEche & "'"
    recEche.Open strSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
    strSQL = "SELECT * FROM FactURE_REMUNERATION where  eche_id ='" & IdEche & "'ORDER by FARE_ID DESC"
    recFact.Open strSQL, cn, adOpenStatic, adLockReadOnly, adCmdText

    'Mise à jour de l'échéance avec l'enregistrement précédent
    recEche.MoveFirst
    With recEche

    If recFact.EOF And recFact.BOF Then ' aucune facture
        .Fields("ECHE_FARE_RANG") = Null
        .Fields("ECHE_FARE_STAT") = Null
        .Fields("ECHE_FARE_MODE_REGL") = Null
        .Fields("ECHE_FARE_DATE_EXIG") = Null
        .Fields("ECHE_FARe_NUME") = Null
        .Fields("ECHE_FARE_MONN") = Null
        .Fields("ECHE_FARE_COMM") = Null
        .Fields("ECHE_FARE_REFE") = Null
        .Fields("ECHE_FARE_DATE_EDIT") = Null
        '.Fields("TTVA_CODE") = Null
        '.Fields("ECHE_TALE_ASSU_TVA") = Null
        '.Fields("ECHE_TALE_TAUX_TVA") = Null
        '.Fields("ECHE_TALE_TYPE_FACT") = Null
        .Fields("ECHE_TIER_PAYR") = Null
        .Fields("ECHE_TIER_PAYE") = Null
        .Fields("ECHE_FARE_COMP_CODE") = Null
        .Fields("ECHE_FARE_MONT_TVA") = Null
        .Fields("ECHE_FARE_MONT_TTC") = Null
        .Fields("ECHE_FARE_DATE_RAPP") = Null
        .Fields("ECHE_FARE_NOMB_RAPP") = Null
        .Fields("ECHE_FARE_CSG_DEDU") = Null
        .Fields("ECHE_FARE_CSG_NON_DEDU") = Null
        .Fields("ECHE_FARE_RDS_NON_DEDU") = Null
        .Fields("ECHE_FARE_RETE_SOUR") = Null
        .Fields("ECHE_FARE_COTI_MALA_MAJO") = Null
        .Update

    Else
        recFact.MoveFirst

        .Fields("ECHE_FARE_RANG= vmFactureItem.FARE_RANG")
        .Fields("ECHE_FARE_STAT= vmFactureItem.FARE_STAT")
        .Fields("ECHE_FARE_MODE_REGL= vmFactureItem.FARE_MODE_REGL")
        .Fields("ECHE_FARE_DATE_EXIG= vmFactureItem.FARE_DATE_EXIG")
        .Fields("ECHE_FARE_NUME= vmFactureItem.FARe_NUME")
        .Fields("ECHE_FARE_MONN= vmFactureItem.FARE_MONN_CODE")
        .Fields("ECHE_FARE_COMM= vmFactureItem.FARE_COMM")
        .Fields("ECHE_FARE_REFE= vmFactureItem.FARE_REFE")
        .Fields("ECHE_FARE_DATE_EDIT= vmFactureItem.FARE_DATE_EDIT")
        .Fields("TTVA_CODE") = TesterChaineVide(recFact.Fields("TTVA_CODE"))
        .Fields("ECHE_TALE_ASSU_TVA= vmFactureItem.FARE_ASSU_TVA")
        .Fields("ECHE_TALE_TAUX_TVA= vmFactureItem.FARE_TVA_TAUX")
        If recFact.Fields("FARE_STAT") = STI_FACTURE Or recFact.Fields("FARE_STAT") = STI_DEMANDE_FACTURE Or recFact.Fields("FARE_STAT") = STI_AVOIR Or recFact.Fields("FARE_STAT") = STI_DEMANDE_AVOIR Then
            .Fields("ECHE_TALE_TYPE_FACT") = STI_FACTURE
        Else
            .Fields("ECHE_TALE_TYPE_FACT") = STI_APPEL_ECHEANCE
        End If
        .Fields("ECHE_TIER_PAYR= vmFactureItem.FARE_TIER_PAYR")
        .Fields("ECHE_TIER_PAYE= vmFactureItem.FARE_TIER_PAYE")
        .Fields("ECHE_FARE_COMP_CODE= vmFactureItem.COMP_CODE")
        .Fields("ECHE_FARE_MONT_TVA= vmFactureItem.FARE_MONT_TVA")
        .Fields("ECHE_FARE_MONT_TTC= vmFactureItem.FARE_MONT_TTC")
        .Fields("ECHE_FARE_DATE_RAPP= vmFactureItem.FARE_DATE_RAPP")
        .Fields("ECHE_FARE_NOMB_RAPP= vmFactureItem.FARE_NOMB_RAPP")
        .Fields("ECHE_FARE_CSG_DEDU= vmFactureItem.FARE_CSG_DEDU")
        .Fields("ECHE_FARE_CSG_NON_DEDU= vmFactureItem.FARE_CSG_NON_DEDU")
        .Fields("ECHE_FARE_RDS_NON_DEDU= vmFactureItem.FARE_RDS_NON_DEDU")
        .Fields("ECHE_FARE_RETE_SOUR= vmFactureItem.FARE_RETE_SOUR")
        .Fields("ECHE_FARE_COTI_MALA_MAJO= vmFactureItem.FARE_COTI_MALA_MAJO")


        .Update

        End If                  
                 */
            }
        }
        private decimal GetNewRank(EFDbContext _context, decimal idEcheance)
        {
            VMFacture_Remuneration lastItem = RecupDernierFactRemuEcheance(_context, idEcheance);
            if (lastItem == null)
            {
                return 1;
            }
            else
            {
                decimal? newRang = lastItem.FARE_RANG + 1;
                return newRang.Value;
            }
        }

        private VMFacture_Remuneration RecupDernierFactRemuEcheance(EFDbContext _context, decimal idEcheance)
        {
            VMFacture_Remuneration viewModel = null;
            decimal? dernierRang = null;
            List<Facture_Remuneration> modelList = _context.Facture_Remuneration.Where(c => c.ECHE_ID == idEcheance).ToList();
            if (modelList != null && modelList.Any())
            {
                dernierRang = modelList.Max(c => c.FARE_RANG);
                Facture_Remuneration itemFact = modelList.FirstOrDefault(d => d.FARE_RANG == dernierRang);
                viewModel = _mappingContext.GetViewModel<Facture_Remuneration, VMFacture_Remuneration>(itemFact);
            }
            return viewModel;
        }

        public VMFacture_Remuneration FactureTalent_PreImpremer(VMFacture_Remuneration viewModel)
        {
            ServiceIdentification _serviceIdentification = new ServiceIdentification();
            using (EFDbContext _context = new EFDbContext())
            {

                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {

                        if (string.IsNullOrEmpty(viewModel.FARE_NUME))
                        {
                            Societe societeItem = _context.Societe.Where(s => s.SOCI_CODE == SocieteCode).FirstOrDefault();
                            if (societeItem == null)
                                return null;
                            VMSociete vmSocieteItem = _mappingContext.GetViewModel<Societe, VMSociete>(societeItem);
                            // SST et AFA : Remettre la génération du # de facture
                            viewModel.FARE_NUME = _serviceIdentification.IdentifiantFacture9car(_context, vmSocieteItem, CST_Common.STI_FACT_TALENT);
                            if (string.IsNullOrEmpty(viewModel.FARE_NUME))
                                return null;
                        }

                        switch (viewModel.FARE_STAT)
                        {
                            case CST_Factures.STI_DEMANDE_AVOIR:
                            case CST_Factures.STI_AVOIR:
                                viewModel.FARE_STAT = CST_Factures.STI_AVOIR;
                                viewModel.FARE_NOMB_RAPP = 0;
                                viewModel.FactureAction = EnumFactureTalentAction.EditionAvoirTalent;
                                break;
                            case CST_Factures.STI_DEMANDE_FACTURE:
                            case CST_Factures.STI_FACTURE:
                                viewModel.FARE_STAT = CST_Factures.STI_FACTURE;
                                viewModel.FactureAction = EnumFactureTalentAction.EditionFactureTalent;
                                break;
                            case CST_Factures.STI_DEMANDE_APPEL_ECHEANCE:
                            case CST_Factures.STI_APPEL_ECHEANCE:
                                viewModel.FARE_STAT = CST_Factures.STI_APPEL_ECHEANCE;
                                viewModel.FactureAction = EnumFactureTalentAction.EditionAppelEcheTalent;
                                break;
                            case CST_Factures.STI_DEMANDE_ANNULATION_APPEL_ECHEANCE:
                            case CST_Factures.STI_ANNULATION_APPEL_ECHEANCE:
                                viewModel.FARE_STAT = CST_Factures.STI_ANNULATION_APPEL_ECHEANCE;
                                viewModel.FactureAction = EnumFactureTalentAction.EditionAnnulationAppelEcheTalent;
                                break;
                        }
                        if (viewModel.FARE_DATE_EDIT == null)
                        {
                            viewModel.FARE_DATE_EDIT = DateTime.Now;
                        }

                        //commenter pour ne pas avoir l'exception de 
                        //l'EntityFramework
                        viewModel = SaveFactureTalent(viewModel);

                        //Commit de la transaction
                        dbContextTransaction.Commit();

                        return viewModel;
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
        /// <summary>
        /// MCA : Deplacer cette fonction dans le service identification
        /// Attente de confirmation avec SST
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="vmSocieteItem"></param>
        /// <param name="typeDeFacture"></param>
        /// <returns></returns>
        //      public string IdentifiantFacture9car(EFDbContext _context, VMSociete vmSocieteItem, string typeDeFacture)
        //      {
        //          string fare_Num = null;
        //          using (_context)
        //          {
        //              int anneeDuCompteur = vmSocieteItem.SOCI_EXCO_COUR_DEBU.Value.Year;
        //              if (anneeDuCompteur > 0 && anneeDuCompteur < 9999)
        //              {
        //                  Ident_Facture ident_Facture = _context.Ident_Facture.Where(i => i.SOCI_CODE == SocieteCode && i.IDFA_ANNE == anneeDuCompteur.ToString() && i.IDFA_TYPE == typeDeFacture).FirstOrDefault();

        //                  if (ident_Facture == null)
        //                  {
        //                      VMIdent_Facture vmIdent_Facture = new VMIdent_Facture();
        //                      vmIdent_Facture.SOCI_CODE = vmSocieteItem.SOCI_CODE;
        //                      vmIdent_Facture.IDFA_ANNE = anneeDuCompteur.ToString();
        //                      vmIdent_Facture.IDFA_COMP = CST_Core.C_COMPTEUR_VALINIT_DEFAUT;
        //                      vmIdent_Facture.IDFA_TYPE = typeDeFacture;
        //                      ident_Facture = GetModelForInsert<VMIdent_Facture, Ident_Facture>(_context, vmIdent_Facture);
        //                      fare_Num = string.Format("{0:00000}", ident_Facture.IDFA_COMP);
        //                  }
        //                  else
        //                  {
        //                      VMIdent_Facture vmIdent_Facture = _mappingContext.GetViewModel<Ident_Facture, VMIdent_Facture>(ident_Facture);
        //                      vmIdent_Facture.IDFA_COMP = vmIdent_Facture.IDFA_COMP + 1;
        //                      ident_Facture = GetModelForUpdate<VMIdent_Facture, Ident_Facture>(_context, vmIdent_Facture, i => i.SOCI_CODE == SocieteCode && i.IDFA_ANNE == anneeDuCompteur.ToString() && i.IDFA_TYPE == typeDeFacture);
        //                      fare_Num = string.Format("{0:00000}", ident_Facture.IDFA_COMP);
        //                  }

        //                  // Sauvegarde finale dans la base de donnéers
        //                  _context.SaveChanges();

        //              }
        //              else
        //              {

        //                  fare_Num = null;
        //              }
        //              return fare_Num;
        //              #region Code VB6
        //              /*
        //              If(.BOF And.EOF) Then
        //.AddNew
        //      !Soci_Code = SocieteDuCompteur
        //      !IDFA_ANNE = AnneeDuCompteur
        //      !IDFA_COMP = C_COMPTEUR_VALINIT_DEFAUT
        //      !IDFA_TYPE = TypeFact
        //      .Update
        //      lRetour = C_COMPTEUR_VALINIT_DEFAUT
        //  Else
        //      .MoveFirst
        //      !IDFA_COMP = !IDFA_COMP + 1
        //      lRetour = !IDFA_COMP
        //      .Update
        //  End If
        //  If HorsConn = False Then
        //      .Close
        //  End If

        //                  */
        //              #endregion


        //          }
        //      }

        public VMChargeSocialeTaux GetChargeSocialeTaux()
        {
            List<VMCHARGES_SOCIALES> listChargesSociales = _serviceCommun.ListChargesSociales();
            VMChargeSocialeTaux vMChargeSocialeTaux = new VMChargeSocialeTaux();

            vMChargeSocialeTaux.CSGDRSociTaux = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSGDR);
            vMChargeSocialeTaux.CSGDR_POUR_BRUT = getChargesSocialePourcentageBrut(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSGDR);

            vMChargeSocialeTaux.CSGRSociTaux = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSGR);
            vMChargeSocialeTaux.CSGR_POUR_BRUT = getChargesSocialePourcentageBrut(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSGR);

            vMChargeSocialeTaux.CRDSRSociTaux = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CRDSR);
            vMChargeSocialeTaux.CRDSR_POUR_BRUT = getChargesSocialePourcentageBrut(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CRDSR);

            vMChargeSocialeTaux.PSCARSociTaux = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_PSCAR);
            vMChargeSocialeTaux.PSCAR_POUR_BRUT = getChargesSocialePourcentageBrut(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_PSCAR);

            return vMChargeSocialeTaux;
        }

        public VMNoteDroitAuteur GetNoteDroitAuteur(VMFacture_Remuneration factureItem)
        {
            VMNoteDroitAuteur noteDroitAuteur = new VMNoteDroitAuteur()
            { NumFact = factureItem.FARE_NUME };
            ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
            ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
            List<VMCHARGES_SOCIALES> listChargesSociales = serviceCommun.ListChargesSociales();

            VMTalent talent = _serviceTalent.GetTalentBaseInfo(factureItem.TALE_ID.Value);
            switch (typeActeur(talent))
            {
                case EnumTypePersonne.ACTEUR_NORMAL:
                    if (factureItem.FARE_ASSU_TVA_BOOL)
                    {
                        noteDroitAuteur.FlagTVA = true;
                        noteDroitAuteur.TauxTVA2 = 0;
                    }
                    else
                    {
                        noteDroitAuteur.FlagTVA = false;
                        noteDroitAuteur.TauxTVA2 = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_TVA2) * 100;
                    }
                    noteDroitAuteur.TauxTVA1 = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_TVA1) * 100;
                    noteDroitAuteur.TauxAgessa = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AGESSA) * 100;
                    //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
                    noteDroitAuteur.TauxAVD = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AVD) * 100;
                    noteDroitAuteur.TauxAVP = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AVP) * 100;

                    noteDroitAuteur.TauxCotFormationProf = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CFP) * 100;
                    noteDroitAuteur.TauxCSGDeductible = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSGD) * 100;
                    noteDroitAuteur.TauxCSGNonDeductible = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSG) * 100;
                    noteDroitAuteur.TauxRDSNonDeductible = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CRDS) * 100;
                    noteDroitAuteur.TauxRACD = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_RACD) * 100;
                    noteDroitAuteur.TauxRAAP = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_RAAP) * 100;
                    break;
                case EnumTypePersonne.ACTEUR_RETRAITE:
                    if (factureItem.FARE_ASSU_TVA_BOOL)
                    {
                        noteDroitAuteur.FlagTVA = true;
                        noteDroitAuteur.TauxTVA2 = 0;
                    }
                    else
                    {
                        noteDroitAuteur.FlagTVA = false;
                        noteDroitAuteur.TauxTVA2 = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_TVA2) * 100;
                    }
                    //NBA Fiche 532 le 21/06/2018 dans le cas de retraité
                    //noteDroitAuteur.TauxRACD = (decimal)0.01;
                    //noteDroitAuteur.TauxRAAP = (decimal)0.01;
                    noteDroitAuteur.TauxRACD = 1;
                    //noteDroitAuteur.TauxRAAP = 0;
                    noteDroitAuteur.TauxRAAP = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_RAAP_RET) * 100;

                    noteDroitAuteur.TauxTVA1 = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_TVA1) * 100;
                    noteDroitAuteur.TauxAgessa = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AGESSA) * 100;
                    //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
                    noteDroitAuteur.TauxAVD = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AVD) * 100;
                    noteDroitAuteur.TauxAVP = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AVP) * 100;
                    noteDroitAuteur.TauxCotFormationProf = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CFP) * 100;
                    noteDroitAuteur.TauxCSGDeductible = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSGD) * 100;
                    noteDroitAuteur.TauxCSGNonDeductible = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSG) * 100;
                    noteDroitAuteur.TauxRDSNonDeductible = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CRDS) * 100;
                    break;
                case EnumTypePersonne.ACTEUR_ETRANGE:
                    {
                        noteDroitAuteur.TauxTVA1 = 0;
                        noteDroitAuteur.TauxTVA2 = 0;
                        noteDroitAuteur.TauxAgessa = 0;
                        //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
                        noteDroitAuteur.TauxAVD = 0;
                        noteDroitAuteur.TauxAVP = 0;
                        noteDroitAuteur.TauxCotFormationProf = 0;
                        noteDroitAuteur.TauxCSGDeductible = 0;
                        noteDroitAuteur.TauxCSGNonDeductible = 0;
                        noteDroitAuteur.TauxRDSNonDeductible = 0;
                        noteDroitAuteur.TauxRACD = 0;
                        noteDroitAuteur.TauxRAAP = 0;
                    }
                    break;
                case EnumTypePersonne.AYANT_DROIT:
                    using (EFDbContext _context = new EFDbContext())
                    {
                        Ayant_droit ayantDroitItem = _context.Ayant_droit.FirstOrDefault(a => a.AYAN_ID == factureItem.FARE_TIER_PAYE && a.SOCI_CODE == SocieteCode);
                        if (ayantDroitItem == null)
                        {
                            return noteDroitAuteur;
                        }

                        if (ayantDroitItem.AYAN_TVA.IsTrue())
                        {
                            noteDroitAuteur.FlagTVA = true;
                            noteDroitAuteur.TauxTVA2 = 0;
                        }
                        else
                        {
                            noteDroitAuteur.FlagTVA = false;
                            noteDroitAuteur.TauxTVA2 = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_TVA2) * 100;
                        }
                        noteDroitAuteur.TauxTVA1 = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_TVA1) * 100;
                        noteDroitAuteur.TauxAgessa = 0;
                        //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
                        noteDroitAuteur.TauxAVD = 0;
                        noteDroitAuteur.TauxAVP = 0;
                        noteDroitAuteur.TauxCotFormationProf = 0;
                        noteDroitAuteur.TauxCSGDeductible = 0;
                        noteDroitAuteur.TauxCSGNonDeductible = 0;
                        noteDroitAuteur.TauxRDSNonDeductible = 0;
                        noteDroitAuteur.TauxRACD = 0;
                        noteDroitAuteur.TauxRAAP = 0;
                    }
                    break;
            }
            noteDroitAuteur.AssietteTVA1 = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_TVA1);
            noteDroitAuteur.AssietteTVA2 = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_TVA2);
            noteDroitAuteur.AssietteAgessa = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AGESSA);
            //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
            noteDroitAuteur.AssietteAVD = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AVD);
            noteDroitAuteur.AssietteAVP = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_AVP);
            noteDroitAuteur.AssietteCotFormationProf = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CFP);
            noteDroitAuteur.AssietteCSGDeductible = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSGD);
            noteDroitAuteur.AssietteCSGNonDeductible = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CSG);
            noteDroitAuteur.AssietteRDSNonDeductible = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_CRDS);
            noteDroitAuteur.AssietteRACD = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_RACD);
            noteDroitAuteur.AssietteRAAP = getChargesSocialeAssiette(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_RAAP);
            noteDroitAuteur.MntAcompteVerse = 0;
            noteDroitAuteur.MntBrutHT = factureItem.FARE_MONT_BRUT_HT;

            // SST : 04/10/2021
            // Il faudrait que pour tous les auteurs nés en 1954 et avant,
            // // la cotisation RAAP n’apparaisse plus sur la note de droits. En effet,
            //// // les auteurs de 67 ans et plus ne cotisent plus à la RAAP ( retraite ).
            //if (talent.TALE_DATE_NAIS != null)
            //{
            //    const int AuteurAge = 67;
            //    if (DateTime.Now.AddYears(-1 * AuteurAge) >= talent.TALE_DATE_NAIS.Value)
            //    {
            //        noteDroitAuteur.TauxRAAP = 0;
            //        noteDroitAuteur.TauxRAAPVisible = false;
            //    }
            //}

            if (talent.TALE_RETR == "O")
            {
                noteDroitAuteur.TauxRAAP = getChargesSocialeTaux(listChargesSociales, CST_ChargesSociales.STI_CHARGE_SOCIALE_RAAP_RET) * 100;

                noteDroitAuteur.TauxRAAPVisible = true;
            }




            //recuperation des props depuis l'echeance

            noteDroitAuteur = copyEcheanceAndFactureProp(factureItem, noteDroitAuteur);
            //Calcul des Mnt
            // SST : 13/01/2020
            noteDroitAuteur.TotalTalentDroitAuteur = _serviceEcheance.TalentTotalDroitAuteurBrut(talent.TALE_ID, factureItem.FARE_TIER_PAYE,
            //CurrentSociete.SOCI_EXCO_COUR_DEBU.Value.Year - 1);
            // SST : 22/01/2020
            // Mail Noureddine
            // donc sofiane il faut juste mettre l'année en cours dans ta requete au lieu de année -1, le reste tout est bon
            CurrentSociete.SOCI_EXCO_COUR_DEBU.Value.Year);
            noteDroitAuteur = calculMontant(noteDroitAuteur);

            return noteDroitAuteur;
            #region CODE VB6
            /*
             Select Case TypeActeur(t)
                Case TypePersonne.ACTEUR_NORMAL
                    If IIf(MaFacture.AssuTVA = "O", True, False) Then
                        .TVA AVEC
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA1)
                            f.TxTVA1 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA1 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA2)
                            f.TxTVA2 = 100 * Val(Replace(0, ",", "."))
                            f.AsTVA2 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_AGESSA)
                            f.TxAgessa = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsAgessa = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CFP)
                            f.TxCotFormationProf = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCotFormationProf = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSGD)
                            f.TxCSGDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCSGDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSG)
                            f.TxCSGNonDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCSGNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CRDS)
                            f.TxRDSNonDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsRDSNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RACD)
                            f.TxRACD = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsRACD = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RAAP)
                            f.TxRAAP = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsRAAP = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                    Else
                        .TVA SANS
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA1)
                            f.TxTVA1 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA1 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA2)
                            f.TxTVA2 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA2 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_AGESSA)
                            f.TxAgessa = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsAgessa = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CFP)
                            f.TxCotFormationProf = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCotFormationProf = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSGD)
                            f.TxCSGDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCSGDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSG)
                            f.TxCSGNonDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCSGNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CRDS)
                            f.TxRDSNonDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsRDSNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RACD)
                            f.TxRACD = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsRACD = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RAAP)
                            f.TxRAAP = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsRAAP = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                    End If
                    
                Case TypePersonne.ACTEUR_RETRAITE
                    If IIf(MaFacture.AssuTVA = "O", True, False) Then
                        .TVA AVEC
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA1)
                            f.TxTVA1 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA1 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA2)
                            f.TxTVA2 = 100 * Val(Replace(0, ",", "."))
                            f.AsTVA2 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_AGESSA)
                            f.TxAgessa = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsAgessa = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CFP)
                            f.TxCotFormationProf = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCotFormationProf = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSGD)
                            f.TxCSGDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCSGDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSG)
                            f.TxCSGNonDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCSGNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CRDS)
                            f.TxRDSNonDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsRDSNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RACD)
                            f.TxRACD = 100 * Val(Replace(0.01, ",", "."))
                            f.AsRACD = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RAAP)
                            f.TxRAAP = 100 * Val(Replace(0.01, ",", "."))
                            f.AsRAAP = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                    Else
                        .TVA SANS
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA1)
                            f.TxTVA1 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA1 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA2)
                            f.TxTVA2 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA2 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_AGESSA)
                            f.TxAgessa = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsAgessa = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CFP)
                            f.TxCotFormationProf = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCotFormationProf = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSGD)
                            f.TxCSGDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCSGDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSG)
                            f.TxCSGNonDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsCSGNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CRDS)
                            f.TxRDSNonDeductible = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsRDSNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RACD)
                            f.TxRACD = 100 * Val(Replace(0.01, ",", "."))
                            f.AsRACD = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RAAP)
                            f.TxRAAP = 100 * Val(Replace(0.01, ",", "."))
                            f.AsRAAP = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                    End If
                    
            Case TypePersonne.ACTEUR_ETRANGE
                    'If IIf(MaFacture.AssuTVA = "O", True, False) Then
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA1)
                            f.TxTVA1 = 100 * Val(Replace(0, ",", "."))
                            f.AsTVA1 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA2)
                            f.TxTVA2 = 100 * Val(Replace(0, ",", "."))
                            f.AsTVA2 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_AGESSA)
                            f.TxAgessa = 100 * Val(Replace(0, ",", "."))
                            f.AsAgessa = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CFP)
                            f.TxCotFormationProf = 100 * Val(Replace(0, ",", "."))
                            f.AsCotFormationProf = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSGD)
                            f.TxCSGDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsCSGDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSG)
                            f.TxCSGNonDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsCSGNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CRDS)
                            f.TxRDSNonDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsRDSNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RACD)
                            f.TxRACD = 100 * Val(Replace(0, ",", "."))
                            f.AsRACD = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RAAP)
                            f.TxRAAP = 100 * Val(Replace(0, ",", "."))
                            f.AsRAAP = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                    'End if
                Case TypePersonne.AYANT_DROIT
                    If IIf(cAyantDroit.UnAyantDroit(MaFacture.TiersPaye).TVA = "O", True, False) Then
                        .TVA AVEC
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA1)
                            f.TxTVA1 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA1 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA2)
                            f.TxTVA2 = 100 * Val(Replace(0, ",", "."))
                            f.AsTVA2 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_AGESSA)
                            f.TxAgessa = 100 * Val(Replace(0, ",", "."))
                            f.AsAgessa = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CFP)
                            f.TxCotFormationProf = 100 * Val(Replace(0, ",", "."))
                            f.AsCotFormationProf = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSGD)
                            f.TxCSGDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsCSGDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSG)
                            f.TxCSGNonDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsCSGNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CRDS)
                            f.TxRDSNonDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsRDSNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RACD)
                            f.TxRACD = 100 * Val(Replace(0, ",", "."))
                            f.AsRACD = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RAAP)
                            f.TxRAAP = 100 * Val(Replace(0, ",", "."))
                            f.AsRAAP = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                    Else
                        .TVA SANS
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA1)
                            f.TxTVA1 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA1 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_TVA2)
                            f.TxTVA2 = 100 * Val(Replace(.Taux, ",", "."))
                            f.AsTVA2 = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_AGESSA)
                            f.TxAgessa = 100 * Val(Replace(0, ",", "."))
                            f.AsAgessa = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CFP)
                            f.TxCotFormationProf = 100 * Val(Replace(0, ",", "."))
                            f.AsCotFormationProf = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSGD)
                            f.TxCSGDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsCSGDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CSG)
                            f.TxCSGNonDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsCSGNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_CRDS)
                            f.TxRDSNonDeductible = 100 * Val(Replace(0, ",", "."))
                            f.AsRDSNonDeductible = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RACD)
                            f.TxRACD = 100 * Val(Replace(0, ",", "."))
                            f.AsRACD = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                        With cService.RecupChargeSociale(STI_CHARGE_SOCIALE_RAAP)
                            f.TxRAAP = 100 * Val(Replace(0, ",", "."))
                            f.AsRAAP = 100 * Val(Replace(.PourcentageBrut, ",", "."))
                        End With
                    End If
            End Select
    
    
            .MntAcompteVerse = 0
            .MntBrutHT = CSng(MaFacture.MontantHT)

             */
            #endregion
        }
        public decimal? RelanceFacture(decimal NumeroFact,
            string Commentaire, bool Supprime)
        {
            DateTime today = DateTime.Now;
            string szSQL;
            decimal? nbLignesAffectes = null;
            if (Supprime)
            {
                szSQL = "UPDATE FACTURE_REMUNERATION "
                    + "SET FARE_DATE_RAPP = Null,"
                    + "    FARE_NOMB_RAPP = Null ,"
                    + "    FARE_COMM_RAPP = '',"
                    + $"    FARE_OPER_CODE = '{CurrentUser.UserLogin}',"
                    + $"    FARE_DATE_MODI = '{today.GetDateValue()}'"
                    + $" WHERE (FARE_NUME = '{NumeroFact}'"
                    + $" OR   FARE_NUME = '{NumeroFact}*')"
                    + $" AND SOCI_CODE ='{SocieteCode}'";
            }
            else
            {
                szSQL = "UPDATE FACTURE_REMUNERATION "
                    + $"SET FARE_DATE_RAPP = '{today.GetDateValue()}',"
                    + "    FARE_NOMB_RAPP ="
                    + "    (CASE WHEN FARE_NOMB_RAPP IS NULL THEN  1 "
                    + "         ELSE FARE_NOMB_RAPP+1 END) ,"
                    + $"    FARE_COMM_RAPP = '{Commentaire.FormatSql()}',"
                    + $"    FARE_OPER_CODE = '{CurrentUser.UserLogin}',"
                    + $"    FARE_DATE_MODI = '{today.GetDateValue()}'"
                    + $" WHERE (FARE_NUME = '{NumeroFact}'"
                    + $" OR   FARE_NUME = '{NumeroFact}*')"
                    + $" AND SOCI_CODE ='{SocieteCode}'";
            }
            using (EFDbContext _context = new EFDbContext())
            {
                nbLignesAffectes = _context.Database.ExecuteSqlCommand(szSQL);
            }
            return nbLignesAffectes;
        }
        private decimal? getChargesSocialeAssiette(List<VMCHARGES_SOCIALES> listChargesSociales, string chargesSocialeCode)
        {
            return listChargesSociales.Where(i => i.CHAR_SOCI_CODE == chargesSocialeCode).FirstOrDefault()?.CHAR_SOCI_POUR_BRUT * 100;
        }
        private decimal? getChargesSocialeTaux(List<VMCHARGES_SOCIALES> listChargesSociales, string chargesSocialeCode)
        {
            return listChargesSociales.Where(i => i.CHAR_SOCI_CODE == chargesSocialeCode).FirstOrDefault()?.CHAR_SOCI_TAUX;
        }
        private decimal? getChargesSocialePourcentageBrut(List<VMCHARGES_SOCIALES> listChargesSociales, string chargesSocialeCode)
        {
            return listChargesSociales.Where(i => i.CHAR_SOCI_CODE == chargesSocialeCode).FirstOrDefault()?.CHAR_SOCI_POUR_BRUT;
        }
        private EnumTypePersonne typeActeur(VMTalent talent)
        {
            EnumTypePersonne typeActeur = EnumTypePersonne.ACTEUR_NORMAL;
            if (talent.TALE_RETR == "N" && talent.TALE_RESI_FRAN == "O" && talent.TALE_DCD != "O")
            {
                //Cas normal
                typeActeur = EnumTypePersonne.ACTEUR_NORMAL;
            }
            else
            {
                if (talent.TALE_RETR == "O" && talent.TALE_RESI_FRAN == "O" && talent.TALE_DCD != "O")
                {
                    //Cas retraité
                    typeActeur = EnumTypePersonne.ACTEUR_RETRAITE;
                }
                else
                {
                    if (talent.TALE_RESI_FRAN == "N" && talent.TALE_DCD != "O")
                    {
                        //Cas Etrangé
                        typeActeur = EnumTypePersonne.ACTEUR_ETRANGE;
                    }
                    else
                    {
                        if (talent.TALE_DCD == "O")
                        {
                            //Cas Ayant-droit
                            typeActeur = EnumTypePersonne.AYANT_DROIT;
                        }
                    }
                }
            }
            return typeActeur;
        }

        private VMNoteDroitAuteur copyEcheanceAndFactureProp(VMFacture_Remuneration factureItem, VMNoteDroitAuteur noteDroitAuteur)
        {
            using (EFDbContext ctx = new EFDbContext())
            {
                Echeance echeance = ctx.Echeance.FirstOrDefault(e => e.ECHE_ID == factureItem.ECHE_ID);
                if (echeance != null)
                {
                    noteDroitAuteur.AFFA_ID = echeance.AFFA_ID;
                    noteDroitAuteur.ECHE_ID = echeance.ECHE_ID;
                    noteDroitAuteur.FARE_DATE_EDIT = factureItem.FARE_DATE_EDIT;
                    noteDroitAuteur.FARE_TIER_PAYE = factureItem.FARE_TIER_PAYE;
                    noteDroitAuteur.ECHE_RANG = echeance.ECHE_RANG;
                }
                return noteDroitAuteur;
            }
        }

        private VMNoteDroitAuteur calculMontant(VMNoteDroitAuteur noteDroitAuteur)
        {
            //const decimal PLAFOND_DROIT_AUTEUR_ANNUEL = 41136;
            //NBA Mettre cette variable dans la base comme ça on ne livre pas une nouvelle version chaque fois qu'on modifié cette variable
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            decimal PLAFOND_DROIT_AUTEUR_ANNUEL = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPlafondDroitAuteurAnnuelAgessa).GetDecimalValue();

            // Taux / assiette absents (ex. RAPP non paramétrée pour le talent) = 0 : sinon un seul null
            // rend null tout le calcul et le NET, le NET à payer et le NET imposable s'affichent à 0.
            noteDroitAuteur.MntBrutHT = noteDroitAuteur.MntBrutHT ?? 0;
            noteDroitAuteur.MntAcompteVerse = noteDroitAuteur.MntAcompteVerse ?? 0;
            noteDroitAuteur.TauxTVA1 = noteDroitAuteur.TauxTVA1 ?? 0;
            noteDroitAuteur.TauxTVA2 = noteDroitAuteur.TauxTVA2 ?? 0;
            noteDroitAuteur.TauxAgessa = noteDroitAuteur.TauxAgessa ?? 0;
            noteDroitAuteur.TauxAVD = noteDroitAuteur.TauxAVD ?? 0;
            noteDroitAuteur.TauxAVP = noteDroitAuteur.TauxAVP ?? 0;
            noteDroitAuteur.TauxCotFormationProf = noteDroitAuteur.TauxCotFormationProf ?? 0;
            noteDroitAuteur.TauxCSGDeductible = noteDroitAuteur.TauxCSGDeductible ?? 0;
            noteDroitAuteur.TauxCSGNonDeductible = noteDroitAuteur.TauxCSGNonDeductible ?? 0;
            noteDroitAuteur.TauxRDSNonDeductible = noteDroitAuteur.TauxRDSNonDeductible ?? 0;
            noteDroitAuteur.TauxRACD = noteDroitAuteur.TauxRACD ?? 0;
            noteDroitAuteur.TauxRAAP = noteDroitAuteur.TauxRAAP ?? 0;
            noteDroitAuteur.AssietteTVA1 = noteDroitAuteur.AssietteTVA1 ?? 0;
            noteDroitAuteur.AssietteTVA2 = noteDroitAuteur.AssietteTVA2 ?? 0;
            noteDroitAuteur.AssietteAgessa = noteDroitAuteur.AssietteAgessa ?? 0;
            noteDroitAuteur.AssietteAVD = noteDroitAuteur.AssietteAVD ?? 0;
            noteDroitAuteur.AssietteAVP = noteDroitAuteur.AssietteAVP ?? 0;
            noteDroitAuteur.AssietteCotFormationProf = noteDroitAuteur.AssietteCotFormationProf ?? 0;
            noteDroitAuteur.AssietteCSGDeductible = noteDroitAuteur.AssietteCSGDeductible ?? 0;
            noteDroitAuteur.AssietteCSGNonDeductible = noteDroitAuteur.AssietteCSGNonDeductible ?? 0;
            noteDroitAuteur.AssietteRDSNonDeductible = noteDroitAuteur.AssietteRDSNonDeductible ?? 0;
            noteDroitAuteur.AssietteRACD = noteDroitAuteur.AssietteRACD ?? 0;
            noteDroitAuteur.AssietteRAAP = noteDroitAuteur.AssietteRAAP ?? 0;

            noteDroitAuteur.MntTVA1 = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteTVA1 / 100)) * (noteDroitAuteur.TauxTVA1 / 100);
            noteDroitAuteur.MntTVA2 = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteTVA2 / 100)) * (noteDroitAuteur.TauxTVA2 / 100);

            noteDroitAuteur.MntTTC = noteDroitAuteur.MntBrutHT + noteDroitAuteur.MntTVA1 - noteDroitAuteur.MntTVA2;

            noteDroitAuteur.MntAgessa = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteAgessa / 100)) * (noteDroitAuteur.TauxAgessa / 100);
            //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
            noteDroitAuteur.MntAVD = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteAVD / 100)) * (noteDroitAuteur.TauxAVD / 100);

            // La cotisation 0.4% Agessa déplafonnée n’existe plus en 2020.
            // Merci de la supprimer en effet.
            noteDroitAuteur.AssietteAVD = 0;
            noteDroitAuteur.TauxAVDEnabled = false;

            if (noteDroitAuteur.TotalTalentDroitAuteur > PLAFOND_DROIT_AUTEUR_ANNUEL)
            {
                // SST 20/01/2020 
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/823
                // Bloquer la case Assurance vieillesse plafonnée à 6.9 lorsque le montant global 
                // des droits d'auteur du talent atteint le montant de 41 136 € bruts.
                // Dans ce cas, le MntAVP sera 0 car plafond dépassé
                //noteDroitAuteur.TauxAVP = 6.9M;
                // SST: 06/02/2020
                //exactement mais juste une petite remarque ce n'est plus 6,9 
                // mais c'est 6,15 c'est une contante récuperer de la base  dans la GDM ->parametrage
                // charges sociales =>AVP
                noteDroitAuteur.AssietteAVP = 0;
                noteDroitAuteur.TauxAVPEnabled = false;
                noteDroitAuteur.MntAVP = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteAVP / 100)) * (noteDroitAuteur.TauxAVP / 100);
            }
            else
            {
                if (noteDroitAuteur.TotalTalentDroitAuteur + noteDroitAuteur.MntBrutHT > PLAFOND_DROIT_AUTEUR_ANNUEL)
                {
                    // SST 30/01/2020 : Suite demande supplémentaire ArtMedia du 29/01/2020 expliquée par NBA sur Skype
                    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/823 : NOUVELLE REGLE DE GESTION
                    // Si la somme entre le cumul droit d'auteur et le Brut Ht de la NDA en cours dépassent le plafond : 
                    // Dans ce cas, pour calculer MntAVP, ne pas utiliser la base du brut HT du NDA en cours 
                    // mais plutôt le reliquat entre le PLAFOND_DROIT_AUTEUR_ANNUEL et le cumul droit d'auteur
                    decimal baseBrutHT = PLAFOND_DROIT_AUTEUR_ANNUEL - noteDroitAuteur.TotalTalentDroitAuteur;
                    noteDroitAuteur.MntAVP = (baseBrutHT * (noteDroitAuteur.AssietteAVP / 100)) * (noteDroitAuteur.TauxAVP / 100);
                    noteDroitAuteur.TauxAVPEnabled = true;
                }
                else
                {
                    // SST 30/01/2020 : Suite demande supplémentaire ArtMedia du 29/01/2020 expliquée par NBA sur Skype
                    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/823 : NOUVELLE REGLE DE GESTION
                    // Si la somme entre le cumul droit d'auteur et le Brut Ht de la NDA en cours ne dépassent pas le plafond : 
                    // Dans ce cas, le calcul ne change pas - ne pas toucher ni TauxAVP ni AssietteAVP
                    noteDroitAuteur.MntAVP = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteAVP / 100)) * (noteDroitAuteur.TauxAVP / 100);
                    noteDroitAuteur.TauxAVPEnabled = true;
                }
            }
            
            noteDroitAuteur.MntCotFormationProf = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteCotFormationProf / 100)) * (noteDroitAuteur.TauxCotFormationProf / 100);
            noteDroitAuteur.MntCSGDeductible = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteCSGDeductible / 100)) * (noteDroitAuteur.TauxCSGDeductible / 100);
            noteDroitAuteur.MntCSGNonDeductible = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteCSGNonDeductible / 100)) * (noteDroitAuteur.TauxCSGNonDeductible / 100);
            noteDroitAuteur.MntRDSNonDeductible = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteRDSNonDeductible / 100)) * (noteDroitAuteur.TauxRDSNonDeductible / 100);
            noteDroitAuteur.MntRACD = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteRACD / 100)) * (noteDroitAuteur.TauxRACD / 100);
            noteDroitAuteur.MntRAAP = (noteDroitAuteur.MntBrutHT * (noteDroitAuteur.AssietteRAAP / 100)) * (noteDroitAuteur.TauxRAAP / 100);

            //noteDroitAuteur.MntNet = noteDroitAuteur.MntTTC - (noteDroitAuteur.MntAgessa + noteDroitAuteur.MntCotFormationProf + noteDroitAuteur.MntCSGDeductible + noteDroitAuteur.MntCSGNonDeductible + noteDroitAuteur.MntRDSNonDeductible + noteDroitAuteur.MntRACD + noteDroitAuteur.MntRAAP);
            //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
            noteDroitAuteur.MntNet = noteDroitAuteur.MntTTC - (noteDroitAuteur.MntAVD + noteDroitAuteur.MntAVP + noteDroitAuteur.MntCotFormationProf + noteDroitAuteur.MntCSGDeductible + noteDroitAuteur.MntCSGNonDeductible + noteDroitAuteur.MntRDSNonDeductible + noteDroitAuteur.MntRACD + noteDroitAuteur.MntRAAP);
            noteDroitAuteur.MntNetPaye = noteDroitAuteur.MntNet - noteDroitAuteur.MntAcompteVerse;

            if (noteDroitAuteur.FlagTVA)
            {
                noteDroitAuteur.MntNetImpossable = noteDroitAuteur.MntNet - noteDroitAuteur.MntTVA1 + noteDroitAuteur.MntCSGNonDeductible + noteDroitAuteur.MntRDSNonDeductible;
            }
            else
            {
                noteDroitAuteur.MntNetImpossable = noteDroitAuteur.MntNet + noteDroitAuteur.MntCSGNonDeductible + noteDroitAuteur.MntRDSNonDeductible;
            }

            noteDroitAuteur.MntAgessaPartPatronal = noteDroitAuteur.MntBrutHT * new decimal(1.1) / 100;

            if (noteDroitAuteur.TauxRACD == 6)
            {
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/863
                // SST : 21/01/2021
                // Merci de modifier le taux à 3% au lieu de 2 sur toutes les notes de droits. FACTURATION TALENTS / NDA
                noteDroitAuteur.MntRACDPartPatronal = noteDroitAuteur.MntBrutHT * 3 / 100;
            }
            else
            {
                noteDroitAuteur.MntRACDPartPatronal = 0;
            }

            noteDroitAuteur.MntTVA1 = getDecimalRound2(noteDroitAuteur.MntTVA1);
            noteDroitAuteur.MntTVA2 = getDecimalRound2(noteDroitAuteur.MntTVA2);
            noteDroitAuteur.MntTTC = getDecimalRound2(noteDroitAuteur.MntTTC);
            noteDroitAuteur.MntAgessa = getDecimalRound2(noteDroitAuteur.MntAgessa);
            //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
            noteDroitAuteur.MntAVD = getDecimalRound2(noteDroitAuteur.MntAVD);
            noteDroitAuteur.MntAVP = getDecimalRound2(noteDroitAuteur.MntAVP);
            noteDroitAuteur.MntCotFormationProf = getDecimalRound2(noteDroitAuteur.MntCotFormationProf);
            noteDroitAuteur.MntCSGDeductible = getDecimalRound2(noteDroitAuteur.MntCSGDeductible);
            noteDroitAuteur.MntCSGNonDeductible = getDecimalRound2(noteDroitAuteur.MntCSGNonDeductible);
            noteDroitAuteur.MntRDSNonDeductible = getDecimalRound2(noteDroitAuteur.MntRDSNonDeductible);
            noteDroitAuteur.MntRACD = getDecimalRound2(noteDroitAuteur.MntRACD);
            noteDroitAuteur.MntRAAP = getDecimalRound2(noteDroitAuteur.MntRAAP);
            noteDroitAuteur.MntNet = getDecimalRound2(noteDroitAuteur.MntNet);
            noteDroitAuteur.MntNetPaye = getDecimalRound2(noteDroitAuteur.MntNetPaye);
            noteDroitAuteur.MntNetImpossable = getDecimalRound2(noteDroitAuteur.MntNetImpossable);
            noteDroitAuteur.MntAgessaPartPatronal = getDecimalRound2(noteDroitAuteur.MntAgessaPartPatronal);
            noteDroitAuteur.MntRACDPartPatronal = getDecimalRound2(noteDroitAuteur.MntRACDPartPatronal);

            // SST  / MCA 10/04/2018
            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/300
            // NBA fiche 731 le 22/02/2019
            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/731
            if (noteDroitAuteur.MntRACD.GetDecimalValue() == 0 && noteDroitAuteur.MntRAAP.GetDecimalValue() == 0)
            {
                noteDroitAuteur.MntRACDPartPatronal = 0;
            }
            /*if (noteDroitAuteur.MntRAAP.GetDecimalValue() == 0)
            {
                noteDroitAuteur.MntAgessaPartPatronal = 0;
            }*/

            return noteDroitAuteur;
        }

        private decimal getDecimalRound2(decimal? value)
        {
            if (value == null)
                return new decimal(0);
            else
                return decimal.Round(value.Value, 2);
        }
    }
}
