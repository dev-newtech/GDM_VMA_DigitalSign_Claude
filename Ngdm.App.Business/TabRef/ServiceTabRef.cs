using Ngdm.App.Business.Base;
using Ngdm.App.Extensions;
using Ngdm.App.Entities;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ngdm.App.Enums.EnumParametrage;
using Ngdm.App.ViewModels.Core;
using System.Linq.Expressions;
using Ngdm.App.Enums.Constants;

namespace Ngdm.App.Business.TabRef
{
    public class ServiceTabRef : ServiceBase
    {
        MappingContext<AutoMapperRefDataConfig> _mappingContext = null;
        public ServiceTabRef(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperRefDataConfig>(SocieteCode);
        }
        public ServiceTabRef(string societeCode) : base(societeCode)
        {
            _mappingContext = new MappingContext<AutoMapperRefDataConfig>(SocieteCode);
        }
        /// <summary>
        /// Gets list of civilities.
        /// </summary>
        public List<VMCivilite> CivilitesByGender(string genre = "")
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Civilite> lstModel = _context.Civilite.ToList();
                List<VMCivilite> lstViewModel = _mappingContext.GetListViewModel<Civilite, VMCivilite>(lstModel);
                if (!string.IsNullOrEmpty(genre))
                {
                    lstViewModel = lstViewModel.Where(c => c.CIVI_SEXE == genre).ToList();
                }
                return lstViewModel;
            }
        }

        public List<VMAgent> AgentsBySociete(string sociCode = null)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Agent> lstModel = _context?.Agent.ToList();
                List<VMAgent> lstViewModel = _mappingContext.GetListViewModel<Agent, VMAgent>(lstModel);
                if (string.IsNullOrEmpty(sociCode))
                {
                    return lstViewModel;
                }
                else
                {
                    return lstViewModel.Where(agt => agt.SOCI_CODE == sociCode).ToList();
                }
            }
        }
        public List<VMSelectItem> ListRepLegalContractant()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = " SELECT ";
                szSQL += " CONT_REPR_LEGA AS ItemLabel";
                szSQL += " FROM Contractant ";
                szSQL += " WHERE ISNULL(CONT_REPR_LEGA, '') != '' ";
                szSQL += " ORDER BY 1 ASC";
                List<VMSelectItem> listViewModel = _context.Database.SqlQuery<VMSelectItem>(szSQL)?.ToList();
                return listViewModel;
            }
        }
        /// <summary>
        /// MCA : list des compte utilisable: pour charger le combo compte générale module comptabilite
        /// sous module mvt de fond : 06/10/2017
        /// </summary>
        /// <param name="type_Mvt_fond"></param>
        /// <param name="blCollectif"></param>
        /// <returns></returns>
        public List<VMCompte_utilisable> ServCompteUtilType(/*string type_Mvt_fond,*/ string strTri, string typeCompte = null, string selection = "=", bool blCollectif = false)
        {
            #region ServCompteUtilType
            /*
             szSQL = " SELECT COUT_GENE, COUT_LIBE, TYCO_CODE, " & _
                    " COUT_BANC_NOM, COUT_SUPP, " & _
                    " COUT_SUPP_EFFE, COUT_OPER_CODE,SOCI_CODE, " & _
                    " COUT_DATE_CREA, COUT_DATE_MODI, COUT_SUPP_EFFE,COUT_BANC_RIB,COUT_BANC_VILL," & _
                    " COUT_BANC_CP, COUT_BANC_ADR1, COUT_BANC_ADR2, COUT_SIGL_MOTC " & _
                    " FROM Compte_Utilisable WHERE SOCI_CODE='" & Ste & "'"
        If blCollectif Then
            szSQL = szSQL & " AND TYCO_CODE like 'C%'"
            ElseIf TypeCompte <> "" Then szSQL = szSQL & " AND TYCO_CODE" & Selection & "'" & TypeCompte & "'"
        End If
        szSQL = szSQL & " ORDER BY COUT_LIBE "

         */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMCompte_utilisable> lstVmCompteUtil = new List<VMCompte_utilisable>();
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder();
                StringBuilder strSQLSort = new StringBuilder();
                //
                //selection = "=";
                strSQLSelect.AppendLine(" SELECT COUT_GENE, COUT_LIBE, TYCO_CODE, ");
                strSQLSelect.AppendLine(" COUT_BANC_NOM, COUT_SUPP, ");
                strSQLSelect.AppendLine(" COUT_SUPP_EFFE, COUT_OPER_CODE,SOCI_CODE, ");
                strSQLSelect.AppendLine(" COUT_DATE_CREA, COUT_DATE_MODI, COUT_SUPP_EFFE,COUT_BANC_RIB,COUT_BANC_VILL,");
                strSQLSelect.AppendLine(" COUT_BANC_CP, COUT_BANC_ADR1, COUT_BANC_ADR2, COUT_SIGL_MOTC ");
                strSQLFrom.AppendLine(" FROM Compte_Utilisable ");
                strSQLWhere.AppendLine($" WHERE SOCI_CODE ='{SocieteCode}' ");
                //if (type_Mvt_fond != null)
                //{
                //    typeCompte = "";
                //    switch (type_Mvt_fond)
                //    {
                //        case CST_Mouvements.STI_CHA:
                //        case CST_Mouvements.STI_CHV:
                //        case CST_Mouvements.STI_VIR:
                //        case CST_Mouvements.STI_REV:
                //            typeCompte = CST_Mouvements.STI_BQ;
                //            break;
                //        case CST_Mouvements.STI_ODA:
                //            typeCompte = CST_Mouvements.STI_ATT;
                //            break;
                //        case CST_Mouvements.STI_ODD:
                //            typeCompte = CST_Mouvements.STI_BQ;
                //            selection = " <> ";
                //            break;
                //        default:
                //            break;
                //    }
                //}
                //else
                //{
                //    if (typeCompte == CST_Mouvements.STI_BQ)
                //    {
                //        selection = " <> ";

                //    }
                //}

                if (blCollectif)
                    strSQLWhere.AppendLine($" AND TYCO_CODE like 'C%'");
                else if (typeCompte != "")
                    strSQLWhere.AppendLine($" AND TYCO_CODE {selection} '{typeCompte}'");
                strSQLSort.AppendLine($" ORDER BY {strTri} ");
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()} {strSQLSort.ToString()}";
                lstVmCompteUtil = _context.Database.SqlQuery<VMCompte_utilisable>(sqlDb).ToList();
                //  List<VMSelectItem> listViewModel = _context.Database.SqlQuery<VMSelectItem>(sqlDb)?.ToList();
                //   return listViewModel;
                return lstVmCompteUtil;
            }
        }

        public List<VM> LoadTabRefFromDataStore<VM>(Expression<Func<VM, bool>> clauseWhere = null)
            where VM : ViewModelBase
        {
            List<VM> listViewModel = null;
            string vmDataType = typeof(VM).Name;
            using (EFDbContext ctx = new EFDbContext())
            {
                switch (vmDataType)
                {
                    case "VMSociete":
                        {
                            List<Societe> listModel = ctx.Societe.ToList<Societe>().Where(item => !item.SOCI_SUPP.IsTrue()).OrderBy(item => item.SOCI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Societe, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMCivilite":
                        {
                            List<Civilite> listModel = ctx.Civilite.ToList().OrderBy(item => item.CIVI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Civilite, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMActivite":
                        {
                            List<Activite> listModel = ctx.Activite.ToList().OrderBy(item => item.ACTI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Activite, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMPeriodicite_Appel":
                        {
                            List<Periodicite_Appel> listModel = ctx.Periodicite_Appel.ToList().OrderBy(item => item.PERI_MOIS).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Periodicite_Appel, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMRepertoire":
                        {
                            List<Repertoire> listModel = ctx.Repertoire.ToList().Where(item => !item.REPE_SUPP.IsTrue()).OrderBy(item => item.REPE_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Repertoire, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMAgent":
                        {
                            List<Agent> listModel = null;
                            // SST 18/08/2017
                            // Correctionproblm sur Affaire --> Toujours afficher tous les agents même supprimés -->
                            // celui qui veut que les non supprimés, passe le critère en paramètre !item.REPE_SUPP.IsTrue())
                            listModel = ctx.Agent.OrderBy(item => item.AGEN_NOM).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Agent, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMCheveux":
                        {
                            List<Cheveux> listModel = ctx.Cheveux.ToList().OrderBy(item => item.CHEV_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Cheveux, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMYeux":
                        {
                            List<Yeux> listModel = ctx.Yeux.ToList().OrderBy(item => item.YEUX_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Yeux, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMLangue":
                        {
                            List<Langue> listModel = ctx.Langue.ToList().OrderBy(item => item.LANG_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Langue, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMAssistante":
                        {
                            List<Assistante> listModel = ctx.Assistante.ToList().OrderBy(item => item.ASSI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Assistante, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMPays":
                        {
                            List<Pays> listModel = ctx.Pays.ToList().Where(item => !item.PAYS_SUPP.IsTrue()).OrderBy(item => item.PAYS_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Pays, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMStatut_Talent":
                        {
                            List<Statut_Talent> listModel = ctx.Statut_Talent.ToList().OrderBy(item => item.STAT_TALE_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Statut_Talent, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMSituation_Familiale":
                        {
                            List<Situation_Familiale> listModel = ctx.Situation_Familiale.ToList().Where(item => !item.STFM_SUPP.IsTrue()).OrderBy(item => item.STFM_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Situation_Familiale, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMNationalite":
                        {
                            List<Nationalite> listModel = ctx.Nationalite.ToList().OrderBy(item => item.NATI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Nationalite, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMSport":
                        {
                            List<Sport> listModel = ctx.Sport.ToList().OrderBy(item => item.SPOR_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Sport, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMContact_presse":
                        {
                            List<Contact_presse> listModel = ctx.Contact_presse.ToList().OrderBy(item => item.PRES_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Contact_presse, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMContact_compta":
                        {
                            //NBA le 16/03/2021 ne séléctionner que les comptable non supprimer
                            List<Contact_compta> listModel = ctx.Contact_compta.ToList().OrderBy(item => item.COMP_LIBE).Where(item => !item.COMP_SUPP.IsTrue()).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Contact_compta, VM>(listModel);
                            //listViewModel = _mappingContext.GetListViewModel<Contact_compta, VM>(listModel, clauseWhere);
                            
                        }
                        break;
                    case "VMEntreprise":
                        {
                            List<Entreprise> listModel = ctx.Entreprise.ToList().OrderBy(item => item.ENTR_ADRE_MOT).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Entreprise, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMMetier":
                        {
                            List<Metier> listModel = ctx.Metier.ToList().OrderBy(item => item.METI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Metier, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMCategorie_Oeuvre":
                        {
                            List<Categorie_Oeuvre> listModel = ctx.Categorie_Oeuvre.ToList().OrderBy(item => item.CATE_OEUV_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Categorie_Oeuvre, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMSecteur_Activite":
                        {
                            List<Secteur_Activite> listModel = ctx.Secteur_Activite.ToList().OrderBy(item => item.SEAC_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Secteur_Activite, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMMonnaie":
                        {
                            List<Monnaie> listModel = ctx.Monnaie.ToList().OrderBy(item => item.MONN_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Monnaie, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMContact_juridique":
                        {
                            List<Contact_juridique> listModel = ctx.Contact_juridique.ToList().OrderBy(item => item.JURI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Contact_juridique, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMJournal":
                        {
                            List<Journal> listModel = ctx.Journal.ToList().OrderBy(item => item.JNAL_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Journal, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMDistributeur":
                        {
                            List<Distributeur> listModel = ctx.Distributeur.ToList().OrderBy(item => item.DIST_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Distributeur, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMSpecialite":
                        {
                            List<Specialite> listModel = ctx.Specialite.ToList().OrderBy(item => item.SPEC_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Specialite, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMCategorie_Professionnelle":
                        {
                            List<Categorie_Professionnelle> listModel = ctx.Categorie_Professionnelle.ToList().OrderBy(item => item.CAPR_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Categorie_Professionnelle, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_remuneration":
                        {
                            List<Type_remuneration> listModel = ctx.Type_remuneration.ToList().OrderBy(item => item.TYPE_REMU_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_remuneration, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMModele":
                        {
                            List<Modele> listModel = ctx.Modele.ToList().OrderBy(item => item.MODL_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Modele, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMTVA_Talent":
                        {
                            List<TVA_Talent> listModel = ctx.TVA_Talent.ToList().OrderBy(item => item.TTVA_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<TVA_Talent, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMRepresentant_Societe":
                        {
                            List<Representant_Societe> listModel = ctx.Representant_Societe.ToList().OrderBy(item => item.AGEN_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Representant_Societe, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMCHARGES_SOCIALES":
                        {
                            List<CHARGES_SOCIALES> listModel = ctx.CHARGES_SOCIALES.ToList().OrderBy(item => item.CHAR_SOCI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<CHARGES_SOCIALES, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMChaine":
                        {
                            List<Chaine> listModel = ctx.Chaine.ToList().OrderBy(item => item.CHAI_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Chaine, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMDetail_Planning":
                        {
                            List<Detail_Planning> listModel = ctx.Detail_Planning.ToList().OrderBy(item => item.ENGA_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Detail_Planning, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Planning":
                        {
                            List<Type_Planning> listModel = ctx.Type_Planning.ToList().OrderBy(item => item.TYPL_CODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Planning, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMRemuneration_Metier":
                        {
                            List<Remuneration_Metier> listModel = ctx.Remuneration_Metier.ToList().OrderBy(item => item.TYPE_REMU_CODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Remuneration_Metier, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMTVA":
                        {
                            List<TVA> listModel = ctx.TVA.ToList().OrderBy(item => item.TVA_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<TVA, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMLocalisation_fiscale":
                        {
                            List<Localisation_fiscale> listModel = ctx.Localisation_fiscale.ToList().OrderBy(item => item.LOCA_FISC_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Localisation_fiscale, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_adresse":
                        {
                            List<Type_adresse> listModel = ctx.Type_adresse.ToList().OrderBy(item => item.TYPE_ADRE_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_adresse, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Contrat":
                        {
                            List<Type_Contrat> listModel = ctx.Type_Contrat.ToList().OrderBy(item => item.COTY_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Contrat, VM>(listModel, clauseWhere);
                        }
                        break;

                    case "VMType_Talent_Document":
                        {
                            List<Type_Talent_Document> listModel = ctx.Type_Talent_Document.ToList().OrderBy(item => item.TDTY_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Talent_Document, VM>(listModel, clauseWhere);
                        }
                        break;
                        
                    case "VMType_Document_Mandat":
                        {
                            List<Type_Document_Mandat> listModel = ctx.Type_Document_Mandat.ToList().OrderBy(item => item.TYDM_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Document_Mandat, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Document_Decompte":
                        {
                            List<Type_Document_Decompte> listModel = ctx.Type_Document_Decompte.ToList().OrderBy(item => item.TYDD_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Document_Decompte, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMSous_Type_Compteur":
                        {
                            List<Sous_Type_Compteur> listModel = ctx.Sous_Type_Compteur.ToList().OrderBy(item => item.STCO_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Sous_Type_Compteur, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Compteur":
                        {
                            List<Type_Compteur> listModel = ctx.Type_Compteur.ToList().OrderBy(item => item.TYCT_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Compteur, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Compte":
                        {
                            List<Type_Compte> listModel = ctx.Type_Compte.ToList().OrderBy(item => item.TYCO_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Compte, VM>(listModel, clauseWhere);
                        }
                        break;
                        
                    case "VMClasse":
                        {
                            List<Classe> listModel = ctx.Classe.ToList().OrderBy(item => item.CLAS_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Classe, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMRubrique":
                        {
                            List<Rubrique> listModel = ctx.Rubrique.ToList().OrderBy(item => item.RUBR_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Rubrique, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMQualite_Payeur":
                        {
                            List<Qualite_Payeur> listModel = ctx.Qualite_Payeur.ToList().OrderBy(item => item.QUAL_PAYE_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Qualite_Payeur, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMChapitre":
                        {
                            List<Chapitre> listModel = ctx.Chapitre.ToList().OrderBy(item => item.CHAP_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Chapitre, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_journal":
                        {
                            List<Type_journal> listModel = ctx.Type_journal.ToList().OrderBy(item => item.TYJO_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_journal, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMNature_Planning":
                        {
                            List<Nature_Planning> listModel = ctx.Nature_Planning.ToList().OrderBy(item => item.NAPL_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Nature_Planning, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Document_Financement_Oeuvre":
                        {
                            List<Type_Document_Financement_Oeuvre> listModel = ctx.Type_Document_Financement_Oeuvre.ToList().OrderBy(item => item.TYDF_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Document_Financement_Oeuvre, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Contrat_Financement_Oeuvre":
                        {
                            List<Type_Contrat_Financement_Oeuvre> listModel = ctx.Type_Contrat_Financement_Oeuvre.ToList().OrderBy(item => item.TYCF_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Contrat_Financement_Oeuvre, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMClasseur":
                        {
                            List<Classeur> listModel = ctx.Classeur.ToList().OrderBy(item => item.CLASS_TYPE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Classeur, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMTVA_AD_Compteur":
                        {
                            List<TVA_AD_Compteur> listModel = ctx.TVA_AD_Compteur.Where(t => t.SOCI_CODE == SocieteCode).ToList().OrderBy(item => item.TVAA_ANNE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<TVA_AD_Compteur, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Mandat":
                        {
                            List<Type_Mandat> listModel = ctx.Type_Mandat.OrderBy(item => item.TYMA_CODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Mandat, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMStatut_Clause":
                        {
                            List<Statut_Clause> listModel = ctx.Statut_Clause.ToList().OrderBy(item => item.STCL_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Statut_Clause, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Mvt_fond":
                        {
                            List<Type_Mvt_fond> listModel = ctx.Type_Mvt_fond.ToList().OrderBy(item => item.TYMO_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Mvt_fond, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMCarton":
                        {
                            List<Carton> listModel = ctx.Carton.ToList<Carton>().Where(item => item.SOCI_CODE == SocieteCode).OrderBy(item => item.CART_CODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Carton, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMCarton_Mandat":
                        {
                            List<Carton_Mandat> listModel = ctx.Carton_Mandat.ToList<Carton_Mandat>().Where(item => item.SOCI_CODE == SocieteCode).OrderBy(item => item.CART_MAND_CODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Carton_Mandat, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMArmoire":
                        {
                            List<Armoire> listModel = ctx.Armoire.ToList<Armoire>().OrderBy(item => item.ARMO_CODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Armoire, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMBoite":
                        {
                            List<Boite> listModel = ctx.Boite.ToList<Boite>().Where(item => item.SOCI_CODE == SocieteCode).OrderBy(item => item.BOIT_CODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Boite, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMBoite_Mandat":
                        {
                            List<Boite_Mandat> listModel = ctx.Boite_Mandat.ToList<Boite_Mandat>().Where(item => item.SOCI_CODE == SocieteCode).OrderBy(item => item.BOIT_MAND_CODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Boite_Mandat, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMType_Date_Reference":
                        {
                            List<Type_Date_Reference> listModel = ctx.Type_Date_Reference.ToList<Type_Date_Reference>().OrderBy(item => item.TYDR_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Type_Date_Reference, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMStatut_Contrat":
                        {
                            List<Statut_Contrat> listModel = ctx.Statut_Contrat.ToList<Statut_Contrat>().OrderBy(item => item.STTU_LIBE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Statut_Contrat, VM>(listModel, clauseWhere);
                        }
                        break;
                    case "VMModele_recap_revenu":
                        {
                            List<Modele_recap_revenu> listModel = ctx.Modele_recap_revenu.OrderBy(item => item.MORE_NOM_MODE).ToList();
                            listViewModel = _mappingContext.GetListViewModel<Modele_recap_revenu, VM>(listModel, clauseWhere);
                        }
                        break;
                        
                }
                return listViewModel;
            }
        }

        public List<VMRubrique> RecupListeRubrique(string typeRemu = null)
        {
            #region
            /*
               szSQL = ""
    szSQL = " SELECT TYPE_REMU_CODE,RUBRIQUE.CLAS_CODE, RUBR_CODE, RUBR_LIBE,  " & _
                " RUBR_SENS, RUBR_PRIS_CPTE, " & _
                " RUBR_OPER_CODE, RUBR_DATE_CREA, RUBR_DATE_MODI,CLAS_SENS " & _
                " FROM Rubrique " & _
                " LEFT JOIN CLASSE ON RUBRIQUE.CLAS_CODE =  CLASSE.CLAS_CODE"
                If TypeRemu <> "" Then
                    szSQL = szSQL & " WHERE TYPE_REMU_CODE ='" & TypeRemu & "'"
                End If
                szSQL = szSQL & " ORDER BY " & ColonneTri & " " & SensTri
            */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = " SELECT TYPE_REMU_CODE,RUBRIQUE.CLAS_CODE, RUBR_CODE, RUBR_LIBE,  ";
                szSQL += " RUBR_SENS, RUBR_PRIS_CPTE, ";
                szSQL += " RUBR_OPER_CODE, RUBR_DATE_CREA, RUBR_DATE_MODI,CLAS_SENS ";
                szSQL += " FROM Rubrique ";
                szSQL += " LEFT JOIN CLASSE ON RUBRIQUE.CLAS_CODE =  CLASSE.CLAS_CODE";

                if (!string.IsNullOrEmpty(typeRemu))
                    szSQL += $" WHERE TYPE_REMU_CODE ='{typeRemu}'";

                szSQL += " ORDER BY RUBR_CODE  ASC";
                List<VMRubrique> lstVmRubri = _context.Database.SqlQuery<VMRubrique>(szSQL).ToList();
                return lstVmRubri;
            }
        }

        public VMItemDeleted TestSuppressionLogique<VM>(string itemCode)
            where VM : ViewModelBase
        {
            DateTime? DateSuppEffe = null;
            VMItemDeleted itemDeleted = new VMItemDeleted();

            if (string.IsNullOrEmpty(itemCode))
            {
                return itemDeleted;
            }

            string vmDataType = typeof(VM).Name;
            using (EFDbContext ctx = new EFDbContext())
            {
                switch (vmDataType)
                {
                    case "VMActivite":
                        DateSuppEffe = ctx.Activite.FirstOrDefault(item => item.ACTI_CODE == itemCode)?.ACTI_SUPP_EFFE;
                        break;
                    case "VMCategorie_Oeuvre":
                        DateSuppEffe = ctx.Categorie_Oeuvre.FirstOrDefault(item => item.CATE_OEUV_CODE == itemCode)?.CATE_OEUV_SUPP_EFFE;
                        break;
                    case "VMAgent":
                        DateSuppEffe = ctx.Agent.FirstOrDefault(item => item.AGEN_CODE == itemCode)?.AGEN_SUPP_EFFE;
                        break;
                    case "VMContact_compta":
                        DateSuppEffe = ctx.Contact_compta.FirstOrDefault(item => item.COMP_CODE == itemCode)?.COMP_SUPP_EFFE;
                        break;
                    case "VMAssistante":
                        DateSuppEffe = ctx.Assistante.FirstOrDefault(item => item.ASSI_CODE == itemCode)?.ASSI_SUPP_EFFE;
                        break;
                    case "VMContact_presse":
                        DateSuppEffe = ctx.Contact_presse.FirstOrDefault(item => item.PRES_CODE == itemCode)?.PRES_SUPP_EFFE;
                        break;
                    case "VMContact_juridique":
                        DateSuppEffe = ctx.Contact_juridique.FirstOrDefault(item => item.JURI_CODE == itemCode)?.JURI_SUPP_EFFE;
                        break;
                    case "VMContractant":
                        DateSuppEffe = ctx.Contractant.FirstOrDefault(item => item.CONT_ID.ToString() == itemCode)?.CONT_SUPP_EFFE;
                        break;
                    case "VMOeuvre":
                        DateSuppEffe = ctx.Oeuvre.FirstOrDefault(item => item.OEUV_ID.ToString() == itemCode)?.OEUV_SUPP_DATE;
                        break;
                    case "VMTVA_Talent":
                        DateSuppEffe = ctx.TVA_Talent.FirstOrDefault(item => item.TTVA_CODE.ToString() == itemCode)?.TTVA_SUPP_EFFE;
                        break;
                    case "VMAyant_droit":
                        DateSuppEffe = ctx.Ayant_droit.FirstOrDefault(item => item.AYAN_ID.ToString() == itemCode)?.AYAN_SUPP_EFFE;
                        break;
                    case "VMCompte_utilisable":
                        DateSuppEffe = ctx.Compte_utilisable.FirstOrDefault(item => item.COUT_GENE == itemCode)?.COUT_SUPP_EFFE;
                        break;
                    case "VMTVA":
                        DateSuppEffe = ctx.TVA.FirstOrDefault(item => item.TVA_CODE.ToString() == itemCode)?.TVA_SUPP_EFFE;
                        break;
                }

                itemDeleted.IsDeleted = TestSuppressionLogique(DateSuppEffe);
                itemDeleted.DeleteDate = DateSuppEffe;
                return itemDeleted;
            }
        }

        public bool TestSuppressionLogique(DateTime? dateSupp)
        {
            bool isDeleted = false;
            if (dateSupp == null)
            {
                isDeleted = false;
            }
            else if (dateSupp.Value <= DateTime.Now)
            {
                isDeleted = true;
            }
            else
            {
                isDeleted = false;
            }
            return isDeleted;
        }


        public List<VMDocument_Archive_Decompte> GetListDocByTypeTaleSocClauseAndRang(string TypeDocumentDecompte, decimal idTalent, decimal clauseID, int decoRang)
        {
            #region
            /*
               strSQL = "SELECT * FROM DOCUMENT_ARCHIVE_DECOMPTE Where TALE_ARCH_ID = '" & IdTalent & "' AND Soci_Code = '" & Soci_Code & "'" & _
    " AND CLAUSE_ID = '" & ClauseID & "' AND DECO_RANG = '" & decoRang & "' AND TYDD_CODE  = '" & TypeDocumentDecompte & "'"
            */
            #endregion
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = " SELECT *   ";
                szSQL += " FROM DOCUMENT_ARCHIVE_DECOMPTE ";
                szSQL += $" WHERE TALE_ARCH_ID = {idTalent}";
                szSQL += $" AND Soci_Code ='{SocieteCode}'";
                szSQL += $" AND CLAUSE_ID = {clauseID}";
                szSQL += $" AND DECO_RANG ={decoRang}";
                szSQL += $" AND TYDD_CODE ='{TypeDocumentDecompte}'";
                List<VMDocument_Archive_Decompte> lstVmDocumentDec = _context.Database.SqlQuery<VMDocument_Archive_Decompte>(szSQL).ToList();
                return lstVmDocumentDec;
            }
        }

        public List<VMActivite> GetListActiviteByMetier(string codeMetier)
        {
            List<VMActivite> listVMActivite = new List<VMActivite>();
            #region VB6
            //        If recActiviteParMetier Is Nothing Then
            //    Set recActiviteParMetier = New ADODB.Recordset
            //    Dim szSQL As String
            //    szSQL = "SELECT ACTI_CODE, ACTI_LIBE " & _
            //            "FROM Activite " & _
            //            "WHERE METI_CODE='" & idMetier & "' " & _
            //            "ORDER BY ACTI_LIBE"
            //    recActiviteParMetier.Open szSQL, cnService, adOpenStatic, adLockOptimistic
            //Else
            //    recActiviteParMetier.Close
            //        szSQL = "SELECT ACTI_CODE, ACTI_LIBE " & _
            //            "FROM Activite " & _
            //            "WHERE METI_CODE='" & idMetier & "' " & _
            //            "ORDER BY ACTI_LIBE"
            //    recActiviteParMetier.Open szSQL, cnService, adOpenStatic, adLockOptimistic
            //    recActiviteParMetier.Requery
            //End If
            #endregion

            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = " SELECT ACTI_CODE , ACTI_LIBE";
                szSQL += " FROM Activite ";
                szSQL += $" WHERE METI_CODE = '{codeMetier}'";
                szSQL += " ORDER BY ACTI_LIBE";
                listVMActivite = _context.Database.SqlQuery<VMActivite>(szSQL).ToList();
                return listVMActivite;
            }
        }
        public List<VMType_Mandat> GetListTypeMandatAvenant()
        {

            #region VB6
            /* ChaineSQL = "SELECT tyma_code, tyma_libe " & _
                     "FROM type_mandat " & _
                     "WHERE tyma_code='ATS' OR tyma_code='SIG'"
         rec.Open ChaineSQL, cnService, adOpenStatic, adLockBatchOptimistic
         Set ServTypeAvenant = rec*/
            #endregion
            List<VMType_Mandat> listVMTypeMandat = new List<VMType_Mandat>();
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = " SELECT tyma_code, tyma_libe";
                szSQL += " FROM type_mandat ";
                szSQL += $" WHERE tyma_code = 'ATS' OR tyma_code='SIG'";
                listVMTypeMandat = _context.Database.SqlQuery<VMType_Mandat>(szSQL).ToList();

            }
            return listVMTypeMandat;
        }

    }
}


