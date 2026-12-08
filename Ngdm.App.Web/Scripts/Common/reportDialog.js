/// <reference path="D:\Google Drive\Projets\NGDM\Ngdm.App\Ngdm.App\Ngdm.App.Web\MVVM/report/viewModels/listOeuvre.js" />
/// <reference path="D:\Google Drive\Projets\NGDM\Ngdm.App\Ngdm.App\Ngdm.App.Web\MVVM/report/viewModels/listOeuvre.js" />
// ***************************************************************************
// SDA, SST et AFA 15/05/2017
// Ouverture de popup de saisie des paramètres d'édition Kendo pour
// tout le projet GDM Web
// ATENTION : reportName doit correspondre au non de la vue
// MVVM ".html" et également à l'édition ".trdp"
// ***************************************************************************

function fnShowDialogReport(reportName, popupLevel, popupArgs, popupWidth, popupHeight, isCalledFrom) {

    // appel synchrone pas besoin d'attendre car redirection si pas loggué 
    checkIsUserConnected();

    let droitView = true;
    switch (reportName) {
        case "editionstatistiquerecapitulation":
        case "statistiquePortefeuille":
        case "statistiqueChiffrePeriodique":
            droitView = hasDroit(CST_Droits.STI_DROIT_STATISTIQUE); // DROIT 15
            break;
    }

    // Valider la config
    if (!droitView) {
        generateWithModal("Accès refusé", 'error');
        return;
    }

    if (!popupLevel) {
        popupLevel = 1;
    }

    // Récuprér le config de la popuo
    let reportPopupConfig = fnGetDialogReportConfig(reportName, popupArgs);

    if (popupWidth && popupHeight) {
        reportPopupConfig.popupWidth = popupWidth;
        reportPopupConfig.popupHeight = popupHeight;
    }

    // Valider la config
    if (!reportPopupConfig) {
        generateWithModal("Report popup config missing", 'error');
        return;
    }
    let divDialog = "";
    switch (popupLevel) {
        case 1:  // Premier niveau
        case 2: // Deuxième niveau SST et SDA 19/06/2017 (comme lettreCompteur --> Liste des textes de compteurs)
            divDialog = kendo.format("divKendoWindow[popupLevel='{0}']", popupLevel);
            break;
        default:
            generateWithModal("Report popup level not supported", 'error');
            return;
    }

    // Ouvrir la template MVVM
    let popupReportUrl = kendo.format("{0}/{1}.html", urlMvvmViewsReportBaseUrl, reportName);
    console.log("popupUrl", popupReportUrl);
    let KendoWindowPopup = $("div#" + divDialog).kendoWindow({
        content: {
            url: popupReportUrl,
            type: "GET",
            error: function (xhr, status, error) {
                AjaxError(xhr, status, error);
                KendoWindowPopup.data("kendoWindow").center().close();
            },
        },
        draggable: true,
        modal: true,
        resizable: false,
        visible: false /*don't show it yet*/
    }

    );
    $("div#" + divDialog).data("kendoWindow").title(reportPopupConfig.popupTitle)
        .setOptions({
            width: reportPopupConfig.popupWidth,
            height: reportPopupConfig.popupHeight
        });

    // Au chargement de la popup
    $("div#" + divDialog).data("kendoWindow").bind("refresh", function (e) {
        fnBindReport(reportName, popupArgs);
        //MCA & AFA 29/01/2018
        //Appel de la fiche comptable affaire depuis 
        //le bouton outil de la liste affaires
        //ou bien du menu des editions
        if (typeof (isCalledFrom) != "undefined" && isCalledFrom.toLowerCase() == "outilaffaire") {
            bindingReportViewModelObject.set("isCallFromCompta", false);
        }
    });
    // Montrer la zone pour sélectionner
    $("div#" + divDialog).removeClass("hidden");

    // Ouvrir la fenêtre
    KendoWindowPopup.data("kendoWindow").center().open();
}

function fnShowDialogReportMandatsEnAttenteARelancer(reportName, popupLevel, popupArgs) {
    let msgValidation = "Voulez-vous imprimer une page par agent ?</br>";
    showDialogYesNo(msgValidation, fnShowDialogReportMandatsEnAttenteARelancer_CallBack)
}
function fnShowDialogReportMandatsEnAttenteARelancer_CallBack(reponse) {
    ShowSpinner();
    let paramSautDepage;
    if (reponse == false) {
        paramSautDepage = 'N';
    }
    else {
        paramSautDepage = 'O';
    }
    let reportParams = [{ paramName: "paramSautDepage", stiParam: "SautDePage", paramValue: paramSautDepage }];
    fnGetCrystalReport('ReportGeneral', 'EditListeMandatsEnAttenteARelancer', 'ED_LIS_MAR', 'Liste des mandats en attente à relancer', reportParams);
    HideSpinner();
}


