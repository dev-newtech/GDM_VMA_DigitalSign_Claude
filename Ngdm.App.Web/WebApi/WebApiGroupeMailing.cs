using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Core.WebApi;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiGroupeMailingController : NeoWebApiController
    {
        private ServiceGroupeMailing _serviceGroupeMailing = null;

        public WebApiGroupeMailingController() : base()
        {
            _serviceGroupeMailing = new ServiceGroupeMailing(CurrentUser);
        }

        [HttpGet]
        public List<VMOperateur> ListOperateur()
        {
            List<VMOperateur> lstItem = _serviceGroupeMailing.RecupListeOperateur();
            return lstItem;
        }

        [HttpGet]
        public List<VMGroupe_Mailing> ListGroupMail()
        {
            List<VMGroupe_Mailing> lstItem = _serviceGroupeMailing.ServGroupMail();
            return lstItem;
        }
        [HttpGet]
        public List<VMDETAIL_GROUP_MAILING> ListOperateurParGroupe(int? idGroupe)
        {
            List<VMDETAIL_GROUP_MAILING> lstItem = new List<VMDETAIL_GROUP_MAILING>();
            if (idGroupe != null && idGroupe != 0)
                lstItem = _serviceGroupeMailing.GetOperateurByGroupMailing(idGroupe.GetIntValue());
            return lstItem;
        }

        [HttpPost]
        public bool OperateurGroupMail_Save(VMDETAIL_GROUP_MAILING item)
        {
            if (item == null)
                return false;
            return _serviceGroupeMailing.AjoutOperateurInGroupMailing(item);
        }
        [HttpPost]
        public bool OperateurGroupMail_Delete(VMDETAIL_GROUP_MAILING item)
        {
            if (item == null)
                return false;
            else return _serviceGroupeMailing.SpprimOperateurInGroupMailing(item);
        }
        [HttpPost]
        public bool AjoutGroupMailing([FromBody] string nomGroup)
        {
            return _serviceGroupeMailing.AjoutGroupMailing(nomGroup);
        }
    }
}