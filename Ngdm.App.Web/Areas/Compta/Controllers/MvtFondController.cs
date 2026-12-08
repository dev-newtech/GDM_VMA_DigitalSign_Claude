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
    public class MvtFondController : NeoController
    {
        private ServiceMvtFond _serviceMvtFond = null;
        // GET: Compta/MvtFond
        public MvtFondController()
        {
            _serviceMvtFond = new ServiceMvtFond(CurrentUser);
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListModeMvtFond)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }
        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }
        public ActionResult MvtFond_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

        {
            List<VMMvt_fond> list = _serviceMvtFond.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            // SST : 05/12/2017 : Correction problm HTTP 500 sur export Excel
            // Ne pas utiliser  : 
            // return Json(result, JsonRequestBehavior.AllowGet);
            // mais
            // return GetJsonResult(result);
            // GetJsonResultest centralisé dan sla classe parente
            return GetJsonResult(result);
        }
        public ActionResult MvtFond_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMMvt_fond> list = _serviceMvtFond.Liste(critere);
            return GetJsonResult(list);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MvtFond_Save(VMMvt_fond item)
        {

            if (item != null && ModelState.IsValid)
            {
                item = _serviceMvtFond.SaveMvtFond(item);
                return Json(new { success = true, itemId = item.MVTF_NUME_OPER });

            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MvtFond_BeforeDestroy(VMMvt_fond item)
        {
            List<VMDataRule> rules = _serviceMvtFond.ControleSuppression(item);
            return Json(rules);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MvtFond_Destroy(VMMvt_fond item)
        {
            if (item != null && ModelState.IsValid)
            {
                _serviceMvtFond.Delete(item);
                return Json(new { success = true, itemId = item.MVTF_NUME_OPER });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult SetCOUT_LIBE(string coutGene)
        {
            VMMvt_fond item = _serviceMvtFond.SetCOUT_LIBE(coutGene);
            return Json(item);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetBatchMutexStatus(string batch, bool isRunning = true)
        {
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            bool res = _serviceCommun.GetBatchMutexStatus(batch, isRunning);
            return Json(new { result = res });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public void SetBatchMutexStatus(string batch, bool isRunning = true)
        {
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            _serviceCommun.SetBatchMutexStatus(batch, isRunning);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public void UpdateCHARemi(bool etatRemi, decimal numCha)
        {
            _serviceMvtFond.UpdateCHARemi(etatRemi, numCha);
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Contrepasser_CreerMvtFondAndAffectation(VMMvt_fond item)
        {
            item = _serviceMvtFond.CreerMvtFondAndAffectation(item);
            return Json(item);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ControleSaisie(VMMvt_fond item)
        {
            VMModelStateError result = _serviceMvtFond.ControleSaisie(item);
            if (!result.IsValid)
            {
                ModelState.AddModelError(result.FieldName, result.FieldError);
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }
            else
            {
                return Json(new { success = true, itemId = item.MVTF_NUME_OPER });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MvtFond_SaisieForcage(VMMvt_fond item)
        {
            List<VMDataRule> rules = _serviceMvtFond.ControleSaisieAvecForcage(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MvtFond_SetAuxiliaireInfo(string coutGene, string revAuxi)
        {
            VMMvt_fond item = _serviceMvtFond.SetCOUT_LIBE(coutGene);

            VMMvt_fond itemAuxi = _serviceMvtFond.SetAuxiliaireInfo(item, revAuxi);
            return Json(itemAuxi);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RechercheInfoFacture(string numFact, string typeAffectationMono)
        {
            ServiceEcheance _serviceEcheance = new ServiceEcheance(CurrentUser);
            VMDataRule dataRule = new VMDataRule();
            VMEcheance echeanceRecup = _serviceEcheance.RechercheInfoFacture(numFact, typeAffectationMono, ref dataRule);
            return Json(new { data = echeanceRecup, dataRule = dataRule });

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ExclureMvtf(VMMvt_fond item)
        {
            int nbUpdate = _serviceMvtFond.ExclureMvtf(item);

            return Json(new { data = nbUpdate });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult InclureTousMVTF(VMBordereau item)
        {
            int nbUpdate = _serviceMvtFond.InclureTousMVTF(item);

            return Json(new { data = nbUpdate });
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult InclureMvtf(VMMvt_fond item)
        {
            int nbUpdate = _serviceMvtFond.InclureMvtf(item);

            return Json(new { data = nbUpdate });
        }
        
    }
}