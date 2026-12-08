using Kendo.Mvc.UI;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Core.WebApi;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Ngdm.App.Extensions;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiCompteurController : NeoWebApiController
    {
        private ServiceCompteurs _serviceCompteurs = null;
        public WebApiCompteurController() : base()
        {
            _serviceCompteurs = new ServiceCompteurs(CurrentUser);
        }

        #region LettreCompteurCRUD
        // GET wapi/WebApiRefData/ListMois
        [HttpGet]
        public List<VMTexte_Lettre> LettreCompteur_Read()
        {
            List<VMTexte_Lettre> lstItem = _serviceCompteurs.LettreCompteur_Liste();
            return lstItem;
        }
        [HttpPost]
        public VMTexte_Lettre LettreCompteur_Save(VMTexte_Lettre item)
        {
            item = _serviceCompteurs.LettreCompteur_Save(item);
            return item;
        }
        [HttpPost]
        public VMTexte_Lettre LettreCompteur_Destroy(VMTexte_Lettre item)
        {
            item = _serviceCompteurs.LettreCompteur_Destroy(item);
            return item;
        }
        #endregion

        #region LettreCompteurCRUDBatch
        //public void LettreCompteur_Save_Batch(List<VMTexte_Lettre> items)
        //{
        //    foreach(VMTexte_Lettre viewModel in items)
        //    {
        //        LettreCompteur_Save(viewModel);
        //    }

        //}
        //public void LettreCompteur_Destroy_Batch(List<VMTexte_Lettre> items)
        //{
        //    foreach (VMTexte_Lettre viewModel in items)
        //    {
        //        LettreCompteur_Destroy(viewModel);
        //    }
        //}
        #endregion

        [HttpGet]
        public List<VMSelectItem> ListCompteurByTypeClause(string typeClause, decimal? idOeuvre)
        {
            ServiceCompteurs _serviceCompteurs = new ServiceCompteurs(CurrentUser);
            List<VMSelectItem> lstItem = _serviceCompteurs.ListCompteurByTypeClause(typeClause, idOeuvre);
            return lstItem;
        }
        /// <summary>Compteurs > Diff. TV : diffusions de la table DIFFUSION_TV pour une date de traitement (aaaa-mm-jj).</summary>
        [HttpGet]
        public List<VMDiffusionTv> DiffusionsTv_Read(string dateTraitement, bool tous = false, string dateFin = null)
        {
            // tous : case « Afficher tout » (toutes les dates de traitement) ; dateFin : « Date fin traitement » (intervalle)
            return _serviceCompteurs.ListeDiffusionsTv(DateTraitementDiffusionsTv(dateTraitement), tous: tous, dateFin: DateFinDiffusionsTv(dateFin));
        }
        /// <summary>Compteurs > Relance diff. TV : diffusions de la table DIFFUSION_TV_TEMP pour une date (aaaa-mm-jj).</summary>
        [HttpGet]
        public List<VMDiffusionTv> DiffusionsTvTemp_Read(string dateTraitement, bool tous = false, string dateFin = null)
        {
            // tous : case « Afficher tout » (toutes les dates de traitement de la table temporaire) ; dateFin : intervalle
            return _serviceCompteurs.ListeDiffusionsTv(DateTraitementDiffusionsTv(dateTraitement), temp: true, tous: tous, dateFin: DateFinDiffusionsTv(dateFin));
        }
        /// <summary>Compteurs > Relance diff. TV, « Relancer le batch » : relance le batch pour une date (aaaa-mm-jj), résultat dans DIFFUSION_TV_TEMP.</summary>
        [HttpPost]
        public VMDiffusionTvRelance DiffusionsTv_Relancer([FromBody] string dateTraitement, string chaiCode = null, bool purger = false, string dateFin = null)
        {
            // purger : case « Purger avant relance » (table temporaire vidée avant de lancer le batch) ; dateFin : relance de chaque date de l'intervalle
            return _serviceCompteurs.RelancerBatchDiffusionsTv(DateTraitementDiffusionsTv(dateTraitement), chaiCode, purger, DateFinDiffusionsTv(dateFin));
        }
        /// <summary>Compteurs > Diff. TV (hyperviseur), « Relancer le batch » : intégration de l'historique (zips de Traités) dans DIFFUSION_TV.</summary>
        [HttpPost]
        public VMDiffusionTvRelance DiffusionsTv_Integrer(bool recommencer = false, bool temp = false, string chaiCode = null)
        {
            // temp : page Relance diff. TV (DIFFUSION_TV_TEMP) ; chaiCode : une seule chaîne
            return _serviceCompteurs.IntegrerDiffusionsTv(recommencer, temp, chaiCode);
        }
        /// <summary>Compteurs > Diff. TV (hyperviseur) : l'intégration de l'historique est-elle en cours ?</summary>
        [HttpGet]
        public bool DiffusionsTv_IntegrationEnCours(bool temp = false)
        {
            return _serviceCompteurs.IntegrationDiffusionsTvEnCours(temp);
        }
        /// <summary>Compteurs > Diff. TV (hyperviseur), « Arrêter le batch » : arrête l'intégration en cours.</summary>
        [HttpPost]
        public VMDiffusionTvRelance DiffusionsTv_ArreterIntegration(bool temp = false)
        {
            return _serviceCompteurs.ArreterIntegrationDiffusionsTv(temp);
        }
        /// <summary>Compteurs > Relance diff. TV : une relance du batch est-elle en cours ?</summary>
        [HttpGet]
        public bool DiffusionsTv_RelanceEnCours()
        {
            return _serviceCompteurs.RelanceDiffusionsTvEnCours();
        }
        /// <summary>Compteurs > Relance diff. TV, « Arrêter le batch » : arrête la relance en cours.</summary>
        [HttpPost]
        public VMDiffusionTvRelance DiffusionsTv_ArreterRelance()
        {
            return _serviceCompteurs.ArreterRelanceDiffusionsTv();
        }
        /// <summary>Compteurs > Relance diff. TV, « Purge Temp » : vide DIFFUSION_TV_TEMP (les deux sociétés).</summary>
        [HttpPost]
        public int DiffusionsTvTemp_Purger()
        {
            return _serviceCompteurs.PurgerDiffusionsTvTemp();
        }
        /// <summary>Compteurs > Relance diff. TV, « Fichier HTML » : liste HTML de la relance (dossier Relances) pour une date (aaaa-mm-jj).</summary>
        [HttpGet]
        public HttpResponseMessage DiffusionsTvRelance_Html(string dateTraitement)
        {
            DateTime date = DateTraitementDiffusionsTv(dateTraitement);
            string html = _serviceCompteurs.LireHtmlRelanceDiffusionsTv(date);
            if (html == null)
            {
                html = "<html><head><meta charset=\"utf-8\"></head><body>Aucun fichier de relance des diffusions TV pour le "
                    + date.ToString("dd/MM/yyyy") + ".</body></html>";
            }
            HttpResponseMessage reponse = new HttpResponseMessage(HttpStatusCode.OK);
            reponse.Content = new StringContent(html, System.Text.Encoding.UTF8, "text/html");
            return reponse;
        }
        private static DateTime DateTraitementDiffusionsTv(string dateTraitement)
        {
            DateTime date;
            if (!DateTime.TryParseExact(dateTraitement, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out date))
            {
                date = DateTime.Today;
            }
            return date;
        }
        /// <summary>Compteurs > Diff. TV et Relance diff. TV, popup « Cas des non retenues » : liste des cas.</summary>
        [HttpGet]
        public List<VMCasNonRetenuDiffusionTv> DiffusionsTv_CasNonRetenus()
        {
            return _serviceCompteurs.ListeCasNonRetenusDiffusionsTv();
        }
        /// <summary>Popup « Cas des non retenues » : élimine ou rétablit un cas (deux sociétés). Renvoie un message d'erreur, vide si c'est fait.</summary>
        [HttpPost]
        public string DiffusionsTv_EliminerCasNonRetenu(string code, bool elimine)
        {
            return _serviceCompteurs.EliminerCasNonRetenuDiffusionsTv(code, elimine) ?? "";
        }
        /// <summary>« Date fin traitement » (aaaa-mm-jj), null si vide ou invalide.</summary>
        private static DateTime? DateFinDiffusionsTv(string dateFin)
        {
            DateTime date;
            if (!string.IsNullOrWhiteSpace(dateFin) && DateTime.TryParseExact(dateFin, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out date))
            {
                return date;
            }
            return null;
        }
        /// <summary>Compteurs > Diff. TV : valide les diffusions cochées (DITV_ID) au statut « À valider » ou « Non retenue ».</summary>
        [HttpPost]
        public VMDiffusionTvValidation DiffusionsTv_Valider([FromBody] List<decimal> idsDiffusion)
        {
            return _serviceCompteurs.ValiderDiffusionsTv(idsDiffusion);
        }
        /// <summary>Compteurs > Relance diff. TV, « Intégrer la sélection » : même traitement que « Valider la sélection »
        /// sur les lignes cochées (« À valider » / « Non retenue ») de DIFFUSION_TV_TEMP.</summary>
        [HttpPost]
        public VMDiffusionTvValidation DiffusionsTvTemp_Valider([FromBody] List<decimal> idsDiffusion)
        {
            return _serviceCompteurs.ValiderDiffusionsTv(idsDiffusion, temp: true);
        }
        [HttpPost]
        public string ChercherDiffusionTV([FromBody] string strdateDiffusion)
        {
            return _serviceCompteurs.getNameFileHtml(strdateDiffusion);
        }
    }
}