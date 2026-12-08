using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaAutresObjetsController(string controllerName)
        {
            switch (controllerName)
            {
                case "AyantDroit":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("AyantDroit_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("GetAyantDroit", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ShowAyantDroit", CST_Droits.STI_DROIT_CONS_REF));

                    /* Write */
                    Actions.Add(new NeoMvcAction("AyantDroit_CreateKeyWord", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("AyantDroit_HistoriqueTva", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("AyantDroit_GetCiviSexe", CST_Droits.STI_DROIT_MAJ_REF));


                    Actions.Add(new NeoMvcAction("AyantDroit_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("AyantDroit_Destroy", CST_Droits.STI_DROIT_MAJ_REF));

                    break;
            }
        }
    }
}
