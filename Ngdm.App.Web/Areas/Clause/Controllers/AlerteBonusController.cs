using Ngdm.App.Business.Clauses;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels.Core;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Clause.Controllers
{
    /// <summary>
    /// Cloche « Alertes Bonus entrées » du bandeau GDM.
    /// </summary>
    public class AlerteBonusController : NeoController
    {
        private readonly ServiceAlerteBonus _serviceAlerteBonus = null;

        public AlerteBonusController()
        {
            _serviceAlerteBonus = new ServiceAlerteBonus(CurrentUser);
        }

        /// <summary>
        /// Liste des alertes (paliers franchis, bientôt atteints, compteurs manquants)
        /// de la société de connexion.
        /// </summary>
        [HttpGet]
        public ActionResult AlerteBonus_Liste()
        {
            VMAlerteBonusResultat resultat = _serviceAlerteBonus.Liste();
            return Json(new { success = true, data = resultat }, JsonRequestBehavior.AllowGet);
        }
    }
}
