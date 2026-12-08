using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels;
using System.Collections.Generic;
using System.Web.Http;
using Ngdm.App.Business.Comptabilite;
using System.Web.Http.Results;
using Ngdm.App.Business.Parametrage;
using System.Web.Http.ModelBinding;
using Kendo.Mvc.UI;
using System.Web.UI.WebControls;
using Kendo.Mvc.Extensions;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiCompteUtilisableController : NeoWebApiController
    {
        private ServiceCompteUtilisable _serviceCompteUtilisable = null;

        public WebApiCompteUtilisableController() : base()
        {
            _serviceCompteUtilisable = new ServiceCompteUtilisable(CurrentUser);
        }

        [HttpGet]
        public DataSourceResult CompteUtilisable_Read([ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request)
        {
            List<VMCompte_utilisable> lstItem = _serviceCompteUtilisable.RecupCompteUtil();
            return lstItem.ToDataSourceResult(request);
        }

        public VMCompte_utilisable CompteUtilisable_Save(VMCompte_utilisable item)
        {
            item = _serviceCompteUtilisable.SaveCompteUtilisable(item);
            return item;
        }


        public bool CompteUtilisable_Destroy(VMCompte_utilisable item)
        {
            return _serviceCompteUtilisable.SupprimeCompteUtil(item);
        }
    }
}