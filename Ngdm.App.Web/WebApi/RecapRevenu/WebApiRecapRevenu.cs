using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels;
using System.Collections.Generic;
using System.Web.Http;
using Ngdm.App.Business.Comptabilite;
using System.Web.Http.Results;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiRecapRevenuController : NeoWebApiController
    {
        private ServiceRecapRevenu _serviceRecapRevenu = null;

        public WebApiRecapRevenuController() : base()
        {
            _serviceRecapRevenu = new ServiceRecapRevenu(CurrentUser);
        }

        [HttpGet]
        public List<VMModele_recap_revenu> ModeleRecapRevenu_Read(string typeRemuCode = "")
        {
            if (string.IsNullOrEmpty(typeRemuCode))
            {
                return new List<VMModele_recap_revenu>();
            }
            List<VMModele_recap_revenu> lstItem = _serviceRecapRevenu.ListeModeleRevenu(typeRemuCode);
            return lstItem;
        }

        [HttpGet]
        public bool ModeleRecapRevenu_Delete(decimal idModeleRevenu)
        {
            if (idModeleRevenu != 0)
            {
                return _serviceRecapRevenu.SupprimeTotalite(idModeleRevenu);
            }
            else
            {
                return false;
            }
        }

        public VMModele_recap_revenu ModeleRecapRevenu_Save(VMModele_recap_revenu item)
        {
            item = _serviceRecapRevenu.SaveModeleRecapRevenu(item);
            return item;
        }
    }
}