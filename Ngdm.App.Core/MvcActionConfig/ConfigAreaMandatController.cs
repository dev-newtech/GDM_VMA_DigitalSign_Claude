using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaMandatController(string controllerName)
        {
            switch (controllerName)
            {
                case "Mandat":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Mandat_Read", CST_Droits.STI_DROIT_CONS_REF));

                    break;
            }

        }

    }
}
