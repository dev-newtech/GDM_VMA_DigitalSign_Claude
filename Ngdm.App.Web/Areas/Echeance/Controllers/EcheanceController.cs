using Kendo.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Echeance.Controllers
{
    public class EcheanceController : NeoController
    {
        private ServiceEcheance _serviceEcheance = null;

        public EcheanceController()
        {
            _serviceEcheance = new ServiceEcheance(CurrentUser);
        }

        // GET: Echeance/Echeance
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult List(EnumListMode listMode = EnumListMode.ListEcheanceEncaisses)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }

        public ActionResult Echeance_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            //MCA 20/02/2018 :correction du bug OutOfrange exception 
            if (dsRequest.Sorts.Count != 0)
            {  // Passage du tri Kendo dans l'objet critere
                critere.SortField = dsRequest.Sorts[0].Member;
                critere.SortDirection = dsRequest.Sorts[0].SortDirection.ToString();
            }
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceEcheance.ListeGrille(critere, dsRequest);
            // return Json(result, JsonRequestBehavior.AllowGet);
            return GetJsonResult(result);
        }
        public ActionResult Echeance_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMEcheance> list = _serviceEcheance.Liste(critere);
            return GetJsonResult(list);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CreateEcheance(decimal idAffaire)
        {
            VMEcheance vm = _serviceEcheance.CreateEcheance(idAffaire);
            return Json(vm);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Echeance_SaisieForcage(VMEcheance item)
        {
            List<VMDataRule> rules = _serviceEcheance.ControleSaisieAvecForcage(item);
            return Json(rules);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Echeance_Copy(VMEcheance itemToCopy, VMCopyEcheance copyParams)
        {

            bool res = _serviceEcheance.CopyEcheance(itemToCopy, copyParams);
            return Json(res);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Echeance_Save(VMEcheance item)
        {

            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceEcheance.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceEcheance.SaveEcheance(item);
                    return Json(new { success = true, itemId = item.ECHE_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Echeance_BeforeDestroy(VMEcheance item)
        {
            List<VMDataRule> rules = _serviceEcheance.ControleSuppression(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Echeance_Destroy(VMEcheance item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceEcheance.Delete(item);
                return Json(new { success = true, itemId = item.ECHE_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

    }
}