using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Agents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Ngdm.App.ViewModels.Core;
using Newtonsoft.Json;
using System.Collections.Generic;
using Ngdm.App.Business.Messages;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Enums.Core;
using Ngdm.App.Web.ErrorHandler;

namespace Ngdm.App.Web.Areas.Agent.Controllers
{
    public class AgentController : NeoController
    {
        private ServiceAgent _serviceAgent = null;

        public AgentController()
        {
            _serviceAgent = new ServiceAgent(CurrentUser);
        }

        // GET: Agent/Agent
        public ActionResult Index()
        {
            return View();
        }
        // GET: AgentList
        public ActionResult List(EnumListMode listMode = EnumListMode.ListAgent)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult Agent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceAgent.ListeGrille(critere, dsRequest);
            //return Json(result, JsonRequestBehavior.AllowGet);
            return GetJsonResult(result);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Agent_Save(VMAgent item)
        {
            string erreurMail = item == null ? null : _serviceAgent.VerifierMailAgent(item.AGEN_MAIL);
            if (erreurMail != null)
                ModelState.AddModelError("AGEN_MAIL", erreurMail);

            if (item != null && ModelState.IsValid)
            {
                 item = _serviceAgent.SaveAgent(item);
                return Json(new { success = true, itemId = item.AGEN_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Agent_Destroy(VMAgent item)
        {

            if (item != null && ModelState.IsValid)
            {
               item = _serviceAgent.Delete(item);
                return Json(new { success = true, itemId = item.AGEN_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Agent_EnregistreMDP(VMAgent item)
        {

            if (item != null && ModelState.IsValid)
            {
                item = _serviceAgent.EnregistreMDP(item);
                return Json(new { success = true, itemId = item.AGEN_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }

    }
}