using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.MvcItems
{
    public class NeoMvcArea
    {
        internal bool OnlyForHyperviseur = false;
        private string _areaName;
        internal Dictionary<string, NeoMvcController> Controllers;

        internal NeoMvcArea(string areaName, bool onlyForHyperviseur = false)
        {
            _areaName = areaName;
            OnlyForHyperviseur = onlyForHyperviseur;
            // Si toute la zone est accordée que pour l'hyperviseur, pas besoin de recenser les controlleurs / actions
            if (OnlyForHyperviseur)
            {
                return;
            }
            Controllers = new Dictionary<string, NeoMvcController>();
            switch (areaName)
            {
                case CST_Core.NEO_MVC_MAIN_AREA:
                    configController("Main", "Home");
                    configController("Main", "Menu");
                    configController("Main", "Navigation");
                    configController("Main", " NavigationAutoComplete");
                    break;
                case "Security":
                    configController(areaName, "Account");
                    break;

                case "Editions":
                    configController(areaName, "ReportClient");
                    configController(areaName, "ReportServer");
                    break;

                case "Affaire":
                    configController(areaName, "Affaire");
                    configController(areaName, "AffaireTalents");
                    configController(areaName, "AffaireAgents");
                    configController(areaName, "AffaireContractants");
                    configController(areaName, "AffaireEcheances");
                    configController(areaName, "AffaireEncaComm");
                    configController(areaName, "AffaireEncaTalent");
                    configController(areaName, "AffaireContrats");
                    configController(areaName, "AffaireSignature");
                    configController(areaName, "AffaireClausesMat");
                    configController(areaName, "AffaireClauses");
                    configController(areaName, "AffaireTest");
                    configController(areaName, "HistoriqueContractantAffaire");
                    configController(areaName, "HistoriqueAgentAffaire");
                    break;
                case "Talent":
                    configController(areaName, "Talent");
                    configController(areaName, "TalentMandats");
                    configController(areaName, "TalentSpecialites");
                    configController(areaName, "TalentAffaires");
                    configController(areaName, "TalentPlanning");
                    configController(areaName, "TalentDistinctions");
                    configController(areaName, "TalentAyDroit");
                    configController(areaName, "TalentCV");
                    configController(areaName, "TalentSyncCV");
                    configController(areaName, "TalentOeuvres");
                    configController(areaName, "TalentEcheances");
                    configController(areaName, "TalentEncaComm");
                    configController(areaName, "TalentEncaTalent");
                    configController(areaName, "TalentResumes");
                    configController(areaName, "TalentClauses");
                    configController(areaName, "TalentDocuments");
                    break;


                case "Distinction":
                    configController(areaName, "Distinction");
                    break;
                // _onlyForHyperviseur = true => Pas besoin d'aller au niveau controller
                //case "Parametrage":
                //    break;
                // _onlyForHyperviseur = true => Pas besoin d'aller au niveau controller
                //case "RefData":
                //    break;

                case "Planning":
                    configController(areaName, "Planning");
                    configController(areaName, "Engagement");
                    configController(areaName, "PlanningAgent");
                    break;
                case "Oeuvre":
                    configController(areaName, "Oeuvre");
                    configController(areaName, "OeuvreArchive");
                    configController(areaName, "OeuvreTalents");
                    configController(areaName, "OeuvreAffairesMg");
                    configController(areaName, "OeuvreAffairesPrc");
                    configController(areaName, "OeuvreEcheances");
                    configController(areaName, "OeuvrePlanning");
                    configController(areaName, "OeuvreDistinctions");
                    configController(areaName, "OeuvreCompteurs");
                    configController(areaName, "OeuvreEncaComm");
                    configController(areaName, "OeuvreEncaTalent");

                    break;

                case "Encaissement":
                    configController(areaName, "EncaComm");
                    configController(areaName, "EncaTalent");
                    break;

                case "Agent":
                    configController(areaName, "Agent");
                    configController(areaName, "AgentTalent");
                    configController(areaName, "AgentAffaires");
                    configController(areaName, "AgentOeuvres");
                    configController(areaName, "AgentPlanning");
                    configController(areaName, "AgentResumes");
                    configController(areaName, "AgentStatistiques");



                    break;
                case "Assistant":
                    configController(areaName, "Assistant");
                    configController(areaName, "RechercheGlobale");
                    break;
                case "AutresObjets":
                    configController(areaName, "AyantDroit");
                    break;
                case "Clause":
                    configController(areaName, "Clause");
                    configController(areaName, "ClauseAffaire");
                    configController(areaName, "Decompte");
                    configController(areaName, "AlerteBonus");
                    break;
                case "Compta":
                    configController(areaName, "FactureTalent");
                    configController(areaName, "FactureCommission");
                    configController(areaName, "MvtFond");
                    configController(areaName, "BatchCompta");
                    configController(areaName, "Affectation");
                    configController(areaName, "BatchFact");
                    configController(areaName, "RemiseDeCheques");
                    configController(areaName, "BordereauDetail");
                    configController(areaName, "ModeleRecapRevenu");
                    break;
                case "Compteur":
                    configController(areaName, "Compteur");
                    configController(areaName, "CompteurOeuvre");
                    configController(areaName, "CompteurDetail");
                    configController(areaName, "Comptage");
                    configController(areaName, "CompteurClauses");

                    break;
                case "Contractant":
                    configController(areaName, "Contractant");
                    configController(areaName, "ContractantOeuvre");
                    configController(areaName, "ContractantAffaire");
                    configController(areaName, "ContractantEcheance");
                    configController(areaName, "ContractantEncaComm");
                    configController(areaName, "ContractantEncaTalent");
                    configController(areaName, "ContractantAgent");
                    configController(areaName, "ContractantClause");
                    break;
                case "Echeance":
                    configController(areaName, "Echeance");
                    configController(areaName, "AlerteEcheance");
                    break;
                case "Mandat":
                    configController(areaName, "Mandat");
                    break;
                case "Contrat":
                    configController(areaName, "ModeleContrat");
                    configController(areaName, "ChampFusion");
                    break;
                case "Stat":
                    configController(areaName, "Stat");
                    break;
                case "GestionArchives":
                    configController(areaName, "GDAMain");
                    configController(areaName, "GDATalent");
                    configController(areaName, "GDACarton");
                    configController(areaName, "GDAArmoire");
                    configController(areaName, "GDABoite");
                    configController(areaName, "DossierArchive");
                    configController(areaName, "DocumentArchive");
                    configController(areaName, "DocumentArchiveMandat");
                    configController(areaName, "DocumentArchiveDec");
                    configController(areaName, "ContratPourArchive");
                    configController(areaName, "MandatsPourUnTalent");

                    break;
                default:
                    break;

            }
        }
        private void configController(string parent, string entryKey)
        {
            Controllers.Add(entryKey, new NeoMvcController(parent, entryKey));
        }




    }
}
