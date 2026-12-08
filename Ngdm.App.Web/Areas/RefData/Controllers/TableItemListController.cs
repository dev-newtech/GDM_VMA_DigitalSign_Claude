using Kendo.Mvc.UI;
using Ngdm.RefData.Business;
using Ngdm.RefData.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Ngdm.App.Core.Mvc;
using Ngdm.RefData.ViewModels;
using Ngdm.App.Core.RefData;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
namespace Ngdm.App.Web.Areas.RefData.Controllers
{
    public class TableItemListController : NeoController
    {
        private ServiceTableItems _serviceTableItems = null;
        private ServiceTableDesc _serviceTableDesc = null;
        public TableItemListController()
        {
            _serviceTableItems = new ServiceTableItems(CurrentUser);
            _serviceTableDesc = new ServiceTableDesc();
        }

        // GET: RefData/RefData

        public ActionResult TableItemList(string tableName,string listTitle)
        {
            VMTableWrapper tableWrapper = _serviceTableItems.GetTableData(tableName);
            VMTableDesc tableDesc = _serviceTableDesc.GetTableConfig(tableName);
            ViewBag.TableDescriptor = tableWrapper as ITableDesc;
            ViewBag.CurrentUserLogin = CurrentUser.UserLogin;
            // tester si "IsDeleted" existe dans le viewModelAttri ou pas
            ViewBag.ExisteSupp = tableDesc.ColumnDesc.FirstOrDefault(c => c.ViewModelAttri == "IsDeleted");
            tableWrapper.NbElements = _serviceTableItems.GetNombreDesElements(tableWrapper, tableDesc);
            //get the title for popup and delete window 
            // ViewBag.listTitle = listTitle;
            return View("TableItemList", tableWrapper);
        }

        public ActionResult TableItemListTableItem_Read([DataSourceRequest]DataSourceRequest dsRequest, string tableName)
        {//TableItemListTableItem_Read
            VMTableWrapper lstItems = _serviceTableItems.GetTableData(tableName);
            //ToDataSourceResult: using when Server-side Filtering, Paging, and Sorting with the Grid or ListView.
            DataSourceResult result = lstItems.Items.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TableItemListTableItem_Save([DataSourceRequest] DataSourceRequest dsRequest, VMTableItem tableItem)
        {//TableItemListTableItem_Save
            if (tableItem != null && ModelState.IsValid)
            {
                tableItem = _serviceTableItems.SaveRefData(tableItem);
            }
            return Json(new[] { tableItem }.ToDataSourceResult(dsRequest, ModelState));
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TableItemListTableItem_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMTableItem tableItem)
        {
            if (tableItem != null && ModelState.IsValid)
            {
                _serviceTableItems.DeleteRefData(tableItem);
            }
            return Json(new[] { tableItem }.ToDataSourceResult(dsRequest, ModelState));
        }


    }
}