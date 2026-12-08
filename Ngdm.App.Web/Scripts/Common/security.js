// Fabrication client (JS) enum droit

var CST_Droits = {

    STI_DROIT_NO_RESTRICTION: -1,
    //Droit D'accés
    //Droit accés Opérateur
    STI_DROIT_OPER: 0,
    //Droit Reference
    STI_DROIT_CONS_REF: 1,
    STI_DROIT_MAJ_REF: 2,
    //Droit Memo Deal
    STI_DROIT_CONS_MEMODEAL: 3,
    STI_DROIT_MAJ_MEMODEAL: 4,
    //Droit Annuaire
    STI_DROIT_CONS_ANNUAIRE: 5,
    STI_DROIT_MAJ_ANNUAIRE: 6,
    //Droit Comptabilite MG
    STI_DROIT_CONS_COMPT: 7,
    STI_DROIT_MAJ_COMPT: 8,
    //Droit Comptabilite %
    STI_DROIT_CONS_POURCENTAGE: 9,
    STI_DROIT_MAJ_POURCENTAGE: 10,
    // droit validation affaire
    STI_DROIT_VALIDATION_AFFAIRE: 11,
    // droit création texte lettre %
    STI_DROIT_CREATION_TEXTE_LETTRE_PCT: 12,
    // droit édition lettre %
    STI_DROIT_EDITION_LETTRE_PCT: 13,
    // droit créaction modèle de contrat
    STI_DROIT_MODELE_CONTRAT: 14,
    // droits sur l//accès au menu statistiques
    STI_DROIT_STATISTIQUE: 15,
    // droits sur la contrepassation des mouvements de fonds
    STI_DROIT_CONTREPASSER: 16,
    // droits de muter un titre ou un contractant d'une oeuvre sans historiser
    STI_DROIT_MUTER: 17,
    // droits de Mvtf négatif
    STI_DROIT_MVTF_NEGATIF: 18,
    // droits de Mvtf négatif
    STI_DROIT_IMPRESSION_ADRESSE: 19,
    //Course
    STI_DROIT_CONS_COURSE: 20,
    STI_DROIT_MAJ_COURSE: 21,
    STI_DROIT_ACCEPTATION_EXECUTION_COURSE: 22,
    //Archive
    STI_DROIT_CONS_ARCHIVE_AFFAIRE: 23,
    STI_DROIT_MAJ_ARCHIVE_AFFAIRE: 24,
    STI_DROIT_LIEN_CINDOC: 25,

    //Droit Main d'oeuvre
    STI_DROIT_MAIN_D_OEUVRE: 26,

    //Droit Modification contrat
    STI_DROIT_MAJ_CONTRAT: 27,

    //Droit modification Activité catégorie d'oeuvre d'une affaire
    STI_DROIT_MAJ_ACTIVITE_CATEGORIE: 28,

    //Droit De transfert Talent entre deux société
    STI_DROIT_TRANSFERT_TALENT: 29,

    //Droit De transfert Talent entre deux société
    STI_DROIT_AFFICHAGE_OEUVRE_REGR_AFFICHAGE_CHAP: 30,

    //Droit de création de mandat en attente
    STI_DROIT_TALENT_MANDANT_ATTENTE: 31,

    //Droit de visualisation des affaires de deux sociétés
    STI_DROIT_VISUALISATION_AFFAIRE_TOUTE_SOCIETES: 32,

    //Droit de modification de libellé et du type d'échéance dans tous les cas
    STI_DROIT_MODIFICATION_LIB_TYP_ECHE: 33,

    //Droit de recherche affaire par libellé
    STI_DROIT_RECHERCHE_AFFAIRE_LIBELLE: 34,

    //Archive
    STI_DROIT_CONS_ARCHIVE_MANDAT: 35,
    STI_DROIT_MAJ_ARCHIVE_MANDAT: 36,

    //Droit Temporaire qui permet de modifier la socéité d'origine des mandat
    //et de pouvoir créer des Mandats Avenant sans Mandat Attente Avenant
    STI_DROIT_REPRISE_MANDAT: 37,

    //Export talent
    STI_DROIT_EXPORT: 38,

    //Changement de societe
    STI_DROIT_CHG_SOCI: 39,

    //Droit de visualisation des affaires de toutes les sociétés
    STI_DROIT_VISU_AFFAIRE_ALL_SOCIETES: 40,

    // droits sur l//accès au sous menu statistiques(Récap Annuel, Tableau récap commision)
    STI_DROIT_RECAP_STATISTIQUE: 41,

    // droit permettant d'outre passer le verou empechant de choisir une date d'echeance postérieure à 1 an.
    STI_DROIT_SAISIE_ECHEANCE_PLUS_1AN: 42,


    // droit permettant de traiter les sorties cinéma ainsi que les diffision TV.
    STI_DROIT_TRAIT_SORTIE_CINE_DIFFISION_TV: 43,

    // droit permettant de modifier le Taux TVA talent.
    STI_DROIT_MODIF_TVA_TALENT: 44,

    // droit permettant d'ajouter ou mettre a jour un Ayant Droit.
    STI_DROIT_ADD_MODIF_AYANT_DROIT: 45,

    //droit de consultation  des stat des Documents Impayés
    STI_DROIT_STAT_RECAP_CONSULT: 46,

    //droit de consultation  des stat Facturation
    STI_DROIT_CONSULT_STAT_FACT: 47,

    //droit de consultation  des stat Facturation par operateur
    STI_DROIT_CONSULT_OPER_STAT_FACT: 48,

    STI_DROIT_MAX: 49
};


function hasDroit(droit) {
    return currentUserProfile.DroitDomaines.indexOf(droit) != -1;
}


function PeutModifierCompta()
{
    let bModifComptable = false;
    let bModifCommCV = false;

    if (hasDroit(CST_Droits.STI_DROIT_MAJ_COMPT) && !hasDroit(CST_Droits.STI_DROIT_MAJ_REF) )
    {
        bModifComptable = true;
        bModifCommCV = false;
    }
    if (hasDroit(CST_Droits.STI_DROIT_MAJ_MEMODEAL) && !hasDroit(CST_Droits.STI_DROIT_MAJ_REF) && bModifComptable == false)
    {
        bModifComptable = false;
        bModifCommCV = true;
    }

    return { modifCompta: bModifComptable, modifComptaCV: bModifCommCV };
}


function checkIsUserConnected() {
    $.post({
        url: urlIsUserAuthenticated,
        data: {},
        async : false,
        success(data) {
            if (data.isAuthenticated == false) {
                // Renvoie vers la page Login
                switch (currentUserProfile.CurrentApplication) {
                    case 0: // GMD WEB
                        top.location.href = urlLogin;
                        break;
                    case 1: // GDA WEB
                        top.location.href = urlLoginGDA;
                        break;
                }
            }
        }
    });

}