function fnGetDialogReportConfig(reportName, popupArgs) {
    let reportConfigPopupItem = {};
    switch (reportName.toLowerCase()) {

        case "listaffaire":
            reportConfigPopupItem.popupTitle = "Liste des Affaires";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 530;
            break;
        case "listoeuvre":
            reportConfigPopupItem.popupTitle = "Liste des oeuvres";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 520;
            break;
        case "listtalent":
            reportConfigPopupItem.popupTitle = "Liste des talents";
            reportConfigPopupItem.popupWidth = 620;
            reportConfigPopupItem.popupHeight = 700;
            break;
        case "listtalentstrans":
            reportConfigPopupItem.popupTitle = "Liste des Talents Transférés";
            reportConfigPopupItem.popupWidth = 620;
            reportConfigPopupItem.popupHeight = 140;
            break;
        case "listtalentsparspec":
            reportConfigPopupItem.popupTitle = "Liste des Talents par spécialité";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 140;
            break;
        case "listayantdroit":
            reportConfigPopupItem.popupTitle = "Liste des ayants droits";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 140;
            break;
        case "listtalentsparagent":
            reportConfigPopupItem.popupTitle = "Liste des Talents par Agent";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 140;
            break;
        case "listmandat":
            reportConfigPopupItem.popupTitle = "Edition des mandats";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 490;
            break;
        case "listcontractants":
            reportConfigPopupItem.popupTitle = "Edition des contractants";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 440;
            break;
        case "listcadencier":
            reportConfigPopupItem.popupTitle = "Cadencier : inventaire de l'état des clauses";
            reportConfigPopupItem.popupWidth = 780;
            reportConfigPopupItem.popupHeight = 720;
            break;
        case "listaffaireprctsansclausesprct":
            reportConfigPopupItem.popupTitle = "Liste des affaire % sans clauses de pourcentage";
            reportConfigPopupItem.popupWidth = 650;
            reportConfigPopupItem.popupHeight = 390;
            break;
        case "listclausesansdecompte":
            reportConfigPopupItem.popupTitle = "Liste des clauses sans décompte";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 150;
            break;
        case "listdecompteamettereajour":
            reportConfigPopupItem.popupTitle = "Liste des décomptes à mettre à jour";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 150;
            break;
        case "listdecomptenonfacture":
            reportConfigPopupItem.popupTitle = "Liste des décomptes non facturées";
            reportConfigPopupItem.popupWidth = 520;
            reportConfigPopupItem.popupHeight = 150;
            break;
        case "lettreducompteur":
            reportConfigPopupItem.popupTitle = "Lettre du compteur";
            reportConfigPopupItem.popupWidth = 840;
            reportConfigPopupItem.popupHeight = 635;
            break;
        case "listremuparoeuvre":
            reportConfigPopupItem.popupTitle = "Liste des rémunérations supplémentaires par Oeuvre";
            reportConfigPopupItem.popupWidth = 840;
            reportConfigPopupItem.popupHeight = 240;
            break;
        case "listremuparcontractant":
            reportConfigPopupItem.popupTitle = "Liste des rémunérations supplémentaires par Contractant";
            reportConfigPopupItem.popupWidth = 840;
            reportConfigPopupItem.popupHeight = 280;
            break;
        case "listcompteursanscompterecent":
            reportConfigPopupItem.popupTitle = "Liste des compteurs sans compte récent";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 490;
            break;
        case "listremusupppartalent":
            reportConfigPopupItem.popupTitle = "Liste des rémunérations supplémentaires par talent";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 250;
            break;
        case "popuplettrecompteur":
            reportConfigPopupItem.popupTitle = "Lettres du compteur";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 630;
            break;
        case "listfichecomptableaffaire":
            reportConfigPopupItem.popupTitle = "Fiche Comptable Affaire";
            reportConfigPopupItem.popupWidth = 620;
            reportConfigPopupItem.popupHeight = 620;
            break;
        case "listaffaterminenonvalide":
            reportConfigPopupItem.popupTitle = "Liste des affaires validées non terminées";
            reportConfigPopupItem.popupWidth = 560;
            reportConfigPopupItem.popupHeight = 530;
            break;
        case "ndafacture":
            reportConfigPopupItem.popupTitle = "Saisie NDA";
            reportConfigPopupItem.popupWidth = 850;
            reportConfigPopupItem.popupHeight = 850;
            break;
        case "listanniversaire":
            reportConfigPopupItem.popupTitle = "Liste des anniversaires des talents";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 180;
            break;
        case "listcumulimpayesparcontractant":
            reportConfigPopupItem.popupTitle = "Edition du cumul des impayés par contractant";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 495;
            break;
        case "listecheancesfacturees":
            reportConfigPopupItem.popupTitle = "Edition des échéances facturées";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 720;
            break;
        case "listecheancesfactureesimpayees":
            reportConfigPopupItem.popupTitle = "Edition des échéances facturées Impayées";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 870;
            break;
        case "listecheancesnonfacturees":
            reportConfigPopupItem.popupTitle = "Edition des échéances non facturées";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 965;
            break;
        case "duplicatafacture":
            reportConfigPopupItem.popupTitle = "Edition de duplicata de facture";
            reportConfigPopupItem.popupWidth = 500;
            reportConfigPopupItem.popupHeight = 360;
            break;
        case "listrelancefactureparcontractant":
            reportConfigPopupItem.popupTitle = "Lettre de relance";
            reportConfigPopupItem.popupWidth = 500;
            reportConfigPopupItem.popupHeight = 410;
            break;
        case "journaldesfacturesetdesavoirscommissions":
            reportConfigPopupItem.popupTitle = "Journal des Factures et des Avoirs Commissions";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 680;
            break;
        case "journaldesfacturesetdesavoirstalents":
            reportConfigPopupItem.popupTitle = "Journal des Factures et des Avoirs Talents";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 390;
            break;
        case "journaldesprovisions":
            reportConfigPopupItem.popupTitle = "Edition du Journal des provisions";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 172;
            break;
        case "journaldesmouvementsdefondsbancairescomptabilisables":
            reportConfigPopupItem.popupTitle = "Journal des Mouvements de Fonds Bancaires Comptabilisables";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 495;
            break;
        case "journaldesmouvementsdefondsnoncomptabilisables":
            reportConfigPopupItem.popupTitle = "Journal des Mouvements de Fonds Non Comptabilisables";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 370;
            break;
        case "journaldesautresmouvementsdefondscomptabilisables":
            reportConfigPopupItem.popupTitle = "Journal des Autres Mouvements de Fonds Comptabilisables";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 580;
            break;
        case "listdeschaenattentedeventilation":
            reportConfigPopupItem.popupTitle = "Liste des CHA en attente de Ventilation";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 370;
            break;
        case "listdedetaildeventilationdesmvtsdefondscomptabilisables":
            reportConfigPopupItem.popupTitle = "Ventilations des Mouvements de Fonds Comptabilisables";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 370;
            break;
        case "etataidealadeclarationdetvadescommissions":
            reportConfigPopupItem.popupTitle = "Etat d'Aide à la Déclaration de TVA des Commissions";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 210;
            break;
        case "etataidealadeclarationdetvadestalents":
            reportConfigPopupItem.popupTitle = "Etat d'Aide à la Déclaration de TVA des Talents";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 245;
            break;
        case "relevedesoperationsencomptecourant":
            reportConfigPopupItem.popupTitle = "Relevé des opérations en compte courant";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 370;
            break;
        case "talentsoumisatva":
            reportConfigPopupItem.popupTitle = "Talent soumis à TVA";
            reportConfigPopupItem.popupWidth = 400;
            reportConfigPopupItem.popupHeight = 180;
            break;
        case "listmandatsasurveiller":
            reportConfigPopupItem.popupTitle = "Mandats à Surveiller";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 275;
            break;
        case "oeuvressansaffaire":
            reportConfigPopupItem.popupTitle = "Liste des oeuvres sans affaires";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 210;
            break;
        case "listoeuvresmodifiees":
            reportConfigPopupItem.popupTitle = "Liste des oeuvres modifiées";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 440;
            break;
        case "listtalentsetmandats":
            reportConfigPopupItem.popupTitle = "Edition Talents et Mandats";
            reportConfigPopupItem.popupWidth = 650;
            reportConfigPopupItem.popupHeight = 420;
            break;
        case "listtalentsdecedes":
            reportConfigPopupItem.popupTitle = "Liste des Talents Décédés";
            reportConfigPopupItem.popupWidth = 650;
            reportConfigPopupItem.popupHeight = 250;
            break;
        case "listtalentsansaffairedepuis":
            reportConfigPopupItem.popupTitle = "Talents sans affaires";
            reportConfigPopupItem.popupWidth = 450;
            reportConfigPopupItem.popupHeight = 140;
            break;
        case "listtalentaveccvnondemande":
            reportConfigPopupItem.popupTitle = "Talents avec CVs non demandés";
            reportConfigPopupItem.popupWidth = 450;
            reportConfigPopupItem.popupHeight = 170;
            break;
        case "editionduplanning":
            reportConfigPopupItem.popupTitle = "Edition du planning";
            reportConfigPopupItem.popupWidth = 450;
            reportConfigPopupItem.popupHeight = 380;
            break;
        case "declarationmensuelleaumindutravail":
            reportConfigPopupItem.popupTitle = "Déclaration mensuelle au Ministère du Travail";
            reportConfigPopupItem.popupWidth = 450;
            reportConfigPopupItem.popupHeight = 230;
            break;
        case "tableaudesuiviecheances":
            reportConfigPopupItem.popupTitle = "Talbeau de Suivi des échéances";
            reportConfigPopupItem.popupWidth = 590;
            reportConfigPopupItem.popupHeight = 315;
            break;
        case "batchdefacturation":
            reportConfigPopupItem.popupTitle = "Batch de facturation";
            reportConfigPopupItem.popupWidth = 600;
            reportConfigPopupItem.popupHeight = 410;
            break;
        case "statistiqueportefeuille":
            reportConfigPopupItem.popupTitle = "Portefeuille Mensuel";
            reportConfigPopupItem.popupWidth = 500;
            reportConfigPopupItem.popupHeight = 320;
            break;
        case "editionstatistiquerecapitulation":
            reportConfigPopupItem.popupTitle = "Récaputilation annuelle";
            reportConfigPopupItem.popupWidth = 500;
            reportConfigPopupItem.popupHeight = 600;
            break;

        case "listaffairesnontermineessanscontrat":
            if (popupArgs && popupArgs.popupTitle) {
                reportConfigPopupItem.popupTitle = popupArgs.popupTitle;
            }
            reportConfigPopupItem.popupWidth = 450;
            reportConfigPopupItem.popupHeight = 250;
            break;
        case "transfertcvsurweb":
            reportConfigPopupItem.popupTitle = "Transfert des CV";
            reportConfigPopupItem.popupWidth = 400;
            reportConfigPopupItem.popupHeight = 230;
            break;
        case "listrecaprevenus":
            reportConfigPopupItem.popupTitle = "Edition récapitulatif des revenus perçus";
            reportConfigPopupItem.popupWidth = 900;
            reportConfigPopupItem.popupHeight = 700;
            break;

    }
    return reportConfigPopupItem;
}


