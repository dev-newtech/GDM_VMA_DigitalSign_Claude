using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Ngdm.App.ViewModels
{
    /// <summary>
    /// Page d'accueil : un film annoncé dans le fichier GDMWeb_ListSortieCine.html
    /// produit chaque mercredi par le batch "SortieCinema".
    /// </summary>
    public class VMSortieCineAccueil
    {
        public string Titre { get; set; }
        public string Realisateur { get; set; }
        public DateTime? DateSortie { get; set; }
        /// <summary>Date telle qu'écrite dans le fichier, si elle n'a pas pu être lue comme une date.</summary>
        public string DateSortieTexte { get; set; }
        public string Producteur { get; set; }
        /// <summary>Société à laquelle le batch a rattaché le film (001 Artmedia, 002 VMA), null si inconnue.</summary>
        public string SociCode { get; set; }
        public List<VMSortieCineTalent> Talents { get; set; } = new List<VMSortieCineTalent>();
        /// <summary>Le batch n'a pas pu rapprocher le film de façon sûre ("à vérifier manuellement").</summary>
        public bool AVerifier { get; set; }
        /// <summary>Nom du fichier d'affiche téléchargé par le batch dans le sous-dossier "Affiches" du dossier daté.</summary>
        public string AfficheFichier { get; set; }
        /// <summary>Adresse de l'affiche calculée par le site web (non enregistrée).</summary>
        [XmlIgnore]
        public string AfficheUrl { get; set; }
    }

    /// <summary>Talent cité dans la liste, avec sa société (couleur dans le fichier du batch).</summary>
    public class VMSortieCineTalent
    {
        public string Nom { get; set; }
        public string SociCode { get; set; }
    }

    /// <summary>Résultat de la lecture de la dernière liste de sorties cinéma.</summary>
    public class VMSortiesCineAccueil
    {
        /// <summary>Dossier racine cherché (clé TmpPathHtmlSortieCine), pour le diagnostic.</summary>
        public string DossierRacine { get; set; }
        /// <summary>Vrai si le dossier racine n'existe pas ou n'est pas lisible par le site.</summary>
        public bool DossierRacineIntrouvable { get; set; }
        /// <summary>Date du dossier lu (AAAAMMJJ), ou null si aucun dossier n'a été trouvé.</summary>
        public DateTime? DateListe { get; set; }
        /// <summary>Vrai si le dossier existe mais ne contient pas GDMWeb_ListSortieCine.html.</summary>
        public bool FichierAbsent { get; set; }
        public List<VMSortieCineAccueil> Films { get; set; } = new List<VMSortieCineAccueil>();
    }
}
