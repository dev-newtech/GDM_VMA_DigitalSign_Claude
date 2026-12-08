using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentSpecialitesController : NeoController
    {
        private ServiceTalentSpecialites _serviceTalentSpecialites = null;

        public TalentSpecialitesController()
        {
            _serviceTalentSpecialites = new ServiceTalentSpecialites(CurrentUser);
        }

        public ActionResult List(decimal idTalent)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            ViewBag.CurrentTalentId = idTalent;
            return View("List");
        }

        public ActionResult TalentSpecialites_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal idTalent)
        {
            var list = _serviceTalentSpecialites.Liste(idTalent);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentSpecialites_Save([DataSourceRequest] DataSourceRequest dsRequest, VMSpecialite_Talent item)
        {
            #region ModelStateClear
            // The reason for current behavior is that the Grid build-in schema doesn't support complex models 
            //and the nested "Date" fields are not parsed. In current case I would suggest to flatter your model 
            //by creating new ViewModel and contain only the "id" of the "OtherClass" inside it. 
            // http://www.telerik.com/forums/the-value-%27-date(-62135578800000)-%27-is-not-valid-for
            ModelState.Remove("Specialite.SPEC_DATE_CREA");
            ModelState.Remove("Specialite.SPEC_DATE_MODI");
            #endregion
            if (item != null && ModelState.IsValid)
            {
                item = _serviceTalentSpecialites.Save(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentSpecialites_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMSpecialite_Talent item)
        {
            _serviceTalentSpecialites.Delete(item.SPTA_ID);
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [HttpPost]
        public ActionResult SetRang(decimal id, string operation)
        {
            try
            {
                EnumListRowUpDown rangOperation;
                if (Enum.TryParse(operation.ToUpper(), out rangOperation))
                {
                    bool result = _serviceTalentSpecialites.SetRang(id, rangOperation);
                    return Json(new { success = result }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        error = "Invalid operation"
                    });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}