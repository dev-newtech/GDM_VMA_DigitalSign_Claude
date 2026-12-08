using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Affaire.Controllers
{
    public class AffaireClausesMatController : NeoController
    {
        private ServiceClauseMat _serviceClauseMat = null;

        public AffaireClausesMatController()
        {
            _serviceClauseMat = new ServiceClauseMat(CurrentUser);
        }

        public ActionResult List(decimal idAffaire)
        {
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            ViewBag.CurrentAffaireID = idAffaire;
            return View("List");
        }

        public ActionResult AffaireClausesMAT_Read([DataSourceRequest]DataSourceRequest dsRequest, decimal? idAffaire)
        {
            var list = _serviceClauseMat.List(idAffaire);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult AffaireClausesMAT_Save([DataSourceRequest] DataSourceRequest dsRequest, VMClause_Materiel item)
        {
    
            if (item != null && ModelState.IsValid)
            {
                item = _serviceClauseMat.Save(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult AffaireClausesMAT_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMClause_Materiel item)
        {
            _serviceClauseMat.Delete(item.CLMA_ID);
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        //public ActionResult Copy(decimal idClauses)
        //{
        //    VMClause_Materiel vm = _serviceClauseMat.Getclauses_Materiel(idClauses);
        //    return PartialView("EditorTemplates/Popup_AffaireClausesMAT", vm);
        //}

    }
}
