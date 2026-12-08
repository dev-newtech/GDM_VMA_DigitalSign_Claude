using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Entities
{
    /// <summary>
    /// Les objets cross tenant (communs à toutes les abonnés doivent 
    /// implémenter cete interface
    /// </summary>
    public partial class Ident_Contractant : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }

    public partial class Ident_Ecriture : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }

    public partial class Idx_Adresse : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Mot_Supp : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Cle_Adresse : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Idx_Annuaire : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Idx_Contractant : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }

    public partial class Representant_Societe : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }

    public partial class Entreprise : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Qualite_Payeur : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Activite : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Armoire : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Armoire_Mandat : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Categorie_Oeuvre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Categorie_Professionnelle : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Chaine : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Chapitre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class CHARGES_SOCIALES : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Cheveux : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Civilite : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Classe : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Classeur : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Comptage : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Compteur : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Contractant : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Cumul_affaire_paye : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Cumul_affaire_payeur : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Cumul_affaire_payeur_temp : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Cumul_affaire_paye_temp : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Cumul_affaire_stat : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Cumul_affaire_stat_temp : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class DETAIL_GROUP_MAILING : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Detail_modele : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Detail_Planning : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Distributeur : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class dtproperties : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Ecriture : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Exception : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Historique_Producteur : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Historique_Titre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Ident_Oeuvre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Idx_Oeuvre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Incident : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Langue : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Localisation_fiscale : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Metier : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Modele : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Modele_Contrat : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Modele_recap_revenu : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Monnaie : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Mutex_Compta : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Mutex_Ecriture : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Mutex_Ecriture_001 : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Mutex_Ecriture_002 : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Mutex_Ecriture_003 : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Mutex_Fact : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Nationalite : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Nature_Planning : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Oeuvre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class parametres_systeme : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Pays : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Periodicite_Appel : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Remuneration_Metier : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Rubrique : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Rubriques_Modele : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Scenario : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Secteur_Activite : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Situation_Familiale : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Solde_compte_courant : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Solde_compte_courant_temp : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Sous_Type_Compteur : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Specialite : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Sport : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Statut_Clause : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Statut_Contrat : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Statut_Talent : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class sysdiagrams : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Texte_Categorie : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Texte_Lettre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class TVA_Talent : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_adresse : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Compte : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Compteur : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Contrat : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Contrat_Financement_Oeuvre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Date_Reference : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Document_Decompte : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Document_Financement_Oeuvre : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Document_Mandat : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Dossier : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_journal : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Mandat : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Mvt : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Mvt_fond : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_Planning : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Type_remuneration : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Yeux : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Coursier : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }
    public partial class Talent_CV_Synchro : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }

    public partial class Tampon_Edition : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }

    public partial class Type_Talent_Document : IEntity, ICrossSociete { public global::System.String SOCI_CODE { get; set; } }

    
}
