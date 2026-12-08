using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.RefData;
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

namespace Ngdm.App.Web.Areas.Compteur.Controllers
{
    public class ComptageController : NeoController
    {
        private ServiceComptages _serviceComptage = null;
        public ComptageController()
        {
            _serviceComptage = new ServiceComptages(CurrentUser);
        }


        /// <summary>
        /// Liste par défaut, affichée depuis la main zone Compteur
        /// </summary>
        /// <returns></returns>
        public ActionResult List(EnumListMode listMode = EnumListMode.ListComptage)
        {
            SetNavigationContext(listMode);
            return PartialView("ListComptage");
        }
   
        public ActionResult Comptage_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMComptage> list = _serviceComptage.Liste(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Comptage_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMComptage> list = _serviceComptage.Liste(critere);
            return GetJsonResult(list);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Comptage_Save(VMComptage item)
        {

            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceComptage.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceComptage.SaveComptage(item);
                    return Json(new { success = true, itemId = item.CMPT_RANG });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Comptage_GetCptrForDeleteCpte(VMComptage item)
        {
            VMDataRule dataRule = new VMDataRule();
            VMCompteur CptrReadyForMAJ = _serviceComptage.GetCptrForDeleteCpte(item, ref dataRule);
            return Json(new { data = CptrReadyForMAJ, dataRule = dataRule });

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Comptage_Destroy(VMComptage item)
        {
            VMDataRule dataRule = new VMDataRule();
            VMComptage itemSupp= _serviceComptage.Suppression(item, ref dataRule);
            return Json(new { dataRule = dataRule });

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetChaine(string chain_Code)
        {
            VMChaine chaine = _serviceComptage.GetChaine(chain_Code);
            return Json(new { data = chaine });

        }
        
    }
}