using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaEcheanceController(string controllerName)
        {
            switch (controllerName)
            {
                case "Echeance":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Echeance_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Echeance_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_COMPT));

                    /* Write */
                    Actions.Add(new NeoMvcAction("CreateEcheance", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Echeance_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Echeance_SaisieForcage", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Echeance_BeforeDestroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Echeance_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Echeance_Copy", CST_Droits.STI_DROIT_MAJ_REF));
                    break;
                case "AlerteEcheance":
                    /* Cloche du bandeau : alertes échéances à facturer */
                    Actions.Add(new NeoMvcAction("AlerteEcheance_Liste", CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
            }
        }
    }
}
