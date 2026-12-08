using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaContratController(string controllerName)
        {
            switch (controllerName)
            {
                case "ModeleContrat":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ListModeleContrat", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ModeleContrat_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ModeleContrat_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("DocumentModeleContratExiste", CST_Droits.STI_DROIT_CONS_REF));

                    /* Write */
                    Actions.Add(new NeoMvcAction("ModeleContrat_Save", CST_Droits.STI_DROIT_MODELE_CONTRAT));
                    Actions.Add(new NeoMvcAction("ModeleContrat_Destroy", CST_Droits.STI_DROIT_MODELE_CONTRAT));
                    Actions.Add(new NeoMvcAction("UploadLocalFile", CST_Droits.STI_DROIT_MODELE_CONTRAT));

                    break;

                case "ChampFusion":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ListChampFusion", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ChampFusion_Read", CST_Droits.STI_DROIT_CONS_REF));
                    break;

            }

        }

    }
}
