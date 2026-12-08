using Ngdm.App.Business.Services;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Reports;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Ngdm.App.Web.Areas.Editions.Controllers
{
    public partial class ReportClientController : NeoController
    {
        // GET: Reports/Report
        [HttpGet]
        public ActionResult ReportView(string id)
        {
            ReportConfig reportConfig = new ReportConfig();
            reportConfig.reportKendoParameters = new Dictionary<string, object>();
            reportConfig.reportKendoParameters.Add("SociCode", CurrentUser.UserSocieteLoginCode);
            reportConfig.reportKendoParameters.Add("UserCode", CurrentUser.UserLogin);
            reportConfig.reportKendoFileName = $@"ReportGeneral\{id}.trdp";
            return View(reportConfig);

        }

        [HttpGet]
        public ActionResult Test(string id)
        {
            return Content("Hi there!" + id);
        }
        // GET: Reports/Report
        [HttpGet]
        public ActionResult ReportView_RefData(string id, string tableName, string listTitle)
        {
            ReportConfig reportConfig = new ReportConfig();
            reportConfig.reportKendoParameters = new Dictionary<string, object>();
            reportConfig.reportKendoParameters.Add("SociCode", CurrentUser.UserSocieteLoginCode);
            reportConfig.reportKendoParameters.Add("UserCode", CurrentUser.UserLogin);
            reportConfig.reportKendoParameters.Add("TableName", tableName);
            reportConfig.reportKendoParameters.Add("ListTitle", listTitle);

            reportConfig.reportKendoFileName = $@"ReportRefData\{id}.trdp";
            return View("ReportView", reportConfig);

        }
        // GET: Reports/Report
        [HttpPost]
        public ActionResult ReportView_General()
        {
            string reportConfigJsonData = Request.Form["reportConfig"];
            var serializer = new JavaScriptSerializer();
            ReportConfig reportConfig = (ReportConfig)serializer.Deserialize(reportConfigJsonData, typeof(ReportConfig));

            // Fabriquer les paramètres de l'état Kendo Report R2 2017
            reportConfig.reportKendoParameters = new Dictionary<string, object>();
            reportConfig.reportKendoParameters.Add("SociCode", CurrentUser.UserSocieteLoginCode);
            reportConfig.reportKendoParameters.Add("paramSociCode", CurrentUser.UserSocieteLoginCode);
            reportConfig.reportKendoParameters.Add("UserCode", CurrentUser.UserLogin);
            reportConfig.reportKendoParameters.Add("paramUserCode", CurrentUser.UserLogin);
            foreach (VMReportParam reportParam in reportConfig.reportParams)
            {
                VMReportParam reportParamValues = SetParamValue(reportParam);
                reportConfig.reportKendoParameters.Add(reportParamValues.paramName, reportParamValues.paramValue);
            }

            //11/10/2017 AFA Remplir la table de qui sert a alimenter l'edition 
            ServiceEdition _serviceEdition = new ServiceEdition(CurrentUser);
            reportConfig = _serviceEdition.PrepareEditionAndFillDBTable(reportConfig);
            // Fabriquer le nom du fichier de l'état Kendo Report R2 2017
            reportConfig.reportKendoFileName = $@"ReportGeneral\{reportConfig.reportName}.trdp";

            // Renvoyer la vue client
            return View("ReportView", reportConfig as IReportKendoConfig);
        }
        //18/09/2017
        [HttpPost]
        public ActionResult ReportView_Resume()
        {
            string reportConfigJsonData = Request.Form["reportConfig"];
            var serializer = new JavaScriptSerializer();
            ReportConfig reportConfig = (ReportConfig)serializer.Deserialize(reportConfigJsonData, typeof(ReportConfig));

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
            reportConfig.reportKendoFileName = $@"ReportResume\{reportConfig.reportName}.trdp";

            // Renvoyer la vue client
            return View("ReportView", reportConfig as IReportKendoConfig);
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