function fnBindReport(reportName, popupArgs) {
    switch (reportName.toLowerCase()) {
        case "listaffaire":
            // Implémenté dans ~/MVVM/report/viewModels/listAffaire.js
            bindReportListAffaireViewModel(popupArgs);
            break;
        case "listoeuvre":
            // Implémenté dans ~/MVVM/report/viewModels/listOeuvre.js
            bindReportListOeuvreViewModel(popupArgs);
            break;
        case "listtalent":
            // Implémenté dans ~/MVVM/report/viewModels/listOeuvre.js
            bindReportListTalentViewModel(popupArgs);
            break;
        case "listtalentstrans":
            // Implémenté dans ~/MVVM/report/viewModels/listalentstrans.js
            bindReportLisTalentsTransViewModel(popupArgs);
            break;
        case "listtalentsparspec":
            // Implémenté dans ~/MVVM/report/viewModels/listtalentsparspec.js
            bindReportLisTalentsParSpecViewModel(popupArgs);
            break;
        case "listayantdroit":
            // Implémenté dans ~/MVVM/report/viewModels/listayantdroit.js
            bindReportAyantDroitViewModel(popupArgs);
            break;
        case "listtalentsparagent":
            // Implémenté dans ~/MVVM/report/viewModels/listtalentsparspec.js
            bindReportLisTalentsParAgentViewModel(popupArgs);
            break;
        case "listmandat":
            // Implémenté dans ~/MVVM/report/viewModels/listmandat.js
            bindReportListMandatViewModel(popupArgs);
            break;
        case "listcontractants":
            // Implémenté dans ~/MVVM/report/viewModels/listmandat.js
            bindReportLisContractantsViewModel(popupArgs);
            break;
        case "listcadencier":
            // Implémenté dans ~/MVVM/report/viewModels/listmandat.js
            bindReportListCadencierViewModel(popupArgs);
            break;
        case "listaffaireprctsansclausesprct":
            // Implémenté dans ~/MVVM/report/viewModels/listAffairePrctSansClausesPrct.js
            bindReportListAffairePrctSansClausesPrctViewModel(popupArgs);
            break;
        case "listclausesansdecompte":
            // Implémenté dans ~/MVVM/report/viewModels/listclausesansdecompte.js
            bindReportClauseSansDecompteViewModel(popupArgs);
            break;
        case "listdecompteamettereajour":
            // Implémenté dans ~/MVVM/report/viewModels/listdecompteamettereajour.js
            bindReportDecompteMetterAJourViewModel(popupArgs);
            break;
        case "listdecomptenonfacture":
            // Implémenté dans ~/MVVM/report/viewModels/listdecompteamettereajour.js
            bindReportDecompteNonFactureViewModel(popupArgs);
            break;
        case "lettreducompteur":
            // Implémenté dans ~/MVVM/report/viewModels/lettreDuCompteur.js
            bindReportLettreDuCompteurViewModel(popupArgs);
            break;
        case "listremuparoeuvre":
            // Implémenté dans ~/MVVM/report/viewModels/listRemuParOeuvre.js
            bindReportRemuParOeuvreViewModel(popupArgs);
            break;
        case "listremuparcontractant":
            // Implémenté dans ~/MVVM/report/viewModels/listRemuParContractant.js
            bindReportRemuParContractantViewModel(popupArgs);
            break;
        case "listremusupppartalent":
            // Implémenté dans ~/MVVM/report/viewModels/listRemuSuppParTalent.js
            bindReportListRemuSuppParTalentViewModel(popupArgs);
            break;
        case "listcompteursanscompterecent":
            // Implémenté dans ~/MVVM/report/viewModels/listCompteurSansCompteRecent.js
            bindReportListCompteurSansCompteRecentViewModel(popupArgs);
            break;
        case "popuplettrecompteur":
            // Implémenté dans ~/MVVM/report/viewModels/listCompteurSansCompteRecent.js
            bindPopupLettreCompteurViewModel(popupArgs);
            break;
        case "listfichecomptableaffaire":
            // Implémenté dans ~/MVVM/report/viewModels/listFicheComptableAffaire.js
            bindReportListFicheComptableAffaireViewModel(popupArgs);
            break;
        case "listaffaterminenonvalide":
            // Implémenté dans ~/MVVM/report/viewModels/listAffaTermineNonValide.js
            bindReportAffaTermineNonValideViewModel(popupArgs)
            break;
        case "ndafacture":
            // Implémenté dans ~\MVVM\report\viewModels\viewModelNDAFacture.js
            bindReportNDAFactureViewModel(popupArgs)
            break;
        case "listanniversaire":
            // Implémenté dans ~\MVVM\report\viewModels\listAnniversaire.js
            bindReportListAnniversaireViewModel(popupArgs)
            break;
        case "listcumulimpayesparcontractant":
            // Implémenté dans ~\MVVM\report\viewModels\listCumulImpayesParContractant.js
            bindReportListCumulImpayesParContractantViewModel(popupArgs)
        case "listecheancesfacturees":
            // Implémenté dans ~\MVVM\report\viewModels\listEcheancesFacturees.js
            bindReportListEcheancesFactureesViewModel(popupArgs)
            break;
        case "listecheancesfactureesimpayees":
            // Implémenté dans ~\MVVM\report\viewModels\listEcheancesFactureesImpayees.js
            bindReportListEcheancesFactureesImpayeesViewModel(popupArgs)
            break;
        case "listecheancesnonfacturees":
            // Implémenté dans ~\MVVM\report\viewModels\listEcheancesNonFacturees.js
            bindReportListEcheancesNonFactureesViewModel(popupArgs)
            break;
        case "duplicatafacture":
            // Implémenté dans ~\MVVM\report\viewModels\duplicataFacture.js
            bindReportDuplicataFactureViewModel(popupArgs)
            break;
        case "listrelancefactureparcontractant":
            // Implémenté dans ~\MVVM\report\viewModels\listRelanceFactureParContractant.js
            bindReportRelanceFactureParContractantViewModel(popupArgs)
            break;
        case "journaldesfacturesetdesavoirscommissions":
            // Implémenté dans ~\MVVM\report\viewModels\journalDesFacturesEtDesAvoirsCommissions.js
            bindReportJournalDesFacturesEtDesAvoirsCommissionsViewModel(popupArgs)
            break;
        case "journaldesfacturesetdesavoirstalents":
            // Implémenté dans ~\MVVM\report\viewModels\journalDesFacturesEtDesAvoirsTalents.js
            bindReportJournalDesFacturesEtDesAvoirsTalentsViewModel(popupArgs)
            break;
        case "journaldesprovisions":
            // Implémenté dans ~\MVVM\report\viewModels\journalDesProvisions.js
            bindReportJournalDesProvisionsViewModel(popupArgs)
            break;
        case "journaldesmouvementsdefondsbancairescomptabilisables":
            // Implémenté dans ~\MVVM\report\viewModels\journalDesMouvementsDeFondsBancairesComptabilisables.js
            bindReportJournalDesMouvementsDeFondsBancairesComptabilisablesViewModel(popupArgs)
            break;
        case "journaldesmouvementsdefondsnoncomptabilisables":
            // Implémenté dans ~\MVVM\report\viewModels\journalDesMouvementsDeFondsNonComptabilisables.js
            bindReportJournalDesMouvementsDeFondsNonComptabilisablesViewModel(popupArgs)
            break;
        case "journaldesautresmouvementsdefondscomptabilisables":
            // Implémenté dans ~\MVVM\report\viewModels\journalDesAutresMouvementsDeFondsComptabilisables.js
            bindReportJournalDesAutresMouvementsDeFondsComptabilisablesViewModel(popupArgs)
            break;
        case "listdeschaenattentedeventilation":
            // Implémenté dans ~\MVVM\report\viewModels\listDesCHAEnAttenteDeVentilation.js
            bindReportlistDesCHAEnAttenteDeVentilationViewModel(popupArgs)
            break;
        case "listdedetaildeventilationdesmvtsdefondscomptabilisables":
            // Implémenté dans ~\MVVM\report\viewModels\listDeDetailDeVentilationDesMvtsDeFondsComptabilisables.js
            bindReportListDeDetailDeVentilationDesMvtsDeFondsComptabilisablesViewModel(popupArgs)
            break;
        case "etataidealadeclarationdetvadescommissions":
            // Implémenté dans ~\MVVM\report\viewModels\etatAideALaDeclarationDeTVADesCommissions.js
            bindReportEtatAideALaDeclarationDeTVADesCommissionsViewModel(popupArgs)
            break;
        case "etataidealadeclarationdetvadestalents":
            // Implémenté dans ~\MVVM\report\viewModels\etatAideALaDeclarationDeTVADesTalents.js
            bindReportEtatAideALaDeclarationDeTVADesTalentsViewModel(popupArgs)
            break;
        case "relevedesoperationsencomptecourant":
            // Implémenté dans ~\MVVM\report\viewModels\releveDesOperationsEnCompteCourant.js
            bindReportReleveDesOperationsEnCompteCourantViewModel(popupArgs)
            break;
        case "talentsoumisatva":
            // Implémenté dans ~\MVVM\report\viewModels\talentSoumisATVA.js
            bindReportTalentSoumisATVAViewModel(popupArgs)
            break;
        case "listmandatsasurveiller":
            // Implémenté dans ~\MVVM\report\viewModels\listMandatsASurveiller.js
            bindReportListMandatsASurveillerViewModel(popupArgs)
            break;
        case "oeuvressansaffaire":
            // Implémenté dans ~\MVVM\report\viewModels\oeuvresSansAffaire.js
            bindReportListOeuvresSansAffaireViewModel(popupArgs)
            break;
        case "listoeuvresmodifiees":
            // Implémenté dans ~\MVVM\report\viewModels\listOeuvresModifiees.js
            bindReportListOeuvresModifieesViewModel(popupArgs)
            break;
        case "listtalentsetmandats":
            // Implémenté dans ~\MVVM\report\viewModels\listTalentsEtMandats.js
            bindReportListTalentsEtMandatsViewModel(popupArgs)
            break;
        case "listtalentsdecedes":
            // Implémenté dans ~\MVVM\report\viewModels\listTalentsDecedes.js
            bindReportListTalentsDecedesViewModel(popupArgs)
            break;
        case "listtalentsansaffairedepuis":
            // Implémenté dans ~\MVVM\report\viewModels\listTalentSansAffaireDepuis.js
            bindReportListTalentSansAffaireDepuisViewModel(popupArgs)
            break;
        case "listtalentaveccvnondemande":
            // Implémenté dans ~\MVVM\report\viewModels\listTalentAvecCvNonDemande.js
            bindReportListTalentAvecCvNonDemandeViewModel(popupArgs)
            break;
        case "editionduplanning":
            // Implémenté dans ~\MVVM\report\viewModels\editionDuPlanning.js
            bindReportEditionDuPlanningViewModel(popupArgs)
            break;
        case "declarationmensuelleaumindutravail":
            // Implémenté dans ~\MVVM\report\viewModels\declarationMensuelleAuMinDuTravail.js
            bindReportDeclarationMensuelleAuMinDuTravailViewModel(popupArgs)
            break;
        case "tableaudesuiviecheances":
            // Implémenté dans ~\MVVM\report\viewModels\tableauDeSuiviEcheances.js
            bindReportTableauDeSuiviEcheancesViewModel(popupArgs)
            break;
        case "batchdefacturation":
            // Implémenté dans ~\MVVM\report\viewModels\batchDeFacturation.js
            bindBatchDeFacturationViewModel(popupArgs)
            break;
        case "statistiqueportefeuille":
            // Implémenté dans ~\MVVM\report\viewModels\StatistiquePortefeuille.js
            bindReportStatistiquePortefeuille(popupArgs)
            break;
        case "statistiquechiffreperiodique":
            // Implémenté dans ~\MVVM\report\viewModels\statistiqueChiffrePeriodique.js
            bindReportStatistiqueChiffrePeriodique(popupArgs)
            break;
        case "editionstatistiquerecapitulation":
            bindReportEditionStatistiqueRecapitulation(popupArgs)
            break;
        case "listaffairesnontermineessanscontrat":
            // Implémenté dans ~\MVVM\report\viewModels\listAffairesNonTermineesSansContrat.js
            bindReportAffairesNonTermineesSansContrat(popupArgs)
            break;
        case "transfertcvsurweb":
            // Implémenté dans ~\MVVM\report\viewModels\transfertCvSurWeb.js
            bindReportTransfertCvSurWeb(popupArgs)
            break;
        case "transfertcvsurweb":
            // Implémenté dans ~\MVVM\report\viewModels\transfertCvSurWeb.js
            bindReportTransfertCvSurWeb(popupArgs)
            break;
        case "listrecaprevenus":
            // Implémenté dans ~\MVVM\report\viewModels\listRecapRevenus.js
            bindRecapRevenusViewModel(popupArgs)
            break;
        case "liststatistiqueagent":
            // Implémenté dans ~\MVVM\report\viewModels\listRecapRevenus.js
            bindReportAgentStatistiqueViewModel(popupArgs)
            break;

    }
}


