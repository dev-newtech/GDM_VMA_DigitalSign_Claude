using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaOeuvreController(string controllerName)
        {
            switch (controllerName)
            {
                case "Oeuvre":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Detail", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Oeuvre_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("OeuvrePopup_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("OeuvrePopup_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("OeuvreHistorique_Producteur_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("OeuvreHistorique_Titre_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("OeuvreOeuvreDependante_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Oeuvre_CheckDoublons", CST_Droits.STI_DROIT_CONS_MEMODEAL));                    
                    /* Write */
                    Actions.Add(new NeoMvcAction("CreateOeuvre", CST_Droits.STI_DROIT_MAJ_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Oeuvre_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Oeuvre_SaisieForcage", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("OeuvreHistorique_Titre_Delete", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Oeuvre_BeforeDestroy", CST_Droits.STI_DROIT_MAX));
                    Actions.Add(new NeoMvcAction("Oeuvre_Destroy", CST_Droits.STI_DROIT_MAX));
                    break;
                case "OeuvreArchive":
                    /* Read */
                    Actions.Add(new NeoMvcAction("OeuvreArchiveFinancement", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("OeuvreArchive_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("OeuvreArchive_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    /* Write */
                    Actions.Add(new NeoMvcAction("OeuvreArchive_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("OeuvreArchive_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    break;

                case "OeuvreTalents":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "OeuvreAffairesMg":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "OeuvreAffairesPrc":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "OeuvreEcheances":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "OeuvrePlanning":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "OeuvreDistinctions":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "OeuvreCompteurs":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    break;
                case "OeuvreEncaComm":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "OeuvreEncaTalent":
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;

            }

        }

    }
}
