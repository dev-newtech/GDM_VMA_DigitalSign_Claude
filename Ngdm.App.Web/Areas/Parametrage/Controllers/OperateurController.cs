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

namespace Ngdm.App.Web.Areas.Parametrage.Controllers
{
    public class OperateurController : NeoController
    {
        private ServiceOperateur _serviceOperateur = null;

        public OperateurController()
        {
            _serviceOperateur = new ServiceOperateur(CurrentUser);
        }


        public ActionResult Liste()
        {
            return View("Liste");
        }

        public ActionResult Operateur_Read([DataSourceRequest]DataSourceRequest dsRequest)
        {
            var list = _serviceOperateur.GetAll();

            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Operateur_Save([DataSourceRequest] DataSourceRequest dsRequest, VMOperateur item)
        {
            if (item != null && ModelState.IsValid)
            {

                //NBA: si le mot de passe de l'ancienne GDM est null on l'initialise a "MDP" ("L=K  Décrypter "MDP")
                if (item.OPER_MDP == null)
                {
                    item.OPER_MDP = "L=K";
                }

				item = _serviceOperateur.SaveOperateur(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Operateur_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMOperateur item)
        {
            if (item != null && ModelState.IsValid)
            {
                item = _serviceOperateur.DeleteOperateur(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }


    }
}