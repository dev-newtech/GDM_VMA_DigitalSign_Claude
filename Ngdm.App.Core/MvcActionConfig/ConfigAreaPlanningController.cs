using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaPlanningController(string controllerName)
        {
            switch (controllerName)
            {
                case "Planning":
                    // Read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Planning_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));

                    // Write                      
                    Actions.Add(new NeoMvcAction("Planning_Save", CST_Droits.STI_DROIT_MAJ_MEMODEAL, CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Planning_Destroy", CST_Droits.STI_DROIT_MAJ_MEMODEAL, CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("Planning_Purge", CST_Droits.STI_DROIT_MAJ_MEMODEAL, CST_Droits.STI_DROIT_MAJ_REF));
                    break;

                case "Engagement":
                    // Read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("EngagementDetail_Planning_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));

                    // Write                      
                    Actions.Add(new NeoMvcAction("EngagementDetail_Planning_Save", CST_Droits.STI_DROIT_MAJ_MEMODEAL, CST_Droits.STI_DROIT_MAJ_REF));
                    Actions.Add(new NeoMvcAction("EngagementDetail_Planning_Destroy", CST_Droits.STI_DROIT_MAJ_MEMODEAL, CST_Droits.STI_DROIT_MAJ_REF));
                    break;
                case "PlanningAgent":
                    // Read
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_REF));
                    break;


            }

        }

    }
}
