using Kendo.Mvc.UI.Fluent;
using Ngdm.App.Enums.Business;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Routing;

namespace Ngdm.App.Enums.Navigation
{
    public class NavigationContext
    {
        public NavigationContext(VMUserProfile user, RouteData routeData, EnumListMode listMode)
        {
            _mvcArea = (string)routeData.DataTokens["area"];
            _listMode = listMode;
            _currentUser = user;
        }

        private string _mvcArea { get; set; }
        private VMUserProfile _currentUser { get; set; }
        private EnumListMode _listMode { get; set; }

        public VMSearchCritere GetSearchCritere()
        {
            VMSearchCritere vmCritere = new VMSearchCritere(_listMode);
            switch (_mvcArea)
            {

                case "Oeuvre":
                    switch (_listMode)
                    {
                        case EnumListMode.ListOeuvre:
                            break;
                        case EnumListMode.ListOeuvreTalent:
                            vmCritere.CritereFiltre = CST_Oeuvres.STI_TOUTES;
                            break;
                        case EnumListMode.ListOeuvreContractant:
                            vmCritere.CritereFiltre = CST_Oeuvres.STI_TOUTES;
                            break;
                        case EnumListMode.ListOeuvreAgent:
                            vmCritere.CritereFiltre = CST_Oeuvres.STI_TOUTES;
                            break;
                        case EnumListMode.Selector_ListOeuvreDoublons:
                            break;
                        case EnumListMode.Selector_OeuvreAffaire:
                        case EnumListMode.MvvmSelector_Oeuvre:

                            break;
                    }
                    break;

                case "Talent":
                    switch (_listMode)
                    {
                        case EnumListMode.ListTalent:
                            vmCritere.CritereFiltre = BST_Talents.STI_TALENT_TOUS;
                            break;
                        case EnumListMode.ListTalentOeuvre:
                        case EnumListMode.ListTalentAffaire:
                            //vmCritere.CritereFiltre = BST_Talents.STI_TALENT_MANDANTS;
                            vmCritere.CritereFiltre = BST_Talents.STI_TALENT_TOUS;
                            vmCritere.CritereSelection = null;
                            break;
                        case EnumListMode.ListTalentAgent:
                            //vmCritere.CritereFiltre = BST_Talents.STI_TALENT_MANDANTS;
                            break;
                        case EnumListMode.ListTalentDoublons:
                            break;
                        case EnumListMode.Selector_TalentAffaire:
                        case EnumListMode.MvvmSelector_Talent:
                            vmCritere.CritereFiltre = BST_Talents.STI_TALENT_MANDANTS;
                            vmCritere.CritereSelection = null;
                            break;
                        case EnumListMode.Selector_AyanDroiMvtFond:
                            vmCritere.CritereFiltre = BST_Talents.STI_TALENT_MANDANTS;
                            vmCritere.CritereSelection = null;
                            break;
                        case EnumListMode.ListTalentDocument:

                            break;
                    }
                    break;

                case "Affaire":
                    switch (_listMode)
                    {
                        case EnumListMode.ListAffaire:
                            vmCritere.CritereFiltre = BST_Affaires.STI_AFFAIRE_EN_COURS;
                            break;
                        case EnumListMode.ListAffaireTalent:
                        case EnumListMode.Selector_AffairePlanning:
                        case EnumListMode.Selector_AffaireTalentCV:
                            vmCritere.CritereFiltre = BST_Affaires.STI_AFFAIRE_EN_COURS;
                            break;
                        case EnumListMode.ListAffaireContractant:
                            vmCritere.CritereFiltre = BST_Affaires.STI_AFFAIRE_EN_COURS;
                            break;
                        case EnumListMode.ListAffaireAgent:
                            vmCritere.CritereFiltre = BST_Affaires.STI_AFFAIRE_EN_COURS;
                            break;
                        case EnumListMode.ListAffaireMgOeuvre:
                        case EnumListMode.ListAffairePrcOeuvre:
                            vmCritere.CritereFiltre = BST_Affaires.STI_AFFAIRE_EN_COURS;
                            break;
                        case EnumListMode.Selector_AffaireOrigAffaire:
                            vmCritere.CritereFiltre = BST_Affaires.STI_AFFAIRE_EN_COURS;
                            break;
                        case EnumListMode.MvvmSelector_Affaire:
                            vmCritere.CritereFiltre = BST_Affaires.STI_AFFAIRE_EN_COURS;
                            break;
                    }
                    break;

                case "Planning":
                    switch (_listMode)
                    {
                        case EnumListMode.ListPlanningTalent:
                        case EnumListMode.ListPlanningAgent:
                        case EnumListMode.ListPlanningOeuvre:

                            DateTime toDay = DateTime.Now;
                            int startDateMonth = toDay.AddMonths(-3).Month;
                            int startDateYear = toDay.AddMonths(-3).Year;
                            int endDateMonth = toDay.Month;
                            int endDateYear = toDay.AddYears(1).Year;

                            vmCritere.CritereDateStart = new DateTime(startDateYear, startDateMonth, 1);
                            vmCritere.CritereDateEnd = new DateTime(endDateYear, endDateMonth, 1);
                            break;
                    }
                    break;

                case "Contractant":

                    switch (_listMode)
                    {
                        case EnumListMode.ListContractant:
                            vmCritere.CritereSelection = CST_Common.STI_PlageAlpha1;
                            break;
                        case EnumListMode.ListContractantAffaire:
                        case EnumListMode.Selector_ContractantRegroupement:
                        case EnumListMode.Selector_ContractantTransfert:
                        case EnumListMode.Selector_ContractantCourantAffaire:
                        case EnumListMode.Selector_ContractantCourantNewAffaire:
                        case EnumListMode.Selector_ContractantSubAffaire:
                            vmCritere.CritereFiltre = CST_Common.STI_TOUS;
                            break;// [A-K]
                        case EnumListMode.Selector_ContractantSACDAffaire:
                            vmCritere.CritereSelection = CST_Common.STI_TOUS; // [A-K]
                            break;
                    }
                    break;

                case "Agent":

                    switch (_listMode)
                    {
                        case EnumListMode.ListAgent:
                        case EnumListMode.ListAgentAffaire:
                        case EnumListMode.ListAgentContractant:
                            vmCritere.CritereFiltre = BST_Agents.STI_AGENT_TOUS_CODE;
                            break;
                    }
                    break;

                case "Compteur":
                    switch (_listMode)
                    {

                        // CritereType : Type compteur
                        // CritereSousType : Sous-Type compteur
                        // CritereEtat : Statut du compteur (actif/inactif)
                        // CritereFiltre : Catégorie d'oeuvre si précisée
                        case EnumListMode.ListCompteur:
                            vmCritere.CritereType = "ENT"; // entrée
                            vmCritere.CritereSousType = ""; // cad Tous
                            vmCritere.CritereEtat = CST_Compteurs.STI_STATUT_COMPTEUR_ACTIF;
                            vmCritere.CritereFiltre = ""; // cad Tous
                            break;

                        case EnumListMode.ListCompteurOeuvre:
                            vmCritere.CritereType = "";
                            vmCritere.CritereSousType = "";
                            vmCritere.CritereEtat = "";
                            vmCritere.CritereFiltre = "";
                            break;

                        case EnumListMode.ListCompteurDetail:
                            vmCritere.CritereType = "ENT"; // entrée
                            vmCritere.CritereSousType = ""; // cad Tous
                            //vmCritere.CritereEtat = CST_Compteurs.STI_STATUT_COMPTEUR_ACTIF;
                            vmCritere.CritereEtat = "";
                            vmCritere.CritereFiltre = ""; // cad Tous
                            break;
                    }
                    break;

                case "Echeance":
                    vmCritere.CritereSelection = CST_Echeances.STI_ECHE_TOUS;
                    switch (_listMode)
                    {
                        case EnumListMode.ListEcheanceEncaisses:
                            vmCritere.CritereTrimestre = "";
                            vmCritere.CritereMois = DateTime.Now.ToString("MM"); // Valeur par défaut : Mois en cours
                            vmCritere.CritereAnnee = DateTime.Now.Year; // Valeur par défaut : Année en cours
                            vmCritere.CritereFacturation = CST_Echeances.STI_ECHE_ENCAISSE;
                            break;

                        case EnumListMode.ListEcheanceNonSoldees:
                            vmCritere.CritereFiltre = CST_Echeances.STI_ECHE_FILTRE_STANDARD;
                            break;

                        case EnumListMode.ListEcheanceAffectation:
                        case EnumListMode.ListEcheanceMvtFond:
                        case EnumListMode.ListEcheanceRepriseAttente:
                            vmCritere.CritereFiltre = CST_Echeances.STI_ECHE_FILTRE_STANDARD;
                            break;

                        case EnumListMode.ListEcheanceTalent:
                        case EnumListMode.ListEcheanceContractant:
                        case EnumListMode.ListEcheanceOeuvre:
                            vmCritere.CritereFiltre = CST_Echeances.STI_ECHE_FILTRE_STANDARD;

                            break;
                        case EnumListMode.ListEcheanceAffaire:
                            vmCritere.CritereFiltre = CST_Echeances.STI_ECHE_FILTRE_STANDARD;


                            break;
                        case EnumListMode.MvvmSelector_ListEcheanceFactureeCommission:
                            vmCritere.CritereSelection = CST_Echeances.STI_ECHE_AFFICHAGE_COMMISION;
                            vmCritere.CritereFacturation = CST_Echeances.STI_ECHE_FACTURE;
                            break;
                        case EnumListMode.MvvmSelector_ListEcheanceFactureeRemuneration:
                            vmCritere.CritereSelection = CST_Echeances.STI_ECHE_REMUNERATION;
                            vmCritere.CritereFacturation = CST_Echeances.STI_ECHE_FACTURE;
                            break;
                        case EnumListMode.MvvmSelector_EcheanceFactureesParAffaire:
                        case EnumListMode.MvvmSelector_EcheanceFactureesParTalent:
                        case EnumListMode.MvvmSelector_EcheanceFactureesParContractant:
                            vmCritere.CritereFacturation = CST_Echeances.STI_ECHE_FACTURE;
                            break;
                    }
                    break;
                case "Clause":
                    switch (_listMode)
                    {
                        case EnumListMode.ListClause:
                            vmCritere.SocieteCode = _currentUser.UserSocieteLoginCode;
                            vmCritere.CritereType = CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES; // entrée
                            vmCritere.CritereSousType = ""; // cad Tous
                            vmCritere.CritereEtat = BST_Clause.STI_CLAUSE_EN_COURS;
                            vmCritere.CritereFiltre = ""; // cad Tous
                            break;
                        case EnumListMode.ListClauseAffaire:
                            vmCritere.SocieteCode = _currentUser.UserSocieteLoginCode;
                            vmCritere.CritereType = CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES; // entrée
                            vmCritere.CritereSousType = ""; // cad Tous
                            vmCritere.CritereEtat = BST_Clause.STI_CLAUSE_EN_COURS;
                            vmCritere.CritereFiltre = ""; // cad Tous
                            break;
                        case EnumListMode.ListClauseCompteur:
                            vmCritere.SocieteCode = _currentUser.UserSocieteLoginCode;
                            vmCritere.CritereType = CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES; // entrée
                            vmCritere.CritereSousType = ""; // cad Tous
                            vmCritere.CritereEtat = BST_Clause.STI_CLAUSE_EN_COURS;
                            vmCritere.CritereFiltre = ""; // cad Tous
                            break;
                        case EnumListMode.ListClauseContractant:
                            vmCritere.SocieteCode = _currentUser.UserSocieteLoginCode;
                            vmCritere.CritereType = CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES; // entrée
                            vmCritere.CritereSousType = ""; // cad Tous
                            vmCritere.CritereEtat = BST_Clause.STI_CLAUSE_EN_COURS;
                            vmCritere.CritereFiltre = ""; // cad Tous
                            break;
                        case EnumListMode.ListClauseTalent:
                            vmCritere.SocieteCode = _currentUser.UserSocieteLoginCode;
                            vmCritere.CritereType = CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES; // entrée
                            vmCritere.CritereSousType = ""; // cad Tous
                            vmCritere.CritereEtat = BST_Clause.STI_CLAUSE_EN_COURS;
                            vmCritere.CritereFiltre = ""; // cad Tous
                            break;
                        case EnumListMode.ListClauseCompteurWithSelection:
                            vmCritere.SocieteCode = _currentUser.UserSocieteLoginCode;
                            //vmCritere.CritereType = CST_Compteurs.STI_TYPE_COMPTEUR_ENTREES; // entrée
                            //vmCritere.CritereSousType = ""; // cad Tous
                            vmCritere.CritereEtat = BST_Clause.STI_CLAUSE_EN_COURS;
                            vmCritere.CritereFiltre = ""; // cad Tous
                            break;
                    }
                    break;


                case "Encaissement":
                    switch (_listMode)
                    {
                        case EnumListMode.ListEncaCommAffaire:
                            vmCritere.CritereAnnee = null;
                            break;
                        case EnumListMode.ListEncaCommTalent:
                        case EnumListMode.ListEncaCommContractant:
                        case EnumListMode.ListEncaCommOeuvre:
                            vmCritere.CritereAnnee = DateTime.Now.Year; // Valeur par défaut : Année en cours
                            break;
                        case EnumListMode.ListEncaTalAffaire:
                            vmCritere.CritereAnnee = null;
                            break;
                        case EnumListMode.ListEncaTalTalent:
                        case EnumListMode.ListEncaTalContractant:
                        case EnumListMode.ListEncaTalOeuvre:
                            vmCritere.CritereAnnee = DateTime.Now.Year; // Valeur par défaut : Année en cours
                            break;

                    }
                    break;


                case "Compta":
                    switch (_listMode)
                    {
                        case EnumListMode.ListModeMvtFond:
                        case EnumListMode.ListEncaCommTalent:
                        case EnumListMode.ListEncaCommContractant:
                        case EnumListMode.ListEncaCommOeuvre:
                            vmCritere.CritereFiltre = CST_Mouvements.STI_MVT_FILTRE_STD;// Valeur par défaut : Année en cours
                            vmCritere.CritereType = CST_Mouvements.STI_CNE;
                            break;
                        case EnumListMode.MvvmSelector_MvtFondCHA:
                            vmCritere.CritereType = CST_Mouvements.STI_CHA;
                            vmCritere.CritereFiltre = CST_Mouvements.STI_MVT_FILTRE_STD;// Valeur par défaut : Année en cours

                            break;
                        case EnumListMode.MvvmSelector_MvtFondCHV:
                            vmCritere.CritereType = CST_Mouvements.STI_CHV;
                            vmCritere.CritereFiltre = CST_Mouvements.STI_MVT_FILTRE_STD;// Valeur par défaut : Année en cours

                            break;
                        case EnumListMode.ListModeRemiseDeCheques:
                            vmCritere.CritereMois = DateTime.Now.ToString("MM"); // Valeur par défaut : Mois en cours
                            vmCritere.CritereAnnee = DateTime.Now.Year; // Valeur par défaut : Année en cours

                            break;
                    }
                    break;

                case "Contrat":
                    switch (_listMode)
                    {
                        case EnumListMode.ListModeleContrat:
                            vmCritere.CritereFiltre = CST_Contrats.STI_TYPE_MODELE_CONTRAT;
                            break;

                    }
                    break;
                default:
                    break;
            }

            return vmCritere;

        }
        // SST : 15/08/2017 trops compliqué, il faut se calmer avec les propriétés de la grid
        // qui dépendent du contexte, le plus simple est de passer au control NeoGrid le paramètre gridAutoBind
        // directement : 
        // Exemple : OeuvreHistProd.cshtml
        //           OeuvreHistTitre.cshtml
        //           OeuvresDepDependantes.cshtml
        //           Engagement\List.cshtml

