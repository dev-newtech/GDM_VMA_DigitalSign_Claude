using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Reports;
using System.Collections.Generic;
using System.Web.Http;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiEcheanceController : NeoWebApiController
    {
        private ServiceEcheance _serviceEcheance = null;

        public WebApiEcheanceController() : base()
        {
            _serviceEcheance = new ServiceEcheance(CurrentUser);
        }

        [HttpGet]
        public VMEcheance GetEcheanceById(decimal? idEcheance)
        {
            ServiceEcheance serviceEcheance = new ServiceEcheance(CurrentUser);
            return serviceEcheance.GetEcheanceById(idEcheance);
        }
        [HttpGet]
        public List<VMSelectItem> ListRelance()
        {
            ServiceEcheance serviceEcheance = new ServiceEcheance(CurrentUser);
            return serviceEcheance.ListRelance();
        }

    }
}