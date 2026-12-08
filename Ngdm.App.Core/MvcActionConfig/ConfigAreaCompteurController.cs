using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaCompteurController(string controllerName)
        {
            switch (controllerName)
            {
                case "Compteur":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Compteur_Read", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_POURCENTAGE));

                    break;

                case "CompteurOeuvre":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("CompteurOeuvre_Read", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    break;

                case "CompteurDetail":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("CompteurDetail_Read", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("CompteurDetail_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("LettreDeCompteurFromBTN", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    /* Write */
                    Actions.Add(new NeoMvcAction("CompteurDetail_Save", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("CompteurDetail_Destroy", CST_Droits.STI_DROIT_MAJ_POURCENTAGE)); 
                    Actions.Add(new NeoMvcAction("Compteur_ExisteClause", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Compteur_SuppCptr_Cptage", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    break;

                case "Comptage":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Comptage_Read", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    //Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("GetChaine", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Comptage_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    
                    /* Write */
                    Actions.Add(new NeoMvcAction("Comptage_Save", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Comptage_Destroy", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Comptage_GetCptrForDeleteCpte", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    break;

                case "CompteurClauses":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                 
                    break;
            }

        }

    }
}