function fnShowRefDataReport(tableName, reportTitle) {
    let nbCol = 0;
    switch (tableName) {

        // Report 2 Col
        case "Categorie_Professionnelle":
        case "Cheveux":
        case "Yeux":
        case "Langue":
        case "Monnaie":
        case "Nationalite":
        case "Pays":
        case "Situation_Familiale":
        case "Specialite":
        case "Sport":
        case "Type_Contrat":
        case "Type_Document_Mandat":
        case "Type_Document_Decompte":
            nbCol = 2;
            break;

        // Report 3 Col
        case "Type_adresse":
            nbCol = 3;
            break;

        // Report 4 Col
        case "Assistante":
        case "CHARGES_SOCIALES":
        case "Contact_compta":
        case "Contact_juridique":
        case "Distributeur":
        case "Metier":
        case "Modele":
        case "Contact_presse":
        case "Remuneration_Metier":
        case "Repertoire":
            nbCol = 4;
            break;

        // Report 5 Col
        case "Civilite":
        case "Chaine":
        case "Compte_utilisable_Compte":
        case "Compte_utilisable_Banque":
        case "Journal":
        case "Localisation_fiscale":
        case "Secteur_Activite":
        case "Sous_Type_Compteur":
            nbCol = 5;
            break;

        // Report 6 Col
        case "Activite":
        case "Rubrique":
        case "Type_remuneration":
            nbCol = 6;
            break;

        // Report 7 Col
        case "TVA_Talent":
            nbCol = 7;
            break;

        // Report 8 Col
        case "Categorie_Oeuvre":
            nbCol = 8;
            break;

        // Report 11 Col
        case "TVA":  // tableName "Codes TVA commission"
            nbCol = 11;
            break;
    }

    let reportName = kendo.format("RefData{0}Column", nbCol.toString());

    // Action : public ActionResult ReportRefData(string id, string tableName, string listTitle)
    // Url : ~/Editions/ReportClient/ReportRefData/{0}?tableName={1}&listTitle={2}
    let urlReport = kendo.format(urlReportRefData, reportName, tableName, reportTitle);

    // Ouverture de la fenêtre dans un nouvel onglet du navigateur 
    window.open(urlReport, "editionRefData");

}

