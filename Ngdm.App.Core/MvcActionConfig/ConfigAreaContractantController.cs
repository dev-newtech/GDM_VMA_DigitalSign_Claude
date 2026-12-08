using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaContractantController(string controllerName)
        {
            switch (controllerName)
            {
                case "Contractant":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Contractant_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("ContractantPopup_Read", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("ContractantView", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("ContractantData", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Contractant_Save", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Contractant_Check_Doublon", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    Actions.Add(new NeoMvcAction("Contractant_BeforeDestroy", CST_Droits.STI_DROIT_MAX));
                    Actions.Add(new NeoMvcAction("Contractant_Destroy", CST_Droits.STI_DROIT_MAX));

                    //Les actions d'ecriture
                    break;
                case "ContractantOeuvre":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "ContractantAffaire":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "ContractantEcheance":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "ContractantEncaComm":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "ContractantEncaTalent":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL, CST_Droits.STI_DROIT_CONS_COMPT));
                    break;
                case "ContractantAgent":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
                case "ContractantClause":
                    //Les actions de consultation
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_MEMODEAL));
                    break;
            }


        }

    }
}