        /// <summary>
        /// Dans certaines situations, on peut ne pas vouloir
        /// que la subgrid une fois affichée récupère directement les données 
        /// en AJAX Kendo Read. Exemple sur la subGrid d'un planning
        /// qui doit se remplir uniquement si on a cliqué sur un master
        /// (planning de la liste de dessus). Dans ce cas, en JavaScript on invoque   
        /// RefreshGrid("SubGridEngagementDetail_Planning") pour remplir à la demande 
        /// la liste détails. 
        /// Par contre la liste des engagement d'une oeuvre ou talent ou agent doit
        /// se remplir automatiquement dés qu'elle s'affiche
        /// Cet accesseur à la date du 11/5/2017
        /// est uniquepment utilisé dans la grid
        /// Ngdm.App.Web\Areas\Planning\Views\Engagement\List.cshtml
        /// </summary>
        /// <returns></returns>
        //public bool GridAutoBind
        //{
        //    get
        //    {
        //        bool gridAutoBind = false;
        //        switch (_listMode)
        //        {
        //            case EnumListMode.ListEngagementPlanning:
        //                gridAutoBind = false;
        //                break;
        //            case EnumListMode.ListEngagementAffaire:
        //                gridAutoBind = true;
        //                break;
        //            default:
        //                // Par défaut une subgrid atend un évènement, ou une sélection d'une
        //                // dataRow master pour charger ses données
        //                gridAutoBind = false;
        //                break;

