using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaTalentController(string controllerName)
        {
            switch (controllerName)
            {
                case "Talent":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentView", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentData", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Talent_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Talent_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentHistorique_Transfere_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Talent_HistTrans", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Talent_Historique_Destroy", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Talent_ExisteDansSte", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Talent_GetImage", CST_Droits.STI_DROIT_CONS_REF));

                    Actions.Add(new NeoMvcAction("Talent_UploadPhoto", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("GetTalentDocActNotorite", CST_Droits.STI_DROIT_CONS_REF));
                    /* Write */
                    Actions.Add(new NeoMvcAction("Talent_CreateKeyWord", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Talent_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Talent_CopieAdresse", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("UpdateActeNotoriteScanned", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Talent_MajTVA", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("SaveInfoTalent", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Talent_BeforeDestroy", CST_Droits.STI_DROIT_MAX));
                    Actions.Add(new NeoMvcAction("Talent_Destroy", CST_Droits.STI_DROIT_MAX));


                    // Actions.Add(new NeoMvcAction("Talent_Create", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("EditingPopup_Update", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Talent_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("DocumentACN_Destroy", CST_Droits.STI_DROIT_MAJ_REF));


                    /* Transert */
                    Actions.Add(new NeoMvcAction("Talent_HTransf_add", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    Actions.Add(new NeoMvcAction("Talent_CopyData", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    Actions.Add(new NeoMvcAction("Talent_CopyCVData", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    Actions.Add(new NeoMvcAction("Talent_ExisteDansSte_CV", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    Actions.Add(new NeoMvcAction("List_Historique_Transfere", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    Actions.Add(new NeoMvcAction("TalentHistorique_Transfere_Read", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    Actions.Add(new NeoMvcAction("TalentHistorique_Transfere_Save", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    Actions.Add(new NeoMvcAction("TalentHistorique_Transfere_Destroy", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    Actions.Add(new NeoMvcAction("Talent_SocietesRecep", CST_Droits.STI_DROIT_TRANSFERT_TALENT));
                    break;
                case "TalentMandats":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentMandats_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentMandats_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentMandats_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentMandats_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentMandats_GetDateTransfere", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentMandats_GetDocumentArchive", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentMandats_GenererContrat", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("DocumentContratExiste", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("UploadLocalFile", CST_Droits.STI_DROIT_MAJ_REF));


                    break;
                case "TalentSpecialites":
                    // Read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentSpecialites_Read", CST_Droits.STI_DROIT_CONS_REF));

                    // Write
                    Actions.Add(new NeoMvcAction("TalentSpecialites_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentSpecialites_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("SetRang", CST_Droits.STI_DROIT_MAJ_REF));

                    break;
                case "TalentAffaires":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF, CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "TalentPlanning":
                    // Read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "TalentDistinctions":
                    // Read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentDistinctions_Read", CST_Droits.STI_DROIT_CONS_REF));

                    // Write
                    Actions.Add(new NeoMvcAction("TalentDistinctions_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentDistinctions_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("SetRang", CST_Droits.STI_DROIT_MAJ_REF));
                    break;
                case "TalentAyDroit":
                    // Read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentAyDroit_Read", CST_Droits.STI_DROIT_CONS_REF));

                    // Write
                    Actions.Add(new NeoMvcAction("TalentAyDroit_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentAyDroit_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    break;
                case "TalentCV":
                    //read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_ChapitreMetier", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_SynchroniserCVTalent", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_VisualiserCvTalentPdf", CST_Droits.STI_DROIT_CONS_REF));

                    Actions.Add(new NeoMvcAction("TalentCV_SetReferenceCVRang", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_SetChapitreRang", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_SetSecteurRang", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_SetParametrage_AvanceRang", CST_Droits.STI_DROIT_CONS_REF));

                    Actions.Add(new NeoMvcAction("TalentCV_VisualiserCvTalentPdf", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_VisualiserCvTalentPdf", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_GetTalentCVSupp", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_GetTalentCVPramAdv", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_GetTalentCVIsSynchronised", CST_Droits.STI_DROIT_CONS_REF));

                    Actions.Add(new NeoMvcAction("TalentCVParametrage_chapitre_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCVParametrage_SecteurActiv_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentCVParametrage_Avance_Read", CST_Droits.STI_DROIT_CONS_REF)); 
                    Actions.Add(new NeoMvcAction("TalentCVParametrage_CateOeuvre_Read", CST_Droits.STI_DROIT_CONS_REF));
                    //write
                    Actions.Add(new NeoMvcAction("TalentCV_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_SuppressionLogique", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentCV_ModifierParametrageAvance", CST_Droits.STI_DROIT_MAJ_REF));
                    
                    break;
                case "TalentSyncCV":
                    Actions.Add(new NeoMvcAction("Liste", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentSyncCV_Read", CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "TalentOeuvres":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF, CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "TalentEcheances":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "TalentEncaComm":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "TalentEncaTalent":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "TalentResumes":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "TalentClauses":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    break;
                case "TalentDocuments":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentDocuments_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentDocuments_UploadFile", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentDocuments_Download", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentDocuments_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("TalentDocuments_SendMail", CST_Droits.STI_DROIT_MAJ_REF));


                    Actions.Add(new NeoMvcAction("TalentDocuments_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("TalentDocuments_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_REF));
                    break;
            }

        }

    }
}
