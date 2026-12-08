using Ngdm.App.Enums.Constants;
using System.Collections.Generic;
namespace Ngdm.App.Core.MvcItems
{
    internal partial class NeoMvcController
    {
        private void ConfigAreaReportsController(string controllerName)
        {
            
            switch (controllerName)
            {
                case "ReportClient":
                    // SST : 17/01/2018
                    // Rendre les éditions accessibles à tout le monde
                    // Actions.Add(new NeoMvcAction("ReportView", CST_Droits.STI_DROIT_CONS_REF));
                    Actions.Add(new NeoMvcAction("ReportView"));
                    Actions.Add(new NeoMvcAction("ReportView_RefData"));
                    Actions.Add(new NeoMvcAction("ReportView_General"));
                    Actions.Add(new NeoMvcAction("ReportView_Resume"));
                    Actions.Add(new NeoMvcAction("RenderCrystalReport"));
                    Actions.Add(new NeoMvcAction("PrepareEditionAndFillDBTable"));
                    Actions.Add(new NeoMvcAction("DisplayReportCrystalRender"));
                    Actions.Add(new NeoMvcAction("SaveCrystalReportAsPdf"));
                    Actions.Add(new NeoMvcAction("DisplayReportCrystalRender"));
                    Actions.Add(new NeoMvcAction("DisplayReportCrystalRender"));



                    break;

                case "ReportServer":
                    break;
            }

        }

    }
}
