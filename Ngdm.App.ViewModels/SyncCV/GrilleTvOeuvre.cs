using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Ngdm.App.ViewModels.SyncCV
{
    /* 
     Licensed under the Apache License, Version 2.0

     http://www.apache.org/licenses/LICENSE-2.0
     */

    [XmlRoot(ElementName = "CHAINE")]
    public class CHAINE
    {
        [XmlElement(ElementName = "NOMCHAINE")]
        public string NOMCHAINE { get; set; }
        [XmlAttribute(AttributeName = "CLE")]
        public string CLE { get; set; }
    }

    [XmlRoot(ElementName = "CSA")]
    public class CSA
    {
        [XmlElement(ElementName = "NOMCOURT")]
        public string NOMCOURT { get; set; }
        [XmlElement(ElementName = "NOMLONG")]
        public string NOMLONG { get; set; }
    }

    [XmlRoot(ElementName = "ATTRIBUTS")]
    public class ATTRIBUTS
    {
        [XmlElement(ElementName = "PT1")]
        public string PT1 { get; set; }
        [XmlElement(ElementName = "PT2")]
        public string PT2 { get; set; }
        [XmlElement(ElementName = "CLAIR")]
        public string CLAIR { get; set; }
        [XmlElement(ElementName = "DOLBY")]
        public string DOLBY { get; set; }
        [XmlElement(ElementName = "DOLBY51")]
        public string DOLBY51 { get; set; }
        [XmlElement(ElementName = "STEREO")]
        public string STEREO { get; set; }
        [XmlElement(ElementName = "RATIO")]
        public string RATIO { get; set; }
        [XmlElement(ElementName = "STM")]
        public string STM { get; set; }
        [XmlElement(ElementName = "VOST")]
        public string VOST { get; set; }
        [XmlElement(ElementName = "VM")]
        public string VM { get; set; }
        [XmlElement(ElementName = "HD")]
        public string HD { get; set; }
        [XmlElement(ElementName = "INEDIT")]
        public string INEDIT { get; set; }
        [XmlElement(ElementName = "DIRECT")]
        public string DIRECT { get; set; }
        [XmlElement(ElementName = "DIFFERE")]
        public string DIFFERE { get; set; }
        [XmlElement(ElementName = "PREMDIF")]
        public string PREMDIF { get; set; }
        [XmlElement(ElementName = "DERDIF")]
        public string DERDIF { get; set; }
        [XmlElement(ElementName = "REDIF")]
        public string REDIF { get; set; }
        [XmlElement(ElementName = "SENAT")]
        public string SENAT { get; set; }
        [XmlElement(ElementName = "AUDIOVISION")]
        public string AUDIOVISION { get; set; }
    }

    [XmlRoot(ElementName = "FORMAT")]
    public class FORMAT
    {
        [XmlElement(ElementName = "LIBELLE")]
        public string LIBELLE { get; set; }
        [XmlAttribute(AttributeName = "CLE")]
        public string CLE { get; set; }
    }

    [XmlRoot(ElementName = "GENRE")]
    public class GENRE
    {
        [XmlElement(ElementName = "LIBELLE")]
        public string LIBELLE { get; set; }
        [XmlElement(ElementName = "GENRESIMPLIFIE")]
        public string GENRESIMPLIFIE { get; set; }
        [XmlAttribute(AttributeName = "CLE")]
        public string CLE { get; set; }
    }

    [XmlRoot(ElementName = "TEXTE")]
    public class TEXTE
    {
        [XmlElement(ElementName = "LETEXTE")]
        public string LETEXTE { get; set; }
        [XmlAttribute(AttributeName = "TYPE")]
        public string TYPE { get; set; }
        [XmlElement(ElementName = "SOUSTITRE")]
        public string SOUSTITRE { get; set; }
    }

    [XmlRoot(ElementName = "LESTEXTES")]
    public class LESTEXTES
    {
        [XmlElement(ElementName = "TEXTE")]
        public List<TEXTE> TEXTE { get; set; }
    }
    [XmlRoot(ElementName = "MAGAZINEXY")]
    public class MAGAZINEXY
    {
        [XmlElement(ElementName = "SOUSTITRE")]
        public string SOUSTITRE { get; set; }
        [XmlElement(ElementName = "SAISON")]
        public SAISON SAISON { get; set; }
    }

    [XmlRoot(ElementName = "EMISSION")]
    public class EMISSION
    {
        [XmlElement(ElementName = "FORMAT")]
        public FORMAT FORMAT { get; set; }
        [XmlElement(ElementName = "GENRE")]
        public GENRE GENRE { get; set; }
        [XmlElement(ElementName = "MAGAZINEXY")]
        public MAGAZINEXY MAGAZINEXY { get; set; }
        [XmlElement(ElementName = "LESTEXTES")]
        public LESTEXTES LESTEXTES { get; set; }
        [XmlAttribute(AttributeName = "CLEEMI")]
        public string CLEEMI { get; set; }
        [XmlElement(ElementName = "LESPERSONNES")]
        public List<LESPERSONNES> LESPERSONNES { get; set; }
        [XmlElement(ElementName = "NATIONALITE")]
        public NATIONALITE NATIONALITE { get; set; }
        [XmlElement(ElementName = "SERIE")]
        public SERIE SERIE { get; set; }
        [XmlElement(ElementName = "FILMTELEFILM")]
        public FILMTELEFILM FILMTELEFILM { get; set; }
    }

    [XmlRoot(ElementName = "DIFFUSION")]
    public class DIFFUSION
    {
        [XmlElement(ElementName = "DATEHEURE")]
        public string DATEHEURE { get; set; }
        [XmlElement(ElementName = "DUREE")]
        public string DUREE { get; set; }
        [XmlElement(ElementName = "SURTITRE")]
        public string SURTITRE { get; set; }
        [XmlElement(ElementName = "TITRE")]
        public string TITRE { get; set; }
        [XmlElement(ElementName = "SOUSTITREDIF")]
        public string SOUSTITREDIF { get; set; }
        [XmlElement(ElementName = "CSA")]
        public CSA CSA { get; set; }
        [XmlElement(ElementName = "ATTRIBUTS")]
        public ATTRIBUTS ATTRIBUTS { get; set; }
        [XmlElement(ElementName = "EMISSION", IsNullable = true)]
        public EMISSION EMISSION { get; set; }
        [XmlAttribute(AttributeName = "CLE")]
        public string CLE { get; set; }
    }

    [XmlRoot(ElementName = "FONCTION")]
    public class FONCTION
    {
        [XmlElement(ElementName = "LIBELLE")]
        public string LIBELLE { get; set; }
    }

    [XmlRoot(ElementName = "PERSONNE")]
    public class PERSONNE
    {
        [XmlElement(ElementName = "NOM")]
        public string NOM { get; set; }
        [XmlElement(ElementName = "PRENOM")]
        public string PRENOM { get; set; }
        [XmlAttribute(AttributeName = "CLE")]
        public string CLE { get; set; }
    }

    [XmlRoot(ElementName = "LESPERSONNES")]
    public class LESPERSONNES
    {
        [XmlElement(ElementName = "FONCTION")]
        public FONCTION FONCTION { get; set; }
        [XmlElement(ElementName = "PERSONNE")]
        public PERSONNE PERSONNE { get; set; }
    }

    [XmlRoot(ElementName = "NATIONALITE")]
    public class NATIONALITE
    {
        [XmlElement(ElementName = "PAYS")]
        public string PAYS { get; set; }
        [XmlElement(ElementName = "LIBELLE")]
        public string LIBELLE { get; set; }
        [XmlAttribute(AttributeName = "CLE")]
        public string CLE { get; set; }
    }

    [XmlRoot(ElementName = "COULEUR")]
    public class COULEUR
    {
        [XmlElement(ElementName = "LIBELLE")]
        public string LIBELLE { get; set; }
        [XmlAttribute(AttributeName = "CLE")]
        public string CLE { get; set; }
    }

    [XmlRoot(ElementName = "SERIE")]
    public class SERIE
    {
        [XmlElement(ElementName = "COULEUR")]
        public COULEUR COULEUR { get; set; }
        [XmlElement(ElementName = "SAISON")]
        public SAISON SAISON { get; set; }
        [XmlElement(ElementName = "SOUSTITRE")]
        public string SOUSTITRE { get; set; }
        [XmlElement(ElementName = "ANNEEREALISATION")]
        public string ANNEEREALISATION { get; set; }
        [XmlElement(ElementName = "EPISODE")]
        public EPISODE EPISODE { get; set; }
    }

    [XmlRoot(ElementName = "SAISON")]
    public class SAISON
    {
        [XmlElement(ElementName = "LIBELLE")]
        public string LIBELLE { get; set; }
        [XmlElement(ElementName = "NUMERO")]
        public string NUMERO { get; set; }
    }

    [XmlRoot(ElementName = "EPISODE")]
    public class EPISODE
    {
        [XmlElement(ElementName = "LIBELLE")]
        public string LIBELLE { get; set; }
        [XmlElement(ElementName = "NUMERO")]
        public string NUMERO { get; set; }
        [XmlElement(ElementName = "NOMBRE")]
        public string NOMBRE { get; set; }
    }

    [XmlRoot(ElementName = "FILMTELEFILM")]
    public class FILMTELEFILM
    {
        [XmlElement(ElementName = "ANNEEREALISATION")]
        public string ANNEEREALISATION { get; set; }
        [XmlElement(ElementName = "COULEUR")]
        public COULEUR COULEUR { get; set; }
    }

    [XmlRoot(ElementName = "JOURNEE")]
    public class JOURNEE
    {
        [XmlElement(ElementName = "DIFFUSION")]
        public List<DIFFUSION> DIFFUSION { get; set; }
        [XmlAttribute(AttributeName = "DATE")]
        public string DATE { get; set; }
    }

    [XmlRoot(ElementName = "GRILLETV")]
    public class GRILLETV
    {
        [XmlElement(ElementName = "CHAINE")]
        public CHAINE CHAINE { get; set; }
        [XmlElement(ElementName = "JOURNEE")]
        public List<JOURNEE> JOURNEE { get; set; }
        [XmlAttribute(AttributeName = "noNamespaceSchemaLocation", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string NoNamespaceSchemaLocation { get; set; }
        [XmlAttribute(AttributeName = "GRILLETV", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string _GRILLETV { get; set; }
    }


}


