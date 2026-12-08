using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Comptabilite;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Services;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Compta.Controllers
{
    public class RemiseDeChequesController : NeoController
    {
        private ServiceRemiseDeCheques _serviceRemiseDeCheques = null;
        public RemiseDeChequesController()
        {
            _serviceRemiseDeCheques = new ServiceRemiseDeCheques(CurrentUser);
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListModeRemiseDeCheques)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }
        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }
        public ActionResult RemiseDeCheques_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

        {
            List<VMBordereau> list = _serviceRemiseDeCheques.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemiseDeCheques_Save(VMBordereau itemBordoreau)
        {
            if (itemBordoreau != null && ModelState.IsValid)
            {
                itemBordoreau = _serviceRemiseDeCheques.SaveBordereau(itemBordoreau);
                return Json(new { success = true, itemId = itemBordoreau.BORD_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemiseDeCheques_BeforeDestroy(VMBordereau item)
        {
            List<VMDataRule> rules = _serviceRemiseDeCheques.ControleSuppression(item);
            return Json(rules);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemiseDeCheques_Destroy(VMBordereau item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceRemiseDeCheques.Delete(item);
                return Json(new { success = true, itemId = item.BORD_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemiseDeCheques_Decomptabiliser(decimal bordID)
        {
            int nbUpdate = _serviceRemiseDeCheques.Decomptabiliser(bordID);
            return Json(new { success = true, nbUpdate = nbUpdate });
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RemiseDeCheques_Comptabiliser(decimal bordID)
        {
            int nbUpdate = _serviceRemiseDeCheques.Comptabiliser(bordID);
            return Json(new { success = true, nbUpdate = nbUpdate });

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult VerrouillageBordereau(decimal bordID)
        {
            bool verrouillageBordereau = _serviceRemiseDeCheques.VerrouillageBordereau(bordID);
            return Json(new { success = true, verrouillageBordereau = verrouillageBordereau });

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult VerrouillageForce(decimal bordID)
        {
            _serviceRemiseDeCheques.PoseDuVerrou(bordID);
            return Json(new { success = true });
        }
    }
}