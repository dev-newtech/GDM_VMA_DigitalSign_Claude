using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Reports;
using System.Linq;
using System.Collections.Generic;
using System.Web.Http;
using Ngdm.App.Business.Agents;
using Ngdm.App.Core.RefData;
using System.Web.Mvc;
using Ngdm.App.Business.TabRef;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiAgentController : NeoWebApiController
    {
        private ServiceAgent _serviceAgent = null;

        public WebApiAgentController() : base()
        {
            _serviceAgent = new ServiceAgent(CurrentUser);
        }

        [System.Web.Http.HttpGet]
        public List<VMSelectItem> ListeAgentByType(char typeAgent)
        {
            ServiceAgent _serviceAgent = new ServiceAgent(CurrentUser);
            List<VMSelectItem> lstItem = _serviceAgent.ListeAgentByType(typeAgent);
            return lstItem;
        }
        [System.Web.Http.HttpGet]
        public VMAgent GetAgent(string id)
        {
            _serviceAgent = new ServiceAgent(CurrentUser);
            VMAgent item = _serviceAgent.GetAgent(id);
            return item;
        }
        //MCA : 20/04/2018 http://nbconseil-helpdesk.com/cockpit/tickets/edit/375
        [System.Web.Http.HttpGet]
        public SelectList ListeAgentBySociete(string sociCode)
        {
            ServiceAgent serviceAgent = new ServiceAgent(CurrentUser);
           List<VMAgent> listAgent = serviceAgent.ListeAgentBySociete(sociCode);
           SelectList lstItem = RefDataUI.GetSelectList<VMAgent>(listAgent);
           return lstItem;
        }
    }
}