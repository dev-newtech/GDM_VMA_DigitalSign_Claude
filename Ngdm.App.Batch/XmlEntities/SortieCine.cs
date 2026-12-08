using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Ngdm.App.Batch.XmlEntities
{
    [XmlRoot(ElementName = "Personne")]
    public class Personne
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
        [XmlAttribute(AttributeName = "prenom")]
        public string Prenom { get; set; }
    }

    [XmlRoot(ElementName = "RoleId")]
    public class RoleId
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "Intervenant")]
    public class Intervenant
    {
        [XmlElement(ElementName = "Personne")]
        public Personne Personne { get; set; }
        [XmlElement(ElementName = "RoleId")]
        public RoleId RoleId { get; set; }
        [XmlAttribute(AttributeName = "ordre")]
        public string Ordre { get; set; }
        [XmlAttribute(AttributeName = "nomDansRole")]
        public string NomDansRole { get; set; }
    }

    [XmlRoot(ElementName = "Film")]
    public class Film
    {
        [XmlElement(ElementName = "Intervenant")]
        public List<Intervenant> Intervenant { get; set; }
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "titre")]
        public string Titre { get; set; }
        [XmlAttribute(AttributeName = "resume")]
        public string Resume { get; set; }
        [XmlAttribute(AttributeName = "duree")]
        public string Duree { get; set; }
        [XmlAttribute(AttributeName = "categorieId")]
        public string CategorieId { get; set; }
        [XmlAttribute(AttributeName = "anneeRealisation")]
        public string AnneeRealisation { get; set; }
        [XmlAttribute(AttributeName = "anneeSortie")]
        public string AnneeSortie { get; set; }
        [XmlAttribute(AttributeName = "nationalite")]
        public string Nationalite { get; set; }
        [XmlAttribute(AttributeName = "diffusionId")]
        public string DiffusionId { get; set; }
        [XmlAttribute(AttributeName = "interdictionId")]
        public string InterdictionId { get; set; }
        [XmlAttribute(AttributeName = "couleurId")]
        public string CouleurId { get; set; }
        [XmlAttribute(AttributeName = "titreOriginal")]
        public string TitreOriginal { get; set; }
        [XmlAttribute(AttributeName = "dateMiseEnSalle")]
        public string DateMiseEnSalle { get; set; }
        [XmlAttribute(AttributeName = "jourMiseEnSalle")]
        public string JourMiseEnSalle { get; set; }
    }

    [XmlRoot(ElementName = "Contenus")]
    public class Contenus
    {
        [XmlElement(ElementName = "Film")]
        public List<Film> Film { get; set; }
    }

    [XmlRoot(ElementName = "Version")]
    public class Version
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
    }

    [XmlRoot(ElementName = "Interdiction")]
    public class Interdiction
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
    }

    [XmlRoot(ElementName = "Theme")]
    public class Theme
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
    }

    [XmlRoot(ElementName = "Categorie")]
    public class Categorie
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
        [XmlAttribute(AttributeName = "abreviation")]
        public string Abreviation { get; set; }
    }

    [XmlRoot(ElementName = "Role")]
    public class Role
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
    }

    [XmlRoot(ElementName = "Couleur")]
    public class Couleur
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
    }

    [XmlRoot(ElementName = "Rubrique")]
    public class Rubrique
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
        [XmlAttribute(AttributeName = "abreviation")]
        public string Abreviation { get; set; }
    }

    [XmlRoot(ElementName = "Diffusion")]
    public class Diffusion
    {
        [XmlAttribute(AttributeName = "id")]
        public string Id { get; set; }
        [XmlAttribute(AttributeName = "nom")]
        public string Nom { get; set; }
    }

    [XmlRoot(ElementName = "ElementsDetaches")]
    public class ElementsDetaches
    {
        [XmlElement(ElementName = "Version")]
        public List<Version> Version { get; set; }
        [XmlElement(ElementName = "Interdiction")]
        public List<Interdiction> Interdiction { get; set; }
        [XmlElement(ElementName = "Theme")]
        public List<Theme> Theme { get; set; }
        [XmlElement(ElementName = "Categorie")]
        public List<Categorie> Categorie { get; set; }
        [XmlElement(ElementName = "Role")]
        public List<Role> Role { get; set; }
        [XmlElement(ElementName = "Couleur")]
        public List<Couleur> Couleur { get; set; }
        [XmlElement(ElementName = "Rubrique")]
        public Rubrique Rubrique { get; set; }
        [XmlElement(ElementName = "Diffusion")]
        public List<Diffusion> Diffusion { get; set; }
    }

    [XmlRoot(ElementName = "FluxAgenda")]
    public class FluxAgenda
    {
        [XmlElement(ElementName = "Contenus")]
        public Contenus Contenus { get; set; }
        [XmlElement(ElementName = "ElementsDetaches")]
        public ElementsDetaches ElementsDetaches { get; set; }
        [XmlAttribute(AttributeName = "dateDebut")]
        public string DateDebut { get; set; }
        [XmlAttribute(AttributeName = "jourDebut")]
        public string JourDebut { get; set; }
        [XmlAttribute(AttributeName = "moisDebut")]
        public string MoisDebut { get; set; }
        [XmlAttribute(AttributeName = "dateFin")]
        public string DateFin { get; set; }
        [XmlAttribute(AttributeName = "jourFin")]
        public string JourFin { get; set; }
        [XmlAttribute(AttributeName = "moisFin")]
        public string MoisFin { get; set; }
        [XmlAttribute(AttributeName = "rubriqueId")]
        public string RubriqueId { get; set; }
        [XmlAttribute(AttributeName = "filtreLieu")]
        public string FiltreLieu { get; set; }
    }
}
