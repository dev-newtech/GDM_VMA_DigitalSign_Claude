using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaAffaireController(string controllerName)
        {
            switch (controllerName)
            {
                case "Affaire":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Affaire_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Affaire_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("AffaireView", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireData", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireID", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireHistorique_Contractant_Affaire_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireHistorique_Agent_Affaire_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireEtat", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("SetSecteurActivite", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("SetMetierCode", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("SetDateContrat", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("SetDateSortieOeuvre", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("GetLstAffairePhysicOrMoral", CST_Droits.STI_DROIT_CONS_MEMODEAL));


                    /* Write */

                    Actions.Add(new NeoMvcAction("Affaire_SaisieForcage", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Affaire_Save", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireDetail_Planning_Save", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Delete", CST_Droits.STI_DROIT_MAJ_MEMODEAL));

                    Actions.Add(new NeoMvcAction("Affaire_Valider", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Affaire_Terminer", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Affaire_TransfertWeb_Confirm", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Affaire_TransfertWeb", CST_Droits.STI_DROIT_MAJ_MEMODEAL));

                    Actions.Add(new NeoMvcAction("Affaire_BeforeDestroy", CST_Droits.STI_DROIT_MAX));
                    Actions.Add(new NeoMvcAction("Affaire_Destroy", CST_Droits.STI_DROIT_MAX));

                    Actions.Add(new NeoMvcAction("SaveValidationAffaire", CST_Droits.STI_DROIT_MAJ_MEMODEAL));

                    break;

                case "AffaireTalents":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "AffaireAgents":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "AffaireContractants":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "AffaireEcheances":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "AffaireEncaComm":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "AffaireEncaTalent":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "AffaireContrats":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("AffaireContrats_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ValeurModele", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Affaire_Save", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireContrats_GenererContrat", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("AffaireContrats_IsContratExisteDansGda", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("AffaireContrats_Destroy", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("GetDossierArchiveAffaire", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("AffaireContrats_Save", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireContrats_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("UploadLocalFileContrat", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("AffaireContrats_Mail", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));

                    break;
                case "AffaireSignature":
                    // Fenêtre « Nouvelle demande de signature » d'un contrat (relais vers DigitalSign)
                    Actions.Add(new NeoMvcAction("Prefill", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Search", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Apercu", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    // Envoyer crée la demande et envoie le lien au 1er signataire : droit de mise à jour
                    Actions.Add(new NeoMvcAction("Envoyer", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    break;
                case "AffaireClausesMat":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireClausesMAT_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireClausesMAT_Save", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("AffaireClausesMAT_Destroy", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Copy", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "AffaireClauses":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    break;
            }

        }

    }
}
