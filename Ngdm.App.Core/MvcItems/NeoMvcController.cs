using Ngdm.App.Enums.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        internal bool OnlyForHyperviseur = false;
        private string _controllerName;
        internal List<NeoMvcAction> Actions; // une action est un couple nom de l'action et droit

        internal NeoMvcController(string areaName, string controllerName, bool onlyForHyperviseur = false)
        {
            _controllerName = controllerName;
            OnlyForHyperviseur = onlyForHyperviseur;
            // Si toute la zone est accordée que pour l'hyperviseur, pas besoin de recenser les controlleurs / actions
            if (OnlyForHyperviseur)
            {
                return;
            }
            Actions = new List<NeoMvcAction>();
            switch (areaName)
            {
                /* DEBUT config area Lot I projet GDM Web */
                case "Main":
                    ConfigAreaMainController(controllerName);
                    break;
                case "Editions":
                    ConfigAreaReportsController(controllerName);
                    break;
                case "Security":
                    ConfigAreaSecurityController(controllerName);
                    break;
                case "Affaire":
                    ConfigAreaAffaireController(controllerName);
                    break;
                case "Talent":
                    ConfigAreaTalentController(controllerName);
                    break;
                case "Distinction":
                    ConfigAreaDistinctionController(controllerName);
                    break;
                case "GestionArchives":
                    ConfigAreaGestionArchivesController(controllerName);
                    break;


                //case "Parametrage":
                //    ConfigAreaParametrageController(controllerName);
                //    break;
                //case "RefData":
                //    ConfigAreaRefDataController(controllerName);
                //    break;
                /* FIN config area Lot I projet GDM Web */

                /* DEBUT config area Lot II projet GDM Web */

                case "Planning":
                    ConfigAreaPlanningController(controllerName);
                    break;

                case "Agent":
                    ConfigAreaAgentController(controllerName);
                    break;
                case "Assistant":
                    ConfigAreaAssistantController(controllerName);
                    break;
                case "AutresObjets":
                    ConfigAreaAutresObjetsController(controllerName);
                    break;
                case "Clause":
                    ConfigAreaClauseController(controllerName);
                    break;
                case "Compta":
                    ConfigAreaComptaController(controllerName);
                    break;
                /* FIN config area Lot II projet GDM Web */
                case "Encaissement":
                    ConfigAreaEncaissementController(controllerName);
                    break;

                case "Compteur":
                    ConfigAreaCompteurController(controllerName);
                    break;
                case "Contractant":
                    ConfigAreaContractantController(controllerName);
                    break;
                case "Echeance":
                    ConfigAreaEcheanceController(controllerName);
                    break;
                case "Mandat":
                    ConfigAreaMandatController(controllerName);
                    break;
                case "Contrat":
                    ConfigAreaContratController(controllerName);
                    break;
                case "Oeuvre":
                    ConfigAreaOeuvreController(controllerName);
                    break;
                case "Stat":
                    ConfigAreaStatController(controllerName);
                    break;
                default:
                    break;
            }

        }

    }
}
