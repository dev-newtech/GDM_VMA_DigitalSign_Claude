using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Enums.Core
{

    public enum EnumListMode
    {
        // Aucun
        ListNone,
        ListParamsChapitre,
        // Affaire
        ListAffaire,
        ListAffaireTalent,
        ListAffaireMgOeuvre,
        ListAffairePrcOeuvre,
        ListAffaireContractant,
        ListAffaireAgent,
        ListAffairePlanning,
        Selector_AffairePlanning, // popup de sélection des affaires pour en affcter une à un planning
        Selector_AffaireTalentCV,// popup de sélection des affaires origines des Références CV.
        Selector_AffaireOrigAffaire,
        // Oeuvre
        ListOeuvre,
        ListOeuvreTalent,
        ListOeuvreContractant,
        ListOeuvreAgent, // Liste des oeuvres de l'agent
        Selector_ListOeuvreDoublons,
        ListOeuvreDocArchiveFinancement,
        Selector_OeuvreTalentCV,// popup de sélection des oeuvres origines des Références CV.
        Selector_OeuvreRegroupement, // popup de sélection des oeuvres groupe des autres oeuvres.
        // Les mode d'ouverture pour sélection DOIVENT IMPERATIVEMENT COMMENCER PAR Selector 
        // Suivi de la Area  destination suivi de la source
        Selector_OeuvreTalentDistinction,
        Selector_OeuvreAffaire,

        // Grid ouvertes depuis un bouton "..." MvvmListSelector
        // et ceci depuis les popup d'éditions MVVM
        MvvmSelector_Talent,
        MvvmSelector_Oeuvre,
        MvvmSelector_Contractant,
        MvvmSelector_Affaire,


        Selector_Talent,

        // Clause
        ListClause,
        ListClauseTalent,
        ListClauseContractant,
        ListClauseAffaire,
        ListClauseAffaireNav, // nav : depuis une autre area
        ListClauseCompteur,
        ListClauseCompteurWithSelection,
        //Mandat
        ListMandat,

        //Agent
        ListAgent,
        ListAgentAffaire,
        ListAgentContractant,
        ListAgentResume,
        // Contractants
        ListContractant,
        ListContractantAffaire,
        Selector_ListContractantDoublons,

        // Affectation des contractants sur l'affaire
        Selector_ContractantCourantAffaire,
        Selector_ContractantCourantNewAffaire,
        Selector_ContractantSubAffaire,
        Selector_ContractantSACDAffaire,

        // Affectation des contractants sur le contractant
        Selector_ContractantRegroupement,
        Selector_ContractantTransfert,


        // Affectation des contractants sur l'oeuvre
        Selector_ContractantInitialOeuvre,
        Selector_ContractantCourantOeuvre,


        // Talent
        ListTalent,
        ListTalentAyDroit,
        ListTalentAgent,
        ListTalentOeuvre,
        ListTalentAffaire,
        ListTalentDoublons,
        Selector_TalentAffaire,
        MvvmSelector_AyDroitEcheance,
        MvvmSelector_AyDroitFacture,
        MvvmSelector_AyDroitEditionRelevDesOperCmptCour,
        ListTalentDocument,

        // Planning
        ListPlanningTalent, // Liste des planning du talent
        ListPlanningAgent, // Liste des planning de l'agent
        ListPlanningOeuvre, // Liste des planning de l'oeuvre
        ListPlanningAffaire, // 11/05/2017 On ne l'uitilise pas car on n'afiche pas
        // les plannings d'une afaire mais uniquemen tles engagements

        // Engagement
        ListEngagementPlanning, // Liste des détails planning (cad engagements) d'un planning (talent, Oeuvre ou agent)
        ListEngagementAffaire, // Liste des engagements de l'affaire


        // Echeance
        ListEcheanceEncaisses,
        ListEcheanceNonSoldees, // retard
        ListEcheanceTalent,
        ListEcheanceContractant,
        ListEcheanceAffaire,
        ListEcheanceOeuvre,
        ListEcheanceAffectation,
        ListEcheanceMvtFond,
        ListEcheanceRepriseAttente,

        // Echeance à utiliser sur les selector du multi-affectation
        MvvmSelector_EcheanceFactureesParAffaire,
        MvvmSelector_EcheanceFactureesParTalent,
        MvvmSelector_EcheanceFactureesParContractant,






        // Encaissement (Affectation)
        ListEncaCommAffaire,
        ListEncaCommTalent,
        ListEncaCommContractant,
        ListEncaCommOeuvre,
        ListEncaCommEcheance, // liste des encaissement commission d'une échéance

        ListEncaTalAffaire,
        ListEncaTalTalent,
        ListEncaTalContractant,
        ListEncaTalOeuvre,
        ListEncaTalEcheance, // liste des encaissement talent d'une échéance

        // Facture
        ListFactureTalentEcheance, // liste des factures talent d'une échéance
        ListFactureCommissionEcheance, // liste des factures commission d'une échéance




        // Distinction
        ListDistinctionTalent,
        ListDistinctionOeuvre,

        // Autres Objets
        ListAyantDroit,
        Selector_AyantDroitTalent,
        // Réference CV
        ListReferenceCV,

        //Compteur     
        ListCompteur,  // Liste principale area Compteur - VB6 Equivalent frmListeCompteur 
        ListCompteurOeuvre, // Liste Compteur Oeuvre  - VB6 Equivalent frmCompteurs
        ListCompteurDetail,// ListeCompteurDetail - VB6 Equivalent frmCompteurDetail
        MvvmSelector_ListCompteurClause, // Liste des compteurs de clause % 

        //Comptage 
        ListComptage,

        //compta
        ListModeMvtFond,
        ListModeContractant,
        ListModeTalent,
        ListModeOeuvre,
        ListModeAffaire,
        ListModeBordereau,
        ListModeAffectationMultiple,
        ListModeRemiseDeCheques,
        ListBordereauDetail,
        ListModelRecapRevenu,

        //selector 
        Selector_AyanDroiMvtFond,
        Selector_ContractantMvtFond,
        Selector_TaleMvtFond,
        //MVVMSelector
        MvvmSelector_MvtFondCHA,
        MvvmSelector_MvtFondCHV,
        MvvmSelector_ListEcheanceFactureeRemuneration,
        MvvmSelector_ListEcheanceFactureeCommission,
        // Decompte
        ListDecompteClause,
        MvvmSelector_ListComptage,
        //GDA
        ListGDATalent,
        ListGDABoite,
        ListDossierAffaire,
        ListDocumentMandat,
        ListDocumentAffaire,
        ListDocumentDecompte,
        ListGDABoiteMandat,
        ListContratPourArchive,
        MvvmSelector_ListContratPourArchive,
        ListMandatsPourUnTalent,
        MvvmSelector_ListMandatsPourUnTalent,
        ListDossierDecompte,
        ListContratAffaire,
        ListModeleContrat,
        ListModeleContratAffaire,
        ListModeleContratMandat,

        ListChampFusionContrat,
        ListChampFusionMandat
    }
}
