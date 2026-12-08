using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Contrats;
using Ngdm.App.Business.Echeances;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.Talents;
using Ngdm.App.Core.WebApi;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.SyncCV;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiServiceController : NeoWebApiController
    {
        private ServiceCommun _serviceCommun = null;

        public WebApiServiceController() : base()
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
        }


        /// <summary>
        /// Recupere les in informations concernant le type de rem
        /// </summary>
        /// <param name="echeance">il faut mentionner le TYPE_REMU_CODE dans l'objet echeance 
        /// passé en parametre</param>
        /// <param name="idAyantDroit">l'id de l'ayant droit</param>
        /// <returns></returns>
        [HttpGet]
        public VMEcheance GetTypeRemunerationInfo(string typeRemu, decimal? idTalent,
            decimal? idAyantDroit, decimal? codeTva)
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            return _serviceCommun.GetTypeRemunerationInfo(typeRemu, idTalent, idAyantDroit, codeTva);
        }
        [HttpGet]
        public List<VMTVA> GetListTVAByLocalisationFiscale(string localisationFiscale)
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            return _serviceCommun.GetListTVAByLocalisationFiscale(localisationFiscale);
        }
        [HttpGet]
        public VMTVA GetTVA(decimal? idTVA)
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            return _serviceCommun.GetTVA(idTVA);
        }
        [HttpGet]
        public VMPlafondTVA GetPlafondTVA()
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            VMPlafondTVA vm = new VMPlafondTVA();
            vm.TVA_AN_ENCOUR = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPlafondTVAAnneeEnCours).GetDecimalValue();
            vm.TVA_AN_PRECEDENTE = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPlafondTVAAnneePrecedente).GetDecimalValue();
            return vm;
        }
        [HttpPost]
        public bool SaveParamPlafondTVA(VMPlafondTVA item)
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            return _serviceCommun.UpdateParamPlafondTVA(item);
        }

        [HttpGet]
        public List<VMTVA> GetListTVA()
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            return _serviceCommun.GetListTVA();
        }
        [HttpGet]
        public List<VMCHARGES_SOCIALES> ListChargesSociales()
        {
            _serviceCommun = new ServiceCommun(CurrentUser);
            return _serviceCommun.ListChargesSociales();
        }

        [HttpGet]
        public VMEcheance GetFacture_Informations_In_Echeance(string numFacture, string typeFacture)
        {
            VMEcheance vmEcheance = null;
            ServiceEcheance serviceEcheance = new ServiceEcheance(CurrentUser);
            switch (typeFacture.ToUpper())
            {
                case "TAL":
                    ServiceFactureTalent serviceFactureTalent = new ServiceFactureTalent(CurrentUser);
                    VMFacture_Remuneration vMFacture_Remuneration = serviceFactureTalent.GetFactureTalentById(numFacture);
                    vmEcheance = serviceEcheance.GetEcheanceById(vMFacture_Remuneration?.ECHE_ID);
                    break;
                case "COM":
                    ServiceFactureCommission serviceFactureCommission = new ServiceFactureCommission(CurrentUser);
                    VMFacture_Commission vMFacture_Commission = serviceFactureCommission.GetFacture_CommissionById(numFacture);
                    vmEcheance = serviceEcheance.GetEcheanceById(vMFacture_Commission?.ECHE_ID);
                    break;
            }
            if (vmEcheance != null)
            {
                ServiceTalent serviceTalent = new ServiceTalent(CurrentUser);
                ServiceContractant serviceContractant = new ServiceContractant(CurrentUser);
                VMTalent vmTalent = serviceTalent.GetTalent(vmEcheance.TALE_ID.GetDecimalValue());
                VMContractant vmContractant = serviceContractant.GetContractant(vmEcheance.CONT_ID.GetDecimalValue());
                vmEcheance.TALENT_FULL_NAME = $"{vmTalent?.TALE_PSEU_NOM} {vmTalent?.TALE_PSEU_PREN}";
                vmEcheance.CONTRACTANT_NOM = $"{vmContractant?.CONT_NOM}";
            }
            return vmEcheance;
        }
        [HttpGet]
        public VMFacture_Remuneration GetFacture_Remuneration(string numFacture, string typeFacture)
        {
            VMFacture_Remuneration vMFacture_Remuneration = null;
            switch (typeFacture.ToUpper())
            {
                case CST_Common.STI_FACT_TALENT:
                    ServiceFactureTalent serviceFactureTalent = new ServiceFactureTalent(CurrentUser);
                    vMFacture_Remuneration = serviceFactureTalent.GetFactureTalentById(numFacture);
                    break;
            }
            return vMFacture_Remuneration;
        }
        [HttpGet]
        public VMFacture_Commission GetFacture_Commission(string numFacture, string typeFacture)
        {
            VMFacture_Commission vMFacture_Commission = null;
            switch (typeFacture.ToUpper())
            {
                case CST_Common.STI_FACT_COMMISSION:
                    ServiceFactureCommission serviceFactureCommission = new ServiceFactureCommission(CurrentUser);
                    vMFacture_Commission = serviceFactureCommission.GetFacture_CommissionById(numFacture);
                    break;
            }
            return vMFacture_Commission;
        }
        [HttpGet]
        public decimal? RelanceFacture(string TypeFacture, decimal NumeroFact,
            string Commentaire, bool Supprime)
        {
            decimal? nbLignesAffectes = null;
            switch (TypeFacture.ToUpper())
            {
                case CST_Common.STI_FACT_TALENT:
                    {
                        ServiceFactureTalent serviceFactureTalent = new ServiceFactureTalent(CurrentUser);
                        nbLignesAffectes = serviceFactureTalent.RelanceFacture(NumeroFact, Commentaire, Supprime);
                    }
                    break;
                case CST_Common.STI_FACT_COMMISSION:
                    {
                        ServiceFactureCommission serviceFactureCommission = new ServiceFactureCommission(CurrentUser);
                        nbLignesAffectes = serviceFactureCommission.RelanceFacture(NumeroFact, Commentaire, Supprime);
                    }
                    break;
            }
            return nbLignesAffectes;
        }
        [HttpGet]
        public List<VMSelectItem> GetListSocieteAccessible()
        {
            ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
            return serviceCommun.GetListSocieteAccessible();
        }
        [HttpGet]
        public int TraitementCV(string agentCode, string typeTransfert, string talent = "")
        {
            ServiceCommun serviceCommun = new ServiceCommun(CurrentUser);
            return serviceCommun.TraitementCV(agentCode, typeTransfert, talent);
        }
        /// <summary>
        /// AFA 17/07/2017 a vérifier son nom et son role avec SST
        /// </summary>
        /// <param name="typeVerrou"></param>
        /// <param name="ressource"></param>
        /// <param name="societe"></param>
        /// <returns></returns>
        //[HttpGet]
        //public bool Prend(string typeVerrou, string ressource, bool societe = true) {
        //    _serviceCommun = new ServiceCommun(CurrentUser);
        //    return _serviceCommun.Prend(typeVerrou, ressource, societe);
        //}
        [HttpPost]
        public VMType_Contrat AddTypeDocument([FromBody] string typeCtrLibe)
        {
            ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
            if (string.IsNullOrEmpty(typeCtrLibe) == false)
            {
                VMType_Contrat vm = _serviceContrat.AjoutTypeContrat(typeCtrLibe);
                return vm;
            }
            else return null;
        }

        //Recuperer l'adresse mail selon le type user "Talent" par son Tale_Arch_Id ou "Contractant"
        //Methode appelée depuis l'ArtGed DigitalSignature
        [HttpGet]
        public IHttpActionResult GetEmailAdresse(string typeUser, decimal iduser)
        {
            if (string.IsNullOrEmpty(typeUser) || iduser == 0)
                return BadRequest("Paramétres manquants!");
            string email = _serviceCommun.GetEmailAdresseByTypeUser(typeUser, iduser);
            return Ok(email);
        }
        //YTR: End Point pour Karl : La liste des talents actifs 
        [HttpGet]
        public IHttpActionResult ListTalentActif()
        {
            try
            {
                List<VMApiTalentActif> listTalentActif = _serviceCommun.GetListTalentActif();
                return Ok(listTalentActif);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //YTR: End Point pour Karl : La liste des personnels
        [HttpGet]
        public IHttpActionResult ListAgentActif()
        {
            try
            {

                List<VMApiAgentActif> listAgent = _serviceCommun.GetListAgent();
                return Ok(listAgent);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }


}