// 18/09/2017 MCH/SDA
function fnShowReport(reportName) {

    let reportConfig = {};
    switch (reportName) {
        case 'ResumeTalent':
            // Définition des membres de base
            let selectedTalent = currentDataItem("GridTalent");
            reportConfig = {
                reportName: "ResumeTalentAgent",
                reportKendoTitle: "ResumeTalentAgent",
                reportParams: [{ paramName: "IdTalent", paramValue: selectedTalent.TALE_ID },
                { paramName: "TALENOM", paramValue: selectedTalent.TALE_PSEU_NOM },
                { paramName: "TALEPREN", paramValue: selectedTalent.TALE_PSEU_PREN },]
            }
            break;
        case 'ResumeAgent':
            // Définition des membres de base
            let selectedAgentResume = currentDataItem("GridAgent");

            reportConfig = {
                reportName: "ResumeAgent",
                reportKendoTitle: "ResumeAgent",
                reportParams: [{ paramName: "CodeAgent", paramValue: selectedAgentResume.AGEN_CODE },
                ]
            }
            break;


    }

    // Ouverture de la fenêtre dans un nouvel onglet du navigateur 
    window.open("about:blank", "editionWindowKendo");



    // Récupérer les params du viewModel
    let reportConfigItem = JSON.stringify(reportConfig)

    //Alimenter le chamsp hidden
    $("#frmPostReportParam  input#reportParam").val(reportConfigItem);

    $("#frmPostReportParam")[0].target = "editionWindow";
    $("#frmPostReportParam")[0].method = "POST";
    $("#frmPostReportParam")[0].action = urlReportBaseViewResume;
    $("#frmPostReportParam")[0].submit();
}


