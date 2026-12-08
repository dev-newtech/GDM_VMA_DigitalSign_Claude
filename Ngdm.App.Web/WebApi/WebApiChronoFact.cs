using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Ngdm.App.Business.ChronoFact;
using Ngdm.App.Core.WebApi;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.ChronoFact;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.ModelBinding;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiChronoFactController : NeoWebApiController
    {
        private ServiceCFData _serviceCFData = null;
        private ServiceCFStat _serviceCFStat = null;

        public WebApiChronoFactController() : base()
        {
            _serviceCFData = new ServiceCFData(CurrentUser);
            _serviceCFStat = new ServiceCFStat(CurrentUser);
        }   
        [HttpGet]
        public DataSourceResult ChronoFactData([System.Web.Http.ModelBinding.ModelBinder(typeof(WebApiDataSourceRequestModelBinder))]DataSourceRequest request, [FromUri]VMCFCriteriaData critere)
        {
            List<VMCFResultData> lstItem = new List<VMCFResultData>();
            if (critere != null)
            {
                lstItem = _serviceCFData.ListeFactures(critere);
            }
            return lstItem.ToDataSourceResult(request);
        }

        //[HttpPost]
        //public List<VMCFResultData> ChronoFactData(VMCFCriteriaData critere)
        //{
        //    List<VMCFResultData> lstItem = new List<VMCFResultData>();
        //    lstItem = _serviceCFData.ListeFactures(critere);
        //    return lstItem;
        //}
        [HttpGet]
        public List<VMSelectItem> ListAffaireByTalentAgentContrCompta(string idAgent, string idContractant, string idTalent, string idComptable)

        {
            List<VMSelectItem> lstItem = _serviceCFData.GetListAffaireByTalentAgentContrCompta(idAgent.GetDecimalValue(), idContractant.GetDecimalValue(), idTalent.GetDecimalValue(), idComptable.GetDecimalValue());
            return lstItem;
        }


        [HttpPost]
        public List<VMCFResultStat> ChronoFactStat(VMCFCriteriaStat critereStat)
        {
            List<VMCFResultStat> lstItem = new List<VMCFResultStat>();
            if (string.IsNullOrEmpty(critereStat.Annee_Fin_Stat))
            {
                lstItem = _serviceCFStat.StatFactureChiffreAffaireMois(critereStat);
            }
            else
            {
                lstItem = _serviceCFStat.StatFactureChiffreAffaireAnnee(critereStat);
            }
            return lstItem;
        }

        [HttpGet]
        public List<VMSelectItem> ListComptable()
        {
            List<VMContact_compta> lstCompta = _serviceCFData.ServComptable();
            List<VMSelectItem> lstItem = (from compta in lstCompta
                                          select new VMSelectItem()
                                          {
                                              ItemCode = compta.COMP_CODE,
                                              ItemLabel = compta.COMP_LIBE
                                          }).ToList();
            return lstItem.OrderBy(i => i.ItemLabel).ToList();
        }
    }
}
