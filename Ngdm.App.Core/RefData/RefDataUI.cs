using Ngdm.App.ViewModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Core.Shared;
using System.Reflection;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.Enums;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Business;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Talents;
using System.Linq.Expressions;

namespace Ngdm.App.Core.RefData
{
    public class RefDataUI
    {


        private const string _prefixTabRefCache = "NGDM_Cache_RefData_";

        public static void DropDataCache<VM>() where VM : ViewModelBase
        {
            string vmDataType = typeof(VM).Name;
            string cacheKey = string.Format("{0}_{1}_{2}", _prefixTabRefCache, vmDataType, MvcAppContext.UserSocieteLoginCode);

            if (HttpContext.Current.Cache[cacheKey] != null)
            {
                HttpContext.Current.Cache.Remove(cacheKey);
            }
        }
        public static void DropDataCache(string vmDataType)
        {
            vmDataType = $"VM{vmDataType}";
            string cacheKey = string.Format("{0}_{1}_{2}", _prefixTabRefCache, vmDataType, MvcAppContext.UserSocieteLoginCode);

            if (HttpContext.Current.Cache[cacheKey] != null)
            {
                HttpContext.Current.Cache.Remove(cacheKey);
            }
        }
        public static List<VM> GetList<VM>(Expression<Func<VM, bool>> clauseWhere = null) where VM : ViewModelBase
        {
            IEnumerable lstRefData = null;
            string vmDataType = typeof(VM).Name;
            string cacheKey = string.Format("{0}_{1}_{2}", _prefixTabRefCache, vmDataType, MvcAppContext.UserSocieteLoginCode);
            if (HttpContext.Current.Cache[cacheKey] == null || clauseWhere != null)
            {
                ServiceTabRef serviceTabRef = new ServiceTabRef(MvcAppContext.UserSocieteLoginCode);
                lstRefData = serviceTabRef.LoadTabRefFromDataStore<VM>(clauseWhere);
                HttpContext.Current.Cache[cacheKey] = lstRefData;
            }
            else
            {
                // IIS express correction
                lstRefData = (IEnumerable)(HttpContext.Current.Cache[cacheKey]);
                if ((lstRefData as List<VM>).Count == 0)
                {
                    ServiceTabRef serviceTabRef = new ServiceTabRef(MvcAppContext.UserSocieteLoginCode);
                    lstRefData = serviceTabRef.LoadTabRefFromDataStore<VM>(clauseWhere);
                    HttpContext.Current.Cache[cacheKey] = lstRefData;
                }

            }
            //MCA : 19/06/2018 
            // voir avec sst 
            // ticket 493
            /*Lorsque je crée une clause dans l'affaire et que je veux mettre le type de rémunération il n’apparaît que deux types de rémunérations : Indemnité transactionnelle et redevances autres. 
             Il manque : Droits d'auteur - Produits financiers - Redevances disques - Redevances mannequins - Salaire
             CELA PEUT-ETRE UN BUG ?  */
            // voir avec sst si on ajoute  ou nn  DropDataCache() 
            //  si on ajoute : merci de ne pas oublier 
            // de changer le nom de la methode dans 
            //Ngdm.App.Web\MVVM\areas\viewModels\viewmodelClause.js
            //  url: urlWebApiRefDataBaseUrl + "/ListTypeRemunerationClause", --->  url: urlWebApiRefDataBaseUrl + "/ListTypeRemuneration"
            // si nn ( ne pas ajouter DropDataCache)  : supprimmer ce commentaire c tt .
            //   DropDataCache(vmDataType);
            return lstRefData as List<VM>;
        }
        /// <summary>
        /// 31/03/2017: crée à cause de getlist(clausewhere) meme si clausewhere= null , 
        /// le 2em parametre de invoke(null,null) lance une exception:TargetParameterCountException.
        /// </summary>
        /// <typeparam name="VM"></typeparam>
        /// <returns></returns>
        public static List<VM> GetListRefData<VM>() where VM : ViewModelBase
        {

            IEnumerable lstRefData = null;
            string vmDataType = typeof(VM).Name;
            string cacheKey = string.Format("{0}_{1}_{2}", _prefixTabRefCache, vmDataType, MvcAppContext.UserSocieteLoginCode);
            if (HttpContext.Current.Cache[cacheKey] == null)
            {
                ServiceTabRef serviceTabRef = new ServiceTabRef(MvcAppContext.UserSocieteLoginCode);
                lstRefData = serviceTabRef.LoadTabRefFromDataStore<VM>();
                HttpContext.Current.Cache[cacheKey] = lstRefData;
            }
            else
            {
                lstRefData = (IEnumerable)(HttpContext.Current.Cache[cacheKey]);
            }
            return lstRefData as List<VM>;
        }
        public static List<string> GetListQuery(EnumListQuery listQuery)
        {
            List<string> lstRefData = null;
            string cacheKey = $"{_prefixTabRefCache}_{listQuery}_{MvcAppContext.UserSocieteLoginCode}";
            if (HttpContext.Current.Cache[cacheKey] == null)
            {
                switch (listQuery)
                {
                    case EnumListQuery.ENTREPRISES:
                        lstRefData = ServiceAdresse.RecupListeEntreprise();
                        break;
                    case EnumListQuery.MOTS_CLES:
                        lstRefData = ServiceAdresse.RecupListeCle();
                        break;
                        //case EnumListQuery.LANGUES:
                        //    lstRefData = ServiceTalent.GetLanguesTalent();
                        //    break;
                        //case EnumListQuery.SPORTS:
                        //    lstRefData = ServiceTalent.GetSportsTalent();
                        //    break;
                }
                HttpContext.Current.Cache[cacheKey] = lstRefData;
            }
            else
            {
                lstRefData = (HttpContext.Current.Cache[cacheKey]) as List<string>;
            }
            return lstRefData;
        }

