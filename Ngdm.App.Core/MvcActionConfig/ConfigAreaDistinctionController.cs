using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaDistinctionController(string controllerName)
        {
            switch (controllerName)
            {

                case "Distinction":
                    // Read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Distinction_Read", CST_Droits.STI_DROIT_CONS_REF));

                    // Write
                    Actions.Add(new NeoMvcAction("Distinction_Save", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Distinction_Destroy", CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("SetRang", CST_Droits.STI_DROIT_MAJ_REF));
                    break;

            }

        }

    }
}