function fnGetCrystalReport(reportFolder, reportName, reportAppCode, reportKendoTitle, reportParams, remplirTamponMethodName, windowName, exportFormat) {

    let reportConfig = {
        reportName: reportName,
        reportFolder: reportFolder,
        reportAppCode: reportAppCode,
        reportKendoTitle: reportKendoTitle,
        reportParams: reportParams,
        remplirTamponMethodName: remplirTamponMethodName,
        windowName: windowName,
        reportExportFormat: exportFormat
    };
    //AFA 07/12/2017 
    //amélioration de l'affectation de reportConfig.reportParams 
    //si reportParams n'est pas passé en param alors on initialise par []
    //sinon on le garde telqu'il est
    // l'ancienne version au dessous
    if (!reportParams) {
        reportParams = [];
    }
    reportConfig.reportParams = reportParams;
    /*
    switch (reportName) {
        case 'EditionLog':
        case 'EditionRib':
            // Si besoin d eparamètres, alors les ajouter ici
            reportConfig.reportParams = [];
            break;
        case "AvisEnvoiCNE":
        case "AvisEnvoiCNE001":
        case "AvisEnvoiCNE002":
        case "AvisEnvoiREV":
        case "AvisEnvoiEDT":
        case "AvisEnvoiEDT001":
        case "AvisEnvoiEDT002":
        case "AvisEnvoiVDC":
        case "AvisEnvoiVDC001":
        case "AvisEnvoiVDC002":
        case "EditListeOeuvresModifiees":
            reportConfig.reportParams = reportParams;
            break;
    }
    */
    // Récupérer les params du viewModel
    let reportConfigItem = JSON.stringify(reportConfig)

    //Alimenter le chamsp hidden
    let targetWindow = null;

    let sendReportMail = false;
    let paramMail = _.find(reportConfig.reportParams, function (item) { return item.paramName == "AvecMailing" });

    if (paramMail != null) {
        sendReportMail = paramMail.paramValue;
    }

    if (sendReportMail) {
        ShowSpinner();
        $.post({
            url: urlSaveCrystalReportAsPdf,
            data: reportConfig,
            success(data) {
                HideSpinner();
                if (!data.success) {
                    console.log("error", data.message)
                    generateWithModal("Echec du chargement/envoi par mail de l'édition", "error");
                }
                else {
                    generateWithModal("Edition correctement envoyée par mail à votre adresse de messagerie \"" + currentUserProfile.UserEmail + "\"", "success");
                }
            }
        });
    }
    else {
        // Ouverture de la fenêtre dans un nouvel onglet du navigateur 
        if (windowName == null) {
            targetWindow = kendo.format("editionWindowCrystal_{0}", reportName);
        } else {
            targetWindow = kendo.format("editionWindowCrystal_{0}", windowName);
        }
        window.open("about:blank", targetWindow);
        $("#frmPostReportParam  input#reportParam").val(reportConfigItem);
        $("#frmPostReportParam")[0].target = targetWindow;
        $("#frmPostReportParam")[0].method = "POST";
        $("#frmPostReportParam")[0].action = urlReportCrystalRender;
        $("#frmPostReportParam")[0].submit();

    }


}

