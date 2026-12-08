using Ngdm.App.Business.Services;
using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels.Reports;
using System.Web.Http;
using System.Web.Script.Serialization;
using System;
using System.Collections.Generic;
using System.Web;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiEditionController : NeoWebApiController
    {
        private ServiceEdition _serviceEdition = null;

        public WebApiEditionController() : base()
        {
            _serviceEdition = new ServiceEdition(CurrentUser);
        }
        [HttpPost]
        public void ProcessReport()
        {
            string reportConfigJsonData = HttpContext.Current.Request.Form["reportConfig"];
            var serializer = new JavaScriptSerializer();
            ReportConfig reportConfig = (ReportConfig)serializer.Deserialize(reportConfigJsonData, typeof(ReportConfig));
            reportConfig = prepareReportConfig(reportConfig);
        }

        private ReportConfig prepareReportConfig(ReportConfig reportConfig)
        {
            // Fabriquer les paramètres de l'état Kendo Report R2 2017
            reportConfig.reportKendoParameters = new Dictionary<string, object>();
            reportConfig.reportKendoParameters.Add("SociCode", CurrentUser.UserSocieteLoginCode);
            reportConfig.reportKendoParameters.Add("UserCode", CurrentUser.UserLogin);
            foreach (VMReportParam reportParam in reportConfig.reportParams)
            {
                VMReportParam reportParamValues = SetParamValue(reportParam);
                reportConfig.reportKendoParameters.Add(reportParamValues.paramName, reportParamValues.paramValue);
            }
            // Fabriquer le nom du fichier de l'état Kendo Report R2 2017
            reportConfig.reportKendoFileName = $@"ReportGeneral\{reportConfig.reportName}.trdp";
            return reportConfig;
        }
        private VMReportParam SetParamValue(VMReportParam reportParam)
        {
            VMReportParam reportParamResult = reportParam;
            if (reportParam.paramName.ToLower().Contains("date") == false)
            {
                return reportParamResult;
            }
            else
            {
                DateTime dt = DateTime.Now;
                if (DateTime.TryParse(reportParam.paramValue, out dt))
                {
                    reportParamResult.paramValue = dt.ToString("dd/MM/yyyy");
                }
            }
            return reportParamResult;
        }
    }
}