        /// <summary>
        /// Appelée par le moteur générique RefData
        /// </summary>
        /// <param name="vmDataType"></param>
        /// <returns></returns>
        public static SelectList GetSelectList(string vmDataType)
        {
            SelectList selectList = null;
            if (vmDataType.StartsWith("SimpleList_") == false)
            {
                vmDataType = $"VM{vmDataType}";

                MethodInfo method = typeof(RefDataUI).GetMethod("GetListRefData");
                Type vmType = typeof(ViewModelBase).Assembly.GetTypes()
                                     .FirstOrDefault(t => t.Namespace == "Ngdm.App.ViewModels" && t.Name == vmDataType);
                if (vmType == null)
                {
                    return selectList;
                }
                MethodInfo genericMethod = method.MakeGenericMethod(vmType);

                object lstItems = genericMethod.Invoke(null, null); // No target, no arguments

                IEnumerable lstRefData = lstItems as IEnumerable;
                selectList = GetSelectListItems(vmDataType, lstRefData);
            }
            else
            {
                // Si c'est un simple list (Ne correspond avec les vrais model (mappés sur la base))
                // on charge avce GetSelectSimpleList
                // le nom du model doit commencer par SimpleList_
                selectList = GetSelectSimpleList(vmDataType);
            }
            return selectList;


        }
        /// <summary>
        /// Appelée par le moteur générique RefData
        /// </summary>
        /// <param name="vmDataType"></param>
        /// <returns></returns>
        public static SelectList GetSelectSimpleList(string dataType)
        {
            SelectList selectList = null;
            List<VMSelectItem> lstSimpleRefData = new List<VMSelectItem>();
            switch (dataType)
            {
                case "SimpleList_TypeOeuvre":
                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = CST_Oeuvres.STI_CODE_DIV, ItemLabel = CST_Oeuvres.STI_DIV });
                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = CST_Oeuvres.STI_CODE_FICIN, ItemLabel = CST_Oeuvres.STI_FICIN });
                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = CST_Oeuvres.STI_CODE_FITV, ItemLabel = CST_Oeuvres.STI_FITV });
                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = CST_Oeuvres.STI_CODE_LIVRE, ItemLabel = CST_Oeuvres.STI_LIVRE });
                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = CST_Oeuvres.STI_CODE_THEA, ItemLabel = CST_Oeuvres.STI_THEA });


                    break;
                case "SimpleList_Civilite":
                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = "F", ItemLabel = "Femme" });

                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = "H", ItemLabel = "Homme" });

                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = "S", ItemLabel = "société" });
                    break;
                case "SimpleList_Rubrique":
                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = "+", ItemLabel = "+" });

                    lstSimpleRefData.Add(new VMSelectItem() { ItemCode = "-", ItemLabel = "-" });
                    break;

            }
            selectList = new SelectList(lstSimpleRefData, "ItemCode", "ItemLabel");
            return selectList;
        }
        public static SelectList GetSelectList<VM>(List<VM> lstRefData) where VM : ViewModelBase
        {
            SelectList selectList = null;
            string vmDataType = typeof(VM).Name;
            selectList = GetSelectListItems(vmDataType, lstRefData);
            return selectList;
        }
        /// <summary>
        /// Appelée par l'app NGDM
        /// </summary>
        /// <typeparam name="VM"></typeparam>
        /// <returns></returns>
        public static SelectList GetSelectList<VM>(Expression<Func<VM, bool>> clauseWhere = null) where VM : ViewModelBase
        {
            List<VM> lstRefData = GetList<VM>(clauseWhere);
            SelectList selectList = null;
            string vmDataType = typeof(VM).Name;
            selectList = GetSelectListItems(vmDataType, lstRefData);
            return selectList;
        }
        public static SelectList GetSelectList(EnumListType listType, bool valueIsCode = true)
        {
            SelectList selectList = null;
            List<VMSelectItem> lstRefData = GetEnumDataList(listType);
            if (valueIsCode)
                selectList = new SelectList(lstRefData, "ItemCode", "ItemLabel");
            else
                selectList = new SelectList(lstRefData, "ItemId", "ItemLabel");
            return selectList;
        }

        public static List<VMSelectItem> GetEnumDataList(EnumListType listType, string type = null)
        {
            List<VMSelectItem> lstRefData = new List<VMSelectItem>();

            switch (listType)
            {
                case EnumListType.OperateurType:
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Operateurs.STI_HYPERVISEUR, ItemLabel = CST_Operateurs.STI_HYPERVISEUR_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Operateurs.STI_OPERATEUR, ItemLabel = CST_Operateurs.STI_OPERATEUR_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Operateurs.STI_SUPERVISEUR, ItemLabel = CST_Operateurs.STI_SUPERVISEUR_LIB });
                    break;
                case EnumListType.OperateurGroupe:
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Operateurs.STI_ASSISTANTE, ItemLabel = CST_Operateurs.STI_ASSISTANTE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Operateurs.STI_COMPTABLE, ItemLabel = CST_Operateurs.STI_COMPTABLE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Operateurs.STI_POURCENTAGE, ItemLabel = CST_Operateurs.STI_POURCENTAGE_LIB });
                    break;

                case EnumListType.AffaireModeCommissionnement:
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_MODE_COMM_INCLUSE, ItemLabel = CST_Affaires.STI_MODE_COMM_INCLUSE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_MODE_COMM_PLUS, ItemLabel = CST_Affaires.STI_MODE_COMM_PLUS_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_MODE_COMM_SANS, ItemLabel = CST_Affaires.STI_MODE_COMM_SANS_LIB });
                    break;

                // TO_DO remplir les autres listes

                case EnumListType.AffaireTypeContrat:
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mandats.STI_CONTRAT_INTERNE, ItemLabel = CST_Mandats.STI_CONTRAT_INTERNE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mandats.STI_CONTRAT_EXTERNE, ItemLabel = CST_Mandats.STI_CONTRAT_EXTERNE_LIB });

                    break;
                case EnumListType.AffaireTypeTerminaison:
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_TRANSFERT, ItemLabel = CST_Affaires.STI_TYPE_CLOT_TRANSFERT_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_ABANDON, ItemLabel = CST_Affaires.STI_TYPE_CLOT_ABANDON_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_NORMAL, ItemLabel = CST_Affaires.STI_TYPE_CLOT_NORMAL_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_SUPPRESSION, ItemLabel = CST_Affaires.STI_TYPE_CLOT_SUPPRESSION_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_POUR_INFO, ItemLabel = CST_Affaires.STI_TYPE_CLOT_POUR_INFO_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_COMPTABLE, ItemLabel = CST_Affaires.STI_TYPE_CLOT_COMPTABLE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_POURCENTAGE, ItemLabel = CST_Affaires.STI_TYPE_CLOT_POURCENTAGE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_SANS, ItemLabel = CST_Affaires.STI_TYPE_CLOT_SANS_LIB });
                    break;

                case EnumListType.AffaireEtat:
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_TERMINEE, ItemLabel = BST_Affaires.STI_AFFAIRE_TERMINEE });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_EN_COURS, ItemLabel = BST_Affaires.STI_AFFAIRE_EN_COURS });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_TOUTES, ItemLabel = BST_Affaires.STI_AFFAIRE_TOUTES });

                    break;
                case EnumListType.TalentEtat:
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_EN_ATTENTES, ItemLabel = BST_Talents.STI_TALENT_EN_ATTENTES });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_MANDANTS, ItemLabel = BST_Talents.STI_TALENT_MANDANTS });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_TOUS, ItemLabel = BST_Talents.STI_TALENT_TOUS });
                    break;
                case EnumListType.TalentSpecialiteInclureListe:
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_SPECIALITE_INCLURE_YES, ItemLabel = BST_Talents.STI_TALENT_SPECIALITE_INCLURE_YES_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_SPECIALITE_INCLURE_NO, ItemLabel = BST_Talents.STI_TALENT_SPECIALITE_INCLURE_NO_LIB });
                    break;
                case EnumListType.AffaireSociete:
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_SOCIETE_S001, ItemLabel = BST_Affaires.STI_AFFAIRE_SOCIETE_S001 });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_SOCIETE_S002, ItemLabel = BST_Affaires.STI_AFFAIRE_SOCIETE_S002 });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_SOCIETE_S003, ItemLabel = BST_Affaires.STI_AFFAIRE_SOCIETE_S003 });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_SOCIETE_S004, ItemLabel = BST_Affaires.STI_AFFAIRE_SOCIETE_S004 });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_SOCIETE_S006, ItemLabel = BST_Affaires.STI_AFFAIRE_SOCIETE_S006 });
                    break;
                case EnumListType.AffaireSelection:
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Standard, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Standard });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Contractant, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Contractant });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Talent, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Talent });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Comptable, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Comptable });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Relations_Extérieures, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Relations_Extérieures });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Catégorie, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Catégorie });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Pctg, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Pctg });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Commissionnement, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Commissionnement });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Affaires.STI_AFFAIRE_FILTRE_Recherche, ItemLabel = BST_Affaires.STI_AFFAIRE_FILTRE_Recherche });
                    break;
                /* SST et NBA on n'utilise pilus ces filtres comme dans l'application VB6 suite à la demande au cours de la recette du lot Talent */
                //case EnumListType.TalentSelection:
                //    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_FILTRE_Standard, ItemLabel = BST_Talents.STI_TALENT_FILTRE_Standard });
                //    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_FILTRE_Recherche, ItemLabel = BST_Talents.STI_TALENT_FILTRE_Recherche });
                //    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_FILTRE_Assistante, ItemLabel = BST_Talents.STI_TALENT_FILTRE_Assistante });
                //    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_FILTRE_Agent, ItemLabel = BST_Talents.STI_TALENT_FILTRE_Agent });
                //    lstRefData.Add(new VMSelectItem { ItemCode = BST_Talents.STI_TALENT_FILTRE_A_Effectif, ItemLabel = BST_Talents.STI_TALENT_FILTRE_A_Effectif });
                // break;
                case EnumListType.AgentSelection:
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Agents.STI_AGENT_TOUS_CODE, ItemLabel = BST_Agents.STI_AGENT_TOUS });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Agents.STI_AGENT_INTERNE_CODE, ItemLabel = BST_Agents.STI_AGENT_INTERNE });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Agents.STI_AGENT_EXTERNE_CODE, ItemLabel = BST_Agents.STI_AGENT_EXTERNE });
                    //lstRefData.Add(new VMSelectItem { ItemCode = BST_Agents.STI_AGENT_PARTI_CODE, ItemLabel = BST_Agents.STI_AGENT_PARTI });
                    //lstRefData.Add(new VMSelectItem { ItemCode = BST_Agents.STI_AGENT_PRESENT_CODE, ItemLabel = BST_Agents.STI_AGENT_PRESENT });
                    break;
                case EnumListType.Mois:
                    lstRefData.Add(new VMSelectItem { ItemId = 1, ItemCode = "01", ItemLabel = CST_Common.STI_MOIS_01 });
                    lstRefData.Add(new VMSelectItem { ItemId = 2, ItemCode = "02", ItemLabel = CST_Common.STI_MOIS_02 });
                    lstRefData.Add(new VMSelectItem { ItemId = 3, ItemCode = "03", ItemLabel = CST_Common.STI_MOIS_03 });
                    lstRefData.Add(new VMSelectItem { ItemId = 4, ItemCode = "04", ItemLabel = CST_Common.STI_MOIS_04 });
                    lstRefData.Add(new VMSelectItem { ItemId = 5, ItemCode = "05", ItemLabel = CST_Common.STI_MOIS_05 });
                    lstRefData.Add(new VMSelectItem { ItemId = 6, ItemCode = "06", ItemLabel = CST_Common.STI_MOIS_06 });
                    lstRefData.Add(new VMSelectItem { ItemId = 7, ItemCode = "07", ItemLabel = CST_Common.STI_MOIS_07 });
                    lstRefData.Add(new VMSelectItem { ItemId = 8, ItemCode = "08", ItemLabel = CST_Common.STI_MOIS_08 });
                    lstRefData.Add(new VMSelectItem { ItemId = 9, ItemCode = "09", ItemLabel = CST_Common.STI_MOIS_09 });
                    lstRefData.Add(new VMSelectItem { ItemId = 10, ItemCode = "10", ItemLabel = CST_Common.STI_MOIS_10 });
                    lstRefData.Add(new VMSelectItem { ItemId = 11, ItemCode = "11", ItemLabel = CST_Common.STI_MOIS_11 });
                    lstRefData.Add(new VMSelectItem { ItemId = 12, ItemCode = "12", ItemLabel = CST_Common.STI_MOIS_12 });
                    break;

                case EnumListType.Trimestre:
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Common.STI_PREM_TRIM, ItemLabel = CST_Common.STI_PREM_TRIM });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Common.STI_DEUX_TRIM, ItemLabel = CST_Common.STI_DEUX_TRIM });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Common.STI_TROIS_TRIM, ItemLabel = CST_Common.STI_TROIS_TRIM });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Common.STI_QUATR_TRIM, ItemLabel = CST_Common.STI_QUATR_TRIM });
                    break;

                case EnumListType.EcheanceAffichage: // Commission, Rémunération, Tous
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_AFFICHAGE_COMMISION, ItemLabel = CST_Echeances.STI_ECHE_AFFICHAGE_COMMISION });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_REMUNERATION, ItemLabel = CST_Echeances.STI_ECHE_REMUNERATION });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_TOUS, ItemLabel = CST_Echeances.STI_ECHE_TOUS });
                    break;

                case EnumListType.EcheanceCritereType: // MG, %, V%
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_MINIMUM_GARANTI, ItemLabel = CST_Echeances.STI_ECHE_MINIMUM_GARANTI_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_POURCENTAGE, ItemLabel = CST_Echeances.STI_ECHE_POURCENTAGE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_VALOIR_POURCENTAGE, ItemLabel = CST_Echeances.STI_ECHE_VALOIR_POURCENTAGE_LIB });
                    break;

                case EnumListType.EcheanceCritereTypeRetard: // Standard, Recherche, Oeuvre
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_FILTRE_STANDARD, ItemLabel = CST_Echeances.STI_ECHE_FILTRE_STANDARD_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_FILTRE_RECHERCHE, ItemLabel = CST_Echeances.STI_ECHE_FILTRE_RECHERCHE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_FILTRE_OEUVRE, ItemLabel = CST_Echeances.STI_ECHE_FILTRE_OEUVRE_LIB });
                    break;

                case EnumListType.EcheanceCritereTypeStandard: // Standard
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_FILTRE_STANDARD, ItemLabel = CST_Echeances.STI_ECHE_FILTRE_STANDARD_LIB });
                    break;

                case EnumListType.EcheanceCritereEtat: // Echues soldées, Echues non soldées, Echues a échoir
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_FILTRE_STANDARD, ItemLabel = CST_Echeances.STI_ECHE_FILTRE_STANDARD_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_ECHU_SOLDE, ItemLabel = CST_Echeances.STI_ECHE_ECHU_SOLDE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_ECHU_NON_SOLDE, ItemLabel = CST_Echeances.STI_ECHE_ECHU_NON_SOLDE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_A_ECHOIR, ItemLabel = CST_Echeances.STI_ECHE_A_ECHOIR_LIB });
                    break;

                case EnumListType.EcheanceCritereFacturation: //Encaissée, Escomptée certaine, Escomptée possible, Facturée
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_ENCAISSE, ItemLabel = CST_Echeances.STI_ECHE_ENCAISSE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_ESCOMPT_CERTAIN, ItemLabel = CST_Echeances.STI_ECHE_ESCOMPT_CERTAIN_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_ESCOMPT_POSSIBLE, ItemLabel = CST_Echeances.STI_ECHE_ESCOMPT_POSSIBLE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Echeances.STI_ECHE_FACTURE, ItemLabel = CST_Echeances.STI_ECHE_FACTURE_LIB });
                    break;
                case EnumListType.OrigineReferenceCV:
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_CvsDistinctions.STI_RECV_AFFAIRE_CODE, ItemLabel = CST_CvsDistinctions.STI_RECV_AFFAIRE_LIBE });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_CvsDistinctions.STI_RECV_OEUVRE_CODE, ItemLabel = CST_CvsDistinctions.STI_RECV_OEUVRE_LIBE });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_CvsDistinctions.STI_RECV_SAISIE_CODE, ItemLabel = CST_CvsDistinctions.STI_RECV_SAISIE_LIBE });
                    break;

                case EnumListType.ContractantSelection:
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Common.STI_PlageAlpha1, ItemLabel = CST_Common.STI_PlageAlpha1 });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Common.STI_PlageAlpha2, ItemLabel = CST_Common.STI_PlageAlpha2 });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Common.STI_PlageAlpha3, ItemLabel = CST_Common.STI_PlageAlpha3 });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Common.STI_TOUS, ItemLabel = CST_Common.STI_TOUS });
                    break;

                case EnumListType.StatutCompteur:
                    // SST : 29/06/2017 
                    // Ne pas ajouter Tous car dans \Areas\Compteur\Views\Shared\SearchCriteria.cshtml
                    // on utilise simplement le optionLabel: "Tous" sur le  Html.NeoMvcControls().NeoCombo("Statut", ....
                    //lstRefData.Add(new VMSelectItem { ItemCode = CST_Compteurs.STI_STATUT_COMPTEUR_TOUS, ItemLabel = CST_Compteurs.STI_STATUT_COMPTEUR_TOUS_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Compteurs.STI_STATUT_COMPTEUR_ACTIF, ItemLabel = CST_Compteurs.STI_STATUT_COMPTEUR_ACTIF_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Compteurs.STI_STATUT_COMPTEUR_INACTIF, ItemLabel = CST_Compteurs.STI_STATUT_COMPTEUR_INACTIF_LIB });
                    break;
                case EnumListType.StatutClause:

                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Clause.STI_CLAUSE_EN_COURS, ItemLabel = BST_Clause.STI_CLAUSE_EN_COURS_LIBE });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Clause.STI_CLAUSE_TERMINE, ItemLabel = BST_Clause.STI_CLAUSE_TERMINE_LIBE });
                    lstRefData.Add(new VMSelectItem { ItemCode = BST_Clause.STI_CLAUSE_TOUS, ItemLabel = BST_Clause.STI_CLAUSE_TOUS_LIBE });

                    break;
                case EnumListType.FiltreMvtFnd:

                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_STD, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_STD });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_JOUR, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_JOUR });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_PERIODE, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_PERIODE });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_ANNUL, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_ANNUL });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_NON_IMP, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_NON_IMP });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_NON_COMP, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_NON_COMP });
                    if (type == CST_Mouvements.STI_VIR)
                    {
                        lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_Importes, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_Importes });
                        lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_Importes_Du_Jour, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_Importes_Du_Jour });
                        lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_MVT_FILTRE_EN_ATTENTE, ItemLabel = CST_Mouvements.STI_MVT_FILTRE_EN_ATTENTE });
                    }

                    break;
                case EnumListType.TypeAffectationMono:

                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_AFFECT_OD, ItemLabel = CST_Mouvements.STI_AFFECT_OD_LIBE });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_AFFECT_TALENT, ItemLabel = CST_Mouvements.STI_AFFECT_TALENT_LIBE });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_AFFECT_COMM, ItemLabel = CST_Mouvements.STI_AFFECT_COMM_LIBE });
                    break;
                case EnumListType.Nature:

                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_NATURE_ENC, ItemLabel = CST_Mouvements.STI_NATURE_ENC_LIBE });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Mouvements.STI_NATURE_DEC, ItemLabel = CST_Mouvements.STI_NATURE_DEC_LIBE });

                    break;
                case EnumListType.TypeTerminaison:

                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_TRANSFERT, ItemLabel = CST_Affaires.STI_TYPE_CLOT_TRANSFERT_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_POURCENTAGE, ItemLabel = CST_Affaires.STI_TYPE_CLOT_POURCENTAGE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_COMPTABLE, ItemLabel = CST_Affaires.STI_TYPE_CLOT_COMPTABLE_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_SANS, ItemLabel = CST_Affaires.STI_TYPE_CLOT_SANS_LIB });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Affaires.STI_TYPE_CLOT_POUR_INFO, ItemLabel = CST_Affaires.STI_TYPE_CLOT_POUR_INFO_LIB });
                    break;

                case EnumListType.TypeContrat:

                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Contrats.STI_TYPE_MODELE_CONTRAT, ItemLabel = CST_Contrats.STI_TYPE_MODELE_CONTRAT });
                    lstRefData.Add(new VMSelectItem { ItemCode = CST_Contrats.STI_TYPE_MODELE_MANDAT, ItemLabel = CST_Contrats.STI_TYPE_MODELE_MANDAT });
                    break;
            }
            return lstRefData;
        }

        /// <summary>
        /// MMA 21/03/2017 :  Retourne une liste des chaines de caractères.
        /// </summary>
        /// <param name="listQuery"></param>
        /// <returns></returns>
        public static SelectList GetSelectList(EnumListQuery listQuery)
        {
            List<VMSelectItem> lstRefData = new List<VMSelectItem>();

            lstRefData = GetListQuery(listQuery).Select(x => new VMSelectItem
            {
                ItemCode = x,
                ItemLabel = x
            }).ToList();

            SelectList selectList = new SelectList(lstRefData, "ItemCode", "ItemLabel");
            return selectList;
        }

        private static SelectList GetSelectListItems(string vmDataType, IEnumerable lstRefData)
        {
            SelectList selectList = null;
            switch (vmDataType)
            {
                case "VMSociete":
                    selectList = new SelectList(lstRefData, "SOCI_CODE", "SOCI_LIBE");
                    break;
                case "VMCivilite":
                    selectList = new SelectList(lstRefData, "CIVI_CODE", "CIVI_LIBE");
                    break;
                case "VMRepertoire":
                    selectList = new SelectList(lstRefData, "REPE_CODE", "REPE_LIBE");
                    break;
                case "VMAgent":
                    selectList = new SelectList(lstRefData, "AGEN_CODE", "FULL_NAME");
                    break;
                case "VMCheveux":
                    selectList = new SelectList(lstRefData, "CHEV_CODE", "CHEV_LIBE");
                    break;
                case "VMYeux":
                    selectList = new SelectList(lstRefData, "YEUX_CODE", "YEUX_LIBE");
                    break;
                case "VMLangue":
                    selectList = new SelectList(lstRefData, "LANG_CODE", "LANG_LIBE");
                    break;
                case "VMAssistante":
                    selectList = new SelectList(lstRefData, "ASSI_CODE", "ASSI_LIBE");
                    break;
                case "VMPays":
                    selectList = new SelectList(lstRefData, "PAYS_CODE", "PAYS_LIBE");
                    break;
                case "VMStatut_Talent":
                    selectList = new SelectList(lstRefData, "STAT_TALE_CODE", "STAT_TALE_LIBE");
                    break;
                case "VMSituation_Familiale":
                    selectList = new SelectList(lstRefData, "STFM_ID", "STFM_LIBE");
                    break;
                case "VMNationalite":
                    selectList = new SelectList(lstRefData, "NATI_CODE", "NATI_LIBE");
                    break;
                case "VMSport":
                    selectList = new SelectList(lstRefData, "SPOR_CODE", "SPOR_LIBE");
                    break;
                case "VMContact_presse":
                    selectList = new SelectList(lstRefData, "PRES_CODE", "PRES_LIBE");
                    break;
                case "VMContact_compta":
                    selectList = new SelectList(lstRefData, "COMP_CODE", "COMP_LIBE");
                    break;
                case "VMEntreprise":
                    selectList = new SelectList(lstRefData, "ENTR_ID", "ENTR_ADRE_MOT");
                    break;
                case "VMMetier":
                    selectList = new SelectList(lstRefData, "METI_CODE", "METI_LIBE");
                    break;
                case "VMSpecialite":
                    selectList = new SelectList(lstRefData, "SPEC_CODE", "SPEC_LIBE");
                    break;
                case "VMCategorie_Professionnelle":
                    selectList = new SelectList(lstRefData, "CAPR_CODE", "CAPR_LIBE");
                    break;
                case "VMModele":
                    selectList = new SelectList(lstRefData, "MODL_CODE", "MODL_LIBE");
                    break;
                case "VMTVA_Talent":
                    selectList = new SelectList(lstRefData, "TTVA_CODE", "TTVA_LIBE");
                    break;
                case "VMSecteur_Activite":
                    selectList = new SelectList(lstRefData, "SEAC_CODE", "SEAC_LIBE");
                    break;
                case "VMTVA":
                    selectList = new SelectList(lstRefData, "TVA_CODE", "TVA_LIBE");
                    break;
                case "VMLocalisation_fiscale":
                    selectList = new SelectList(lstRefData, "LOCA_FISC_CODE", "LOCA_FISC_LIBE");
                    break;
                case "VMRepresentant_Societe":
                    //MMA 27/02/2017 : pour le repre_soci ils sauvegardent le libellé de l'agent. 
                    selectList = new SelectList(lstRefData, "AGEN_LIBE", "AGEN_LIBE");
                    break;
                case "VMActivite":
                    selectList = new SelectList(lstRefData, "ACTI_CODE", "ACTI_LIBE");
                    break;

                //MCH 29/03/2017 dans l'ecran categorie oeuvre , le combobox affiche le type de l'oeuvre
                case "VMCategorie_Oeuvre":
                    selectList = new SelectList(lstRefData, "CATE_OEUV_CODE", "CATE_OEUV_LIBE");
                    break;
                case "VMMonnaie":
                    selectList = new SelectList(lstRefData, "MONN_CODE", "MONN_LIBE");
                    break;
                case "VMContact_juridique":
                    selectList = new SelectList(lstRefData, "JURI_CODE", "JURI_LIBE");
                    break;
                case "VMContrat":
                    selectList = new SelectList(lstRefData, "METI_CODE", "COTR_REDA");
                    break;
                case "VMJournal":
                    selectList = new SelectList(lstRefData, "JNAL_CODE", "JNAL_LIBE");
                    break;
                case "VMDistributeur":
                    selectList = new SelectList(lstRefData, "DIST_CODE", "DIST_LIBE");
                    break;
                case "VMType_remuneration":
                    selectList = new SelectList(lstRefData, "TYPE_REMU_CODE", "TYPE_REMU_LIBE");
                    break;
                case "VMType_Compteur":
                    selectList = new SelectList(lstRefData, "TYCT_CODE", "TYCT_LIBE");
                    break;
                case "VMSous_Type_Compteur":
                    selectList = new SelectList(lstRefData, "STCO_CODE", "STCO_LIBE");
                    break;

                case "VMClasse":
                    selectList = new SelectList(lstRefData, "CLAS_CODE", "CLAS_LIBE");
                    break;
                case "VMType_Planning":
                    selectList = new SelectList(lstRefData, "TYPL_CODE", "TYPL_LIBE");
                    break;
                case "VMChaine":
                    selectList = new SelectList(lstRefData, "CHAI_CODE", "CHAI_LIBE");
                    break;
                case "VMQualite_Payeur":
                    selectList = new SelectList(lstRefData, "QUAL_PAYE_CODE", "QUAL_PAYE_LIBE");
                    break;
                case "VMChapitre":
                    selectList = new SelectList(lstRefData, "CHAP_CODE", "CHAP_LIBE");
                    break;
                case "VMType_journal":
                    selectList = new SelectList(lstRefData, "TYJO_CODE", "TYJO_LIBE");
                    break;
                case "VMNature_Planning":
                    selectList = new SelectList(lstRefData, "NAPL_CODE", "NAPL_LIBE");
                    break;
                case "VMType_Document_Financement_Oeuvre":
                    selectList = new SelectList(lstRefData, "TYDF_CODE", "TYDF_LIBE");
                    break;
                case "VMType_Contrat_Financement_Oeuvre":
                    selectList = new SelectList(lstRefData, "TYCF_CODE", "TYCF_LIBE");
                    break;
                case "VMClasseur":
                    selectList = new SelectList(lstRefData, "CLASS_ID", "CLASS_CODE");
                    break;
                case "VMTVA_AD_Compteur":
                    selectList = new SelectList(lstRefData, "TVAAYAN_DROI_CLE", "TVAAYAN_DROI_LIBE");
                    break;
                case "VMType_Mvt_fond":
                    selectList = new SelectList(lstRefData, "TYMO_CODE", "TYMO_CODE");
                    break;
            }
            return selectList;
        }


    }
}