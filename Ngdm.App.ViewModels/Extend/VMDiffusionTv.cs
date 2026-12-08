using System;

namespace Ngdm.App.ViewModels
{
    /// <summary>
    /// Ligne de la table DIFFUSION_TV (écrite par le batch Diffusions TV), affichée dans Compteurs > Diff. TV.
    /// </summary>
    public class VMDiffusionTv
    {
        public decimal DITV_ID { get; set; }
        public DateTime DITV_DATE_TRAIT { get; set; }
        public string SOCI_CODE { get; set; }
        public string CHAI_CODE { get; set; }
        public string DITV_CHAINE { get; set; }
        public DateTime? DITV_DATE_DIFF { get; set; }
        public string DITV_TITRE { get; set; }
        public string DITV_TYPE_PROG { get; set; }
        public string DITV_SAISON { get; set; }
        public string DITV_EPISODE { get; set; }
        public string DITV_CLEEMI { get; set; }
        public decimal? OEUV_ID { get; set; }
        public string DITV_OEUV_TITRE { get; set; }
        public decimal? CPTR_ID { get; set; }
        public string DITV_MODE { get; set; }
        public string DITV_STATUT { get; set; }
        public string DITV_MESSAGE { get; set; }
        public string DITV_AFFAIRES { get; set; }
    }

    /// <summary>
    /// Résultat de la validation des diffusions cochées dans Compteurs > Diff. TV.
    /// </summary>
    public class VMDiffusionTvValidation
    {
        /// <summary>Diffusions « À valider » pour lesquelles un comptage a été créé.</summary>
        public int Validees { get; set; }
        /// <summary>Diffusions « À valider » dont le passage était déjà compté (aucun comptage créé).</summary>
        public int DejaComptees { get; set; }
        /// <summary>Diffusions cochées qui n'étaient pas « À valider » (déjà comptées par le batch) : rien à faire.</summary>
        public int Ignorees { get; set; }
        /// <summary>Messages d'erreur, une ligne par diffusion en échec.</summary>
        public System.Collections.Generic.List<string> Erreurs { get; set; } = new System.Collections.Generic.List<string>();
    }

    /// <summary>
    /// Résultat du bouton « Relancer le batch » (Compteurs > Diff. TV) : le batch est lancé en arrière-plan,
    /// son résultat arrive dans DIFFUSION_TV_TEMP (bouton « Afficher Temp »).
    /// </summary>
    public class VMDiffusionTvRelance
    {
        /// <summary>Le batch a été lancé.</summary>
        public bool Lancee { get; set; }
        /// <summary>Message à afficher à l'utilisateur.</summary>
        public string Message { get; set; }
        /// <summary>Intégration de l'historique : toutes les dates sont déjà intégrées (rien n'a été lancé).</summary>
        public bool ToutIntegre { get; set; }
    }
}
