using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.TalentDocuments;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiTalentController : NeoWebApiController
    {
        private ServiceTalent _serviceTalent = null;

        public WebApiTalentController() : base()
        {
            _serviceTalent = new ServiceTalent(CurrentUser);
        }
        [HttpGet]
        public List<VMSelectItem> ListTalent()
        {

            List<VMSelectItem> lstItem = _serviceTalent.ListeSimple();
            return lstItem;
        }
        [HttpGet]
        public List<VMSelectItem> ListTalentPseuNomPren(bool avecSociCode = false)
        {
            if (avecSociCode)
            {
                List<VMSelectItem> lstItem = _serviceTalent.ListePseuNomPren(CurrentUser.UserSocieteLoginCode);
                return lstItem;
            }
            else
            {
                List<VMSelectItem> lstItem = _serviceTalent.ListePseuNomPren();
                return lstItem;
            }
        }

        [HttpGet]
        public List<VMSelectItem> ListTalentParSociete(string sociCode = "001")
        {
                List<VMSelectItem> lstItem = _serviceTalent.ListePseuNomPren(sociCode);
                return lstItem;
        }

        [HttpGet]
        public List<VMSelectItem> ListTalentByTypeClause(string typeClause, decimal? idOeuvre)
        {
            ServiceTalent ServiceTalent = new ServiceTalent(CurrentUser);
            List<VMSelectItem> lstItem = ServiceTalent.GetTalentByTypeClause(typeClause, idOeuvre);
            return lstItem;
        }
        [HttpGet]
        public List<VMTVA_Talent> ListeTVATalent(string colonneTri = "TVA_LIBE", string sensTri = "ASC")
        {
            ServiceTalent ServiceTalent = new ServiceTalent(CurrentUser);
            List<VMTVA_Talent> lstItem = ServiceTalent.ListeTVATalent(colonneTri, sensTri);
            return lstItem;
        }
        [HttpGet]
        public decimal? GetTauxTvaTalent(string codeTVA)
        {
            ServiceTalent ServiceTalent = new ServiceTalent(CurrentUser);
            return ServiceTalent.GetTauxTvaTalent(codeTVA);
        }
        [HttpPost]
        public VMType_Talent_Document AddTypeDocument([FromBody] string typeDocLibe)
        {
            // SST : 13/01/2020
            // Ils veulent que ça soit une liste déroulante contenant
            // les types des documents talent
            ServiceTalentDocument _serviceTalentDoc = new ServiceTalentDocument(CurrentUser);
            if (string.IsNullOrEmpty(typeDocLibe) == false)
            {
                VMType_Talent_Document vm = _serviceTalentDoc.AjoutTypeDocument(typeDocLibe);
                return vm;
            }
            else return null;
        }




    }
}