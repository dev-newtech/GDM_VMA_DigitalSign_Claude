using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Comptabilite;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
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
    public class AffectationController : NeoController
    {
        private ServiceAffectation _serviceAffectation = null;
        // GET: Compta/MvtFond
        public AffectationController()
        {
            _serviceAffectation = new ServiceAffectation(CurrentUser);
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListModeAffectationMultiple)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult Affectation_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMAffectation> list = _serviceAffectation.ListeAffectationMultiple(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetAffectationFromMvtFond(VMMvt_fond item)
        {
            VMAffectation itemAffecta = _serviceAffectation.GetAffectationFromMvtFond(item);
            return Json(itemAffecta);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetRubrique(string code)
        {
            VMRubrique itemRubri = _serviceAffectation.GetRubrique(code);
            return Json(itemRubri);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SetSigneClasse(string clasCode, string typeRemu)
        {
            ServiceTabRef _serviceTabRef = new ServiceTabRef(CurrentUser.UserSocieteLoginCode);
            VMRubrique lstItem = _serviceTabRef.RecupListeRubrique(typeRemu).FirstOrDefault(c => c.CLAS_CODE == clasCode);
            //Erreur d'application : SyntaxError: Unexpected end of JSON input
            return Json((lstItem == null) ? new VMRubrique() : lstItem);

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SaveAffectation(VMAffectation itemAffecta, VMMvt_fond itemMvtFond)
        {
            try
            {
                if (itemAffecta != null && ModelState.IsValid)
                {
                    VMModelStateError result = _serviceAffectation.ControleSaisie(itemAffecta);
                    if (!result.IsValid)
                    {
                        ModelState.AddModelError(result.FieldName, result.FieldError);
                        return Json(new { success = false, errors = ModelState.ToNeoList() });
                    }
                    else
                    {
                        VMAffectation itemAJour = _serviceAffectation.SaveAffectation(itemAffecta, itemMvtFond);
                        return Json(new { success = true, item = itemAJour });
                    }
                }
                else
                {
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
            }
            catch(Exception ex)
            {
                ex.HandleException(CurrentUser.UserLogin);
                return Json(new { success = false, errorMessage = ex.Message });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CumulRubr(VMAffectation item)
        {
            VMAffectation itemResult = _serviceAffectation.CumulRubr(item);
            return Json(itemResult);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetAffectationFromAffectationMultiple(VMAffectation item)
        {
            VMAffectation itemAffecta = _serviceAffectation.GetAffectationFromAffectationMultiple(item);
            return Json(itemAffecta);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affectation_Destroy(VMAffectation item)
        {
            if (item != null && ModelState.IsValid)
            {
                _serviceAffectation.Delete(item);
                return Json(new { success = true, result = item });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AnnulerAffectationAndMVt(VMMvt_fond item)
        {
            if (item != null && ModelState.IsValid)
            {
                _serviceAffectation.AnnulerAffectationAndMVt(item);
                return Json(new { success = true, result = item });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        /**/
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Affectation_RecupListeRubrique(VMAffectation item)
        {
            if (item != null)
            {
                VMAffectation itemAffecta = _serviceAffectation.InitialiserRubriqueCode(item);
                return Json(new { success = true, result = itemAffecta });
            }
            else
            {
                return Json(new { success = false});
            }

        }
    }
}