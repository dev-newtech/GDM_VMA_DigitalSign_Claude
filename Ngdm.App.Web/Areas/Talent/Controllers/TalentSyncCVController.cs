using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Ngdm.App.Business.Cv;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.ViewModels.SyncCV;
using Ngdm.App.Web.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Talent.Controllers
{
    public class TalentSyncCVController : NeoController
    {
        private ServiceReferenceCv _serviceReferenceCV = null;

        public TalentSyncCVController()
        {
            _serviceReferenceCV = new ServiceReferenceCv(CurrentUser);
        }
        public ActionResult Liste()
        {        
            return View("Liste");
        }

        public ActionResult TalentSyncCV_Read([DataSourceRequest]DataSourceRequest dsRequest)
        {          
            List<VMTalent_CV_Synchro> list = _serviceReferenceCV.ListeCVSynchro();
            DataSourceResult result = list.ToDataSourceResult(dsRequest);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

       


    }
}