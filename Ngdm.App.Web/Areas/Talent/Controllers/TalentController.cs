using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.IO;
using Ngdm.App.ViewModels.Core;
using Newtonsoft.Json;
using System.Collections.Generic;
using Ngdm.App.Business.Messages;
using Ngdm.App.Enums.Business;
using Ngdm.App.Entities;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Web.ErrorHandler;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.Core.RefData;
using System.Configuration;
using Ngdm.App.Extensions;
using Kendo.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentController : NeoController
    {
        private ServiceTalent _serviceTalent = null;
        private ServiceTabRef _serviceTabref = null;


        public TalentController()
        {
            _serviceTalent = new ServiceTalent(CurrentUser);
            _serviceTabref = new ServiceTabRef(CurrentUser);

        }

        //
        // GET: /Talent/Talent/
        public ActionResult Index()
        {
            return View();
        }

        // GET: TalentList
        public ActionResult List(EnumListMode listMode = EnumListMode.ListTalent)
        {
            SetNavigationContext(listMode);
            ViewData["refDataSocietesRecep"] = _serviceTalent.GetAllSocietesButThis(CurrentUser.UserSocieteLoginCode);
            return PartialView("List");
        }

        public ActionResult SearchCriteria(EnumListMode listMode)
        {
            SelectList listEtatsTalent = RefDataUI.GetSelectList(EnumListType.TalentEtat);
            ViewBag.ListEtatsTalent = listEtatsTalent;
            SelectList listSelectionTalent = RefDataUI.GetSelectList(EnumListType.TalentSelection);
            ViewBag.ListSelectionTalent = listSelectionTalent;
            VMSearchCritere searchCritere = GetContextSeachCritere(listMode);
            ViewBag.CodeSociete = CurrentUser.UserSocieteLoginCode;
            return PartialView("SearchCriteria", searchCritere);
        }

        public ActionResult TalentView()
        {
            VMTalent vm = new VMTalent();
            return PartialView("Detail", vm);
        }
        public ActionResult TalentData(decimal id)
        {
			//VMTalent vm = _serviceTalent.GetTalent(id);
			//vm.TALE_PHOTO_PATH = _serviceTalent.Talent_GetImageUrl(vm.TALE_ID);
			//return Json(vm, JsonRequestBehavior.AllowGet);

			VMTalent vm = _serviceTalent.GetTalent(id);
			vm.TALE_PHOTO_PATH = _serviceTalent.Talent_GetImageUrl(vm.TALE_ID);

			var settings = new Newtonsoft.Json.JsonSerializerSettings
			{
				DateFormatHandling = Newtonsoft.Json.DateFormatHandling.IsoDateFormat,
				DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Unspecified
			};
			string json = Newtonsoft.Json.JsonConvert.SerializeObject(vm, settings);
			return Content(json, "application/json");
		}

   

        public JsonResult Talent_UploadPhoto(HttpPostedFileBase photoTalentUpload, decimal? idTalent)
        {
            if (photoTalentUpload != null && idTalent != null)
            {
                //ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
                //bool result = _serviceMandat.RemplaceFichier(fileLocalMandat, idTalent, nomFichierReseau);
                string imgName = $"IMG_{idTalent}.jpg";
                string folderName = "/TalentPhotos";
                string folderFullPath = Server.MapPath(folderName);
                if (Directory.Exists(folderFullPath) == false)
                {
                    Directory.CreateDirectory(folderFullPath);
                }
                string imageVirtualPath = $"{folderName}/{imgName}";
                string imgPhysicalPath = Path.Combine(folderFullPath, imgName);
                if (System.IO.File.Exists(imgPhysicalPath))
                {
                    System.IO.File.Delete(imgPhysicalPath);
                }
                photoTalentUpload.SaveAs(imgPhysicalPath);
                return Json(new { result = true, data = imageVirtualPath }, "text/plain");
            }
            return Json(new { result = false }, "text/plain");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetTalentDocActNotorite(decimal idTalent)
        {
            VMDossier_Archive dossierActNot = _serviceTalent.GetDossierActNotorite(idTalent);
            VMDocument_Archive_Acte_Notorite result = _serviceTalent.GetDocumentActNotorite(dossierActNot);

            return Json(new { success = true, dossierItem = dossierActNot, docItem = result }, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateActeNotoriteScanned(VMDocument_Archive_Acte_Notorite item)
        {
            if (item != null)
            {
                item = _serviceTalent.SaveDocActeNotrite(item);
                return Json(new { success = true, dataItem = item });
            }
            else
                return Json(new { success = false, errors = "Erreur Lors du Sauvegarde du Document Acte Notorité" });
        }

        public JsonResult DocumentACN_Destroy(VMDocument_Archive_Acte_Notorite item)
        {
            if (item != null)
            {
                item = _serviceTalent.DeleteDocACN(item);
                return Json(new { success = true, itemId = item.DOAR_ID });
            }
            else
            {
                return Json(new { success = false, errors = "Erreur lors du supression du document ACN!" });
            }
        }
        public ActionResult Talent_CreateKeyWord(string nom, string pren, string sexe)
        {
            string motCle = "";
            bool motValide = _serviceTalent.CreationMotCleComptable(nom, pren, sexe, out motCle);
            return Json(new { motValide = motValide, motCle = motCle, erreur = motValide ? "" : NeoMessages.GetString("Talent_Talent_CreateKeyWord_MOT_CLE_ERROR") }, JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Talent_Save(VMTalent item)
        {
            //ModelState.AddModelError("TALE_ID", "talent interdit");
            #region ModelStateClear
            // The reason for current behavior is that the Grid build-in schema doesn't support complex models 
            //and the nested "Date" fields are not parsed. In current case I would suggest to flatter your model 
            //by creating new ViewModel and contain only the "id" of the "OtherClass" inside it. 
            // http://www.telerik.com/forums/the-value-%27-date(-62135578800000)-%27-is-not-valid-for
            ModelState.Remove("TALE_ADRE_CORR.ADRE_CONF_BOOL");
            ModelState.Remove("TALE_ADRE_FISC.ADRE_CONF_BOOL");
            ModelState.Remove("TALE_ADRE_CORR.ADRE_ID");
            ModelState.Remove("TALE_ADRE_FISC.ADRE_ID");
            #endregion

            if (item != null && ModelState.IsValid)
            {
                item = _serviceTalent.SaveTalent(item);
                return Json(new { success = true, itemId = item.TALE_ID });
            }
            else
            {
                return Json(new { success = false, errors = ModelState.ToNeoList() });
            }

        }


        public ActionResult Talent_GetImage(decimal talentId = 1234)
        {
            string rootPhoto = Server.MapPath("~/TalentPhotos");
            if (Directory.Exists(rootPhoto) == false)
            {
                Directory.CreateDirectory(rootPhoto);
            }
            string fileName = $"IMG_{talentId}.jpg";
            string imgUrl = Path.Combine(rootPhoto, fileName);
            if (!System.IO.File.Exists(imgUrl))
                imgUrl = Path.Combine(rootPhoto, "IMG_default.jpg");
            return File(imgUrl, "Image/jpg");
        }
        public ActionResult Talent_Read([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            // Tri et filtres de colonne traduisibles en SQL (cas normal) : pagination par SQL Server.
            // Sinon : ancien fonctionnement, chargement complet puis tri/filtre en mémoire.
            TalentRequeteSql requeteSql;
            bool paginationSql = dsRequest.PageSize > 0 && TalentRequeteSql.TryCreer(dsRequest, out requeteSql);
            if (!paginationSql)
            {
                var list = _serviceTalent.Liste(critere, dsRequest);
                DataSourceResult result = list.ToDataSourceResult(dsRequest);
                // return Json(result, JsonRequestBehavior.AllowGet);
                return GetJsonResult(result);
            }

            critere.CriterePage = dsRequest.Page;
            critere.CriterePageSize = dsRequest.PageSize;
            List<VMTalent> page = _serviceTalent.Liste(critere, dsRequest);
            return GetJsonResult(new DataSourceResult()
            {
                Data = page,                      // page demandée, déjà triée et filtrée par SQL Server
                Total = critere.CritereTotalPage  // nombre total de talents correspondant aux critères et filtres
            });
        }
        public ActionResult Talent_Read_DataSourceQuery([DataSourceRequest]DataSourceRequest dsRequest, VMSearchCritere critere)
        {
            List<VMTalent> list = _serviceTalent.Liste(critere, dsRequest);
            return GetJsonResult(list);
        }


        #region Actions for tabStrip

        public ActionResult Talent_SocietesRecep(string codeStatut, bool transfTalent)
        {
            bool tranf = _serviceTalent.PossibiliteTransfert(codeStatut);
            return Json(new { transfert = tranf, erreur = tranf ? "" : NeoMessages.GetString("Talent_Talent_Transfert_CAN_NOT_TRANSFERT", transfTalent ? "" : "des CV ") }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Talent_ExisteDansSte(string nomTalent, string prenomTalent, string codeSte)
        {
            bool anySteButCurrent = string.IsNullOrEmpty(codeSte) == false && codeSte == CurrentUser.UserSocieteLoginCode;
            decimal existantId = _serviceTalent.TalentIDExisteByNomPrenomSociete(nomTalent, prenomTalent, codeSte, anySteButCurrent);
            return Json(new { existantId = existantId, msg = existantId == 0 ? "" : NeoMessages.GetString("Talent_Talent_ExisteDansSte_RETOUR_TALENT", existantId) }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Talent_ExisteDansSte_CV(string nomTalent, string prenomTalent, string codeSte)
        {
            decimal existantId = _serviceTalent.TalentIDExisteByNomPrenomSociete(nomTalent, prenomTalent, codeSte);
            bool statIsEff = CST_Talents.STI_STATUT_TALENT_EFFECTIF == _serviceTalent.GetStatutTalent(existantId, codeSte);
            if (existantId != 0 && statIsEff == false)
            {
                return Json(new { existantId = 0, msg = NeoMessages.GetString("Talent_Talent_ExisteDansSte_CV_TALENT_NOT_EFFE") }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { existantId = existantId, msg = existantId != 0 ? "" : NeoMessages.GetString("Talent_Talent_ExisteDansSte_CV_TALENT_NOTFOUND") }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Talent_CopyData(decimal talentId, string codeSte)
        {

            var result = _serviceTalent.TransfererTalent(talentId, codeSte);
            return Json(new { etat = result.Item1 ? "success" : "erreur", msg = result.Item2 }, JsonRequestBehavior.AllowGet);

        }
        public ActionResult Talent_CopyCVData(string newSociete, decimal IdTalentSocieteReceptrice, decimal IdTalentSocieteOrigine)
        {
            Tuple<bool, string> result = _serviceTalent.TransfertCV(newSociete, IdTalentSocieteReceptrice, CurrentUser.UserLogin, IdTalentSocieteOrigine);
            return Json(new { etat = result.Item1 ? "success" : "erreur", msg = result.Item2 }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Talent_CopieAdresse(decimal idFrom, decimal idTo)
        {
            bool result = _serviceTalent.CopieAdresses(idFrom, idTo);
            return Json(new { etat = result ? "success" : "erreur" }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Popup Transfert Talent
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult List_Historique_Transfere()
        {
            ViewBag.CurrentSoieteCode = CurrentUser.UserSocieteLoginCode;
            return View("List_Historique_Transfere");
        }

        public ActionResult TalentHistorique_Transfere_Read([DataSourceRequest]DataSourceRequest dsRequest, string nomTalent, string prenTalent)
        {
            var list = _serviceTalent.GetHistoriqueTransfert(nomTalent, prenTalent);
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentHistorique_Transfere_Save([DataSourceRequest] DataSourceRequest dsRequest, VMHistorique_Transfere item)
        {
            /* #region ModelStateClear
             // The reason for current behavior is that the Grid build-in schema doesn't support complex models 
             //and the nested "Date" fields are not parsed. In current case I would suggest to flatter your model 
             //by creating new ViewModel and contain only the "id" of the "OtherClass" inside it. 
             // http://www.telerik.com/forums/the-value-%27-date(-62135578800000)-%27-is-not-valid-for
             ModelState.Remove("Specialite.SPEC_DATE_CREA");
             ModelState.Remove("Specialite.SPEC_DATE_MODI");
             #endregion*/
            if (item != null && ModelState.IsValid)
            {
                item = _serviceTalent.SaveHistoriqueTransf(item);
            }
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TalentHistorique_Transfere_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMHistorique_Transfere item)
        {
            _serviceTalent.DeleteHistoriqueTransfert(item.HIST_TRAN_ID);
            return Json(new[] { item }.ToDataSourceResult(dsRequest, ModelState));
        }
        #endregion

        public JsonResult Talent_MajTVA()
        {
            bool result = _serviceTalent.UpdateDateTVATalentAD();
            return Json(new { success = result });
        }

        public JsonResult SaveInfoTalent(decimal idTalent, string ParcoursPro, string RenseingementComplementaire)
        {
            _serviceTalent.UpdateParcourAndRenseignementTalent(idTalent, ParcoursPro, RenseingementComplementaire);
            return Json(new { success = true });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Talent_BeforeDestroy(decimal idTalent)
        {
            List<VMDataRule> rules = _serviceTalent.ControleSuppressionTalent(idTalent);
            return Json(rules);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Talent_Destroy(decimal idTalent)
        {
            try
            {
                 _serviceTalent.DeleteTalent(idTalent);
                return Json(new { success = true, message = "" });
            }
            catch (System.Exception ex)
            {
                string errorDetails = ex.HandleException(userLogin: CurrentUser.UserLogin);
                return Json(new { success = false, message = errorDetails });
            }

        }
    }
}