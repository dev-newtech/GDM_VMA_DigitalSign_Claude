using Ngdm.App.Business.Echeances;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels.Core;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Echeance.Controllers
{
    /// <summary>
    /// Onglet « Échéances » de la cloche du bandeau GDM.
    /// </summary>
    public class AlerteEcheanceController : NeoController
    {
        private readonly ServiceAlerteEcheance _serviceAlerteEcheance = null;

        public AlerteEcheanceController()
        {
            _serviceAlerteEcheance = new ServiceAlerteEcheance(CurrentUser);
        }

        /// <summary>
        /// Échéances à facturer en retard ou arrivant dans les prochains jours
        /// pour la société de connexion.
        /// </summary>
        [HttpGet]
        public ActionResult AlerteEcheance_Liste()
        {
            VMAlerteEcheanceResultat resultat = _serviceAlerteEcheance.Liste();
            return Json(new { success = true, data = resultat }, JsonRequestBehavior.AllowGet);
        }
    }
}
