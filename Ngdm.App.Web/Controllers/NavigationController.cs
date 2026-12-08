using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Navigation;
using Ngdm.App.ViewModels.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Controllers
{
    public class NavigationController : NeoController
    {
        /// <summary>
        /// Responsable du rendu de la vue comune de sélection intra-Area MVC de GDM Web
        /// </summary>
        /// <param name="listMode"></param>
        /// <param name="searchCritere"></param>
        /// <returns></returns>
        public ActionResult DataItemSelection(EnumListMode listMode, string popupTitle,
            string popupWidth, string popupHeight, bool selectionDisabled = false
            , bool showSelectionText = false, EnumDataItemPickerLayout layout = EnumDataItemPickerLayout.Default,
            string overrideLabelWithText = "", string onChangeHandler = "")
        {
            ViewBag.LabelText = "";
            VMDataItemSelector dataItemSelector = new VMDataItemSelector(listMode)
            {
                PopupTitle = popupTitle,
                PopupWidth = popupWidth,
                PopupHeight = popupHeight,
                SelectionDisabled = selectionDisabled,
                Layout = layout,
                OnChangeHandler = onChangeHandler
            };
            // SST 24/05/2017 - ce paramètre optionnel permet par exemple d'utiliser toujours le 
            // même mode EnumListMode.Selector_ContractantInitialOeuvre pour le contractant éditeur initial 
            // si oeuvre de type livre en overridant le libellé "Prod init" par "Edit. init"
            if (string.IsNullOrEmpty(overrideLabelWithText) == false)
            {
                ViewBag.LabelText = overrideLabelWithText;
            }

            if (dataItemSelector.IsConfigurationValid)
                return PartialView("DataItemSelection", dataItemSelector);
            else
                return PartialView("DataItemConfigError", dataItemSelector);

        }


        [HttpPost]
        public ActionResult Excel_Export_Save(string contentType, string base64, string fileName)
        {
            var fileContents = Convert.FromBase64String(base64);

            return File(fileContents, contentType, fileName);
        }

        public ActionResult PreviewItemDetail()
        {
            return PartialView("PreviewItem");
        }
    }
}