        //        }
        //        return gridAutoBind;
        //    }
        //}

        public string JsParamsFunction
        {
            get
            {
                // Toutes les grid ouverte depuis un bouton "..." dataItemSelector
                // Utilisent toutes la même fonction param du read Ajax 
                // Kendo à savoir JsParamsListRead_Selector
                if (_listMode.ToString().StartsWith("Selector_"))
                {
                    return "JsParamsListRead_Selector";
                }
                // Toutes les grid ouverte depuis un bouton "..." MvvmListSelector
                // et ceci depuis les popup d'éditions MVVM
                // Utilisent toutes la même fonction param du read Ajax 
                // Kendo à savoir JsMvvmListRead_Selector
                else if (_listMode.ToString().StartsWith("MvvmSelector_"))
                {
                    return "JsMvvmListRead_Selector";
                }
                else
                {
                    return $"JsParamsListRead_{_mvcArea}_{_listMode.ToString()}";
                }
            }
        }

        /// <summary>
        /// Quand la liste est afichée dans une ppup, pas de column grid edit/destroy
        /// </summary>
        public bool AllowGridPopupEditDestroyCommand
        {
            get
            {
                // Toutes les grid ouverte depuis un bouton "..." dataItemSelector
                // Utilisent toutes la même fonction param du read Ajax 
                // Kendo à savoir JsParamsListRead_Selector
                if (_listMode.ToString().StartsWith("Selector_"))
                {
                    return false;
                }
                // Toutes les grid ouverte depuis un bouton "..." MvvmListSelector
                // et ceci depuis les popup d'éditions MVVM
                // Utilisent toutes la même fonction param du read Ajax 
                // Kendo à savoir JsMvvmListRead_Selector
                else if (_listMode.ToString().StartsWith("MvvmSelector_"))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        public bool GridGroupingEnabled
        {
            get
            {
                bool gridGroupingEnabled = false;
                switch (_listMode)
                {
                    case EnumListMode.ListEcheanceEncaisses:
                    case EnumListMode.ListEcheanceNonSoldees:
                        gridGroupingEnabled = true;
                        break;

                    case EnumListMode.ListEcheanceAffectation:
                    case EnumListMode.ListEcheanceMvtFond:
                    case EnumListMode.ListEcheanceRepriseAttente:
                        gridGroupingEnabled = true;
                        break;

                    case EnumListMode.ListEcheanceTalent:
                    case EnumListMode.ListEcheanceContractant:
                    case EnumListMode.ListEcheanceOeuvre:
                    case EnumListMode.ListEcheanceAffaire:
                        gridGroupingEnabled = false;
                        break;
                }
                return gridGroupingEnabled;
            }
        }

        public string GridGroupingFieldName
        {
            get
            {
                string gridGroupingFieldName = "";
                switch (_listMode)
                {
                    case EnumListMode.ListEcheanceEncaisses:
                    case EnumListMode.ListEcheanceNonSoldees:
                        //gridGroupingFieldName = "";
                        gridGroupingFieldName = "TALE_ID";
                        break;

                    case EnumListMode.ListEcheanceAffectation:
                    case EnumListMode.ListEcheanceMvtFond:
                    case EnumListMode.ListEcheanceRepriseAttente:
                        gridGroupingFieldName = "";
                        break;

                    case EnumListMode.ListEcheanceTalent:
                        gridGroupingFieldName = "";
                        break;


                    case EnumListMode.ListEcheanceContractant:
                        gridGroupingFieldName = "";
                        break;

                    case EnumListMode.ListEcheanceOeuvre:
                        gridGroupingFieldName = "";
                        break;

                    case EnumListMode.ListEcheanceAffaire:
                        gridGroupingFieldName = "";
                        break;

                    case EnumListMode.MvvmSelector_EcheanceFactureesParAffaire:
                        gridGroupingFieldName = "AFFA_ID";
                        break;


                    case EnumListMode.MvvmSelector_EcheanceFactureesParTalent:
                        gridGroupingFieldName = "TALE_ID";
                        break;


                    case EnumListMode.MvvmSelector_EcheanceFactureesParContractant:
                        gridGroupingFieldName = "CONT_ID";
                        break;

                }
                return gridGroupingFieldName;
            }

        }

        public Action<DataSourceAggregateDescriptorFactory<TModel>> GridGroupingAggregates<TModel>() where TModel : class
        {
            return null;
        }

        public int GridPageSize
        {
            get
            {
                int pageSize = 0;
                switch (_listMode)
                {
                    case EnumListMode.Selector_OeuvreTalentDistinction:
                        pageSize = 8;
                        // C'est à dire sur l'affichage de la liste des oeuvres
                        // en mode popup depuis l'évènement ListDataItem_Picker ( reference.js )
                        // lors du click sur le btn pickerItem (...) sur le Popup_TalentDistinctions
                        // on va afficher 8 dataRowOeuvres
                        break;
                    case EnumListMode.Selector_OeuvreAffaire:
                    case EnumListMode.Selector_OeuvreRegroupement:
                        pageSize = 8;
                        break;
                    case EnumListMode.ListAyantDroit:
                        pageSize = 15;
                        break;
                    case EnumListMode.ListReferenceCV:
                        pageSize = 10;
                        break;
                    case EnumListMode.ListPlanningOeuvre:
                    case EnumListMode.ListPlanningTalent:
                    case EnumListMode.ListPlanningAgent:
                    case EnumListMode.ListPlanningAffaire:
                        pageSize = 10;
                        break;
                    case EnumListMode.Selector_ContractantRegroupement:
                    case EnumListMode.Selector_ContractantTransfert:
                        pageSize = 15;
                        break;

                    case EnumListMode.ListCompteurDetail:
                        pageSize = 10;
                        break;

                    default:
                        if (_listMode.ToString().StartsWith("Selector_"))
                            pageSize = CST_Kendo.NEO_DefaultGridSmallPageSize;
                        else if (_listMode.ToString().StartsWith("MvvmSelector_"))
                            pageSize = CST_Kendo.NEO_DefaultGridSmallPageSize;
                        else
                            pageSize = CST_Kendo.NEO_DefaultGridPageSize;
                        break;
                }
                return pageSize;
            }
        }

        public NeoButtonActions[] BtnActions
        {
            get
            {
                List<NeoButtonActions> btnActions = new List<NeoButtonActions>();

                if (_listMode.ToString().StartsWith("MvvmSelector_"))
                {
                    btnActions.Add(NeoButtonActions.SelectRow);

                    // SST / MCA : 15/03/2018
                    // Règles spécifique sur les sléecteur avec possibilité
                    // de créer, modifier supprimer des enregistrements
                    switch (_listMode)
                    {
                        case EnumListMode.MvvmSelector_MvtFondCHA:
                        case EnumListMode.MvvmSelector_MvtFondCHV:
                            btnActions.Add(NeoButtonActions.Visualiser);
                            break;

                        case EnumListMode.MvvmSelector_ListComptage:
                            btnActions.Add(NeoButtonActions.Ajouter);
                            btnActions.Add(NeoButtonActions.Modifier);
                            btnActions.Add(NeoButtonActions.Supprimer);
                            btnActions.Add(NeoButtonActions.Liste);
                            btnActions.Add(NeoButtonActions.ExportExcel);
                            break;
                    }

                    return btnActions.ToArray();
                }

                switch (_mvcArea)
                {

                    case "Oeuvre":
                        switch (_listMode)
                        {
                            case EnumListMode.ListOeuvre:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.SupprimerDefinitif);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                break;
                            case EnumListMode.ListOeuvreTalent:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListOeuvreContractant:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListOeuvreAgent:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.Selector_ListOeuvreDoublons:
                                //btnActions.Add(NeoButtonActions.VisualiserDoublons);
                                btnActions.Add(NeoButtonActions.FermerDoublons);
                                break;
                            case EnumListMode.ListOeuvreDocArchiveFinancement:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Numeriser);
                                btnActions.Add(NeoButtonActions.Uploader);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                break;

                            case EnumListMode.Selector_OeuvreTalentDistinction:
                            case EnumListMode.Selector_OeuvreAffaire:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.Selector_OeuvreTalentCV:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.Selector_OeuvreRegroupement:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                        }
                        break;


                    case "Contractant":
                        switch (_listMode)
                        {
                            case EnumListMode.Selector_ContractantRegroupement:
                            case EnumListMode.Selector_ContractantTransfert:
                            case EnumListMode.Selector_ContractantCourantAffaire:
                            case EnumListMode.Selector_ContractantSubAffaire:
                            case EnumListMode.Selector_ContractantCourantNewAffaire:
                            case EnumListMode.Selector_ContractantSACDAffaire:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;

                            case EnumListMode.ListContractant:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                break;
                            case EnumListMode.ListContractantAffaire:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.Selector_ContractantInitialOeuvre:
                            case EnumListMode.Selector_ContractantCourantOeuvre:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.Selector_ContractantMvtFond:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.Selector_ListContractantDoublons:
                                //btnActions.Add(NeoButtonActions.VisualiserDoublons);
                                btnActions.Add(NeoButtonActions.FermerDoublons);
                                break;
                        }
                        break;

                    case "Distinction":
                        switch (_listMode)
                        {
                            case EnumListMode.ListDistinctionTalent:
                            case EnumListMode.ListDistinctionOeuvre:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Monter);
                                btnActions.Add(NeoButtonActions.Descendre);
                                break;
                        }
                        break;

                    case "Talent":
                        switch (_listMode)
                        {
                            case EnumListMode.ListTalent:
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Transfert);
                                btnActions.Add(NeoButtonActions.TransfertCV);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                break;
                            case EnumListMode.ListMandatsPourUnTalent:
                                btnActions.Add(NeoButtonActions.AjouterMandat);
                                btnActions.Add(NeoButtonActions.AjouterAvenant);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Cindoc);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.VoirLaSource);
                                //btnActions.Add(NeoButtonActions.ExportExcel);
                                break;
                            case EnumListMode.ListTalentAgent:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListTalentAffaire:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListTalentOeuvre:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListTalentDoublons:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListReferenceCV:
                                btnActions.Add(NeoButtonActions.SelectPrevious);
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.SelectNext);

