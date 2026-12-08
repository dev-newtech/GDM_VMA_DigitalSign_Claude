using Ngdm.App.Business.Comptabilite;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels.Core;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Compta.Controllers
{
    public class BatchFactController : NeoController
    {
        private ServiceBatchFact _serviceBatchFact = null;

        public BatchFactController()
        {
            _serviceBatchFact = new ServiceBatchFact(CurrentUser);
        }

        [HttpPost]
        public JsonResult CreationDesDemandesFact(string AFFA_LIBE, string debutDate, string finDate, string Comptable, bool AFFA_SACD)
        {
            bool result = _serviceBatchFact.CreationDesDemandesFact(AFFA_LIBE, debutDate, finDate, Comptable, AFFA_SACD);
            return Json(new { success = result });
        }

        [HttpPost]
        public JsonResult FacturationCommission(string AFFA_LIBE, string debutDate, string finDate, string Comptable, bool AFFA_SACD)
        {
            bool result = _serviceBatchFact.FacturationCommission(AFFA_LIBE, debutDate, finDate, Comptable, AFFA_SACD);
            return Json(new { success=result });
        }
        [HttpPost]
        public JsonResult FacturationFactTalent(string AFFA_LIBE, string debutDate, string finDate, string Comptable, bool AFFA_SACD)
        {
            bool result = _serviceBatchFact.FacturationFactTalent(AFFA_LIBE, debutDate, finDate, Comptable, AFFA_SACD);
            return Json(new { success = result });
        }
        [HttpPost]
        public JsonResult FacturationAETalent(string AFFA_LIBE, string debutDate, string finDate, string Comptable, bool AFFA_SACD)
        {
            bool result =_serviceBatchFact.FacturationAETalent(AFFA_LIBE, debutDate, finDate, Comptable, AFFA_SACD);
            return Json(new { success = result });
        }

    }
}