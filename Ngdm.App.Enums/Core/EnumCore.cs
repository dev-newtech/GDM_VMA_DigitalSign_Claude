using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Core
{

    public enum EnumCurrentApplication
    {
        AccessGDM,
        AccessGDA
    }

    public enum EnumListType
    {
        // Operateur
        OperateurType,
        OperateurGroupe,

        // Affaire
        AffaireModeCommissionnement,
        AffaireTypeContrat,
        AffaireTypeTerminaison,
        AffaireEtat,
        AffaireEngagementNature,
        AffaireSociete,
        AffaireSelection,
        //Talent
        TalentEtat,
        TalentSpecialiteInclureListe,
        TalentSelection,
        //Entreprise
        EntrepriseNames,

        MoisInt,
        Mois,
        Trimestre,

        EcheanceAffichage,
        EcheanceCritereType,
        EcheanceCritereTypeStandard,
        EcheanceCritereTypeRetard,
        EcheanceCritereEtat,
        EcheanceCritereFacturation,

        // TalentCV
        OrigineReferenceCV,


        // Contartant   : Liste des valeurs de sélection
        ContractantSelection,
        // Agent   : Liste des valeurs de sélection
        AgentSelection,
        //clause
        StatutClause,
        // Compteur
        StatutCompteur,
        //compta
        FiltreMvtFnd,
        //pour remplir le combo dont la data source est 
        //affectationListDataSource codé dans viewmodelMvtFond
        TypeAffectationMono,
        Nature,
        TypeTerminaison,

        TypeContrat


    }

    public enum EnumListQuery
    {
        ENTREPRISES,
        MOTS_CLES,
        SPORTS,
        LANGUES,
        SocieteFiltre
    }
    public enum EnumBatchType
    {
        BATCH_ECRITURE,
        BATCH_FACTURE,
        BATCH_COMPTA
    }
    public enum EnumListRowUpDown
    {
        UP,
        DOWN,
        TOP,
        BOTTOM
    }

    public enum EnumDataItemPickerLayout
    {
        Default, // 1 row avec DataMember, btn et DataText
        DefaultLong, // 1 row avec DataMember, btn et DataText avec libelle Long
        OnlyId, // 1 row avec uniquement DataMember, btn
        TowRows // 1 row avec uniquement DataMember, btn et 1 row en-dessous avec DataText
    }
    // Type de client template

    public enum EnumBootStrapColor
    {
        Default,
        Primary,
        Success,
        Info,
        Warning,
        Danger,
        Purple,
        Pink,
        Inverse
    }
    public enum EnumBootStrapTextType
    {
        Label,
        Badge
    }

    public enum EnumFactureTalentAction
    {
        CreationDemandeFact = 0,
        CreationDemandeAvoir = 3,
        CreationDemandeAppEche = 8,
        CreationDemandeAnnulationAppEche = 11,

        ModificationDemandeFacture = 1,
        ModificationDemandeAvoir = 4,
        ModificationDemandeAppEche = 9,
        ModificationDemandeAnnulationAppEche = 12,

        RevisionFacture = 2,
        RevisionAppEche = 10,
        RevisionAvoirTalent = 5,
        RevisionAnnuAppelEche = 13,

        EditionFactureTalent = 6,
        EditionAvoirTalent = 7,
        EditionAppelEcheTalent = 14,
        EditionAnnulationAppelEcheTalent = 16,

        Reprise = 17,
        /* SST  Uniquueent Patch de données  */
        CorrectionEcheance = 18
    }
    public enum EnumFactureCommissionAction
    {

        CreationDemandeFactComm = 0,
        ModificationDemandeFactComm = 1,
        RevisionFactComm = 2,
        CreationDemandeAvoirComm = 3,
        ModificationDemandeAvoirComm = 4,
        RevisionFactAvoirComm = 5,
        EditionFactureComm = 6,
        EditionAvoirComm = 7,
        Reprise = 8,
        Autre = 10,
        /* SST  Uniquueent Patch de données  */
        CorrectionEcheance = 11

    }
    public enum EnumFactureTalentDbSave
    {
        READ,
        ADD,
        UPDATE
    }
    public enum EnumFactureCommissionDbSave
    {
        READ,
        ADD,
        UPDATE
    }

    public enum EnumTypePersonne
    {
        ACTEUR_NORMAL = 0,
        ACTEUR_RETRAITE = 1,
        ACTEUR_ETRANGE = 2,
        AYANT_DROIT = 3
    }
    public enum ConstantesCoteCompletion
    {
        cocGauche = 0,
        cocDroite = 1
    }
    public enum EnumDocumentArchiveAction
    {
        ModificationDocumentArchive,
        CreationDocumentArchive
    }

    public enum EnumMandatAction
    {
        ModificationMandat,
        CreationMandat,
        CreationAvenant
    }
    public enum EnumTypeEcheance
    {
        STI_POURCENTAGE = 0,
        STI_MINIMUM_GARANTI_ET_VALOIR_POURCENTAGE = 1
    }
    public enum EnumTypeEcriture
    {
        CREDIT = 0,
        DEBIT = 1
    }
}
