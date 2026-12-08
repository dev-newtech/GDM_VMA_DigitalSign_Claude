using Ngdm.App.Business.AutresObjets;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Services;
using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Reports;
using System.Web.Http;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiAyantDroitController : NeoWebApiController
    {
        private ServiceAyantDroit _serviceAyantDroit = null;

        public WebApiAyantDroitController() : base()
        {
            _serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
        }

        [HttpGet]
        public VMAyant_droit GetAyantDroit(decimal idAyantDroit)
        {
            _serviceAyantDroit = new ServiceAyantDroit(CurrentUser);
            return _serviceAyantDroit.GetAyantDroit(idAyantDroit);
        }

    }
}