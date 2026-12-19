using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaComptaController(string controllerName)
        {
            switch (controllerName)
            {
                case "FactureTalent":
                    /* Read */
                    Actions.Add(new NeoMvcAction("ListFactureTalent", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("FactureTalent_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("FactureTalent_Reprise", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Facture_Note_Droit_Auteur", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Facture_ChargeSociale", CST_Droits.STI_DROIT_CONS_COMPT));

                    /* Write */
                    Actions.Add(new NeoMvcAction("FactureTalent_BeforeDestroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Create_FactureTalent", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureTalent_SaisieForcage", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureTalent_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureTalent_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureTalent_PreImpremer", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureTalent_Controles", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("UneFactureParNumeFact", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Facture_SaveComment", CST_Droits.STI_DROIT_MAJ_COMPT));
                    
                    break;


                case "FactureCommission":
                    /* Read */
                    Actions.Add(new NeoMvcAction("ListFactureCommission", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("FactureCommission_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("FactureCommission_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("FactureCommission_Reprise", CST_Droits.STI_DROIT_CONS_COMPT));
                    /* Write */
                    Actions.Add(new NeoMvcAction("FactureCommission_BeforeDestroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Create_FactureCommission", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureCommission_SaisieForcage", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureCommission_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureCommission_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureCommission_PreImpremer", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("FactureCommission_Controles", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Facture_SaveComment", CST_Droits.STI_DROIT_MAJ_COMPT));
                    break;
                case "MvtFond":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SetCOUT_LIBE", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("MvtFond_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("MvtFond_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("MvtFond_Save", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("MvtFond_Destroy", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("GetBatchMutexStatus", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SetBatchMutexStatus", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("UpdateCHARemi", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("MvtFond_BeforeDestroy", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("ControleSaisie", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("MvtFond_SaisieForcage", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("MvtFond_SetAuxiliaireInfo", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Contrepasser_CreerMvtFondAndAffectation", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("RechercheInfoFacture", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ExclureMvtf", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("InclureTousMVTF", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("InclureMvtf", CST_Droits.STI_DROIT_MAJ_COMPT));

                    break;


                case "BatchCompta":
                    Actions.Add(new NeoMvcAction("EcrituresComptables", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("AnnulationLot", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("PreparationDesEcritures", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("ComptabilisationU2000", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("ComptabilisationCSV", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("Comptabilisation_LOUMA_CSV", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("Comptabilisation_LOUMA", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("ValidationDesEcritures", CST_Droits.STI_DROIT_MAJ_COMPT));

                    Actions.Add(new NeoMvcAction("DownloadCsvFile", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("DownloadExcelFile", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("DownloadRotFile", CST_Droits.STI_DROIT_MAJ_COMPT));
                    break;
                case "Affectation":
                    Actions.Add(new NeoMvcAction("GetAffectationFromMvtFond", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("GetRubrique", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Affectation_RecupListeRubrique", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SetSigneClasse", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("SaveAffectation", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("CumulRubr", CST_Droits.STI_DROIT_MAJ_COMPT));
                    //vérifier avec sst les droits
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Affectation_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("GetAffectationFromAffectationMultiple", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Affectation_Destroy", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("AnnulerAffectationAndMVt", CST_Droits.STI_DROIT_MAJ_COMPT));
                    break;
                case "BatchFact":
                    Actions.Add(new NeoMvcAction("CreationDesDemandesFact", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("FacturationCommission", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("FacturationFactTalent", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("FacturationAETalent", CST_Droits.STI_DROIT_MAJ_COMPT));
                    break;
                case "RemiseDeCheques":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("RemiseDeCheques_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("RemiseDeCheques_Save", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("RemiseDeCheques_Destroy", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("RemiseDeCheques_BeforeDestroy", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("RemiseDeCheques_Decomptabiliser", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("RemiseDeCheques_Comptabiliser", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("VerrouillageBordereau", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("VerrouillageForce", CST_Droits.STI_DROIT_MAJ_COMPT));
                    break;
                case "BordereauDetail":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("BordereauDetail_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("MAJbordereau", CST_Droits.STI_DROIT_MAJ_COMPT));
                    break;
                case "ModeleRecapRevenu":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ModeleRecapRevenu_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
            }
        }
    }
}
