viewModelPopupContext = {
    saveAffecta(itemAffecta, itemMvtFond, idDiv) {
        //let self = this;
        setElemProgress(idDiv, true);
        $.post({
            url: urlAffecSave,
            data: { itemAffecta: itemAffecta, itemMvtFond: itemMvtFond },
            success: function (response) {
                setElemProgress(idDiv, false);
                if (response.success == false && response.errors) {
                    displaySaveErrors(response.errors);
                } else if (response.success == false && response.errorMessage) {
                    generateWithModal(response.errorMessage, 'error');
                } else {
                    console.log('response Affecta', response)
                    viewModelMvtFond.set('MVTF_SOLD', response.item.MVTF_SOLD);
                    // SST : 04/05/2018
                    // Toket 404	
                    // "Encore une fois 2 mvmts passés en GDM WEB sont non equilibrés 
                    // quand je veux comptabiliser en 
                    // ancienne GDM j'ai à nouveau dû les supprimer et les repasser"
                    switch (idDiv) {
                        case "affectationCommissionView":
                            viewModelAffectationCommission.set("FACT_NUME", response.item.FACT_NUME);
                            break;
                        case "affectationTalentView":
                            viewModelAffectationTalent.set("FACT_NUME", response.item.FACT_NUME);
                            break;
                            //case "affectationODView":
                            //    break;
                    }



                    if (itemAffecta.callFrom == "MvtFond") {
                        navigationContext.closeKendoWindow();
                        RefreshGridWithArgs("GridMvtFond", "SelectDataRowOnLoad", "MVTF_NUME_OPER", response.item.MVTF_NUME_OPER);
                        viewModelMvtFond.set("isEditable", false);
                    } else {
                        navigationContext.closeKendoWindow(2);
                        //instruction obligatoire: en cas d'ajout du mvtf puis ajouter des affectation
                        // le MVTF_NUME_OPER dans jsreadparam est encore undefined
                        viewModelMvtFond.set("MVTF_NUME_OPER", response.item.MVTF_NUME_OPER);
                        viewModelAffectationMultiple.set("isEditable", false);
                        RefreshGrid("GridAffectation");
                    }
                    DataSaved(null, true);
                }
            }
        });
    },
    // Binding MVVM de l'écran popup génération d'ID affaire
    bindViewModel_PopupAffaireId: function () {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelAffaireIdClass.extend();
        viewModelAffaireId = new viewModelClass();

        // bind panel datail to viewModel
        kendo.bind($("div#panelAffaireId"), viewModelAffaireId); //
    },


    // Binding MVVM de l'écran popup copie d'échéance
    bindViewModel_PopupCopyEcheance: function () {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelCopyEcheanceClass.extend();
        viewModelCopyEcheance = new viewModelClass();

        // bind panel datail to viewModel
        kendo.bind($("div#viewCopyEcheance"), viewModelCopyEcheance); //
    },

    // Binding MVVM de l'écran popup Clause Cumul Details
    bindViewModel_PopupClauseCumul: function (dataItem) {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelClauseCumulClass.extend();
        viewModelClauseCumul = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#clauseCumulDetail"), viewModelClauseCumul); //
    },
    // Binding MVVM de l'écran popup Clause Cumul Details
    bindViewModel_PopupCalculRemuTalent: function (dataItem) {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelCalculRemuTalentClass.extend();
        viewModelCalculRemuTalent = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#calculRemuTalentDetail"), viewModelCalculRemuTalent); //
    },
    bindViewModel_PopupAgentClefStat: function (dataItem) {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelAgentClefStatClass.extend();
        //   viewModelClass = viewModelAgentClass.extend();
        viewModelAgentClefStat = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#agentclefstat"), viewModelAgentClefStat); //
    },
    bindViewModel_PopupCalculEntree: function (dataItem) {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelCalculEntreeClass.extend();
        viewModelCalculEntree = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#calculEntree"), viewModelCalculEntree); //
        // 11/09/17 SST& MCA Initialisation des prop du viewModel de calcul
        viewModelCalculEntree.dataBind();
    },
    //bindViewModel_PopupAgentStatistique: function (dataItem) {
    //    let viewModelClass = viewModelAgentStatistiqueClass.extend();
    //    viewModelAgentStatistique = new viewModelClass(dataItem);
    //    // bind panel datail to viewModel
    //    kendo.bind($("div#agentStatistiqueId"), viewModelAgentStatistique); //
    //},
    bindViewModel_PopupRechercheMvtFond: function (dataItem) {
        let viewModelClass = viewModelRechercheMvtFondClass.extend();
        viewModelRechercheMvtFond = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#panelRechercheMvtFond"), viewModelRechercheMvtFond); //
    },
    bindViewModel_PopupRechercheAffaire: function (dataItem) {
        let viewModelClass = viewModelRechercheAffaireClass.extend();
        viewModelRechercheAffaire = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#panelRechercheAffaire"), viewModelRechercheAffaire); //
    },
    bindViewModel_PopupAffectationTalent: function (dataItem) {
        let viewModelClass = viewModelAffectationTalentClass.extend();
        viewModelAffectationTalent = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#affectationTalentView"), viewModelAffectationTalent); //
    },
    bindViewModel_PopupCumulAffectationTalent: function (dataItem) {
        let viewModelClass = viewModelCumulAffectationTalentClass.extend();
        viewModelCumulAffectationTalent = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#cumulAffectationTalentView"), viewModelCumulAffectationTalent); //
    },
    bindViewModel_PopupAffectationCommission: function (dataItem) {
        let viewModelClass = viewModelAffectationCommissionClass.extend();
        viewModelAffectationCommission = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#affectationCommissionView"), viewModelAffectationCommission); //
    },

    bindViewModel_PopupviewModelAffectationOD: function (dataItem) {
        let viewModelClass = viewModelAffectationODClass.extend();
        viewModelAffectationOD = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#affectationODView"), viewModelAffectationOD); //
    },

    bindViewModel_PopupviewModelAffectationOD_REV: function (dataItem) {
        let viewModelClass = viewModelAffectationOD_REVClass.extend();
        viewModelAffectationOD_REV = new viewModelClass(dataItem);
        kendo.bind($("div#affectationOD_RevView"), viewModelAffectationOD_REV); //
    },

    bindViewModel_PopupPreviewAyantDroit: function (dataItem) {
        talentAyantDroitViewModel = new kendo.data.ObservableObject(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#divAyantDroitPopup"), talentAyantDroitViewModel);
        // get tva Hist
        fnFillTVAHistory(dataItem.AYAN_ID);
    },
    bindViewModel_PopupModeleRecapRevenuDetail: function () {
        // Extraire les vrais booleans
        //dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelRecapRevenuDetailClass.extend();
        viewModelRecapRevenuDetail = new viewModelClass();
        // bind panel datail to viewModel
        kendo.bind($("div#ModeleRevenuDetailView"), viewModelRecapRevenuDetail);
        viewModelRecapRevenuDetail.databind();
    },
    bindViewModel_PopupPurgePlanning: function () {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelPurgePlanningClass.extend();
        viewModelPurgePlanning = new viewModelClass();
        // bind panel datail to viewModel
        kendo.bind($("div#panelPurgePlanning"), viewModelPurgePlanning);
    },
    bindViewModel_PopupPlafondTVA: function (dataItem) {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelPlafondTVAClass.extend();
        viewModelPlafondTVA = new viewModelClass(dataItem);
        kendo.bind($("div#panelPlafondTVA"), viewModelPlafondTVA);
    },
    bindViewModel_PopupUpdateIdPlurimedia: function () {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelPlurimediaClass.extend();
        viewModelPlurimedia = new viewModelClass();
        // bind panel datail to viewModel
        kendo.bind($("div#panelOeuvrePlurimedia"), viewModelPlurimedia);
    },
    bindViewModel_PopupGroupeMailing: function () {
        let viewModelClass = viewModelGroupeMailingClass.extend();
        viewModelGroupeMailing = new viewModelClass();
        kendo.bind($("div#panelGroupeMailing"), viewModelGroupeMailing);
    },
    bindViewModel_PopupMAJIDPlurimedia: function (popupArgs) {
        let viewModelClass = viewModelMAJIDPlurimediaClass.extend();
        viewModelMAJIDPlurimedia = new viewModelClass();
        kendo.bind($("div#panelMAJIDPlurimedia"), viewModelMAJIDPlurimedia);
        viewModelMAJIDPlurimedia.set("TITRE_OEUV", popupArgs);
        viewModelMAJIDPlurimedia.set("TITRE_OEUV_MODIF", popupArgs);
    },
    bindViewModel_PopupFACOComment: function () {
        kendo.bind($("div#panelFactureComment"), viewModelFactureCommission);
    },
    bindViewModel_PopupFAREComment: function () {
        kendo.bind($("div#panelFactureComment"), viewModelFactureTalent);
    },
    bindViewModel_PopupRechecheResultatSortiCineDiffTV: function (popupArgs) {
        let viewModelClass = viewModelResultatCineClass.extend();
        viewModelResultatSortiCineDiffTV = new viewModelClass();
        kendo.bind($("div#panelResultatCine"), viewModelResultatSortiCineDiffTV);
    },
}
