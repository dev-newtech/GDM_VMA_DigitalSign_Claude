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

namespace Ngdm.App.Web.Areas.Clause.Controllers
{
    public class ClauseController : NeoController
    {
        private ServiceClauses _serviceClause = null;
        private ServiceSociete _serviceSociete = null;

        public ClauseController()
        {
            _serviceClause = new ServiceClauses(CurrentUser);
            _serviceSociete = new ServiceSociete(CurrentUser);
        }

        // GET: Clause/Clause
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult List(EnumListMode listMode= EnumListMode.ListClause)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }
       public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);

            List<VMSociete> societeList  = _serviceSociete.GetListSocieteAccess();

            ViewBag.RefDataSocietesAccess = new SelectList(societeList, "SOCI_CODE", "SOCI_LIBE");
 
            return PartialView("SearchCriteria", searchCritere);
        }
        public ActionResult Clause_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)

        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceClause.ListeGrille(critere, dsRequest);
            //MCA 23/01/2018
            //{"Erreur lors de la sérialisation ou de la 
            // désérialisation à l'aide de JSON JavaScriptSerializer.
            // La longueur de la chaîne dépasse la valeur définie dans 
            // la propriété maxJsonLength."}
            return GetJsonResult(result);
        }
        public ActionResult Clause_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMClause> list = _serviceClause.Liste(critere);
            return GetJsonResult(list);
        }

    }
}