using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ngdm.App.ViewModels;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Enums;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Core.Shared;
using System.Data.Entity.Validation;
using Ngdm.App.Business.Messages;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Web.ErrorHandler;

namespace Ngdm.App.Web.Areas.Parametrage.Controllers
{
    public class SocieteController : NeoController
    {
        private ServiceSociete _serviceSociete = null;
        private ServiceTabRef _serviceTabref = null;

        public SocieteController()
        {
            _serviceSociete = new ServiceSociete(CurrentUser);
            _serviceTabref = new ServiceTabRef(CurrentUser);
        }

        private void setViewData(Controller controller, string sociCode)
        {
            controller.ViewData["refDataCivilite"] = _serviceTabref.CivilitesByGender(CST_Common.STI_SOCIETE);
            controller.ViewData["refDataCiviAll"] = _serviceTabref.CivilitesByGender();
            controller.ViewData["refDataAgents"] = _serviceTabref.AgentsBySociete(sociCode);
        }

        // GET: Societe
        public ActionResult Liste()
        {
            VMSociete VMSociete = _serviceSociete.FirstSociete;

            if (VMSociete == null)
            {
                VMSociete = new VMSociete();
            }
            setViewData(this, VMSociete.SOCI_CODE);
            return View("Liste", VMSociete);
        }

        public ActionResult Details(string id)
        {
            VMSociete VMSociete = _serviceSociete.GetSociete(id);

            if (VMSociete == null)
            {
                VMSociete = new VMSociete();
            }
            setViewData(this, VMSociete.SOCI_CODE);
            return PartialView("FicheSociete", VMSociete);
        }
        public ActionResult Societe_Read([DataSourceRequest]DataSourceRequest dsRequest)
        {
            var list = _serviceSociete.GetAll();

            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Societe_Save(VMSociete item)
        {

            // MMA 02/03/2017 pour pouvoir tester le save.
            if (item != null && ModelState.IsValid)
            {
                _serviceSociete.SaveSociete(item);
                return Json(new { success = true, id = item.SOCI_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }


        }


        public ActionResult NewSociete()
        {
            VMSociete vm = new VMSociete();
            ModelState.Clear();
            vm.SOCI_CODE = _serviceSociete.DefaultNewSociCode;
            setViewData(this, null);
            return View("FicheSociete", vm);
        }



    }
}