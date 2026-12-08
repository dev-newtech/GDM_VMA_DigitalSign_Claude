using Ngdm.App.Business.Base;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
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
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Compteurs
{
    public class ServiceFactureCommission : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        MappingContext<AutoMapperComptaConfig> _mappingContext = null;

        public ServiceFactureCommission(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperComptaConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
        }
        public void SaveComment(decimal idFact, string comment)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "UPDATE FACTURE_COMMISSION"
                  + $" SET FACO_COMM={comment.ToSqlValue()} "
                  + $" WHERE FACO_ID= {idFact} ";
                _context.Database.ExecuteSqlCommand(strSQL);
            }
        }

        public List<VMFacture_Commission> Liste(ISearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMFacture_Commission> listViewModel = new List<VMFacture_Commission>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                StringBuilder strSQLOrderBy = new StringBuilder();

                strSQLSelect.AppendLine(" SELECT FACO_ID,FACO_TYPE_FACT,FACO_RANG,FACO_STAT,FACO_MONT_HT, ");
                strSQLSelect.AppendLine(" Contractant.CONT_NOM as PAYEUR_FULL_NAME,");
                strSQLSelect.AppendLine(" FACTURE_COMMISSION.TVA_CODE,FACO_TVA_TAUX, ");
                strSQLSelect.AppendLine(" FACO_MONT_TVA, FACO_MONT_TTC, FACO_MODE_REGL, FACO_NUME, ");
                strSQLSelect.AppendLine(" FACO_MONN_CODE, FACO_TIER_PAYR,  COMP_CODE, FACO_COMM, ");//Facture_Commission.FACO_TIER_PAYE,
                strSQLSelect.AppendLine(" FACO_DATE,FACO_REFE, ");
                strSQLSelect.AppendLine(" FACO_DATE_EDIT, FACO_COMP, FACO_DATE_COMP, FACO_JNAL, FACO_NUME_PIEC, ");
                strSQLSelect.AppendLine(" FACO_DATE_MODI, FACO_DATE_CREA, FACO_OPER_CODE, FACO_COMP_VENT, ");
                strSQLSelect.AppendLine(" FACO_COMP_TVA_COLL, FACO_COMP_TVA_PAYE, FACO_DATE_RAPP, FACO_NOMB_RAPP, ");
                strSQLSelect.AppendLine(" FACO_MODE_COMP, FACO_MODE_COMP, ECHE_ID, FACO_DATE_EXIG, ");
                strSQLSelect.AppendLine(" Facture_Commission.SOCI_CODE, FACO_MODE_COMP, Facture_Commission.LOCA_FISC_CODE, ");
                strSQLSelect.AppendLine(" FACO_TYPE_ADR, ANNEE_COMPTA ");


                //strSQLSelect.AppendLine(" , (select max(faco_nume) from FACTURE_COMMISSION as Fact2");
                //strSQLSelect.AppendLine($"  where Fact1.faco_rang=Fact2.faco_rang and Fact1.faco_nume<>Fact2.faco_nume and ECHE_ID ='{critere.CritereItemId}' ) as FactPrec ");
                //strSQLSelect.AppendLine($" ,(SELECT MAX(FACO_ID)  FROM Facture_commission WHERE ECHE_ID ='{critere.CritereItemId}' GROUP BY ECHE_ID) as maxi_id");


                strSQLFrom.AppendLine(" FROM Facture_Commission ");
                strSQLFrom.AppendLine($" LEFT JOIN Contractant ON Contractant.CONT_ID = Facture_Commission.FACO_TIER_PAYR ");
                strSQLFrom.AppendLine($" LEFT JOIN TVA ON TVA.SOCI_CODE = '{SocieteCode}' AND TVA.TVA_CODE = Facture_Commission.TVA_CODE ");

                strSQLWhere.AppendLine($" AND Facture_Commission.ECHE_ID = '{critere.CritereItemId}'");

                strSQLOrderBy.AppendLine($" ORDER BY FACO_RANG ");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMFacture_Commission>(sqlDb).ToList();

                return listViewModel;
            }
        }
        public VMFacture_Commission GetFacture_CommissionById(string NumFacture)
        {
            // SST : http://nbconseil-helpdesk.com/cockpit/tickets/edit/427
            // Encore une fois j'ai voulu solder un virement mais la GDM Web n'a pas trouvé la facture alors qu'elle existe bien.
            NumFacture = NumFacture.Trim();

            VMFacture_Commission vMFacture_Commission = null;
            using (EFDbContext _context = new EFDbContext())
            {
                Facture_Commission model = _context.Facture_Commission.FirstOrDefault(e => (e.FACO_NUME == NumFacture || e.FACO_NUME == NumFacture + "*") && e.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    vMFacture_Commission = _mappingContext.GetViewModel<Facture_Commission, VMFacture_Commission>(model);
                }
            }
            return vMFacture_Commission;
        }
        public List<VMDataRule> ControleSuppression(VMFacture_Commission item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            #region codeVb6

            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                if (item.FACO_STAT == CST_Factures.STI_AVOIR ||
                   item.FACO_STAT == CST_Factures.STI_FACTURE)
                {
                    modelStateErrorList.Add(new VMDataRule("Impossible de supprimer une facture ou un avoir."));
                }
                return modelStateErrorList;
            }
        }

        public VMModelStateError ControleReprise(decimal? eche_id)
        {
            VMModelStateError modelStateError = new VMModelStateError();
            ServiceEcheance serviceEcheance = new ServiceEcheance(CurrentUser);

            VMEcheance echeanceItem = serviceEcheance.GetEcheanceById(eche_id);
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

        public VMFacture_Commission Reprise(decimal? idEcheance)
        {
            ServiceEcheance serviceEcheance = new ServiceEcheance(CurrentUser);
            VMEcheance viewModelEcheance = serviceEcheance.GetEcheanceById(idEcheance);
            VMFacture_Commission viewModel = new VMFacture_Commission();
            viewModel.ECHE_ID = idEcheance.GetDecimalValue();
            viewModel = RecupInfoEcheance(viewModel, viewModelEcheance);
            viewModel = MettreAjourMontFacture(viewModel);
            viewModel.FactureAction = EnumFactureCommissionAction.Reprise;
            return viewModel;
        }

        public VMFacture_Commission GetFactureCommissionByIdEcheance(decimal? idEcheance)
        {
            VMFacture_Commission viewModelFactCommission = null;
            using (EFDbContext _context = new EFDbContext())
            {
                Facture_Commission model = _context.Facture_Commission.FirstOrDefault(e => e.ECHE_ID == idEcheance && e.SOCI_CODE == SocieteCode);
                if (model != null)
                {
                    viewModelFactCommission = _mappingContext.GetViewModel<Facture_Commission, VMFacture_Commission>(model);

                }
                return viewModelFactCommission;
            }
        }

        public VMFacture_Commission RecupInfoEcheance(VMFacture_Commission viewModelFacture, VMEcheance viewModelEcheance)
        {
            ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
            #region
            /*With FeuilleAppelante
    txtMontHT = .txtMontComm
    txtTVA = .TxtTauxTVAComm
    txtMontTVA = .txtMontTvaComm
    txtTTC = .txtMontCommTTC
    txtDateEXig = .txtDateEche
    txtLocaFisc = .txtLocaFisc
    txtTiersPayeur = .txtTiersPayeur

    Call txtTiersPayeur_Change
    cboCodeTVA.BoundText = .cboCodeTVA.BoundText
    cboCompt.BoundText = .cboCompt.BoundText
    
End With*/
            /*
             If txtLibelleTiersPayeur <> "" Then
                        If bTva = False Then
                            Call FeuilleAppelante.FeuilleAppelante.cEcheance.RecupTvaContractant(CodeSociete, txtTiersPayeur, TauxTVA, CodeTVA, LocaFisc, ComptVente, ComptTVAColl, ComptTVAPaye)
                            txtLocaFisc = LocaFisc
                            'NBA fiche 1785 le 24/02/2014 mise ne commentaire des 2 lignes ci dessous
                            'cboCodeTVA.BoundText = CodeTVA
                            'txtTVA = TauxTVA
                            txtMontTVA = ConvertEnMontant(ConvertEnMontant(TesterChaineVide(txtMontHT, "0")) * ConvertEnMontant(TesterChaineVide(txtTVA, "0")) / 100)
                            txtTTC = ConvertEnMontant(ConvertEnMontant(txtMontTVA) + ConvertEnMontant(TesterChaineVide(txtMontHT, "0")))
                            txtComptVente = ComptVente
                            txtComptTVAColl = ComptTVAColl
                            txtComptTVAApaye = ComptTVAPaye
                        End If

                         */
            #endregion
            viewModelFacture.FACO_MONT_HT = viewModelEcheance.ECHE_COMM_MONT;
            viewModelFacture.FACO_TVA_TAUX = viewModelEcheance.ECHE_COMM_TAUX_TVA;
            viewModelFacture.FACO_MONT_TVA = viewModelEcheance.ECHE_COMM_MONT_TVA;
            viewModelFacture.FACO_MONT_TTC = viewModelEcheance.ECHE_COMM_TTC;
            viewModelFacture.FACO_DATE_EXIG = viewModelEcheance.ECHE_DATE;
            viewModelFacture.LOCA_FISC_CODE = viewModelEcheance.LOCA_FISC_CODE;
            //MCA : 06/062018 --> ticket 440
            viewModelFacture.FACO_TIER_PAYR = viewModelEcheance.ECHE_TIER_PAYR;
            viewModelFacture.PAYEUR_FULL_NAME = viewModelEcheance.PAYEUR_NOM;
            //
            if (viewModelFacture.FACO_TIER_PAYR != null)
            {   //voir avec sst (If bTva = False Then)
                VMTVA item = serviceContractant.GetTvaContractant(viewModelFacture.FACO_TIER_PAYR);
                viewModelFacture.LOCA_FISC_CODE = item.LOCA_FISC_CODE;
                viewModelFacture.FACO_MONT_TVA = viewModelFacture.FACO_MONT_HT.GetDecimalValue() * viewModelFacture.FACO_TVA_TAUX.GetDecimalValue() / 100;
                viewModelFacture.FACO_MONT_TTC = viewModelFacture.FACO_MONT_TVA.GetDecimalValue() + viewModelFacture.FACO_MONT_HT.GetDecimalValue();
                viewModelFacture.FACO_COMP_VENT = item.TVA_COMP_VENT;
                viewModelFacture.FACO_COMP_TVA_COLL = item.TVA_COMP_TVA_COLL;
                viewModelFacture.FACO_COMP_TVA_PAYE = item.TVA_COMP_TVA_PAYE;
            }

            viewModelFacture.TVA_CODE = viewModelEcheance.TVA_CODE;
            viewModelFacture.COMP_CODE = viewModelEcheance.COMP_CODE;
            return viewModelFacture;
        }


        private string DernierStatutFacturation(VMEcheance viewModelEcheance)
        {
            string dernierStatutFac = "";

            using (EFDbContext _context = new EFDbContext())
            {
                List<Facture_Commission> listModel = _context.Facture_Commission.Where(t => t.ECHE_ID == viewModelEcheance.ECHE_ID).ToList();
                if (listModel.Any() == false)
                {
                    return "";
                }
                dernierStatutFac = listModel.OrderByDescending(t => t.FACO_ID).FirstOrDefault()?.FACO_STAT;
                return dernierStatutFac;
            }
        }

        public VMModelStateError ControleCreate_FactureCommission(VMEcheance viewModelEcheance)
        {
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            VMModelStateError modelStateError = new VMModelStateError();
            //MCA :http://nbconseil-helpdesk.com/cockpit/tickets/edit/358
            //VMEcheance viewModelEcheance = _serviceEcheance.GetEcheanceById(item.ECHE_ID);
            string dernierStatutFac = DernierStatutFacturation(viewModelEcheance);

            if (_serviceEcheance.NbrTotalFactureCommission(viewModelEcheance) == 19)
            {
                modelStateError.FieldName = "Echéance";
                modelStateError.FieldError = "Le nombre maximum de facture est atteint, vous devez créer une nouvelle échéance.";
                return modelStateError;
            }
            if (dernierStatutFac == CST_Factures.STI_FACTURE)
            {
                if (viewModelEcheance.ECHE_COMM_CUMU.GetDecimalValue() != 0)
                {
                    modelStateError.FieldName = "Echéance : Encaissement Commission";
                    modelStateError.FieldError = "Impossible de créer un avoir car des réglements ont été effectués.";
                    return modelStateError;

                }
            }

            return modelStateError;
        }


        public VMFacture_Commission Create_FactureCommission(VMEcheance viewModelEcheance)
        {
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            VMTVA item = null;
            //MCA http://nbconseil-helpdesk.com/cockpit/tickets/edit/358
            //VMEcheance viewModelEcheance = _serviceEcheance.GetEcheanceById(viewModelFacture.ECHE_ID);

            //MCA 07/05/2018 :
            // S:\Ngdm\Recette\GDM – Compta – Tests SST 05-2018 
            //5.	Créer avoir sur facture commission,  
            // le compte de vente n’est pas renseigné et 
            // la référence facture n’est pas renseignée
            //VMFacture_Commission viewModelFacture = GetFactureCommissionByIdEcheance(viewModelEcheance.ECHE_ID);
            // SST / MCA 01/06/2018
            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/464
            // Ne plus faire GetFactureCommissionByIdEcheance
            VMFacture_Commission viewModelFacture = new VMFacture_Commission()
            {
                FACO_ID = 0,
                ECHE_ID = viewModelEcheance.ECHE_ID,
                COMP_CODE = null,
                TVA_CODE = null,
                FACO_RANG = 0,
                FACO_STAT = "",
                FACO_MONT_HT = 0,
                FACO_TVA_TAUX = 0,
                FACO_MONT_TVA = 0,
                FACO_MONT_TTC = 0,
                FACO_MODE_REGL = "",
                FACO_DATE_EXIG = null,
                FACO_NUME = null,
                FACO_MONN_CODE = "",
                FACO_TIER_PAYR = null,
                FACO_COMM = "",
                FACO_REFE = "",
                FACO_DATE_EDIT = null,
                FACO_COMP = "N",
                FACO_DATE_COMP = null,
                FACO_COMM_RAPP = "",
                FACO_DATE_RAPP = null,
                FACO_NOMB_RAPP = 0,
                FACO_CLASS_ID = null,
                ANNEE_COMPTA = "",

                SOCI_CODE = SocieteCode,
                FACO_DATE_CREA = DateTime.Now,
                FACO_DATE_MODI = DateTime.Now,
                FACO_OPER_CODE = CurrentUser.UserLogin
            };

            switch (CurrentSociete.SOCI_MODE)
            {
                case "T":
                    viewModelFacture.FACO_MODE_COMP = "ENCT";
                    break;
                case "G":
                    viewModelFacture.FACO_MODE_COMP = "ENGT";
                    break;
            }
            // Fabriquer la référence
            // .Reference = FeuilleAppelante.IdAffaire & "/" & tEcheance.Rang & "/" & tEcheance.ContractantId
            //viewModelFacture.FACO_REFE = $"{viewModelEcheance.AFFA_ID}/{viewModelEcheance.ECHE_RANG}/{viewModelEcheance.CONT_ID}";

            
            string dernierStatutFac = DernierStatutFacturation(viewModelEcheance);

            switch (dernierStatutFac)
            {
                case CST_Factures.STI_AVOIR:
                    viewModelFacture = RecupInfoEcheance(viewModelFacture, viewModelEcheance);
                    #region cboCodeTVA_Click() vb
                    /* cboCodeTVA_Click()
                     *  txtTVA = FeuilleAppelante.FeuilleAppelante.cEcheance.RecupTauxTva(cboCodeTVA.BoundText, CodeSociete, CompteVente, CompteTvaColl, CompteTvaPaye)
                        txtComptVente = CompteVente
                        txtComptTVAColl = CompteTvaColl
                        txtComptTVAApaye = CompteTvaPaye
                        txtMontTVA = Format(ConvertEnMontant(TesterChaineVide(txtMontHT, "0")) * ConvertEnMontant(TesterChaineVide(txtTVA, "0")) / 100, "0.00")
                        txtTTC = Format(ConvertEnMontant(TesterChaineVide(txtMontHT, "0")) + ConvertEnMontant(TesterChaineVide(txtMontTVA, "0")), "0.00")
  */
                    #endregion

                    #region voir avec sst : cboCodeTVA_Click
                    viewModelFacture = MettreAjourMontFacture(viewModelFacture);
                    #endregion

                    viewModelFacture.FactureAction = EnumFactureCommissionAction.CreationDemandeFactComm;
                    viewModelFacture.isEditable = true;
                    viewModelFacture.FACO_RANG = null;
                    viewModelFacture.FACO_STAT = "";
                    viewModelFacture.FACO_MODE_REGL = "";
                    // viewModelFacture.FACO_DATE_EXIG = FeuilleAppelante.txtDateEche;
                    viewModelFacture.FACO_COMM = "";
                    viewModelFacture.FACO_DATE_EDIT = null;
                    viewModelFacture.FACO_NUME = "";
                    break;
                case "FAC":
                    if (viewModelEcheance.ECHE_COMM_CUMU.GetDecimalValue() == 0)
                    {
                        // récupérer les data de la dernière facture
                        viewModelFacture = RecupDernierFactCommEcheance(viewModelEcheance.ECHE_ID);
                        viewModelFacture.FACO_COMP = CST_Common.STI_NON;
                        viewModelFacture.FactureAction = EnumFactureCommissionAction.CreationDemandeAvoirComm;
                        viewModelFacture.FACO_DATE_EDIT = null;
                        viewModelFacture.FACO_NUME = "";
                        viewModelFacture = SaveFactureCommission(viewModelFacture);
                        viewModelFacture.isEditable = false;
                    }

                    break;

                case "":
                default:
                    viewModelFacture.TVA_CODE = viewModelEcheance.TVA_CODE;
                    viewModelFacture.FactureAction = EnumFactureCommissionAction.CreationDemandeFactComm;
                    viewModelFacture = RecupInfoEcheance(viewModelFacture, viewModelEcheance);

                    #region voir avec sst : cboCodeTVA_Click
                    viewModelFacture = MettreAjourMontFacture(viewModelFacture);
                    #endregion
                    break;
            }

            return viewModelFacture;

        }
        /// <summary>
        /// cboCodeTVA_Click en vb
        /// </summary>
        /// <param name="viewModelFacture"></param>
        [StiMethodAttribute(STIClass = "frmFacture", Vb6Function = "cboCodeTVA_Click")]
        private VMFacture_Commission MettreAjourMontFacture(VMFacture_Commission viewModelFacture)
        {
            VMTVA item = null;
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            item = _serviceCommun.GetTVA(viewModelFacture.TVA_CODE);
            viewModelFacture.FACO_TVA_TAUX = item?.TVA_TAUX;
            viewModelFacture.FACO_MONT_TVA = viewModelFacture.FACO_MONT_HT.GetDecimalValue() * viewModelFacture.FACO_TVA_TAUX.GetDecimalValue() / 100;
            viewModelFacture.FACO_MONT_TTC = viewModelFacture.FACO_MONT_TVA.GetDecimalValue() + viewModelFacture.FACO_MONT_HT.GetDecimalValue();
            viewModelFacture.FACO_COMP_VENT = item?.TVA_COMP_VENT;
            viewModelFacture.FACO_COMP_TVA_COLL = item?.TVA_COMP_TVA_COLL;
            viewModelFacture.FACO_COMP_TVA_PAYE = item?.TVA_COMP_TVA_PAYE;
            return viewModelFacture;
        }

        public VMModelStateError ControleSaisie(VMFacture_Commission item)
        {
            VMModelStateError modelStateError = new VMModelStateError();
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            ServiceContractant _serviceContractant = new ServiceContractant(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                switch (item.FactureAction)
                {
                    case EnumFactureCommissionAction.CreationDemandeAvoirComm:
                    case EnumFactureCommissionAction.EditionAvoirComm:
                        return modelStateError;
                    default:
                        break;
                }

                if (item.FACO_DATE_EXIG == null)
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
                if (item.FactureAction == EnumFactureCommissionAction.Reprise)
                {

                    if (item.FACO_DATE_EDIT == null)
                    {
                        modelStateError.FieldName = "Date de la facture";
                        modelStateError.FieldError = "Ce champs est obligatoire";
                        return modelStateError;

                    }
                    else if (item.FACO_DATE_EDIT >= DateTime.Parse(CST_Reprises.STI_DATE_REPRISE))
                    {
                        modelStateError.FieldName = "Date de la facture";
                        modelStateError.FieldError = $"La date de la facture doit être antérieure au {CST_Reprises.STI_DATE_REPRISE}";
                        return modelStateError;

                    }
                    else if (string.IsNullOrEmpty(item.FACO_NUME))
                    {
                        modelStateError.FieldName = "Numéro de facture";
                        modelStateError.FieldError = "Ce champs est obligatoire";
                        return modelStateError;
                    }
                    else if (item.FACO_NUME.Length < 6)
                    {
                        modelStateError.FieldName = "Numéro de facture";
                        modelStateError.FieldError = "Numéro de facture non valide.";
                        return modelStateError;
                    }
                    else if (long.Parse(item.FACO_NUME.Substring(0, 4)) >= CST_Reprises.STI_YEAR_REPRISE)
                    {
                        modelStateError.FieldName = "Numéro de facture";
                        modelStateError.FieldError = $"L'année du numéro de facture doit être inférieure à {CST_Reprises.STI_YEAR_REPRISE}";
                        return modelStateError;
                    }
                }
                if (item.TVA_CODE == null)
                {
                    modelStateError.FieldName = "Code Tva";
                    modelStateError.FieldError = "Ce champs est obligatoire";
                    return modelStateError;
                }
                // Récupérer l'échéance 
                VMEcheance echeanceViewModel = _serviceEcheance.GetEcheanceById(item.ECHE_ID);
                if (echeanceViewModel.ECHE_FARE_TIER_PAYR != item.FACO_TIER_PAYR
               && echeanceViewModel.ECHE_FARE_TIER_PAYR != null
               && item.FACO_TIER_PAYR != null)
                {
                    modelStateError.FieldName = "Tiers payeur";
                    modelStateError.FieldError = "Choix du tiers payeur impossible car il est différent de celui de la facture talent";
                    return modelStateError;
                }
                //contractant N'existe pas ?
                decimal? tierPayeur = item.FACO_TIER_PAYR != null ? item.FACO_TIER_PAYR : echeanceViewModel.CONT_ID;
                if (_serviceContractant.ContractantExiste(tierPayeur) == false)
                {
                    modelStateError.FieldName = "Tiers payeur";
                    modelStateError.FieldError = "Ce contractant n'existe pas.";

                }
                item.FACO_REFE = $"{echeanceViewModel.AFFA_ID}/{echeanceViewModel.ECHE_RANG}/{tierPayeur}";
                return modelStateError;

            }
        }

        public List<VMDataRule> ControleSaisieAvecForcage(VMFacture_Commission item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            VMItemDeleted itemDeletedComp = null;
            VMItemDeleted itemDeletedTVA = null;
            VMEcheance echeanceViewModel = _serviceEcheance.GetEcheanceById(item.ECHE_ID);
            using (EFDbContext _context = new EFDbContext())
            {
                itemDeletedComp = _serviceTabRef.TestSuppressionLogique<VMContact_compta>(item.COMP_CODE);
                if (itemDeletedComp.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le comptable sélectionné est supprimé depuis le {itemDeletedComp.DeleteDate.ToShortDate()}"));
                }

                itemDeletedTVA = _serviceTabRef.TestSuppressionLogique<VMTVA>(item.TVA_CODE.ToString());
                if (itemDeletedTVA.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule("Le code TVA est supprimé"));
                }

                if (item.FACO_TIER_PAYR != null
                     && item.FACO_TIER_PAYR != echeanceViewModel.CONT_ID
                     && item.FACO_TIER_PAYR != echeanceViewModel.AFFA_CONT_SUB_ID)
                {
                    modelStateErrorList.Add(new VMDataRule("Le tiers payeur saisie est différent du contractant de l'affaire et de son subrogé."));
                }
                return modelStateErrorList;
            }
        }
        private decimal GetNewRank(EFDbContext _context, decimal idEcheance)
        {
            VMFacture_Commission lastItem = RecupDernierFactCommEcheance(_context, idEcheance);
            if (lastItem == null)
            {
                return 1;
            }
            else
            {
                decimal? newRang = lastItem.FACO_RANG + 1;
                return newRang.Value;
            }
        }
        private VMFacture_Commission RecupDernierFactCommEcheance(decimal idEcheance)
        {
            VMFacture_Commission viewModel = null;
            decimal? dernierId = null;
            using (EFDbContext _context = new EFDbContext())
            {
                List<Facture_Commission> modelList = _context.Facture_Commission.Where(c => c.ECHE_ID == idEcheance).ToList();
                if (modelList != null && modelList.Any())
                {
                    dernierId = modelList.Max(c => c.FACO_ID);
                    Facture_Commission itemFact = modelList.FirstOrDefault(d => d.FACO_ID == dernierId);
                    viewModel = _mappingContext.GetViewModel<Facture_Commission, VMFacture_Commission>(itemFact);
                }
            }
            return viewModel;
        }
        private VMFacture_Commission RecupDernierFactCommEcheance(EFDbContext _context, decimal idEcheance)
        {
            VMFacture_Commission viewModel = null;
            decimal? dernierId = null;
            List<Facture_Commission> modelList = _context.Facture_Commission.Where(c => c.ECHE_ID == idEcheance).ToList();
            if (modelList != null && modelList.Any())
            {
                dernierId = modelList.Max(c => c.FACO_ID);
                Facture_Commission itemFact = modelList.FirstOrDefault(d => d.FACO_ID == dernierId);
                viewModel = _mappingContext.GetViewModel<Facture_Commission, VMFacture_Commission>(itemFact);
            }
            return viewModel;
        }
        public VMFacture_Commission SaveFactureCommission(VMFacture_Commission viewModel)
        {
            ServiceOperateur _serviceOperateur = new ServiceOperateur(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        switch (CurrentSociete.SOCI_MODE)
                        {
                            case "T":
                                viewModel.FACO_MODE_COMP = "ENCT";
                                break;
                            case "G":
                                viewModel.FACO_MODE_COMP = "ENGT";
                                break;
                        }
                        // SST 18/04/2018
                        // cette ligne de code n'est pas nécessaire à GDM web
                        // mais pour que dans ancienne GDM pas de plantage
                        // Dans FACO_MODE_REGL mettre '' au lieu de null
                        viewModel.FACO_MODE_REGL = viewModel.FACO_MODE_REGL.GetStringValue();

                        // Récupérer l'échéance 
                        VMEcheance echeanceViewModel = _serviceEcheance.GetEcheanceById(viewModel.ECHE_ID);

                        EnumFactureCommissionDbSave factureCommissionDbSave = EnumFactureCommissionDbSave.READ;
                        switch (viewModel.FactureAction)
                        {
                            case EnumFactureCommissionAction.CreationDemandeFactComm:
                                factureCommissionDbSave = EnumFactureCommissionDbSave.ADD;
                                viewModel.FACO_STAT = CST_Factures.STI_DEMANDE_FACTURE;
                                break;
                            case EnumFactureCommissionAction.ModificationDemandeFactComm:
                            case EnumFactureCommissionAction.EditionAvoirComm:
                            case EnumFactureCommissionAction.EditionFactureComm:
                                factureCommissionDbSave = EnumFactureCommissionDbSave.UPDATE;
                                if (viewModel.FactureAction == EnumFactureCommissionAction.EditionAvoirComm)
                                {
                                    viewModel.FACO_NOMB_RAPP = 0;
                                    viewModel.FACO_DATE_RAPP = null;
                                }
                                // viewModel.FACO_STAT = CST_Factures.STI_DEMANDE_FACTURE;
                                break;
                            case EnumFactureCommissionAction.CreationDemandeAvoirComm:

                                factureCommissionDbSave = EnumFactureCommissionDbSave.ADD;
                                viewModel.FACO_STAT = CST_Factures.STI_DEMANDE_AVOIR;
                                if (CurrentSociete.SOCI_EXCO_PREC_CLOS == CST_Common.STI_NON)
                                {
#if DEBUG
                                    string dest = "chaabane.marwa@neoconcept.tn";
#else
            string dest =_serviceOperateur.GetMailingOperateurGroup("Chef_Compta");
#endif

                                    string bodyMail = $"Bonjour,< br >< br > Mme / Mr { CurrentUser.UserFirstName} { CurrentUser.UserLastName}  a saisi un avoir, Veuillez tranferer < br >< P > Cordialement,< br >< br > { CurrentUser.UserFirstName} & { CurrentUser.UserLastName} ";
                                    string subjectMail = "Saisie avoir";
                                    SmtpTools _smtpTools = new SmtpTools();
                                    SmtpTools.SendMail(dest, bodyMail, subjectMail, null, null, null);

                                }
                                break;
                            case EnumFactureCommissionAction.RevisionFactAvoirComm:
                                factureCommissionDbSave = EnumFactureCommissionDbSave.UPDATE;
                                viewModel.FACO_NUME = MarkReference(viewModel.FACO_NUME);
                                break;
                            case EnumFactureCommissionAction.Reprise:
                                factureCommissionDbSave = EnumFactureCommissionDbSave.ADD;
                                viewModel.FACO_STAT = CST_Factures.STI_FACTURE;
                                break;
                            case EnumFactureCommissionAction.CorrectionEcheance:
                                factureCommissionDbSave = EnumFactureCommissionDbSave.UPDATE;
                                break;
                            default:
                                throw new System.Exception("SaveFactureCommission: Mode non supporté.");
                        }
                        Facture_Commission model = null;
                        switch (factureCommissionDbSave)
                        {
                            case EnumFactureCommissionDbSave.ADD:

                                viewModel.FACO_ID = 0;
                                switch (viewModel.FACO_STAT)
                                {
                                    case CST_Factures.STI_DEMANDE_FACTURE:
                                    case CST_Factures.STI_FACTURE:
                                        //viewModel.FACO_RANG = _serviceCommun.GetNewEntityRank<VMFacture_Commission>(_context, viewModel);
                                        viewModel.FACO_RANG = GetNewRank(_context, viewModel.ECHE_ID);
                                        break;
                                    default:
                                        decimal rangLastFacture = getCurrentEcheance_FactureCommission_MaxRang(echeanceViewModel.ECHE_ID);
                                        viewModel.FACO_RANG = rangLastFacture;
                                        break;
                                }
                                model = GetModelForInsert<VMFacture_Commission, Facture_Commission>(_context, viewModel);
                                model.FACO_COMP = CST_Common.STI_NON;
                                model.FACO_DATE_CREA = DateTime.Now;
                                model.FACO_DATE_MODI = DateTime.Now;
                                model.FACO_OPER_CODE = CurrentUser.UserLogin;
                                break;
                            case EnumFactureCommissionDbSave.UPDATE:
                                //bug out of memory
                                // model = GetModelForUpdate<VMFacture_Commission, Facture_Commission>(_context, viewModel, item => item.FACO_ID == viewModel.FACO_ID);
                                viewModel = updateFactureCommission(_context, viewModel);
                                break;
                        }


                        // La mise à jour de l'échéance va se faire en même temps que la sauvegarde de la facture
                        echeanceViewModel = _serviceEcheance.MajEcheanceFromFactureCommission(viewModel);

                        // Mettre à jour l'échéance
                        echeanceViewModel = _serviceEcheance.UpdateEcheance(_context, echeanceViewModel);
                        #region Incid code vb
                        /*   If Incid <> "" Then
           'CreeIncidentMod tFacture.Oper, "Création/Modification d'une activité potentielle pour le talent (" & tFacture.IdEcheance & ") avec " & Incid
        End If*/
                        #endregion
                        _context.SaveChanges();
                        if (factureCommissionDbSave == EnumFactureCommissionDbSave.ADD)
                            _mappingContext.SetViewModel<Facture_Commission, VMFacture_Commission>(model, viewModel);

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

        private VMFacture_Commission updateFactureCommission(EFDbContext _context, VMFacture_Commission viewModel)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(" UPDATE Facture_Commission  ");
            sb.AppendLine($" SET ");
            sb.AppendLine($" TVA_CODE= {viewModel.TVA_CODE.ToSqlValue()} ");
            //sb.AppendLine($" ECHE_ID= {viewModel.ECHE_FACO_RANG.ToSqlValue()} ");          
            sb.AppendLine($" , COMP_CODE= {viewModel.COMP_CODE.ToSqlValue()} ");
            sb.AppendLine($" , LOCA_FISC_CODE= {viewModel.LOCA_FISC_CODE.ToSqlValue()} ");
            sb.AppendLine($" , FACO_TYPE_FACT= {viewModel.FACO_TYPE_FACT.ToSqlValue()} ");
            sb.AppendLine($" , FACO_RANG= {viewModel.FACO_RANG.ToSqlValue()} ");
            sb.AppendLine($" , FACO_STAT= {viewModel.FACO_STAT.ToSqlValue()} ");
            sb.AppendLine($" , FACO_MODE_COMP= {viewModel.FACO_MODE_COMP.ToSqlValue()} ");
            sb.AppendLine($" , FACO_MONT_HT= {viewModel.FACO_MONT_HT.ToSqlValue()} ");
            sb.AppendLine($" , FACO_TVA_TAUX= {viewModel.FACO_TVA_TAUX.ToSqlValue()} ");
            sb.AppendLine($" , FACO_MONT_TVA= {viewModel.FACO_MONT_TVA.ToSqlValue()} ");
            sb.AppendLine($" , FACO_MONT_TTC= {viewModel.FACO_MONT_TTC.ToSqlValue()} ");
            sb.AppendLine($" , FACO_MODE_REGL= {viewModel.FACO_MODE_REGL.ToSqlValue()} ");
            sb.AppendLine($" , FACO_DATE_EXIG= {viewModel.FACO_DATE_EXIG.ToSqlValue()} ");
            sb.AppendLine($" , FACO_NUME= {viewModel.FACO_NUME.ToSqlValue()} ");
            sb.AppendLine($" , FACO_DATE= {viewModel.FACO_DATE.ToSqlValue()} ");
            sb.AppendLine($" , FACO_MONN_CODE= {viewModel.FACO_MONN_CODE.ToSqlValue()} ");
            sb.AppendLine($" , FACO_TIER_PAYR= {viewModel.FACO_TIER_PAYR.ToSqlValue()} ");
            sb.AppendLine($" , FACO_COMM= {viewModel.FACO_COMM.ToSqlValue()} ");
            sb.AppendLine($" , FACO_REFE= {viewModel.FACO_REFE.ToSqlValue()} ");
            sb.AppendLine($" , FACO_DATE_EDIT= {viewModel.FACO_DATE_EDIT.ToSqlValue()} ");
            sb.AppendLine($" , FACO_COMP= {viewModel.FACO_COMP.ToSqlValue()} ");
            sb.AppendLine($" , FACO_DATE_COMP= {viewModel.FACO_DATE_COMP.ToSqlValue()} ");
            sb.AppendLine($" , FACO_NUME_PIEC= {viewModel.FACO_NUME_PIEC.ToSqlValue()} ");
            sb.AppendLine($" , FACO_JNAL= {viewModel.FACO_JNAL.ToSqlValue()} ");
            sb.AppendLine($" , FACO_COMM_RAPP= {viewModel.FACO_COMM_RAPP.ToSqlValue()} ");
            sb.AppendLine($" , FACO_DATE_RAPP= {viewModel.FACO_DATE_RAPP.ToSqlValue()} ");
            sb.AppendLine($" , FACO_NOMB_RAPP= {viewModel.FACO_NOMB_RAPP.ToSqlValue()} ");
            sb.AppendLine($" , FACO_NUME_ECRI= {viewModel.FACO_NUME_ECRI.ToSqlValue()} ");
            sb.AppendLine($" , FACO_DATE_CREA= {viewModel.FACO_DATE_CREA.ToSqlValue()} ");
            sb.AppendLine($" , FACO_DATE_MODI= {DateTime.Now.ToSqlValue()} ");
            sb.AppendLine($" , FACO_OPER_CODE= {CurrentUser.UserLogin.ToSqlValue()} ");
            sb.AppendLine($" , FACO_COMP_VENT= {viewModel.FACO_COMP_VENT.ToSqlValue()} ");
            sb.AppendLine($" , FACO_COMP_TVA_COLL= {viewModel.FACO_COMP_TVA_COLL.ToSqlValue()} ");
            sb.AppendLine($" , FACO_COMP_TVA_PAYE= {viewModel.FACO_COMP_TVA_PAYE.ToSqlValue()} ");
            sb.AppendLine($" , FACO_TYPE_ADR= {viewModel.FACO_TYPE_ADR.ToSqlValue()} ");
            sb.AppendLine($" , FACO_CLASS_ID= {viewModel.FACO_CLASS_ID.ToSqlValue()} ");
            sb.AppendLine($" , ANNEE_COMPTA= {viewModel.ANNEE_COMPTA.ToSqlValue()} ");
            sb.AppendLine(" WHERE  ");
            sb.AppendLine($" ECHE_ID  = {viewModel.ECHE_ID}  ");
            sb.AppendLine($" and FACO_ID  = {viewModel.FACO_ID}  ");

            string sqlUpdate = sb.ToString();

            _context.Database.ExecuteSqlCommand(sqlUpdate);

            return viewModel;
        }

        public decimal getCurrentEcheance_FactureCommission_MaxRang(decimal idEcheance)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Facture_Commission> listModel = _context.Facture_Commission.Where(t => t.ECHE_ID == idEcheance).ToList();
                if (listModel.Any() == false)
                {
                    return 1;
                }
                decimal? returnValue = listModel.OrderByDescending(t => t.FACO_RANG).FirstOrDefault()?.FACO_RANG;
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

        public VMFacture_Commission Delete(VMFacture_Commission item)
        {
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string ChaineSQL = " DELETE FROM Facture_Commission ";
                        ChaineSQL += $" WHERE FACO_ID = {item.FACO_ID}";
                        _context.Database.ExecuteSqlCommand(ChaineSQL);

                        //decrémente le compteur de rang facture
                        _serviceCommun.ReduceEntityRank<VMFacture_Commission>(_context, item);

                        Echeance echeanceItem = _context.Echeance.Where(e => e.ECHE_ID == item.ECHE_ID).FirstOrDefault();
                        VMEcheance echeance = _mappingContext.GetViewModel<Echeance, VMEcheance>(echeanceItem);
                        if (echeance == null)
                            return item;

                        Facture_Commission factureItem = _context.Facture_Commission.OrderByDescending(f => f.FACO_ID).FirstOrDefault();
                        VMFacture_Commission vmFactureItem = _mappingContext.GetViewModel<Facture_Commission, VMFacture_Commission>(factureItem);

                        //Mise à jour de l'échéance avec l'enregistrement précédents
                        if (vmFactureItem == null)
                        {
                            // aucune facture
                            echeance.ECHE_FACO_RANG = null;
                            echeance.ECHE_FACO_STAT = null;
                            echeance.ECHE_FACO_MODE_REGL = null;
                            echeance.ECHE_FACO_DATE_EXIG = null;
                            echeance.ECHE_FACO_NUME = null;
                            echeance.ECHE_FACO_MONN = null;
                            echeance.ECHE_FACO_COMM = null;
                            echeance.ECHE_FACO_REF = null;
                            echeance.ECHE_FACO_DATE_COMP = null;
                            echeance.ECHE_FACO_DATE_EDIT = null;
                            echeance.ECHE_FACO_COMP_CODE = null;
                            echeance.ECHE_FACO_MODE_COMP = null;
                            echeance.ECHE_FACO_JNAL = null;
                            echeance.ECHE_FACO_NUME_PIEC = null;
                        }
                        else
                        {
                            echeance = _serviceEcheance.MajEcheanceFromFactureCommission(vmFactureItem);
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
            }
        }
        public VMFacture_Commission FactureCommission_PreImpremer(VMFacture_Commission viewModel)
        {
            ServiceIdentification _serviceIdentification = new ServiceIdentification();
            using (EFDbContext _context = new EFDbContext())
            {

                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        if (string.IsNullOrEmpty(viewModel.FACO_NUME))
                        {
                            viewModel.FACO_NUME = _serviceIdentification.IdentifiantFacture9car(_context, CurrentSociete, CST_Common.STI_FACT_COMMISSION);

                        }
                        switch (viewModel.FACO_STAT)
                        {
                            case CST_Factures.STI_DEMANDE_AVOIR:
                            case CST_Factures.STI_AVOIR:
                                viewModel.FACO_STAT = CST_Factures.STI_AVOIR;
                                viewModel.FACO_NOMB_RAPP = 0;
                                viewModel.FactureAction = EnumFactureCommissionAction.EditionAvoirComm;
                                break;
                            default:
                                viewModel.FACO_STAT = CST_Factures.STI_FACTURE;
                                viewModel.FactureAction = EnumFactureCommissionAction.EditionFactureComm;
                                break;
                        }
                        if (viewModel.FACO_DATE_EDIT == null)
                        {
                            viewModel.FACO_DATE_EDIT = DateTime.Now;
                        }

                        //commenter pour ne pas avoir l'exception de 
                        //l'EntityFramework
                        viewModel = SaveFactureCommission(viewModel);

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

        public string IdentifiantFacture9car(EFDbContext _context, VMSociete vmSocieteItem, string typeDeFacture)
        {
            string fare_Num = null;
            using (_context)
            {
                int anneeDuCompteur = vmSocieteItem.SOCI_EXCO_COUR_DEBU.Value.Year;
                if (anneeDuCompteur > 0 && anneeDuCompteur < 9999)
                {
                    Ident_Facture ident_Facture = _context.Ident_Facture.Where(i => i.SOCI_CODE == SocieteCode && i.IDFA_ANNE == anneeDuCompteur.ToString() && i.IDFA_TYPE == typeDeFacture).FirstOrDefault();
                    if (ident_Facture == null)
                    {
                        VMIdent_Facture vmIdent_Facture = new VMIdent_Facture();
                        vmIdent_Facture.SOCI_CODE = vmSocieteItem.SOCI_CODE;
                        vmIdent_Facture.IDFA_ANNE = anneeDuCompteur.ToString();
                        vmIdent_Facture.IDFA_COMP = CST_Core.C_COMPTEUR_VALINIT_DEFAUT;
                        vmIdent_Facture.IDFA_TYPE = typeDeFacture;
                        ident_Facture = GetModelForInsert<VMIdent_Facture, Ident_Facture>(_context, vmIdent_Facture);
                        fare_Num = string.Format("{0:00000}", ident_Facture.IDFA_COMP);
                    }
                    else
                    {
                        VMIdent_Facture vmIdent_Facture = _mappingContext.GetViewModel<Ident_Facture, VMIdent_Facture>(ident_Facture);
                        vmIdent_Facture.IDFA_COMP = vmIdent_Facture.IDFA_COMP + 1;
                        ident_Facture = GetModelForUpdate<VMIdent_Facture, Ident_Facture>(_context, vmIdent_Facture, i => i.SOCI_CODE == SocieteCode && i.IDFA_ANNE == anneeDuCompteur.ToString() && i.IDFA_TYPE == typeDeFacture);
                        fare_Num = string.Format("{0:00000}", ident_Facture.IDFA_COMP);
                    }

                    // Sauvegarde finale dans la base de donnéers
                    _context.SaveChanges();
                }
                else
                {
                    fare_Num = null;
                }
                return fare_Num;
            }
        }

        public decimal? RelanceFacture(decimal NumeroFact,
            string Commentaire, bool Supprime)
        {
            DateTime today = DateTime.Now;
            string szSQL;
            decimal? nbLignesAffectes = null;
            if (Supprime)
            {
                szSQL = "UPDATE FACTURE_COMMISSION "
                    + "SET FACO_DATE_RAPP = Null,"
                    + "    FACO_NOMB_RAPP = Null ,"
                    + "    FACO_COMM_RAPP = '',"
                    + $"    FACO_OPER_CODE = '{CurrentUser.UserLogin}',"
                    + $"    FACO_DATE_MODI = '{today.GetDateValue()}'"
                    + $" WHERE (FACO_NUME = '{NumeroFact}'"
                    + $" OR   FACO_NUME = '{NumeroFact}*')"
                    + $" AND SOCI_CODE ='{SocieteCode}'";
            }
            else
            {
                szSQL = "UPDATE FACTURE_COMMISSION "
                   + $"SET FACO_DATE_RAPP = '{today.GetDateValue()}',"
                   + "    FACO_NOMB_RAPP ="
                   + "    (CASE WHEN FACO_NOMB_RAPP IS NULL THEN  1 "
                   + "         ELSE FACO_NOMB_RAPP+1 END) ,"
                   + $"    FACO_COMM_RAPP = '{Commentaire.FormatSql()}',"
                   + $"    FACO_OPER_CODE = '{CurrentUser.UserLogin}',"
                   + $"    FACO_DATE_MODI = '{today.GetDateValue()}'"
                   + $" WHERE (FACO_NUME = '{NumeroFact}'"
                   + $" OR   FACO_NUME = '{NumeroFact}*')"
                   + $" AND SOCI_CODE ='{SocieteCode}'";
            }
            using (EFDbContext _context = new EFDbContext())
            {
                nbLignesAffectes = _context.Database.ExecuteSqlCommand(szSQL);
            }
            return nbLignesAffectes;
        }
        public decimal? ModRangFactureComm(decimal ECHE_ID, EFDbContext _context)
        {
            string strSQL = " SELECT SOCI_CODE, ECHE_ID, RAFA_COMM_COMP FROM RANG_FACTURE_COMMISSION "
                + $" WHERE SOCI_CODE='{SocieteCode}' AND ECHE_ID = {ECHE_ID} ";
            VMRang_Facture_Commission vmRang_Facture_Commission;
            using (_context)
            {
                vmRang_Facture_Commission = _context.Database.SqlQuery<VMRang_Facture_Commission>(strSQL).ToList().FirstOrDefault();
                if (vmRang_Facture_Commission == null)
                {
                    vmRang_Facture_Commission = new VMRang_Facture_Commission();
                    vmRang_Facture_Commission.SOCI_CODE = SocieteCode;
                    vmRang_Facture_Commission.ECHE_ID = ECHE_ID;
                    vmRang_Facture_Commission.RAFA_COMM_COMP = CST_Common.C_COMPTEUR_VALINIT_DEFAUT;
                    Rang_Facture_Commission model = GetModelForInsert<VMRang_Facture_Commission, Rang_Facture_Commission>(_context, vmRang_Facture_Commission);
                    _context.SaveChanges();
                    return CST_Common.C_COMPTEUR_VALINIT_DEFAUT;
                }
                else
                {
                    decimal? RAFA_COMM_COMP = vmRang_Facture_Commission.RAFA_COMM_COMP + 1;
                    strSQL = "UPDATE RANG_FACTURE_COMMISSION "
                       + $" SET RAFA_COMM_COMP={RAFA_COMM_COMP} "
                       + $" WHERE SOCI_CODE='{SocieteCode}' AND ECHE_ID = {ECHE_ID} ";
                    _context.Database.ExecuteSqlCommand(strSQL);
                    return RAFA_COMM_COMP;
                }
            }
        }
        public List<VMFacture_Commission> ListeDemandeFactAvoirComm(string Affaire, string CodeComptable, string DateDeb, string DateFin, bool SACD = false)
        {
            string szSQL = "";
            szSQL = "Select FACTURE_COMMISSION.* from FACTURE_COMMISSION "
               + " LEFT JOIN ECHEANCE ON ECHEANCE.ECHE_ID = FACTURE_COMMISSION.ECHE_ID ";
            if (SACD = true || string.IsNullOrEmpty(Affaire) == false)
            {
                szSQL = szSQL + " LEFT JOIN AFFAIRE ON Echeance.AFFA_ID = AFFAIRE.AFFA_ID AND Echeance.SOCI_CODE = AFFAIRE.SOCI_CODE ";
            }
            szSQL = szSQL + $" where (FACO_STAT='{CST_Factures.STI_DEMANDE_FACTURE}' ";
            szSQL = szSQL + $" OR FACO_STAT='{CST_Factures.STI_DEMANDE_AVOIR}') AND FACTURE_COMMISSION.SOCI_CODE ='{SocieteCode}'";
            if (string.IsNullOrEmpty(Affaire) == false)
            {
                szSQL = szSQL + " AND AFFAIRE.AFFA_ID = '" + Affaire + "'";
            }
            if (string.IsNullOrEmpty(CodeComptable) == false)
            {
                szSQL = szSQL + " AND ECHEANCE.COMP_CODE ='" + CodeComptable + "'";
            }
            if (string.IsNullOrEmpty(DateDeb) == false && string.IsNullOrEmpty(DateFin) == false)
            {
                szSQL = szSQL + $" AND ECHE_DATE >='{DateDeb}'";
                szSQL = szSQL + $" AND ECHE_DATE <='{DateFin}'";
            }
            if (SACD == true)
            {
                szSQL = szSQL + " AND AFFAIRE.CATE_OEUV_CODE ='SCD' ORDER BY AFFA_TALE_NOM";
            }
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.SqlQuery<VMFacture_Commission>(szSQL)?.ToList();
            }

        }
        public VMFacture_Commission GetFacture_CommissionByIdFacture(decimal idFacture)
        {
            VMFacture_Commission vMFactureComm = null;
            using (EFDbContext _context = new EFDbContext())
            {
                Facture_Commission model = _context.Facture_Commission.FirstOrDefault(e => e.FACO_ID == idFacture);
                if (model != null)
                {
                    vMFactureComm = _mappingContext.GetViewModel<Facture_Commission, VMFacture_Commission>(model);
                }
            }
            return vMFactureComm;
        }
    }
}
