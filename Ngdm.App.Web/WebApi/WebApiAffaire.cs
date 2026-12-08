using Ngdm.App.Business.Affaires;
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
    public class WebApiAffaireController : NeoWebApiController
    {
        private ServiceAffaire _serviceAffaire = null;

        public WebApiAffaireController() : base()
        {
            _serviceAffaire = new ServiceAffaire(CurrentUser);
        }


        // GET api/<controller>
        [HttpGet]
        public bool AffaireExist(string id)
        {
            bool returnValue = _serviceAffaire.AffaireExiste(id);
            return returnValue;
        }
        [HttpGet]
        public List<VMSelectItem> ListAffaireByIdAffaireIdContractantIdTalant(string idAffaireDebut = "0", string idAffaireFin = "0", string idContractant = "0", string idTalent = "0", string idOeuvre = "0")
        {
            List<VMSelectItem> lstItem = _serviceAffaire.ListAffaireByIdAffaireIdContractantIdTalant(idAffaireDebut, idAffaireFin, idContractant, idTalent, idOeuvre);
            return lstItem;
        }

        [HttpGet]
        public List<VMSelectItem> ListAffaireByIdTalent(decimal idTalent, string sociCode)
        {
            List<VMSelectItem> lstItem = _serviceAffaire.ListAffaireByIdTalent(idTalent, sociCode);
            return lstItem;
        }
        

        [HttpGet]
        public VMAffaire GetAffaire(decimal id)
        {
            _serviceAffaire = new ServiceAffaire(CurrentUser);
            return _serviceAffaire.GetAffaire(id);
        }
        [HttpGet]
        public DateTime? RechercheMoisTraite(DateTime? dateDecl)
        {
            _serviceAffaire = new ServiceAffaire(CurrentUser);
            return _serviceAffaire.RechercheMoisTraite(dateDecl);
        }
    }
}