function fnGetCrystalReportTableauRecapitulatifCommissionHT() {

    if (hasDroit(CST_Droits.STI_DROIT_STATISTIQUE) == false)  // DROIT 15
    {
        generateWithModal("Accès refusé", 'error');
        return;
    }

    let reportFolder = "ReportStat";
    let reportName = "EditRecapCommission";
    let reportAppCode = "ED_REC_COM";
    //Tableau Recap********************************
    //Dernier jour de l'année précédente
    let previousDateDebutExercice = getJsonDate(new Date((new Date(getJsonDate(currentUserProfile.SocieteExercieCourantDebut))).setDate(0)))
    let reportKendoTitle = "TABLEAU RECAPITULATIF COMMISSIONS H.T FACTUREES PAR AGENT AU";
    let reportParams = [{ paramName: "dateDebutExercice", stiParam: "dateDebutExercice", paramValue: getJsonDate(previousDateDebutExercice) },
    { paramName: "displayDateDebutExercice", stiParam: "displayDateDebutExercice", paramValue: getJsonDate(previousDateDebutExercice) }];
    let dateDebutExercice = getJsonDate(currentUserProfile.SocieteExercieCourantDebut);

    //1
    fnGetCrystalReport(reportFolder, reportName, reportAppCode, reportKendoTitle, reportParams, null, "editionWindowCrystal_1");

    //Factures Impayées exercice Préc.*************************************
    reportName = "EditRecapFactureNonSoldees";
    reportKendoTitle = "Renseignée dans la setReportParamHeader de ReportClientController";
    reportParams = [{ paramName: "dateDebutExercice", stiParam: "dateDebutExercice", paramValue: getJsonDate(dateDebutExercice) },
    { paramName: "displayDateDebutExercice", stiParam: "displayDateDebutExercice", paramValue: getJsonDate(previousDateDebutExercice) }];
    //2
    fnGetCrystalReport(reportFolder, reportName, "ED_REC_2", reportKendoTitle, reportParams, null, "editionWindowCrystal_2");

    reportName = "EditRecapFactureNonSoldeesParAgent";
    reportKendoTitle = "Renseignée dans la setReportParamHeader de ReportClientController";
    //3
    fnGetCrystalReport(reportFolder, reportName, "ED_REC_3", reportKendoTitle, reportParams, null, "editionWindowCrystal_3");

    reportParams = [{ paramName: "dateDebutExercice", stiParam: "dateDebutExercice", paramValue: getJsonDate(dateDebutExercice) }];
    reportName = "EditRecapFactureNonSoldees";
    reportKendoTitle = "Liste des factures clients depuis le ";

    //4
    let nextDateDebutExercice = getJsonDate(new Date((new Date()).setDate((new Date()).getDate() + 1)));
    reportParams = [{ paramName: "dateDebutExercice", stiParam: "dateDebutExercice", paramValue: getJsonDate(nextDateDebutExercice) },
    { paramName: "displayDateDebutExercice", stiParam: "displayDateDebutExercice", paramValue: getJsonDate(dateDebutExercice) },
    { paramName: "dateFinExercice", stiParam: "dateFinExercice", paramValue: getJsonDate(dateDebutExercice) }];

    fnGetCrystalReport(reportFolder, reportName, "ED_REC_4", reportKendoTitle, reportParams, null, "editionWindowCrystal_4");
    reportName = "EditRecapFactureNonSoldeesParAgent";
    reportKendoTitle = "Liste des factures clients depuis le ";
    //5
    fnGetCrystalReport(reportFolder, reportName, "ED_REC_5", reportKendoTitle, reportParams, null, "editionWindowCrystal_5");

}