                                break;
                            case EnumListMode.Selector_TalentAffaire:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.ListTalentAyDroit:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                break;

                            case EnumListMode.MvvmSelector_AyDroitEcheance:
                            case EnumListMode.MvvmSelector_AyDroitFacture:
                            case EnumListMode.MvvmSelector_AyDroitEditionRelevDesOperCmptCour:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.Selector_TaleMvtFond:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.ListTalentDocument:
                                btnActions.Add(NeoButtonActions.plus);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Telecharger);
                                btnActions.Add(NeoButtonActions.Mail);
                                break;
                        }
                        break;


                    case "Planning":
                        switch (_listMode)
                        {
                            case EnumListMode.ListPlanningTalent:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Ajouter);
                                break;
                            case EnumListMode.ListPlanningAgent:
                            case EnumListMode.ListPlanningAffaire:
                            case EnumListMode.ListPlanningOeuvre:
                                // btnActions.Add(NeoButtonActions.Ajouter);
                                // 15/06/2017 -- SST 
                                // Si on est dans la area oeuvre ou agent ou affaire
                                //  On ne doit pas pouvoir ajouter ni modifier un planning sur un talent depuis le module 
                                // œuvre mais expliquer au client de le faire depuis le module Talent. 
                                // Car on ne sait pas le talent sur lequel on va rajouter le planning.
                                // Exemple   : L’œuvre 30050000377 (Long métrage) « Le héros de la famille »
                                // Elle a huit talent
                                // Déjà dans le titre de la popup VB6 ça se voit qu’on n’a pas le talent.
                                // Ce qui va causer le crash plus loin lors de la validation
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;

                        }
                        break;
                    case "Clause":
                        switch (_listMode)
                        {
                            case EnumListMode.ListClause:
                                btnActions.Add(NeoButtonActions.DetailDeLaClause);
                                btnActions.Add(NeoButtonActions.Decompte);
                                btnActions.Add(NeoButtonActions.Cumuls);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                break;
                            case EnumListMode.ListClauseCompteur:
                                //détail de la clause 
                                btnActions.Add(NeoButtonActions.DetailDeLaClause);
                                btnActions.Add(NeoButtonActions.Decompte);
                                btnActions.Add(NeoButtonActions.Cumuls);
                                break;

                            case EnumListMode.ListClauseContractant:
                            case EnumListMode.ListClauseTalent:
                                ////détail de la clause 
                                //btnActions.Add(NeoButtonActions.DetailDeLaClause);
                                //btnActions.Add(NeoButtonActions.Decompte);
                                //btnActions.Add(NeoButtonActions.Cumuls);
                                break;

                            case EnumListMode.ListClauseAffaire:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Decompte);
                                btnActions.Add(NeoButtonActions.Cumuls);
                                break;
                            case EnumListMode.ListClauseAffaireNav:
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Decompte);
                                btnActions.Add(NeoButtonActions.Cumuls);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            case EnumListMode.ListDecompteClause:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Echeance_Menu);
                                btnActions.Add(NeoButtonActions.Classer);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                        }
                        break;

                    case "Affaire":
                        switch (_listMode)
                        {
                            case EnumListMode.ListAffaire:
                                btnActions.Add(NeoButtonActions.ListeAll);
                                btnActions.Add(NeoButtonActions.OutilAffaire_Menu);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                btnActions.Add(NeoButtonActions.Valider);
                                btnActions.Add(NeoButtonActions.Invalider);
                                break;
                            case EnumListMode.ListAffaireTalent:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListAffaireContractant:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListAffaireAgent:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListAffaireMgOeuvre:
                            case EnumListMode.ListAffairePrcOeuvre:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.Selector_AffairePlanning:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.Selector_AffaireTalentCV:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.Selector_AffaireOrigAffaire:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.ListContratAffaire:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.VisualiserContrat);
                                btnActions.Add(NeoButtonActions.ImportCindoc);
                                btnActions.Add(NeoButtonActions.Cindoc);
                                btnActions.Add(NeoButtonActions.ImprimerContratResultat);
                                btnActions.Add(NeoButtonActions.Mail);
                                btnActions.Add(NeoButtonActions.VoirLaSource);
                                break;

                        }
                        break;
                    case "Compteur":
                        switch (_listMode)
                        {
                            case EnumListMode.ListCompteur:
                                btnActions.Add(NeoButtonActions.VersLesCompteurs);
                                // NBA : 30/11/17
                                // le bouton traitement diffusion TV a supprimer vu que c'est traiter par batch
                                //btnActions.Add(NeoButtonActions.TrtDiffusionTv);
                                btnActions.Add(NeoButtonActions.ListeDesComptes);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                btnActions.Add(NeoButtonActions.EffacerLesFiltres);
                                break;

                            case EnumListMode.ListCompteurOeuvre:
                                btnActions.Add(NeoButtonActions.GererLesCompteurs);
                                break;

                            case EnumListMode.ListCompteurDetail:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Lettre);
                                btnActions.Add(NeoButtonActions.DateAppel);
                                btnActions.Add(NeoButtonActions.ListeDesComptes);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;

                            case EnumListMode.ListComptage:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Liste);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            case EnumListMode.MvvmSelector_ListCompteurClause:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;

                            case EnumListMode.ListClauseCompteurWithSelection:

                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                        }
                        break;

                    case "Mandat":
                        switch (_listMode)
                        {
                            case EnumListMode.ListMandat:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                break;
                        }
                        break;

                    case "Echeance":
                        switch (_listMode)
                        {
                            case EnumListMode.ListEcheanceContractant:
                            case EnumListMode.ListEcheanceOeuvre:
                            case EnumListMode.ListEcheanceTalent:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;

                            case EnumListMode.ListEcheanceEncaisses:
                            case EnumListMode.ListEcheanceNonSoldees:

                            case EnumListMode.ListEcheanceAffectation:
                            case EnumListMode.ListEcheanceMvtFond:
                            case EnumListMode.ListEcheanceRepriseAttente:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                break;
                            case EnumListMode.ListEcheanceAffaire:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.ModifierFacturer);
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                break;
                            case EnumListMode.MvvmSelector_ListEcheanceFactureeCommission:
                            case EnumListMode.MvvmSelector_ListEcheanceFactureeRemuneration:
                            case EnumListMode.MvvmSelector_EcheanceFactureesParAffaire:
                            case EnumListMode.MvvmSelector_EcheanceFactureesParTalent:
                            case EnumListMode.MvvmSelector_EcheanceFactureesParContractant:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                        }
                        break;

                    case "Compta":
                        switch (_listMode)
                        {
                            case EnumListMode.ListFactureTalentEcheance:
                                btnActions.Add(NeoButtonActions.FactDemandeFacturation);
                                btnActions.Add(NeoButtonActions.FactNDA);
                                btnActions.Add(NeoButtonActions.FactReprise);
                                btnActions.Add(NeoButtonActions.FactImpression);
                                btnActions.Add(NeoButtonActions.FactDuplicata);
                                btnActions.Add(NeoButtonActions.FactRevision);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            case EnumListMode.ListFactureCommissionEcheance:
                                btnActions.Add(NeoButtonActions.FactDemandeFacturation);
                                btnActions.Add(NeoButtonActions.FactReprise);
                                btnActions.Add(NeoButtonActions.FactImpression);
                                btnActions.Add(NeoButtonActions.FactDuplicata);
                                btnActions.Add(NeoButtonActions.FactRevision);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            case EnumListMode.ListModeMvtFond:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Imprimer);
                                btnActions.Add(NeoButtonActions.Mail);
                                btnActions.Add(NeoButtonActions.Contrepasser);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            //case EnumListMode.MvvmSelector_MvtFondCHA:
                            //case EnumListMode.MvvmSelector_MvtFondCHV:
                            //    btnActions.Add(NeoButtonActions.SelectRow);
                            //    btnActions.Add(NeoButtonActions.Visualiser);
                            //    break;

                            case EnumListMode.ListModeAffectationMultiple:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            case EnumListMode.ListModeRemiseDeCheques:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Imprimer);
                                btnActions.Add(NeoButtonActions.Comptabiliser);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;

                            case EnumListMode.ListBordereauDetail:
                                btnActions.Add(NeoButtonActions.InclureTous);
                                btnActions.Add(NeoButtonActions.InclureCHA);
                                btnActions.Add(NeoButtonActions.InclureCHV);
                                btnActions.Add(NeoButtonActions.Exclure);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                        }
                        break;
                    case "Agent":
                        switch (_listMode)
                        {
                            case EnumListMode.ListAgent:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.ModifAgentCle);
                                btnActions.Add(NeoButtonActions.ExportExcel);
                                break;
                            case EnumListMode.ListAgentContractant:
                            case EnumListMode.ListAgentAffaire:
                                //btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListAgentResume:
                                btnActions.Add(NeoButtonActions.Liste);
                                break;
                        }
                        break;
                    case "Encaissement":
                        switch (_listMode)
                        {
                            case EnumListMode.ListEncaCommAffaire:
                            case EnumListMode.ListEncaCommTalent:
                            case EnumListMode.ListEncaCommContractant:
                            case EnumListMode.ListEncaCommOeuvre:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListEncaTalAffaire:
                            case EnumListMode.ListEncaTalTalent:
                            case EnumListMode.ListEncaTalContractant:
                            case EnumListMode.ListEncaTalOeuvre:
                                btnActions.Add(NeoButtonActions.Visualiser);
                                break;
                            case EnumListMode.ListEncaCommEcheance:
                            case EnumListMode.ListEncaTalEcheance:
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                        }
                        break;
                    case "AutresObjets":
                        switch (_listMode)
                        {
                            case EnumListMode.ListAyantDroit:
                                // C'est une grid popup donc aucun bouton
                                break;

                            case EnumListMode.Selector_AyantDroitTalent:
                                // C'est une grid popup donc aucun bouton
                                // Juste le bouton de sélection
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.Selector_AyanDroiMvtFond:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;

                        }
                        break;
                    case "Contrat":
                        switch (_listMode)
                        {
                            case EnumListMode.ListModeleContratMandat:
                            case EnumListMode.ListModeleContratAffaire:
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.SelectModeleContrat);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;

                            case EnumListMode.ListModeleContrat:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;

                        }
                        break;
                    case "GestionArchives":
                        switch (_listMode)
                        {
                            case EnumListMode.ListGDABoite:
                            case EnumListMode.ListGDABoiteMandat:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.voirLeContenuDeLaBoite);
                                break;
                            case EnumListMode.ListGDATalent:
                                btnActions.Add(NeoButtonActions.ListeDossier);
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);

                                break;
                            case EnumListMode.ListDossierAffaire:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Reprise);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.VisualiserDossier);
                                btnActions.Add(NeoButtonActions.Documents);
                                btnActions.Add(NeoButtonActions.Etiquette);
                                break;
                            case EnumListMode.ListDocumentAffaire:
                                btnActions.Add(NeoButtonActions.Classer);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.VisualiserDossier);
                                btnActions.Add(NeoButtonActions.ImportCindoc);
                                btnActions.Add(NeoButtonActions.Reprise);
                                btnActions.Add(NeoButtonActions.Numeriser);
                                btnActions.Add(NeoButtonActions.Uploader);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            case EnumListMode.ListDocumentDecompte:
                                btnActions.Add(NeoButtonActions.Ajouter);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.ImportCindoc);
                                btnActions.Add(NeoButtonActions.Visualiser);
                                btnActions.Add(NeoButtonActions.Numeriser);
                                btnActions.Add(NeoButtonActions.Uploader);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            case EnumListMode.ListDocumentMandat:
                                btnActions.Add(NeoButtonActions.Classer);
                                btnActions.Add(NeoButtonActions.Modifier);
                                btnActions.Add(NeoButtonActions.Supprimer);
                                btnActions.Add(NeoButtonActions.VisualiserDossier);
                                btnActions.Add(NeoButtonActions.ImportCindoc);
                                btnActions.Add(NeoButtonActions.Numeriser);
                                btnActions.Add(NeoButtonActions.Uploader);
                                btnActions.Add(NeoButtonActions.Fermer);
                                break;
                            case EnumListMode.MvvmSelector_ListContratPourArchive:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;
                            case EnumListMode.MvvmSelector_ListMandatsPourUnTalent:
                                btnActions.Add(NeoButtonActions.SelectRow);
                                break;

                        }
                        break;

                    default:
                        break;
                }
                return btnActions.ToArray();
            }
        }
    }
}


