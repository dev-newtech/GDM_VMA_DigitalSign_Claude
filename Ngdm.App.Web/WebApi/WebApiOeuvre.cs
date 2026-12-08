using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.WebApi;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Reports;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiOeuvreController : NeoWebApiController
    {
        private ServiceOeuvre _serviceOeuvre = null;

        public WebApiOeuvreController() : base()
        {
            _serviceOeuvre = new ServiceOeuvre(CurrentUser);
        }

        [HttpGet]
        public List<VMSelectItem> ListOeuvre()
        {
            ServiceOeuvre serviceOeuvre = new ServiceOeuvre(CurrentUser);
            List<VMSelectItem> lstItem = serviceOeuvre.ListeSimple();
            return lstItem;
        }


        [HttpGet]
        public VMOeuvreInfo GetOeuvreInfo(string idOeuvre)
        {
            ServiceOeuvre serviceOeuvre = new ServiceOeuvre(CurrentUser);
            return serviceOeuvre.GetOeuvreInfo(idOeuvre);
        }

        [HttpGet]
        public List<VMOeuvre> ListOeuvrePlurimedia()
        {
            List<VMOeuvre> lstItem = _serviceOeuvre.ListeOeuvrePlurimedia();
            return lstItem;
        }

        [HttpPost]
        public bool UpdateIdPlurimedia(VMMajPlurimedia paramsMajPlurimedia)
        {
            return _serviceOeuvre.MajIdPlurimedia(paramsMajPlurimedia.idOeuvre, paramsMajPlurimedia.newIdPlurimedia.ToString());
        }
        [HttpPost]
        public VMMAJIDPlurimedia FindIdPlurimedia(VMMAJIDPlurimedia vmPlurimedia)
        {
            return _serviceOeuvre.FindIdPlurimedia(vmPlurimedia: vmPlurimedia);
        }
        //https://stackoverflow.com/questions/37842231/webapi-2-post-with-single-string-parameter-not-wokring
        [HttpPost]
        public bool ChercherResultatSortieCine([FromBody] string DocName)
        {
            bool fileExist = _serviceOeuvre.isDossierExiste(DocName);
            return fileExist;
        }
    }
}