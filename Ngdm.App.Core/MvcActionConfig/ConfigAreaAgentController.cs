using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaAgentController(string controllerName)
        {
            switch (controllerName)
            {
                case "Agent":
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Agent_Read", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("Agent_Save", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Agent_Destroy", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Agent_EnregistreMDP", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    

                    break;
                case "AgentTalent":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "AgentAffaires":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "AgentOeuvres":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "AgentPlanning":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "AgentResumes":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("ListResume", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("AgentResumes_Read", CST_Droits.STI_DROIT_CONS_REF));
                    break;
                case "AgentStatistiques":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ValideClef", CST_Droits.STI_DROIT_CONS_REF));
                    
                    break;

            }

        }

    }
}