function EditRecapCommission2021(d) {
    let reportFolder = "ReportStat";
    let reportName = "EditRecapCommission";
    let reportAppCode = "ED_REC_COM";
    //Tableau Recap********************************
    //Dernier jour de l'année précédente
    let previousDateDebutExercice = getJsonDate(new Date((new Date(getJsonDate(currentUserProfile.SocieteExercieCourantDebut))).setDate(0)))
    let reportKendoTitle = "TABLEAU RECAPITULATIF COMMISSIONS H.T FACTUREES PAR AGENT AU";
    let reportParams = [{ paramName: "datestat", stiParam: "datestat", paramValue: d },
    { paramName: "dateDebutExercice", stiParam: "dateDebutExercice", paramValue: getJsonDate(previousDateDebutExercice) },
    { paramName: "displayDateDebutExercice", stiParam: "displayDateDebutExercice", paramValue: getJsonDate(previousDateDebutExercice) }];
    let dateDebutExercice = getJsonDate(currentUserProfile.SocieteExercieCourantDebut);

    //1
    fnGetCrystalReport(reportFolder, reportName, reportAppCode, reportKendoTitle, reportParams, null, "editionWindowCrystal_1");

}

//affiche directement les editions et SANS REMPLIR LA TABLE TAMPON
function fnDisplayReportCrystal(reportConfigItem, windowTitle) {
    //affiche directement les editions et SANS REMPLIR LA TABLE TAMPON
    //displayReportCrystal affiche directement les editions et SANS REMPLIR LA TABLE TAMPON
    windowTitle = kendo.format("editionWindow{0}", windowTitle);
    var newWindow = window.open("about:blank", windowTitle);
    // Post fixer ReportGeneral
    //Alimenter le chamsp hidden
    $("#frmPostReportParam  input#reportParam").val(reportConfigItem);
    $("#frmPostReportParam")[0].target = windowTitle;
    $("#frmPostReportParam")[0].method = "POST";
    $("#frmPostReportParam")[0].action = urlDisplayReportCrystalRender;
    $("#frmPostReportParam")[0].submit();
}