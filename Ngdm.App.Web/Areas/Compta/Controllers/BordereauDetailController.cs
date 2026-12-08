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
    public class BordereauDetailController : NeoController
    {
        private ServiceRemiseDeCheques _serviceRemiseDeCheques = null;
        public BordereauDetailController()
        {
            _serviceRemiseDeCheques = new ServiceRemiseDeCheques(CurrentUser);
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult List(EnumListMode listMode = EnumListMode.ListBordereauDetail)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }
        public ActionResult BordereauDetail_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

        {
            ServiceMvtFond _serviceMvtFond = new ServiceMvtFond(CurrentUser);
            List<VMMvt_fond> list = _serviceMvtFond.ListeDetailBordereaux(critere);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return GetJsonResult(result);

        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult MAJbordereau(decimal numeroBordereau)
        {
            int nbUpdate = _serviceRemiseDeCheques.MAJbordereau(numeroBordereau);

            return Json(new { data = nbUpdate });
        }
    }
}