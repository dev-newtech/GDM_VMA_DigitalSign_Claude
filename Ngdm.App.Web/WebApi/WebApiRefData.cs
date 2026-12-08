
using Ngdm.App.Business.Agents;
using Ngdm.App.Business.Clauses;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.RefData;
using Ngdm.App.Core.WebApi;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiRefDataController : NeoWebApiController
    {
        // GET wapi/WebApiRefData/ListMois
        [HttpGet]
        public List<VMSelectItem> ListMois()
        {
            List<VMSelectItem> lstItem = RefDataUI.GetEnumDataList(EnumListType.Mois);
            return lstItem;
        }
        [HttpGet]
        public List<VMActivite> ListActivite()
        {
            List<VMActivite> lstItem = RefDataUI.GetList<VMActivite>();
            return lstItem;
        }
        [HttpGet]
        public List<VMActivite> ListActiviteByMetier(string idMetier)
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMActivite> lstItem = _serviceTabRef.GetListActiviteByMetier(idMetier);
            return lstItem;
        }
        [HttpGet]
        public List<VMType_Mandat> ListTypeMandatAvenant()
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMType_Mandat> lstItem = _serviceTabRef.GetListTypeMandatAvenant();
            return lstItem;
        }
        [HttpGet]
        public List<VMPeriodicite_Appel> ListPeriodicite()
        {
            List<VMPeriodicite_Appel> lstItem = RefDataUI.GetList<VMPeriodicite_Appel>();
            return lstItem;
        }

        [HttpGet]
        public List<VMCategorie_Oeuvre> ListCategorieOeuvre()
        {
            List<VMCategorie_Oeuvre> lstItem = RefDataUI.GetList<VMCategorie_Oeuvre>();
            return lstItem;
        }

        [HttpGet]
        public List<VMSelectItem> ListTypeEcheance()
        {
            List<VMSelectItem> lstItem = RefDataUI.GetEnumDataList(EnumListType.EcheanceCritereType);
            return lstItem;
        }

        [HttpGet]
        public List<VMChaine> ListChaineTV()
        {
            List<VMChaine> lstItem = RefDataUI.GetList<VMChaine>();
            return lstItem;
        }

        [HttpGet]
        public List<VMSelectItem> ListModeCommissionnement()
        {
            List<VMSelectItem> lstItem = RefDataUI.GetEnumDataList(EnumListType.AffaireModeCommissionnement);
            return lstItem;
        }


        [HttpGet]
        public List<VMSociete> ListSociete()
        {
            List<VMSociete> lstItem = RefDataUI.GetList<VMSociete>().OrderBy(item => item.SOCI_CODE).ToList();


            return lstItem;
        }
        [HttpGet]
        public List<VMSociete> ListSocieteAccessible()
        {
            ServiceSociete _serviceSociete = new ServiceSociete(CurrentUser);
            List<VMSociete> lstItem = _serviceSociete.ListSocieteAccessible();
            return lstItem;
        }
        [HttpGet]
        public List<VMSpecialite> ListSpecialite()
        {
            List<VMSpecialite> lstItem = RefDataUI.GetList<VMSpecialite>();

            return lstItem;
        }
        [HttpGet]
        public List<VMSelectItem> ListAgent()
        {

            ServiceTabRef ServiceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMAgent> lstItem = ServiceTabRef.AgentsBySociete(CurrentUser.UserSocieteLoginCode);

            List<VMSelectItem> lstItemSelect = (from agent in lstItem
                                                select new VMSelectItem()
                                                {
                                                    ItemCode = agent.AGEN_CODE,
                                                    ItemLabel = agent.AGEN_NOM + " " + agent.AGEN_PREN

                                                }).ToList();
            var liste = lstItemSelect;
            return lstItemSelect.OrderBy(i => i.ItemLabel).ToList();
        }

        [HttpGet]
        public List<VMSelectItem> ListAgentInterne()
        {
            ServiceTabRef ServiceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMAgent> lstItem = ServiceTabRef.AgentsBySociete(CurrentUser.UserSocieteLoginCode)
                .Where(a => a.AGEN_TYPE == "I").ToList();
            List<VMSelectItem> lstItemSelect = (from agent in lstItem
                                                select new VMSelectItem()
                                                {
                                                    ItemCode = agent.AGEN_CODE,
                                                    ItemLabel = agent.AGEN_NOM + " " + agent.AGEN_PREN

                                                }).OrderBy(a => a.ItemLabel).ToList();
            return lstItemSelect;
        }

        [HttpGet]
        public List<VMAssistante> ListAssistante()
        {
            List<VMAssistante> lstItem = RefDataUI.GetList<VMAssistante>();
            return lstItem;
        }

        [HttpGet]
        public List<VMContact_presse> ListPresse()
        {
            List<VMContact_presse> lstItem = RefDataUI.GetList<VMContact_presse>();
            return lstItem;
        }
        [HttpGet]
        public List<VMContact_compta> ListCompta()
        {
            List<VMContact_compta> lstItem = RefDataUI.GetList<VMContact_compta>();
            return lstItem;
        }
        [HttpGet]
        public List<VMType_Compteur> ListTypeCompteur()
        {
            List<VMType_Compteur> lstItem = RefDataUI.GetList<VMType_Compteur>();
            return lstItem;
        }



        [HttpGet]
        public List<VMSous_Type_Compteur> ListSousTypeCompteur()
        {
            List<VMSous_Type_Compteur> lstItem = RefDataUI.GetList<VMSous_Type_Compteur>();
            return lstItem;
        }

        [HttpGet]
        public List<VMSous_Type_Compteur> ListSousTypeCompteurByType(string typeCompteur)
        {

            List<VMSous_Type_Compteur> lstItem = RefDataUI.GetList<VMSous_Type_Compteur>(c => c.TYCT_CODE == typeCompteur);
            return lstItem;
        }


        [HttpGet]
        public List<VMMetier> ListMetier()
        {
            List<VMMetier> lstItem = RefDataUI.GetList<VMMetier>();

            return lstItem;
        }


        [HttpGet]
        public List<VMType_Mandat> ListTypeMandat()
        {
            List<string> listCodes = new List<string>(new string[] { "ATT", "AAV", "ESS" , "IMP" , "NOR",
                "OCC","SOC","SCI","SCN","SAN","AUT","AU1","AU2","AU3","LET","LE1","LE2","LE3","LR1"
            }); ;

            List<VMType_Mandat> lstItem = RefDataUI.GetList<VMType_Mandat>();
            List<VMType_Mandat> listFiltred = new List<VMType_Mandat>();
            listFiltred = lstItem.Where(item => listCodes.Contains(item.TYMA_CODE)).OrderBy(item => item.TYMA_LIBE).ToList();

            return listFiltred;

        }
        [HttpGet]
        public List<VMType_Mandat> ListTypeMandatForEditionListMandatsASurveiller()
        {
            List<string> listCodesIgnored = new List<string>(new string[] { "ATT", "IMP" ,"SCI","AVT"
            });
            List<VMType_Mandat> lstItem = RefDataUI.GetList<VMType_Mandat>();
            List<VMType_Mandat> listFiltred = new List<VMType_Mandat>();
            listFiltred = lstItem.Where(item => listCodesIgnored.Contains(item.TYMA_CODE) == false).OrderBy(item => item.TYMA_LIBE).ToList();
            return listFiltred;
        }
        [HttpGet]
        public List<VMStatut_Talent> ListStatutTalent()
        {
            List<VMStatut_Talent> lstItem = RefDataUI.GetList<VMStatut_Talent>();

            return lstItem;
        }
        [HttpGet]
        public List<VMQualite_Payeur> ListCodePayeur()
        {
            List<VMQualite_Payeur> lstItem = RefDataUI.GetList<VMQualite_Payeur>();

            return lstItem;
        }
        [HttpGet]
        public List<VMSelectItem> ListRepLegalContractant()
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser);
            return _serviceTabRef.ListRepLegalContractant();
        }

        [HttpGet]
        public List<VMType_remuneration> ListTypeRemuneration(string metier = null)
        {
            List<VMType_remuneration> lstItem = null;
            if (metier != null)
            {
                List<VMRemuneration_Metier> lstRemuMetier = RefDataUI.GetList<VMRemuneration_Metier>(rm => rm.METI_CODE == metier);
                lstItem = RefDataUI.GetList<VMType_remuneration>(tr => lstRemuMetier.Any(rm => rm.TYPE_REMU_CODE == tr.TYPE_REMU_CODE));
            }
            else
            {

                lstItem = RefDataUI.GetList<VMType_remuneration>();
            }
            return lstItem;
        }
        [HttpGet]
        public List<VMType_remuneration> ListTypeRemunerationClause()
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMType_remuneration> lstItem = _serviceTabRef.LoadTabRefFromDataStore<VMType_remuneration>();
            return lstItem;
        }
        [HttpGet]
        public List<VMStatut_Clause> ListStatut()
        {
            List<VMStatut_Clause> lstItem = RefDataUI.GetList<VMStatut_Clause>();

            return lstItem;
        }
        [HttpGet]
        public List<VMCivilite> ListCivilite()
        {
            List<VMCivilite> lstItem = RefDataUI.GetList<VMCivilite>();
            return lstItem;
        }
        [HttpGet]
        public List<VMSelectItem> ListTypeAffectationMono()
        {
            List<VMSelectItem> lstItem = RefDataUI.GetEnumDataList(EnumListType.TypeAffectationMono);
            return lstItem;
        }

        [HttpGet]
        public List<VMSelectItem> ListNature()
        {
            List<VMSelectItem> lstItem = RefDataUI.GetEnumDataList(EnumListType.Nature);
            return lstItem;
        }
        [HttpGet]
        public List<VMCompte_utilisable> ServCompteUtilType(/*string type_Mvt_Fond, */string strTri, string typeCompte, string selection, bool blCollectif = false)
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMCompte_utilisable> lstItem = _serviceTabRef.ServCompteUtilType(strTri, typeCompte, selection, blCollectif);
            return lstItem;
        }
        [HttpGet]
        public List<VMModele> RecupListeModeleParTypeRemu(string typeRemu)
        {
            List<VMModele> lstItem = RefDataUI.GetList<VMModele>(c => c.TYPE_REMU_CODE == typeRemu);
            return lstItem;

        }
        [HttpGet]
        public List<VMRubrique> RecupListeRubrique(string ClasCode, string TypeRemu)
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMRubrique> lstItem = _serviceTabRef.RecupListeRubrique(TypeRemu).FindAll(c => c.CLAS_CODE == ClasCode);
            return lstItem;

        }
        [HttpGet]
        public List<VMLangue> ListLangue()
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMLangue> listLangue = _serviceTabRef.LoadTabRefFromDataStore<VMLangue>();
            return listLangue;
        }
        [HttpGet]
        public List<VMSport> ListSport()
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMSport> listLangue = _serviceTabRef.LoadTabRefFromDataStore<VMSport>();
            return listLangue;
        }

        [HttpGet]
        public List<VMSelectItem> ListFiltreByType(string typeMvtFond)
        {
            List<VMSelectItem> lstItem = RefDataUI.GetEnumDataList(EnumListType.FiltreMvtFnd, typeMvtFond);
            return lstItem;
        }
        [HttpGet]
        public List<VMSelectItem> SampleListViewItems()
        {
            List<VMSelectItem> lstItem = new List<VMSelectItem>() {
                        new VMSelectItem() { ItemCode= "12", ItemLabel= "doc12" },
                        new VMSelectItem() { ItemCode= "13", ItemLabel= "doc13" },
                        new VMSelectItem() { ItemCode= "14", ItemLabel= "doc14" },
                        new VMSelectItem() { ItemCode= "15", ItemLabel= "doc15" },
                        new VMSelectItem() { ItemCode= "16", ItemLabel= "doc15" }
                        };
            return lstItem;
        }
        [HttpGet]
        public List<VMCarton> ListCarton()
        {
            List<VMCarton> lstItem = RefDataUI.GetList<VMCarton>();
            return lstItem;
        }

        [HttpGet]
        public List<VMSelectItem> ListTypeTerminaison()
        {
            List<VMSelectItem> lstItem = RefDataUI.GetEnumDataList(EnumListType.TypeTerminaison);
            return lstItem;
        }
        [HttpGet]
        public List<VMArmoire> ListArmoire()
        {
            List<VMArmoire> lstItem = RefDataUI.GetList<VMArmoire>();
            return lstItem;
        }

        [HttpGet]
        public List<VMBoite> ListBoite()
        {
            List<VMBoite> lstItem = RefDataUI.GetList<VMBoite>();
            return lstItem;
        }
        [HttpGet]
        public List<VMType_Contrat> ListTypeContrat()
        {
            //MCA : garde l'historique ==> les nouvelles valuers ne sont pas pris en compte
            // c'et pk on commente ce bout de code 
            //List<VMType_Contrat> lstItem = RefDataUI.GetList<VMType_Contrat>();
            //return lstItem;
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMType_Contrat> lstItem = _serviceTabRef.LoadTabRefFromDataStore<VMType_Contrat>();
            return lstItem;
        }
        [HttpGet]
        public List<VMType_Talent_Document> ListTypeTalentDocument()
        {
            // SST : 13/01/2020
            // Ils veulent que ça soit une liste déroulante contenant
            // les types des documents talent
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMType_Talent_Document> lstItem = _serviceTabRef.LoadTabRefFromDataStore<VMType_Talent_Document>();
            return lstItem;
        }

        [HttpGet]
        public List<VMType_Document_Mandat> ListTypeDocumentMandat()
        {
            List<VMType_Document_Mandat> lstItem = RefDataUI.GetList<VMType_Document_Mandat>();
            return lstItem;
        }
        [HttpGet]
        public List<VMBoite_Mandat> ListBoiteMandat()
        {
            List<VMBoite_Mandat> lstItem = RefDataUI.GetList<VMBoite_Mandat>();
            return lstItem;
        }

        [HttpGet]
        public List<VMCarton_Mandat> ListCartonMandat()
        {
            List<VMCarton_Mandat> lstItem = RefDataUI.GetList<VMCarton_Mandat>();
            return lstItem;
        }
        [HttpGet]
        public List<VMType_Date_Reference> ListDateReference()
        {
            List<VMType_Date_Reference> lstItem = RefDataUI.GetList<VMType_Date_Reference>();
            return lstItem;
        }

        [HttpGet]
        public List<VMType_Document_Decompte> ListTypeDocumentDecompte()
        {
            List<VMType_Document_Decompte> lstItem = RefDataUI.GetList<VMType_Document_Decompte>();
            return lstItem;
        }

        [HttpGet]
        public List<VMType_Document_Financement_Oeuvre> ListTypeDocumentFinanceOeuvre()
        {
            List<VMType_Document_Financement_Oeuvre> lstItem = RefDataUI.GetList<VMType_Document_Financement_Oeuvre>();
            return lstItem;
        }
        [HttpGet]
        public List<VMType_Contrat_Financement_Oeuvre> ListTypeContratFinanceOeuvre()
        {
            List<VMType_Contrat_Financement_Oeuvre> lstItem = RefDataUI.GetList<VMType_Contrat_Financement_Oeuvre>();
            return lstItem;
        }

        [HttpGet]
        public List<VMClasseur> ListClasseur(string typeDocument = CST_Archives.STI_ARCHIVE_DECOMPTE_CODE)
        {
            List<VMClasseur> lstItem = RefDataUI.GetList<VMClasseur>(c => c.CLASS_TYPE == typeDocument);
            return lstItem;
        }

        [HttpGet]
        public List<VMSelectItem> ListDocByTypeTaleSocClauseAndRang(string TypeDocumentDecompte, decimal idTalent, decimal clauseID, int decoRang)
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            List<VMDocument_Archive_Decompte> listItem = _serviceTabRef.GetListDocByTypeTaleSocClauseAndRang(TypeDocumentDecompte, idTalent, clauseID, decoRang);
            List<VMSelectItem> lstItemSelect = null;
            if (listItem.Any())
            {
                lstItemSelect = (from document in listItem
                                 select new VMSelectItem()
                                 {
                                     ItemCode = "" + document.DOAA_DATE_CLASS,
                                     ItemLabel = "Classé le " + document.DOAA_DATE_CLASS

                                 }).OrderBy(a => a.ItemLabel).ToList();
            }
            return lstItemSelect;
        }
        [HttpGet]
        public List<VMStatut_Contrat> ListStatutContrat()
        {
            List<VMStatut_Contrat> lstItem = RefDataUI.GetList<VMStatut_Contrat>();

            return lstItem;
        }
        [HttpGet]
        public List<VMSecteur_Activite> ListSecteurActivite()
        {
            List<VMSecteur_Activite> lstItem = RefDataUI.GetList<VMSecteur_Activite>();
            return lstItem;
        }
        [HttpGet]
        public List<VMModele_recap_revenu> ServModeleParTypeRemu(string typeRemu)
        {
            List<VMModele_recap_revenu> lstItem = RefDataUI.GetList<VMModele_recap_revenu>().FindAll(c => c.TYPE_REMU_CODE == typeRemu);
            return lstItem;
        }

        [HttpGet]
        public List<VMType_Compte> ServTypeCompte()
        {
            List<VMType_Compte> lstItem = RefDataUI.GetList<VMType_Compte>();
            return lstItem;
        }

        [HttpGet]
        public VMDecompte GetDecompte(decimal idClause,decimal rang)
        {
            ServiceDecompte _serviceDecompte = new ServiceDecompte(CurrentUser);
            VMDecompte vmDecompte = _serviceDecompte.GetDecompte(idClause,rang);
            return vmDecompte;
        }
    }

}