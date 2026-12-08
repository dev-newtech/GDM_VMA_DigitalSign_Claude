using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels;
using System.Collections.Generic;
using System.Web.Http;
using Ngdm.App.Business.Comptabilite;
using System.Web.Http.Results;
using Ngdm.App.Core.RefData;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiRecapRevenuDetailController : NeoWebApiController
    {
        private ServiceRecapRevenu _serviceRecapRevenu = null;

        public WebApiRecapRevenuDetailController() : base()
        {
            _serviceRecapRevenu = new ServiceRecapRevenu(CurrentUser);
        }

        [HttpGet]
        public List<VMDetail_modele> ModeleRecapRevenuDetail_Read(decimal moreId, decimal demoRang)
        {
            List<VMDetail_modele> lstItem = _serviceRecapRevenu.ListeModeleDetailRevenu(moreId, demoRang);
            return lstItem;
        }

        [HttpGet]
        public bool ModeleRecapRevenuDetail_Delete(decimal idModelDetail)
        {
            if (idModelDetail != 0)
            {
                return _serviceRecapRevenu.SupprimeModelDetail(idModelDetail);
            }
            else
            {
                return false;
            }
        }
        
        public VMDetail_modele ModeleRecapDetail_Save(VMDetail_modele item)
        {
            item = _serviceRecapRevenu.SaveModeleDetail(item);
            return item;
        }
        [HttpGet]
        public List<VMClasse> ListClasseModelRecap()
        {
            List<VMClasse> lstItem = RefDataUI.GetList<VMClasse>();
            return lstItem;
        }

        [HttpGet]
        public List<VMRubrique> ListRubriqueParClasseParTypeRemu(string classCode, string typeRemu)
        {
            List<VMRubrique> lstItem = _serviceRecapRevenu.GetListRubriqueParClasseParTypeRemu(classCode, typeRemu);
            return lstItem;
        }


    }
}