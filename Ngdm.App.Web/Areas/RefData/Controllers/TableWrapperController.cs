using Kendo.Mvc.UI;
using Ngdm.RefData.ViewModels.Core;
using System;
using Ngdm.RefData.Business;
using Kendo.Mvc.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ngdm.App.Business.Messages;
using System.Data;
using Ngdm.App.Core.Mvc;
//using Ngdm.App.Business.Messages;
namespace Ngdm.App.Web.Areas.RefData.Controllers
{
    public class TableWrapperController : NeoController
    {
        private ServiceTableItems _serviceTableItems = null;

        public TableWrapperController()
        {
            _serviceTableItems = new ServiceTableItems(CurrentUser);
        }

        //public ActionResult TableWrapperTableItem_Read([DataSourceRequest]DataSourceRequest dsRequest, string tableName)
        //{//TableItemListTableItem_Read
        //   //// VMTableWrapper lstItems = _serviceTableItems.GetTableData(tableName);
        //   // //ToDataSourceResult: using when Server-side Filtering, Paging, and Sorting with the Grid or ListView.
        //   // DataSourceResult result = lstItems.Items.ToDataSourceResult(dsRequest);
        //   // return Json(result, JsonRequestBehavior.AllowGet);
        //}

        //[AcceptVerbs(HttpVerbs.Post)]
        //public ActionResult TableWrapperTableItem_Save([DataSourceRequest] DataSourceRequest dsRequest, VMTableItem tableItem)
        //{//TableItemListTableItem_Save
        //    if (tableItem != null && ModelState.IsValid)
        //    {
        //        _serviceTableItems.SaveRefData(tableItem);
        //    }
        //    return Json(new[] { tableItem }.ToDataSourceResult(dsRequest, ModelState));
        //}
       

        //[AcceptVerbs(HttpVerbs.Post)]
        //public ActionResult TableWrapperTableItem_Destroy([DataSourceRequest] DataSourceRequest dsRequest, VMTableItem tableItem)
        //{
        //    if (tableItem != null && ModelState.IsValid)
        //    {
        //        _serviceTableItems.DeleteRefData(tableItem);
        //    }
        //    return Json(new[] { tableItem }.ToDataSourceResult(dsRequest, ModelState));
        //}

    }
}