using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Echeances;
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
using System.Threading.Tasks;

namespace Ngdm.App.Business.Clauses
{
    public class ServiceDecompte : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        MappingContext<AutoMapperClauseConfig> _mappingContext = null;
        private ServiceClauses _serviceClauses = null;
        private ServiceCompteurs _serviceCompteurs = null;
        private ServiceComptages _serviceComptages = null;
        private ServiceCommun _serviceCommun = null;
        private ServiceTalent _serviceTalent = null;
        private ServiceAffaire _serviceAffaire = null;
        private ServiceCompteurs _serviceCompteur = null;
        private ServiceTalentHerite _serviceTalentHerite = null;
        private ServiceEcheance _serviceEcheance = null;
        public ServiceDecompte(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperClauseConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
        }

        public List<VMDecompte> Liste(ISearchCritere critere)
        {
            #region vb6Code
            /*
            strSQL = "SELECT DECO_RANG AS Rang, CONVERT(char(10), DECO_DATE,103) AS Date, " _
                & " DECO_NOMB AS Entrees, DECO_BASE AS MontantBase, " _
                & " DECO_REMU_TALE AS Remuneration, DECO_COMM_MONT AS Commission,DECO_SUPP, " _
                & " DECO_ECHE_FAIT As Echeance, CLAU_ID, DECO_DATE " _
                & " FROM Decompte "
    If Not strRecherche = "" Then strSQL = strSQL & " WHERE " & strRecherche
    ' debut fiche du 20/10/2009

    'If strTri <> "" Then strSQL = strSQL & " ORDER BY " & strTri & " " & strSens & IIf(Trim(strTri) = "CLAU_ID" Or Trim(strTri) = "Titre" Or Val(Trim(strTri)) = "1", "", " ,1 ASC")


                         */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMDecompte> listViewModel = new List<VMDecompte>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1 = 1 ");
                StringBuilder strSQLSort = new StringBuilder();


                strSQLSelect.AppendLine(" SELECT  DECOMPTE.[DECO_ID],  DECOMPTE.[CLAU_ID], DECOMPTE.[DECO_RANG], DECOMPTE.[AFFA_ID], DECOMPTE.[SOCI_CODE], ");
                strSQLSelect.AppendLine(" DECOMPTE.[CPTR_ID], DECOMPTE.[CMPT_RANG], DECOMPTE.[TYPE_REMU_CODE], DECOMPTE.[DECO_DATE], DECOMPTE.[DECO_NOMB], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_BASE], DECOMPTE.[DECO_REFE], DECOMPTE.[DECO_BENE], DECOMPTE.[DECO_COMM], DECOMPTE.[DECO_CLAU_SEU1], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_CLAU_SEU2], DECOMPTE.[DECO_CLAU_SEU3], DECOMPTE.[DECO_CLAU_SEU4], DECOMPTE.[DECO_CLAU_SEU5], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_CLAU_SEU6], DECOMPTE.[DECO_CLAU_SEU7], DECOMPTE.[DECO_CLAU_SEU8], DECOMPTE.[DECO_CLAU_MON1], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_CLAU_MON2], DECOMPTE.[DECO_CLAU_MON3], DECOMPTE.[DECO_CLAU_MON4], DECOMPTE.[DECO_CLAU_MON5], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_CLAU_MON6], DECOMPTE.[DECO_CLAU_MON7], DECOMPTE.[DECO_CLAU_MON8], DECOMPTE.[DECO_CLAU_VUN1], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_CLAU_VUN2], DECOMPTE.[DECO_CLAU_VUN3], DECOMPTE.[DECO_CLAU_VUN4], DECOMPTE.[DECO_CLAU_VUN5], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_CLAU_VUN6], DECOMPTE.[DECO_CLAU_VUN7], DECOMPTE.[DECO_CLAU_VUN8], DECOMPTE.[DECO_CLAU_TEXT], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_CLAU_REGL_AUTO], DECOMPTE.[DECO_REMU_APPE], DECOMPTE.[DECO_REMU_TALE], DECOMPTE.[DECO_COMM_MODE], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_COMM_TAUX], DECOMPTE.[DECO_COMM_MONT], DECOMPTE.[DECO_COMM_APPE], DECOMPTE.[DECO_ECHE_FAIT], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_ECHE_RANG], DECOMPTE.[DECO_OPER_CODE], DECOMPTE.[DECO_SUPP], DECOMPTE.[DECO_DATE_CREA], ");
                strSQLSelect.AppendLine(" DECOMPTE.[DECO_DATE_MODI], DECOMPTE.[DECO_DATE_SCAN], DECOMPTE.[DECO_ARCH], DECOMPTE.[CLASS_ID],       ");
                strSQLSelect.AppendLine(" CLAUSE.TYCT_CODE, CLAUSE.STCO_CODE, CLAUSE.CLAU_TEXT, ");

                strSQLSelect.AppendLine(" TALENT_ARCHIVE.[TALE_ARCH_ID], AFFAIRE.OEUV_ID       ");
                //strSQLSelect.AppendLine(" COMPTAGE.CMPT_DATE ");
                strSQLFrom.AppendLine(" FROM DECOMPTE ");
                strSQLFrom.AppendLine(" LEFT JOIN CLAUSE ON Clause.CLAU_ID = DECOMPTE.CLAU_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN AFFAIRE ON Clause.SOCI_CODE = Affaire.SOCI_CODE AND Clause.AFFA_ID = AFFAIRE.AFFA_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN TALENT_ARCHIVE ON TALENT_ARCHIVE.TALE_ID = AFFAIRE.TALE_ID AND TALENT_ARCHIVE.SOCI_CODE = Affaire.SOCI_CODE ");
                //strSQLFrom.AppendLine(" LEFT JOIN COMPTAGE ON COMPTAGE.CMPT_RANG = DECOMPTE.CMPT_RANG  and COMPTAGE.[CPTR_ID] = DECOMPTE.[CPTR_ID]");

                switch (critere.ListMode)
                {
                    case EnumListMode.ListDecompteClause:
                        strSQLWhere.AppendLine($" AND DECOMPTE.CLAU_ID = {critere.CritereItemId} ");
                        break;

                }

                // Gestion du tri
                // Where
                switch (critere.ListMode)
                {
                    case EnumListMode.ListDecompteClause:
                        strSQLSort.AppendLine($" ORDER BY DECOMPTE.DECO_RANG ASC ");
                        break;

                    default:
                        // Pas de tri (reverse effectué 19/07/07 SST et MCA
                        strSQLSort.AppendLine($" ORDER BY DECOMPTE.DECO_RANG ASC ");
                        break;
                }

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                listViewModel = _context.Database.SqlQuery<VMDecompte>(sqlDb).ToList();

                return listViewModel;
            }
        }

        public VMDecompte SuppressionLogique(VMDecompte itemDecompte, ref VMDataRule dataRule)
        {
            #region
            /*If chkEcheanceFaite.Value = vbChecked Then
                        Call ContrepasserEcheance
                    End If
                    tDecompte.Supp = STI_OUI
                    tDecompte.DateModif = Now
                    tDecompte.Operateur = Operateur.Code
                    Call cDecompte.ModifDecompte(tDecompte)
                    Call ChargeListe
                    Call AfficheSelection
 */
            #endregion
            if (itemDecompte.DECO_ECHE_FAIT == "O")
            {
                itemDecompte = ContrepasserEcheance(itemDecompte, ref dataRule);
            }
            itemDecompte.DECO_SUPP_BOOL = true;
            itemDecompte.DECO_DATE_MODI = DateTime.Now;
            itemDecompte = SaveDecompte(itemDecompte);
            return itemDecompte;
        }

        public VMDecompte ContrepasserEcheance(VMDecompte itemDecompte, ref VMDataRule dataRule)
        {
            #region
            /*
                 If chkEcheanceFaite.Value = vbUnchecked Then
        MessageStatus "Pas d'échéance à annuler"
    Else
        txtRangEcheance.Text = ""
        chkEcheanceFaite.Value = vbUnchecked
        Call EcranVersClasse
        Call cDecompte.ModifDecompte(tDecompte)
        Call Recherche(CStr(tDecompte.Rang))
    End If

             */
            #endregion
            if (itemDecompte.DECO_ECHE_FAIT_BOOL == false)
            {
                dataRule.Message = "Pas d'échéance à annuler";
            }
            else
            {
                itemDecompte.DECO_ECHE_RANG = null;
                itemDecompte.DECO_ECHE_FAIT_BOOL = false;
                itemDecompte = SaveDecompte(itemDecompte);
                #region voir avec SSt
                //Call Recherche(CStr(tDecompte.Rang))
                #endregion
            }
            return itemDecompte;
        }

        public decimal GetNewRank(EFDbContext _context, decimal idClause)
        {
            VMDecompte lastDecompte = RecupDernierClauseDecompte(_context, idClause);
            if (lastDecompte == null)
            {
                return 1;
            }
            else
            {
                decimal newRang = lastDecompte.DECO_RANG + 1;
                return newRang;
            }
        }

        public VMDecompte RecupDernierClauseDecompte(EFDbContext _context, decimal idClause)
        {
            VMDecompte viewModel = null;
            decimal? dernierRang = null;
            //using (EFDbContext _context = new EFDbContext())
            //{
            List<Decompte> modelList = _context.Decompte.Where(c => c.CLAU_ID == idClause).ToList();
            if (modelList != null && modelList.Any())
            {
                dernierRang = modelList.Max(c => c.DECO_RANG);
                Decompte itemDecompte = modelList.FirstOrDefault(d => d.DECO_RANG == dernierRang);
                viewModel = _mappingContext.GetViewModel<Decompte, VMDecompte>(itemDecompte);
            }
            //}
            return viewModel;
        }
        public VMComptage compteDuDernierDecompte(EFDbContext _context, VMDecompte item)
        {

            //récupérer le dernier decompte 
            VMDecompte dernierDecompte = RecupDernierClauseDecompte(_context, item.CLAU_ID);
            if (dernierDecompte == null)
            {
                dernierDecompte = new VMDecompte();
            }

            //récupérer le compte du dernier decompte 
            VMComptage comptedernierDecpt = _serviceComptages.UnCompte(item.CPTR_ID, dernierDecompte.CMPT_RANG);
            return comptedernierDecpt;
        }
        /// <summary>
        /// on prend la plus grande date des décomptes d'une clause
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public VMDecompte RecupDateDuDernierDecompte(EFDbContext _context, VMDecompte item)
        {

            #region requete vb6 
            /* strSQL = "SELECT MAX(DECO_DATE) AS DateDecompte FROM Decompte WHERE CLAU_ID=" & strIdClause _
            & " AND DECO_RANG <> " & strIdDecompte & " GROUP BY CLAU_ID"
             
            StringBuilder strSQLSelect = new StringBuilder();
            strSQLSelect.AppendLine(" SELECT MAX(DECO_DATE) FROM Decompte");
            strSQLSelect.AppendLine($" WHERE CLAU_ID ={item.CLAU_ID} AND DECO_RANG <>{item.DECO_ID} ");
            strSQLSelect.AppendLine(" GROUP BY CLAU_ID");
            string sqlDb= strSQLSelect.ToString();
            VMDecompte vmDernierDecompte = _context.Database.SqlQuery<VMDecompte>(sqlDb).First();
             
             */
            #endregion
            VMDecompte viewModel = null;

            List<Decompte> modelList = _context.Decompte.Where(c => (c.CLAU_ID == item.CLAU_ID && c.DECO_RANG != item.DECO_RANG)).ToList();
            if (modelList != null && modelList.Any())
            {
                DateTime? dernierDate = modelList.Max(c => c.DECO_DATE);
                Decompte itemDecompte = modelList.FirstOrDefault(d => d.DECO_DATE == dernierDate);
                viewModel = _mappingContext.GetViewModel<Decompte, VMDecompte>(itemDecompte);

            }
            return viewModel;
        }
        public bool HasAnyDecompte(decimal? IdClause)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Decompte.Any(e => e.CLAU_ID == IdClause);
            }
        }

        public VMModelStateError ControleSaisie(VMDecompte item)
        {
            VMModelStateError modelStateError = new VMModelStateError();

            using (EFDbContext _context = new EFDbContext())
            {
                _serviceComptages = new ServiceComptages(CurrentUser);
                VMComptage vmCompte = _serviceComptages.UnCompte(item.CPTR_ID, item.CMPT_RANG);
                #region 
                /* If TesterChaineVide(txtRemunerationTalent, "0") < 0 And bl Then
         MessageStatus "5116 (" & cService.RecupErreur(5116) & ")"
         bl = False
         txtRemunerationTalent.SetFocus
     End If

     If TesterChaineVide(txtMontComm, "0") < 0 And bl Then
         MessageStatus "5118 (" & cService.RecupErreur(5118) & ")"
         bl = False
         txtMontComm.SetFocus
     End If*/
                #endregion
                if (item.DECO_REMU_TALE < 0)
                {
                    modelStateError.FieldName = "La rémunération brute talent";
                    modelStateError.FieldError = "Le montant de la rémunération brute talent ne peut être négatif";
                    return modelStateError;
                }
                if (item.DECO_COMM_MONT < 0)
                {
                    modelStateError.FieldName = "Le montant de la commission HT";
                    modelStateError.FieldError = "Le montant de la commission HT ne peut être négatif";
                    return modelStateError;
                }
                // si résultat ou entrée
                if (item.TYCT_CODE != CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES)
                {
                    if (item.CMPT_RANG == null)
                    {
                        modelStateError.FieldName = "Type Compteur";
                        modelStateError.FieldError = "Il faut saisir un compte";
                        return modelStateError;
                    }



                    #region
                    /*
                  If Not cDecompte.DateCreationDecompteValide(szIdClause, dtDateDecompte) Then
                    MessageStatus "5113 (" & cService.RecupErreur(5113) & ")"
                    bl = False
                    txtDateDecompte.SetFocus
                End If
                        If recDecompteCrea.RecordCount = 0 Then 
                        DateCreationDecompteValide = True 
                        Else
                        DateCreationDecompteValide = False
                     */
                    #endregion
                    if (DateCreationDecompteValide(_context, item))
                    {
                        modelStateError.FieldName = "La date du décompte";
                        modelStateError.FieldError = "La date du décompte doit être supérieur aux décomptes précédents";
                        return modelStateError;
                    }

                    #region
                    /*And Not (szTypeCompteur = STI_TYPE_COMPTEUR_PASSAGES) Then
                    tCompte = cCompte.UnCompte(szIdCompteur, txtIdCompte.Text)
                    ' verifier que le compte selectionne existe bien
                    If IsEmpty(tCompte.DateCompte) Then
                        ' si la date de compte est vide, alors c'est que le rang de compte saisi n'existe pas
                        MessageStatus "5114 (" & cService.RecupErreur(5114) & ")"
                        bl = False
                        txtIdCompte.SetFocus
                    End If
                    */
                    #endregion

                    if (vmCompte.CMPT_DATE == null)
                    {
                        modelStateError.FieldName = "Date du compte";
                        modelStateError.FieldError = "Le numéro de compte saisi n'existe pas";
                        return modelStateError;
                    }
                }

            }
            return modelStateError;
        }
        public bool DateCreationDecompteValide(EFDbContext _context, VMDecompte item)
        {
            #region commentaire
            StringBuilder strSQLSelect = new StringBuilder();
            List<VMDecompte> vmDecompteList = new List<VMDecompte>();
            strSQLSelect.AppendLine(" SELECT CLAU_ID, DECO_RANG ");
            strSQLSelect.AppendLine(" FROM Decompte");
            strSQLSelect.AppendLine($" WHERE CLAU_ID={item.CLAU_ID} AND DECO_DATE <= {item.DECO_DATE.ToShortDate()}");

            vmDecompteList = _context.Database.SqlQuery<VMDecompte>(strSQLSelect.ToString()).ToList();
            //if (vmDecompteList.Any())
            //{
            //    return false;
            //}
            //else
            //{
            //    return true;
            //}
            return vmDecompteList.Any();
            #endregion
            //Convert to sql 
            //DateTime? b = item.DECO_DATE.Value.Date;
            //bool a = _context.Decompte.Any(e => e.CLAU_ID == item.CLAU_ID && e.DECO_DATE <= b);
            //return a;

        }

        public VMEcheance AjouterEcheance(VMDecompte itemDecompte, VMAffaire vmAffaire,
             VMCompteur vmCompteur, decimal? idAyantDroit, decimal? remuTalent, decimal montantCommission)
        {
            #region AjoutEcheance
            /*
             Public Function Ajoutecheance(tDecompteEche As Decompte, tAffaire As Affaire, tCompteur As compteur, szAyantDroit As String, ByVal szRemunerationTalent As String, ByVal szMontantCommission As String, szSociete As String) As String

    Dim tEcheanceAuto As Echeance
    Dim cEcheance As New STIEcheance
    Dim szEcheRemuCodeTVA As String
    Dim szEcheRemuTauxTVA As String
    Dim szEcheRemuAssujeti As String
    Dim szEcheRemuType As String
    Dim szEcheLocaFisc As String
    Dim szTVATaux As String
    Dim szTVACode As String
    Dim IdEcheance As Long



On Error GoTo Gestion_Err
        szEcheRemuType = tDecompteEche.TypeRemuneration
        Call AssujTVA(tAffaire.TalentID, TesterNull(tAffaire.ContSubroge, ""), tAffaire.ContCourant, _
                       szAyantDroit, szEcheRemuCodeTVA, szEcheRemuTauxTVA, szEcheRemuAssujeti, szEcheRemuType, _
                       szEcheLocaFisc, szTVATaux, szTVACode, szSociete)
        With tEcheanceAuto
            .Affaire        = tDecompteEche.Affaire
            .TalentID       = tAffaire.TalentID
            .ContractantId = tAffaire.ContCourant
            .OeuvreId       = tAffaire.OeuvreId
            .Libelle        = IIf(tCompteur.Type = STI_TYPE_COMPTEUR_ENTREES, "Entrées : " & tDecompteEche.Nombre, "Comptes arrêtés au " & Format(tDecompteEche.Date, "dd/mm/yyyy"))
            .TypeEche        = STI_ECHE_POURCENTAGE
            .TypeRemu        = tDecompteEche.TypeRemuneration
            .DateEche       = Format(Date, "ddmmyyyy")
            .StatDateEche        = STI_CERTAIN
            .MontEcheTot    = CDbl(TesterNull(szRemunerationTalent, 0)) + CDbl(TesterNull(szMontantCommission, 0))
            .StatMont       = STI_CERTAIN
            .ModeComm       = tDecompteEche.ModeCommission
            .TauxComm       = tDecompteEche.TauxCommission
            .EcheMontRemu      = szRemunerationTalent
            .EcheRemuType       = szEcheRemuType 'type AE
            .EcheRemuTauxTVA    = szEcheRemuTauxTVA
            .EcheRemuAssujeti    = szEcheRemuAssujeti ' " O/N"
            .EcheRemuCodeTVA     = szEcheRemuCodeTVA
            .EcheMontComm        = szMontantCommission
            .EcheLocaFisc       = szEcheLocaFisc ' contractant tiers payeur => TVA code tx => mont TVA
            .EcheCommCodeTva    = szTVACode
            .EcheCommMontTva     = TvaCommission(tDecompteEche.ModeCommission, TesterNull(szRemunerationTalent, 0), TesterNull(szMontantCommission, 0), szTVATaux, szTVACode, szSociete)
            .EcheCommTauxTva    = szTVATaux
            .MontEcheCommTTC    = szMontantCommission + .EcheCommMontTva
            .TiersPayeur         = tAffaire.ContSubroge
            .TiersPaye       = IIf(szAyantDroit = "", Null, szAyantDroit) '  null ou seul Ayant-Droit
            .Comptable       = tAffaire.Comptable
            .Agent1          = tAffaire.Agent1
            .Agent2          = tAffaire.Agent2
            .Agent3             = tAffaire.Agent3
            .AgentExterne    = tAffaire.AgentExterne
            .Operateur          = tDecompteEche.Operateur
            .EcheTaleRelance     = STI_RELANCABLE
            .EcheCommRela       = STI_RELANCABLE
            .Annulation         = STI_NON
        End With
        Call cEcheance.UneEcheance(0)
        IdEcheance = cEcheance.Ajoutecheance(tEcheanceAuto, 0, CStr(tDecompteEche.Operateur), szSociete)
        tEcheanceAuto = cEcheance.UneEcheance(IdEcheance)
        Ajoutecheance = tEcheanceAuto.Rang

Gestion_fin:
    On Error GoTo 0
    Err.Clear
    Exit Function
Gestion_Err:
    Select Case Err.Number
        Case 0
            '
        Case sti_erreur To sti_erreur_max
            Err.Raise Err.Number, Err.Source, Err.Description
        Case Else
            RaiseError 9999, "STIDecompte.CreationEcheance" & vbLf & Err.Number & vbLf & Err.Description
    End Select
    Resume Gestion_fin
    Resume

End Function
             */
            #endregion
            _serviceEcheance = new ServiceEcheance(CurrentUser);
            _serviceCommun = new ServiceCommun(CurrentUser);

            VMEcheance viewModelEcheance = new VMEcheance();

            VMEcheance vmEcheanceAssuj = _serviceEcheance.AssujTVA(vmAffaire, itemDecompte, idAyantDroit);
            // VMTVA vmTVA = _serviceCommun.GetTVA(vmEcheanceAssuj.TTVA_CODE);

            decimal? TVACommission = ((vmEcheanceAssuj.TVA_TAUX == null) ? 0 : vmEcheanceAssuj.TVA_TAUX) * montantCommission / 100;

            viewModelEcheance.AFFA_ID = itemDecompte.AFFA_ID.GetDecimalValue();
            viewModelEcheance.TALE_ID = vmAffaire.TALE_ID;
            viewModelEcheance.CONT_ID = vmAffaire.AFFA_CONT_COUR_ID;
            viewModelEcheance.OEUV_ID = vmAffaire.OEUV_ID;
            // MCA : 19/02/2018: http://nbconseil-helpdesk.com/cockpit/tickets/edit/184
            viewModelEcheance.ECHE_LIBE = (vmCompteur.TYCT_CODE == CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES) ? $"Entrées : {itemDecompte.DECO_NOMB}" : $"Comptes arrêtés au {itemDecompte.DECO_DATE.ToSqlDate("dd/MM/yyyy")}";
            viewModelEcheance.ECHE_TYPE = CST_Echeances.STI_ECHE_POURCENTAGE;
            viewModelEcheance.TYPE_REMU_CODE = itemDecompte.TYPE_REMU_CODE;
            viewModelEcheance.ECHE_DATE = DateTime.Now;//.DateEche = Format(Date, "ddmmyyyy")
            viewModelEcheance.ECHE_DATE_STAT = CST_Factures.STI_CERTAIN;
            viewModelEcheance.ECHE_MONT = remuTalent.GetDecimalValue() + montantCommission.GetDecimalValue(); // MontEcheTot //CDbl(TesterNull(szRemunerationTalent, 0)) + CDbl(TesterNull(szMontantCommission, 0))
            viewModelEcheance.ECHE_MONT_STAT = CST_Factures.STI_CERTAIN;
            viewModelEcheance.ECHE_DATE_STAT_CERT = true;
            viewModelEcheance.ECHE_MODE_COMM = itemDecompte.DECO_COMM_MODE;
            viewModelEcheance.ECHE_SPLIT_TAUX = itemDecompte.DECO_COMM_TAUX; // a vérifier TauxComm
            viewModelEcheance.ECHE_TALE_MONT = remuTalent; //  EcheMontRemu = szRemunerationTalent
            viewModelEcheance.ECHE_TALE_TYPE_FACT = vmEcheanceAssuj.ECHE_TALE_TYPE_FACT; // ECHE_TALE_TYPE_FACT == EcheRemuType /:.EcheRemuType= szEcheRemuType 'type AE
            viewModelEcheance.ECHE_TALE_TAUX_TVA = vmEcheanceAssuj.ECHE_TALE_TAUX_TVA.GetDecimalValue(); //EcheRemuTauxTVA
            viewModelEcheance.ECHE_TALE_ASSU_TVA = vmEcheanceAssuj.ECHE_TALE_ASSU_TVA;//  EcheRemuAssujet
            viewModelEcheance.TTVA_CODE = vmEcheanceAssuj.TTVA_CODE;  //   EcheRemuCodeTVA=
            viewModelEcheance.ECHE_COMM_MONT = montantCommission.GetDecimalValue(); //EcheMontComm
            viewModelEcheance.LOCA_FISC_CODE = vmEcheanceAssuj.LOCA_FISC_CODE; //  EcheLocaFisc
            viewModelEcheance.TVA_CODE = vmEcheanceAssuj.TVA_CODE; //  EcheCommCodeTva
            viewModelEcheance.ECHE_COMM_MONT_TVA = TVACommission;// EcheCommMontTva = TvaCommission(tDecompteEche.ModeCommission, TesterNull(szRemunerationTalent, 0), TesterNull(szMontantCommission, 0), szTVATaux, szTVACode, szSociete)*/
            viewModelEcheance.ECHE_COMM_TAUX_TVA = vmEcheanceAssuj.TVA_TAUX;// EcheCommTauxTva
            viewModelEcheance.ECHE_COMM_TTC = montantCommission.GetDecimalValue() + TVACommission;  //  .MontEcheCommTTC    = szMontantCommission + .EcheCommMontTva
            viewModelEcheance.ECHE_TIER_PAYR = vmAffaire.AFFA_CONT_SUBR_ID;//.TiersPayeur         = tAffaire.ContSubroge
            viewModelEcheance.ECHE_TIER_PAYE = idAyantDroit;// .TiersPaye= IIf(szAyantDroit = "", Null, szAyantDroit) '  null ou seul Ayant-Droit*/
            viewModelEcheance.COMP_CODE = vmAffaire.COMP_CODE;
            viewModelEcheance.ECHE_AGIN_COD1 = vmAffaire.AFFA_AGIN_COUR_COD1;
            viewModelEcheance.ECHE_AGIN_COD2 = vmAffaire.AFFA_AGIN_COUR_COD2;
            viewModelEcheance.ECHE_AGIN_COD3 = vmAffaire.AFFA_AGIN_COUR_COD3;
            viewModelEcheance.ECHE_AGEX_CODE = vmAffaire.AFFA_AGEX_COUR_CODE;
            viewModelEcheance.ECHE_OPER_CODE = itemDecompte.DECO_OPER_CODE;
            viewModelEcheance.ECHE_TALE_RELA = CST_Echeances.STI_RELANCABLE;
            viewModelEcheance.ECHE_COMM_RELA = CST_Echeances.STI_RELANCABLE;
            viewModelEcheance.ECHE_ANNU = CST_Common.STI_NON;
            // Fiche 444
            // Lors de la création d'une échéance a partir d'une décompte sur l'affaire 20030900817 pour 4 ayant 
            // droit la somme dans la colonne solde talent n'est pas deviser sur le nombre des ayants droit 
            // (4 dans ce cas) voir capture ci joint le scénario est reproductible que sur la recette parce que je suis
            // intervenu sur la prod en update directement sur la base
            //viewModelEcheance.ECHE_TALE_SOLD = itemDecompte.DECO_REMU_TALE;
            viewModelEcheance.ECHE_TALE_SOLD = remuTalent;
            
            viewModelEcheance.ECHE_COMM_SOLD = montantCommission;
            // SST et MCA 19/04/2018
            // Cumuls et montants de l'échéance jamais nullL
            viewModelEcheance.ECHE_COMM_CUMU = 0;
            viewModelEcheance.ECHE_TALE_CUMU = 0;
            viewModelEcheance = _serviceEcheance.SaveEcheance(viewModelEcheance);
            return viewModelEcheance;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemDecompte"></param>
        /// <param name="dataRule"></param>
        /// <returns></returns>
        public VMEcheance CreateEcheanceFromDecompte(VMDecompte itemDecompte, ref VMDataRule dataRule)
        {
            VMEcheance viewModelEcheance = new VMEcheance();
            viewModelEcheance.lNbEcheCree = 0;
            _serviceAffaire = new ServiceAffaire(CurrentUser);
            _serviceTalent = new ServiceTalent(CurrentUser);
            _serviceCompteur = new ServiceCompteurs(CurrentUser);
            _serviceTalentHerite = new ServiceTalentHerite(CurrentUser);

            VMAffaire vmAffaire = _serviceAffaire.GetAffaire(itemDecompte.AFFA_ID);
            VMCompteur vmCompteur = _serviceCompteur.Detail(itemDecompte.CPTR_ID);
            VMTalent vmTalent = _serviceTalent.GetTalent(vmAffaire.TALE_ID.GetDecimalValue());

            List<VMHerite> listHerite = _serviceTalentHerite.Liste(EnumListMode.ListTalentAyDroit, vmAffaire.TALE_ID.GetDecimalValue());

            listHerite = listHerite.OrderBy(c => c.HERI_POUR).ToList();

            // Traitement à faire uniquement si talent décédé
            if (vmTalent.TALE_DCD.IsTrue())
            {
                int nbHetrite = listHerite.Count();
                if (nbHetrite == 0)
                {
                    dataRule.Message = "Une échéance sur un talent dcd ne peut être créée que s'il a un ayant droit";
                    return viewModelEcheance;
                }
                else if (nbHetrite == 1)
                {
                    listHerite.FirstOrDefault().HERI_POUR = 100;
                }
                else
                {
                    foreach(VMHerite herite in listHerite) {
                        // 'Si un talent a plusieur ayants droit le % doit être présent
                        // 'et différent de NULL
                        // SST  : 05/03/2020
                        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/842
                        // Dorénavant on peut avoir une répartition entre par exemple 2 AYANTS-DROIT
                        // 100 % et 0 % si un des deux a cédé sa part a son frère/soeur
                        // SST -> Désactiver ce test désormais bloquant
                        //if (herite.HERI_POUR.GetDecimalValue() == 0)
                        //{
                        //    dataRule.Message = "Impossible de créer les échéances car la répartition entre ayants droit est incorrecte.";
                        //    return viewModelEcheance;
                        //}
                    }
                }
            }

            // Traitement à faire uniquement si talent décédé
            if (vmTalent.TALE_DCD.IsTrue())
            {
                int idx = 0;
                decimal? remunerationAyantDroit = 0;
                foreach (VMHerite herite in listHerite)
                {
                    //Partage des montants
                    decimal? remuTalent = herite.HERI_POUR * itemDecompte.DECO_REMU_TALE / 100;
                    decimal? commission = idx == 0 ? itemDecompte.DECO_COMM_MONT : 0;
                    //calcul commission
                    //calcul remun eratIon  1000 * 0.23 10000 * 0.3
                    //'Dernier AYD

                    if (herite == listHerite.Last() && (remunerationAyantDroit.GetDecimalValue() + remuTalent.GetDecimalValue()) != itemDecompte.DECO_REMU_TALE.GetDecimalValue())
                    {
                        remuTalent = itemDecompte.DECO_REMU_TALE - remunerationAyantDroit;
                    }
                    //ticket 265
                    viewModelEcheance = AjouterEcheance(itemDecompte, vmAffaire, vmCompteur, herite.AYAN_ID, remuTalent, commission.GetDecimalValue());
                    viewModelEcheance.lNbEcheCree++;
                    remunerationAyantDroit += remuTalent.GetDecimalValue();
                    idx++;
                }

            }
            else
            {
                decimal? idAyantDroit = null;
                itemDecompte.DECO_COMM_MONT = (itemDecompte.DECO_COMM_MONT == null) ? 0 : itemDecompte.DECO_COMM_MONT;
                viewModelEcheance = AjouterEcheance(itemDecompte, vmAffaire, vmCompteur, idAyantDroit, itemDecompte.DECO_REMU_TALE, itemDecompte.DECO_COMM_MONT.GetDecimalValue());
                viewModelEcheance.lNbEcheCree++;

            }
            dataRule.Message = $"Traitement terminé...{viewModelEcheance.lNbEcheCree} échéance(s) créée(s)";
            itemDecompte.DECO_ECHE_RANG = viewModelEcheance.ECHE_RANG;
            itemDecompte.DECO_ECHE_FAIT_BOOL = true;
            itemDecompte = SaveDecompte(itemDecompte);
            return viewModelEcheance;
        }

        public List<VMDataRule> ControleSaisieAvecForcage(VMDecompte item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            _serviceComptages = new ServiceComptages(CurrentUser);
            VMComptage vmCompte = _serviceComptages.UnCompte(item.CPTR_ID, item.CMPT_RANG);

            using (EFDbContext _context = new EFDbContext())
            {
                if (item.TYCT_CODE != CST_Compteurs.STI_TYPE_COMPTEUR_PASSAGES)
                {
                    #region vb6 code
                    /*
                If dtDateDecompte > Date Then
                lReponse = MsgBox("La date du décompte devrait être inférieure à la date du jour. Voulez-vous continuer avec ce compte ?", vbYesNo, App.ProductName)
                If lReponse = vbNo Then bl = False
                End If
                 */
                    #endregion
                    if (item.DECO_DATE > DateTime.Today)
                    {
                        modelStateErrorList.Add(new VMDataRule("La date du décompte devrait être inférieure à la date du jour"));
                    }
                    #region vb6 code
                    /*
                    If tCompte.DateCompte < cDecompte.DateCompteDuDernierDecompte(szIdClause) And bl Then
                    lReponse = MsgBox("La date du compte devrait être supérieure à la date du compte du décompte précédent.  "Voulez-vous continuer avec ce compte ?", vbExclamation + vbYesNo, App.ProductName)
                    If lReponse = vbNo Then bl = False
                    End If
                  */
                    #endregion
                    DateTime? dateCompteDernierDecompte = (compteDuDernierDecompte(_context, item) == null) ? DateTime.MinValue : compteDuDernierDecompte(_context, item).CMPT_DATE;
                    if (vmCompte.CMPT_DATE < dateCompteDernierDecompte)
                    {
                        modelStateErrorList.Add(new VMDataRule("La date du compte devrait être supérieure à la date du compte du décompte précédent"));
                    }
                    #region vb6 code
                    /*
                     ' la date du décompte doit être > à la date du décompte précédent
                    If dtDateDecompte <= cDecompte.DateDuDernierDecompte(szIdClause, IIf(taAction = tacModification, tDecompte.Rang, "0")) And bl Then
                    lReponse = MsgBox("La date du décompte devrait être supérieure à la date du décompte précédent. Voulez-vous continuer avec ce compte ?", vbYesNo, App.ProductName)
                    If lReponse = vbNo Then bl = False
                    End If
                   */
                    #endregion
                    //IIf(taAction = tacModification, tDecompte.Rang, "0")
                    //decimal? paramDateDernierDecompte = item.CMPT_RANG == null ? 0 : item.CMPT_RANG;
                    VMDecompte vmDecompteDernier = RecupDateDuDernierDecompte(_context, item);
                    if (vmDecompteDernier == null)
                    {
                        vmDecompteDernier = new VMDecompte();
                    }
                    if (item.DECO_DATE <= vmDecompteDernier.DECO_DATE)
                    {
                        modelStateErrorList.Add(new VMDataRule("La date du décompte devrait être supérieure à la date du décompte précédent"));
                    }
                }

                return modelStateErrorList;
            }

        }
        public VMDecompte SaveDecompte(VMDecompte viewModel)
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            _serviceClauses = new ServiceClauses(CurrentUser);
            _serviceCompteurs = new ServiceCompteurs(CurrentUser);

            // Dernier décompte sur la clause


            using (EFDbContext _context = new EFDbContext())
            {
                VMClause vmClause = _serviceClauses.GetClause(viewModel.CLAU_ID);
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {


                        // Set Char(1) Boolean Fields
                        viewModel.DECO_SUPP = viewModel.DECO_SUPP_BOOL.ToStrBool();
                        viewModel.DECO_ECHE_FAIT = viewModel.DECO_ECHE_FAIT_BOOL.ToStrBool();

                        Decompte model = null;
                        if (viewModel.DECO_ID == 0)
                        {
                            VMDecompte lastDecompte = RecupDernierClauseDecompte(_context, viewModel.CLAU_ID);
                            decimal newRang = GetNewRank(_context, viewModel.CLAU_ID);

                            // -Uniquement en création Génération du rang(en mode ajout uniquement)
                            viewModel.DECO_RANG = newRang;
                            viewModel.DECO_REMU_APPE = SommeRemunerationsAppelees(_context, viewModel.CLAU_ID);
                            viewModel.DECO_COMM_APPE = SommeCommissionsAppelees(_context, viewModel.CLAU_ID);
                            #region
                            /*
                              'NBA Fiche 1824 le 08/07/2014
                               tCompteur = cCompteur.UnCompteur(compteurID)
                               If tCompteur.AppelCompte = "O" Then
                               cCompteur.MAJDateAppelByIdCpt compteurID, dateDernAppel
                               End If
                             */
                            #endregion
                            //-Uniquement en création Mise à jour de la date d’appel du compteur
                            VMCompteur vmCompteur = _serviceCompteurs.Detail(viewModel.CPTR_ID);
                            if (vmCompteur.CPTR_APPE_COMP == CST_Common.STI_OUI)
                            {
                                _serviceCompteurs.MAJDateAppelByIdCpt(_context, viewModel.CPTR_ID, viewModel.DECO_DATE);
                            }
                            model = GetModelForInsert<VMDecompte, Decompte>(_context, viewModel);
                        }
                        else
                        {
                            model = GetModelForUpdate<VMDecompte, Decompte>(_context, viewModel, item => item.DECO_ID == viewModel.DECO_ID);
                            //voir avec SST : le rang dans le viewmodel a la valeur null (modification depuis la fonction ContrepasserEcheance) ; 
                            //mais aprés le update son valeur revient a la valeur initial
                            model.DECO_ECHE_RANG = viewModel.DECO_ECHE_RANG;
                        }
                        model.DECO_DATE_MODI = DateTime.Now;
                        model.DECO_OPER_CODE = CurrentUser.UserLogin;
                        #region
                        //-	Mettre à jour la clause
                        //    Call MiseAJourClause(tDecompte.idClause, AjoutDecompte)
                        #endregion
                       
                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();
                        VMClause clauseAJour = _serviceClauses.MAJClauseFromDernierDecompte(_context, viewModel.CLAU_ID);


                        // Aprés le save, juste enrichir le viewModel final
                        // comme récupération de CPTR_ID en cas de création
                        // SST  : Ne pas perdre le champs du viewModel
                        // Non présent dans le model (comme DATE_APPEL_PROCHAINE, ...)
                        // donc utiliser SetViewModel au lieu de GetViewModel
                        _mappingContext.SetViewModel<Decompte, VMDecompte>(model, viewModel);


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

        public List<VMDataRule> ControleSuppression(VMDecompte item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();
            #region codeVb6
            /*
            */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                VMDecompte dernierDecompte = RecupDernierClauseDecompte(_context, item.CLAU_ID);

                if (dernierDecompte.DECO_RANG != item.DECO_RANG)// s'il n'est pas le dernier decompte
                {
                    modelStateErrorList.Add(new VMDataRule("Pour être supprimable, un décompte doit être le dernier décompte de la clause et ne doit pas avoir d'échéance faite"));
                    modelStateErrorList.Add(new VMDataRule("Voulez vous faire une suppression logique ? Cette suppressionn supprimera le lien avec l'échéance si il existe ?"));

                }
                return modelStateErrorList;
            }
        }
        public VMDecompte Delete(VMDecompte item)
        {

            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        #region suppression
                        /*

     Public Function SuppressionDecompte(ByVal id As String, ByVal Rang As String) As ADODB.Recordset
     Dim strSQL As String

     On Error GoTo SuppressionDecompte_err

     If Not (id = "" Or Rang = "") Then
         strSQL = "DELETE FROM Decompte WHERE CLAU_ID=" & id & " AND DECO_RANG=" & Rang
         cn.BeginTrans
         cn.Execute strSQL
         Call modRangDecompteDecremente(id)
         Call MiseAJourClause(id, Rang)
         cn.CommitTrans
     End If

 SuppressionDecompte_fin:
                         */
                        #endregion
                        _serviceCommun = new ServiceCommun(CurrentUser);
                        _serviceClauses = new ServiceClauses(CurrentUser);

                        VMDecompte dernierDecompte = RecupDernierClauseDecompte(_context, item.CLAU_ID);

                        if (dernierDecompte.DECO_RANG == item.DECO_RANG)//s'il est le dernier decompte : supprimer que le dernier decompte
                        {
                            if (item.CLAU_ID != 0 && item.DECO_RANG != 0)
                            {
                                string strSQL = $"DELETE FROM Decompte WHERE CLAU_ID={item.CLAU_ID} AND DECO_RANG={item.DECO_RANG}";
                                _context.Database.ExecuteSqlCommand(strSQL);
                                // enlever reduce entity rank car on a remplacé 
                                // en cas d'jout par le max
                                //_serviceCommun.ReduceEntityRank<VMDecompte>(_context, item);
                                VMClause clauseAJour = _serviceClauses.MAJClauseFromDernierDecompte(_context, item.CLAU_ID);
                                dbContextTransaction.Commit();
                            }
                        }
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

        public VMCalculRemuTalent CalculRemunerationBruteTalent(VMDecompte item)
        {
            _serviceCompteurs = new ServiceCompteurs(CurrentUser);
            //vmClause = new VMClause();
            _serviceClauses = new ServiceClauses(CurrentUser);
            VMClause vmClause = _serviceClauses.GetClause(item.CLAU_ID);
            VMCompteur vmCompteur = _serviceCompteurs.Detail(vmClause.CPTR_ID);
            VMCalculRemuTalent vmClaculReumuTalent = new VMCalculRemuTalent();
            vmClaculReumuTalent.CLAU_ID = vmClause.CLAU_ID;
            vmClaculReumuTalent.Seuil1 = vmClause.CLAU_SEU1;
            vmClaculReumuTalent.Seuil2 = vmClause.CLAU_SEU2;
            vmClaculReumuTalent.Seuil3 = vmClause.CLAU_SEU3;
            vmClaculReumuTalent.Seuil4 = vmClause.CLAU_SEU4;
            vmClaculReumuTalent.Seuil5 = vmClause.CLAU_SEU5;
            vmClaculReumuTalent.Seuil6 = vmClause.CLAU_SEU6;
            vmClaculReumuTalent.Seuil7 = vmClause.CLAU_SEU7;
            vmClaculReumuTalent.Seuil8 = vmClause.CLAU_SEU8;
            vmClaculReumuTalent.Montant1 = vmClause.CLAU_MON1;
            vmClaculReumuTalent.Montant2 = vmClause.CLAU_MON2;
            vmClaculReumuTalent.Montant3 = vmClause.CLAU_MON3;
            vmClaculReumuTalent.Montant4 = vmClause.CLAU_MON4;
            vmClaculReumuTalent.Montant5 = vmClause.CLAU_MON5;
            vmClaculReumuTalent.Montant6 = vmClause.CLAU_MON6;
            vmClaculReumuTalent.Montant7 = vmClause.CLAU_MON7;
            vmClaculReumuTalent.Montant8 = vmClause.CLAU_MON8;
            vmClaculReumuTalent.Valeur1 = vmClause.CLAU_VUN1;
            vmClaculReumuTalent.Valeur2 = vmClause.CLAU_VUN2;
            vmClaculReumuTalent.Valeur3 = vmClause.CLAU_VUN3;
            vmClaculReumuTalent.Valeur4 = vmClause.CLAU_VUN4;
            vmClaculReumuTalent.Valeur5 = vmClause.CLAU_VUN5;
            vmClaculReumuTalent.Valeur6 = vmClause.CLAU_VUN6;
            vmClaculReumuTalent.Valeur7 = vmClause.CLAU_VUN7;
            vmClaculReumuTalent.Valeur8 = vmClause.CLAU_VUN8;
            vmClaculReumuTalent.NbCumuleEntrees = item.DECO_NOMB;
            vmClaculReumuTalent.Remuneration1 = CalculDetailLigne(vmClaculReumuTalent.Seuil1, vmClaculReumuTalent.Montant1, vmClaculReumuTalent.Valeur1, vmClaculReumuTalent.NbCumuleEntrees, 0);
            vmClaculReumuTalent.Remuneration2 = CalculDetailLigne(vmClaculReumuTalent.Seuil2, vmClaculReumuTalent.Montant2, vmClaculReumuTalent.Valeur2, vmClaculReumuTalent.NbCumuleEntrees, vmClaculReumuTalent.Seuil1);
            vmClaculReumuTalent.Remuneration3 = CalculDetailLigne(vmClaculReumuTalent.Seuil3, vmClaculReumuTalent.Montant3, vmClaculReumuTalent.Valeur3, vmClaculReumuTalent.NbCumuleEntrees, vmClaculReumuTalent.Seuil2);
            vmClaculReumuTalent.Remuneration4 = CalculDetailLigne(vmClaculReumuTalent.Seuil4, vmClaculReumuTalent.Montant4, vmClaculReumuTalent.Valeur4, vmClaculReumuTalent.NbCumuleEntrees, vmClaculReumuTalent.Seuil3);
            vmClaculReumuTalent.Remuneration5 = CalculDetailLigne(vmClaculReumuTalent.Seuil5, vmClaculReumuTalent.Montant5, vmClaculReumuTalent.Valeur5, vmClaculReumuTalent.NbCumuleEntrees, vmClaculReumuTalent.Seuil4);
            vmClaculReumuTalent.Remuneration6 = CalculDetailLigne(vmClaculReumuTalent.Seuil6, vmClaculReumuTalent.Montant6, vmClaculReumuTalent.Valeur6, vmClaculReumuTalent.NbCumuleEntrees, vmClaculReumuTalent.Seuil5);
            vmClaculReumuTalent.Remuneration7 = CalculDetailLigne(vmClaculReumuTalent.Seuil7, vmClaculReumuTalent.Montant7, vmClaculReumuTalent.Valeur7, vmClaculReumuTalent.NbCumuleEntrees, vmClaculReumuTalent.Seuil6);
            vmClaculReumuTalent.Remuneration8 = CalculDetailLigne(vmClaculReumuTalent.Seuil8, vmClaculReumuTalent.Montant8, vmClaculReumuTalent.Valeur8, vmClaculReumuTalent.NbCumuleEntrees, vmClaculReumuTalent.Seuil7);

            vmClaculReumuTalent.NbEntreesCompteur = vmCompteur.CPTR_CUMU_ENTR;
            vmClaculReumuTalent.RemunerationTotale = SommeRemuneration(vmClaculReumuTalent);
            vmClaculReumuTalent.RemunerationDejaAppelee = (double)(vmClause.CLAU_DECO_REMU_APPE.GetDecimalValue() + vmClause.CLAU_DECO_REMU_TALE.GetDecimalValue());
            vmClaculReumuTalent.RemunerationAappeler = vmClaculReumuTalent.RemunerationTotale - vmClaculReumuTalent.RemunerationDejaAppelee;


            return vmClaculReumuTalent;
        }

        private double? SommeRemuneration(VMCalculRemuTalent vmClaculReumuTalent)
        {
            double? sum;

            //tester null
            return sum = TesterNull(vmClaculReumuTalent.Remuneration1)
                  + TesterNull(vmClaculReumuTalent.Remuneration2)
                  + TesterNull(vmClaculReumuTalent.Remuneration4)
                  + TesterNull(vmClaculReumuTalent.Remuneration3)
                  + TesterNull(vmClaculReumuTalent.Remuneration5)
                  + TesterNull(vmClaculReumuTalent.Remuneration6)
                  + TesterNull(vmClaculReumuTalent.Remuneration7)
                  + TesterNull(vmClaculReumuTalent.Remuneration8);

        }
        private double? TesterNull(double? remuneration)
        {
            if (remuneration == null)
                return 0;
            else
                return remuneration;
        }

        private double CalculDetailLigne(decimal? seuil, decimal? montant, decimal? valeur, decimal? nbEntrees, decimal? seuilPrecedent)
        {
            double diffSeuil;
            if (seuil == null)
            {
                return 0;
            }
            else if (nbEntrees > seuilPrecedent)
            {
                if (seuil == -1 || nbEntrees < seuil)
                {
                    diffSeuil = (double)(nbEntrees - seuilPrecedent);
                }
                else
                {
                    diffSeuil = (double)(seuil - seuilPrecedent);
                }
                if (montant == null || montant == 0)
                {
                    double calculNbEntree = diffSeuil * (double)(valeur.GetDecimalValue()) + 0.0001;
                    return Math.Round(calculNbEntree, 2);
                }
                else
                {
                    // Montant fixe : dû seulement si le seuil du palier est atteint
                    // (même règle que la cloche, ServiceAlerteBonus.SeuilBonusFixe).
                    // Palier « -1 » (et plus) : dû dès que le seuil précédent est dépassé.
                    if (seuil == -1 || nbEntrees >= seuil)
                        return (double)montant;
                    return 0;
                }
            }
            else
            {
                return 0;
            }
        }

        private decimal? SommeRemunerationsAppelees(EFDbContext _context, decimal? idClause)
        {
            List<VMDecompte> vmDecompteSommeRemu = new List<VMDecompte>();
            StringBuilder strSQL = new StringBuilder();
            strSQL.AppendLine(" SELECT SUM(DECO_REMU_TALE) AS Somme, CLAU_ID ");
            strSQL.AppendLine(" FROM Decompte ");
            strSQL.AppendLine($" WHERE CLAU_ID={idClause}");
            strSQL.AppendLine(" GROUP BY CLAU_ID");
            vmDecompteSommeRemu = _context.Database.SqlQuery<VMDecompte>(strSQL.ToString()).ToList();
            if (vmDecompteSommeRemu.Any())
                return vmDecompteSommeRemu.First().Somme;

            else return null;
        }
        private decimal? SommeCommissionsAppelees(EFDbContext _context, decimal? idClause)
        {
            List<VMDecompte> vmDecompteSommeCommi = new List<VMDecompte>();

            StringBuilder strSQL = new StringBuilder();
            strSQL.AppendLine(" SELECT SUM(DECO_COMM_MONT) AS Somme, CLAU_ID ");
            strSQL.AppendLine(" FROM Decompte ");
            strSQL.AppendLine($" WHERE CLAU_ID={idClause}");
            strSQL.AppendLine(" GROUP BY CLAU_ID");
            vmDecompteSommeCommi = _context.Database.SqlQuery<VMDecompte>(strSQL.ToString()).ToList();

            if (vmDecompteSommeCommi.Any())
            {
                return vmDecompteSommeCommi.First().Somme;

            }
            else
            { return null; }
        }
        public VMDecompte GetDecompte(decimal idClause, decimal rang)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Decompte model = null;
                VMDecompte viewModel = null;
                if (rang != 0)
                    model = _context.Decompte.FirstOrDefault(c => (c.CLAU_ID == idClause && c.DECO_RANG == rang));
                if (model != null)
                {
                    viewModel = _mappingContext.GetViewModel<Decompte, VMDecompte>(model);
                }
                return viewModel;
            }
        }

        public void MAJClasseurDecompte(EFDbContext _context, decimal idClause, decimal deco_Rang, decimal idClasseur)
        {
            #region VB6
            //strSQL = "UPDATE Decompte SET Class_ID= '" & CodeClasseur & "'" _
            //& " FROM Decompte WHERE Clau_ID = '" & idClause & "' and DECO_RANG = '" & decoRang & "'"
            #endregion

            StringBuilder strSQL = new StringBuilder();
            strSQL.AppendLine(" UPDATE Decompte ");
            strSQL.AppendLine($" SET Class_ID={idClasseur} ");
            strSQL.AppendLine($" WHERE CLAU_ID={idClause}");
            strSQL.AppendLine($" AND DECO_RANG={deco_Rang}");

            _context.Database.ExecuteSqlCommand(strSQL.ToString());
        }

    }
}
