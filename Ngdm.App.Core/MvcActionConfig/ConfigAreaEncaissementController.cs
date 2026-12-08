using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaEncaissementController(string controllerName)
        {
            switch (controllerName)
            {
                case "EncaComm":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("EncaComm_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "EncaTalent":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("EncaTalent_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
            }
        }
    }
}
