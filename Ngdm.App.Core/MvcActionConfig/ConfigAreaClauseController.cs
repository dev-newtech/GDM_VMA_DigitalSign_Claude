using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaClauseController(string controllerName)
        {
            switch (controllerName)
            {
                case "Clause":
                    /* Read */
                    Actions.Add(new NeoMvcAction("Index", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("Clause_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("SearchCriteria", CST_Droits.STI_DROIT_CONS_COMPT));
                    break;

                case "ClauseAffaire":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ListPopup", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ClauseAffaire_Read", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ClauseAffaire_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_COMPT));
                    Actions.Add(new NeoMvcAction("ClauseCumuls", CST_Droits.STI_DROIT_CONS_COMPT));
                    /* Write */
                    Actions.Add(new NeoMvcAction("ClauseAffaire_Save", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("ClauseAffaire_BeforeDestroy", CST_Droits.STI_DROIT_MAJ_COMPT));
                    Actions.Add(new NeoMvcAction("ClauseAffaire_Destroy", CST_Droits.STI_DROIT_MAJ_COMPT));
                    break;

                case "AlerteBonus":
                    /* Read : cloche « Alertes Bonus entrées » du bandeau */
                    Actions.Add(new NeoMvcAction("AlerteBonus_Liste", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    break;

                case "Decompte":
                    /* Read */
                    Actions.Add(new NeoMvcAction("List", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Decompte_Read", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("GetCalculRemunerationBruteTalent", CST_Droits.STI_DROIT_CONS_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Decompte_Read_DataSourceQuery", CST_Droits.STI_DROIT_CONS_COMPT));
               
                    /* Write */
                  Actions.Add(new NeoMvcAction("Decompte_Save", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Decompte_SaisieForcage", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Decompte_BeforeDestroy", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Decompte_Destroy", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("Decompte_SaisieForcage", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("CreateEcheanceFromDecompte", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("SuppressionLogique", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    Actions.Add(new NeoMvcAction("AnnulerEcheanceFromDecompte", CST_Droits.STI_DROIT_MAJ_POURCENTAGE));
                    break;
            }

        }

    }
}
