using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Ngdm.App.ViewModels.Core;
using Newtonsoft.Json;
using System.Collections.Generic;
using Ngdm.App.Business.Messages;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Enums.Core;
using Ngdm.App.Web.ErrorHandler;



namespace Ngdm.App.Web.Areas.Contractant.Controllers
{
    public class ContractantController : NeoController
    {
        private ServiceContractant _serviceContractant = null;

        public ContractantController()
        {
            _serviceContractant = new ServiceContractant(CurrentUser);
        }

        //
        // GET: /Contractant/Contractant/
        public ActionResult Index()
        {
            return View();
        }

        // GET: ContractantList
        public ActionResult List(EnumListMode listMode = EnumListMode.ListContractant)
        {
            SetNavigationContext(listMode);
            return PartialView("List");
        }

        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            return PartialView("SearchCriteria", searchCritere);
        }

        public ActionResult Contractant_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceContractant.ListeGrille(critere, dsRequest);
            // return Json(result, JsonRequestBehavior.AllowGet);
            return GetJsonResult(result);
        }
        /// <summary>
        /// NBA & SST 26/04/2017 ; cas particulier car grid contractans dans 
        /// la popup contractant a le même nom que la liste en dessous
        /// </summary>
        /// <param name="dsRequest"></param>
        /// <param name="critere"></param>
        /// <returns></returns>
        public ActionResult ContractantPopup_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Page lue par SQL Server quand la grille le permet, sinon liste complète traitée par Kendo (voir ListeGrille)
            DataSourceResult result = _serviceContractant.ListeGrille(critere, dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // GET: Detail
        public ActionResult ContractantView()
        {
            VMContractant vm = new VMContractant();
            return PartialView("Detail", vm);
        }
        public ActionResult ContractantData(decimal id)
        {
            VMContractant vm = _serviceContractant.GetContractant(id);
            return Json(vm, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Contractant_Save(VMContractant item)
        {
            //ModelState.AddModelError("CONT_ID", "Contractant interdit");
            #region ModelStateClear
            // The reason for current behavior is that the Grid build-in schema doesn't support complex models 
            //and the nested "Date" fields are not parsed. In current case I would suggest to flatter your model 
            //by creating new ViewModel and contain only the "id" of the "OtherClass" inside it. 
            // http://www.telerik.com/forums/the-value-%27-date(-62135578800000)-%27-is-not-valid-for
            ModelState.Remove("CONT_ADRE_CORR.ADRE_CONF_BOOL");
            ModelState.Remove("CONT_ADRE_FISC.ADRE_CONF_BOOL");
            ModelState.Remove("CONT_ADRE_CORR.ADRE_ID");
            ModelState.Remove("CONT_ADRE_FISC.ADRE_ID");
            #endregion

            if (item != null && ModelState.IsValid)
            {
                item = _serviceContractant.EnregisterContractant(item);
                return Json(new { success = true, itemId = item.CONT_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Contractant_Check_Doublon(string nomContractant,
            string numSIREN, decimal? contId)
        {
            VMSearchCritere critere = new VMSearchCritere();
            critere.ListMode = EnumListMode.Selector_ListContractantDoublons;
            if (!String.IsNullOrEmpty(nomContractant))
            {
                critere.CritereFiltre = nomContractant;
            }
            if (!String.IsNullOrEmpty(numSIREN))
            {
                critere.CritereEtat = numSIREN;
            }
            if (contId != null)
            {
                critere.CritereItemId = contId;
            }
            List<VMContractant> liste = _serviceContractant.Liste(critere);
            bool result = liste.Any();
            return Json(new { success = result });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Contractant_BeforeDestroy(decimal idContractant)
        {
            List<VMDataRule> rules = _serviceContractant.ControleSuppressionContractant(idContractant);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Contractant_Destroy(decimal idContractant)
        {
            try
            {
                _serviceContractant.SuppressionPhysique(idContractant);
                return Json(new { success = true, message = "" });
            }
            catch (Exception ex)
            {
                string errorDetails = ex.HandleException(userLogin: CurrentUser.UserLogin);
                return Json(new { success = false, message = errorDetails });
            }

        }

    }
}