using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaGestionArchivesController(string controllerName)
        {
            switch (controllerName)
            {
                case "GDAMain":
                    /* Read */
                    //voir avec sst les droits
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));

                    Actions.Add(new NeoMvcAction("MenuGDA", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    break;
                case "GDATalent":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    /* Read */
                    //voir avec sst les droits
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GDATalent_Read", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GDATalent_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GDATalent_Save", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GDATalent_Destroy", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    break;
                case "GDABoite":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GDABoite_Read", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GDABoite_Save", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GDABoite_Destroy", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    break;
                case "GDAArmoire":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    break;
                case "GDACarton":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    break;
                case "DossierArchive":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DossierArchive_Read", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DossierArchive_Save", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DossierArchive_Destroy", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GetDossierMandat", CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("RelantionAffaireDossierExiste", CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DossierArchive_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));

                    break;
                case "DocumentArchive":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                            CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                            CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchive_Read", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GetList", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchive_Save", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchive_Destroy", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchive_SupprimeDateClassDateNume", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchive_GetContrat", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("UpdateDocumentNumeriseAffaire", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchive_AfterCboTypeDocChanged", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("FindDocAttachedToContrat", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchive_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));

                    break;
                case "DocumentArchiveMandat":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchiveMandat_Read", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchiveMandat_Save", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchiveMandat_Destroy", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GetListDocMandat", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("UpdateDocumentNumeriseMandat", CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GetDocumentArchMandatByTaleSocTypDoc", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("DocumentArchiveMandat_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));

                    break;
                //voir avec sst les droits pour contrat
                case "ContratPourArchive":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("ContratPourArchive_Read", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GetNbreContratPourArchiveList", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));

                    break;

                case "MandatsPourUnTalent":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("MandatsPourUnTalent_Read", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));
                    Actions.Add(new NeoMvcAction("GetNbreContratPourTalentList", CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE, CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT));

                    break;
                case "DocumentArchiveDec":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("DocumentArchiveDec_Read", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("DocumentArchiveDec_Save", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("DocumentArchiveDec_Destroy", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("UpdateDocumentNumeriseDecompte", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("GetDossierArchiveDecompte", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("DocumentArchiveDec_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("AddClasseur", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));

                    break;
            }

        }

    }
}
