using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.Clauses;
using Ngdm.App.Business.Parametrage;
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
using Ngdm.App.Enums.Constants;
using Ngdm.App.Business.Compteurs;

namespace Ngdm.App.Web.Areas.Clause.Controllers
{
    public class ClauseAffaireController : NeoController
    {
        private ServiceClauses _serviceClause = null;
        private ServiceComptages _serviceComptages = null;
        private ServiceCompteurs _serviceCompteurs = null;
        public ClauseAffaireController()
        {
            _serviceClause = new ServiceClauses(CurrentUser);
        }

        public ActionResult List(EnumListMode listMode = EnumListMode.ListClauseAffaire)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult ClauseAffaire_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceClause.ListeGrille(critere, dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ClauseAffaire_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMClause> list = _serviceClause.Liste(critere);
            return GetJsonResult(list);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ClauseAffaire_Save(VMClause item)
        {

            if (item != null && ModelState.IsValid)
            {
                VMModelStateError result = _serviceClause.ControleSaisie(item);
                if (!result.IsValid)
                {
                    ModelState.AddModelError(result.FieldName, result.FieldError);
                    return Json(new { success = false, errors = ModelState.ToNeoList() });
                }
                else
                {
                    item = _serviceClause.SaveClause(item);
                    return Json(new { success = true, itemId = item.CLAU_ID });
                }
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ClauseAffaire_BeforeDestroy(VMClause item)
        {
            List<VMDataRule> rules = _serviceClause.ControleSuppression(item);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ClauseAffaire_Destroy(VMClause item)
        {

            if (item != null && ModelState.IsValid)
            {
                item = _serviceClause.Delete(item);
                return Json(new { success = true, itemId = item.CLAU_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }

        public ActionResult ClauseCumuls(decimal idClause)
        {
            VMClauseCumul itemCumul = _serviceClause.ClauseCumuls(idClause);
            return Json(itemCumul, JsonRequestBehavior.AllowGet);
        }
    }
}