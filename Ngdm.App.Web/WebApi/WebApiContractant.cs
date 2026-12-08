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

namespace Ngdm.App.Web.WebApi
{
    public class WebApiContractantController : NeoWebApiController
    {
        private ServiceContractant _serviceContractant = null;

        public WebApiContractantController() : base()
        {
            _serviceContractant = new ServiceContractant(CurrentUser);
        }

        [HttpGet]
        public List<VMSelectItem> ListContractantComptable()
        {
            ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
            List<VMSelectItem> lstItem = serviceContractant.ListContractantComptable();
            return lstItem;
        }
        [HttpGet]
        public List<VMContact_compta> ListContractantComptableStat()
        {
            ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
            List<VMContact_compta> lstItem = serviceContractant.ListContractantComptableStat();
            return lstItem;
        }
        [HttpGet]
        public List<VMSelectItem> ListContractant(bool avecPrenom = false)
        {
            ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
            List<VMContractant> lstItem = serviceContractant.Liste(null);

            List<VMSelectItem> lstItemSelect = null;
            if (avecPrenom == false)
            {
                lstItemSelect =
                    (from contractant in lstItem
                     select new VMSelectItem()
                     {
                         ItemCode = contractant.CONT_ID.ToString(),
                         ItemLabel = contractant.CONT_NOM
                     }).ToList();
            }
            else
            {
                lstItemSelect =
                (from contractant in lstItem
                 select new VMSelectItem()
                 {
                     ItemCode = contractant.CONT_ID.ToString(),
                     ItemLabel = $"{contractant.CONT_NOM} {contractant.CONT_PREN}"
                 })
                 .OrderBy(i => i.ItemLabel)
                 .ToList();
            }
            return lstItemSelect;
        }

        /// <summary>
        /// renvoi le code de la licalisation fiscale
        /// </summary>
        /// <param name="vmTvaContractant">est un objet VMTVA
        /// on a besoin des props suivantes de cet objet 
        /// TVATaux, TVACode, LocaFisc, CompVent, CompTVAColl, CompTVAPaye
        /// </param>
        /// <param name="idContractant ">l'id du contractant</param>
        /// <returns></returns>
        [HttpGet]
        public VMTVA GetTvaContractant(decimal? idContractant = 0)
        {
            //Les props qu'on a besoin de l'objet vmTvaContractant
            //string TVATaux = null,
            //string TVACode = null,
            //string LocaFisc = null,
            //string CompVent = null,
            //string CompTVAColl = null,
            //string CompTVAPaye = null
            ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
            VMTVA item = serviceContractant.GetTvaContractant(idContractant);
            return item;
        }
        [HttpGet]
        public VMContractant GetContractant(decimal idContractant = 0)
        {
            ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
            return serviceContractant.GetContractant(idContractant);

        }
    }
}