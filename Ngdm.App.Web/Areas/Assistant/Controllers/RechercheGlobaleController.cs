using Ngdm.App.Business.Recherche;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels.Core;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Assistant.Controllers
{
    /// <summary>
    /// Recherche globale du bandeau (Ctrl+K) : talents, affaires, œuvres et factures.
    /// </summary>
    public class RechercheGlobaleController : NeoController
    {
        private readonly ServiceRechercheGlobale _serviceRechercheGlobale = null;

        public RechercheGlobaleController()
        {
            _serviceRechercheGlobale = new ServiceRechercheGlobale(CurrentUser);
        }

        /// <param name="terme">Texte saisi (au moins 2 caractères)</param>
        /// <param name="toutesSocietes">Chercher dans toutes les sociétés autorisées (sinon la société de connexion)</param>
        [HttpGet]
        public ActionResult RechercheGlobale_Chercher(string terme, bool toutesSocietes = true)
        {
            VMRechercheGlobaleResultat resultat = _serviceRechercheGlobale.Chercher(terme, toutesSocietes);
            return Json(new { success = true, data = resultat }, JsonRequestBehavior.AllowGet);
        }
    }
}
