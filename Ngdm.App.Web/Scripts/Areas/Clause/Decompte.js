var currentClauseGlobal = null;
//***********************************************************************************************
// ************************    Crée une nouvelle instance du compteur  ******************************
//***********************************************************************************************

function showListDecompte(currentClause) {
    //.CLAU_ID
    if (!currentClause.CLAU_ID) {
        generateWithModal("Aucune clause sélectionnée.", 'error');
        return;
    }
    if (currentClause.CLAU_ID == 0) {
        generateWithModal("La clause est en création.", 'error');
        return;
    }
    currentClauseGlobal = currentClause;
    let popupTitle = kendo.format("Décomptes de la clause N° {0}"
    , currentClause.CLAU_ID);
    navigationContext.loadUrlPopup(urlDecompteListe, { listMode: "ListDecompteClause" }, popupTitle, 1200, 1000,2);
}



//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridDecompte ********************************
// ************************    se déclenche au 1er chargement
//**********************************************************************************************************
function fnSetDecompteGrid(e) {
    console.log("fnSetDecompteGrid e", e)

    // Affichage initial des boutons toolbar de la grid compteurDetails
    setGridDecompteToolbar("READ")
}

// Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
function setGridDecompteToolbar(mode) {
    let btnAjouter = GridToolbarBtnAction("GridDecompte", "Ajouter");
    let btnModifier = GridToolbarBtnAction("GridDecompte", "Modifier");
    let btnSupprimer = GridToolbarBtnAction("GridDecompte", "Supprimer");
    let btnVisualiser = GridToolbarBtnAction("GridDecompte", "Visualiser");
    let btnEcheance = GridToolbarBtnMenu("GridDecompte", "Echeance_Menu");
    let btnClasser = GridToolbarBtnAction("GridDecompte", "Classer");
    let btnFermer = GridToolbarBtnAction("GridDecompte", "Fermer");

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            btnAjouter.enable(true);
            btnModifier.enable(true);
            btnSupprimer.enable(true);
            btnVisualiser.enable(true);
            $(".btn-menu-container ul[btn-action-id='Echeance_Menu']").data("kendoMenu").enable("li", true);
            btnClasser.enable(true);
            btnFermer.enable(true);
            break;
        case "ADD":
        case "UPDATE":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnModifier.enable(false);
            btnSupprimer.enable(false);
            btnVisualiser.enable(false);
            $(".btn-menu-container ul[btn-action-id='Echeance_Menu']").data("kendoMenu").enable("li", false);
            btnClasser.enable(false);
            btnFermer.enable(false);
            break;
    }
}

function SelectDecompte(e) {
    let grid = $("#GridDecompte").data("kendoGrid");
    var model = grid.dataItem(grid.select());
    if (model.DECO_ID != 0) {
        //Enable Onglet archive
        let tabstripDec = $("#DecompteDetailsTabstrip").data("kendoTabStrip");
        if (tabstripDec != null)
            tabstripDec.enable(tabstripDec.tabGroup.children("li:eq(1)"), true);

        //Binding MVVM
        let viewModel = cloneObject(model);
        viewModelContext.bindViewModel_Decompte(viewModel);
        // Le viewModel initialement n'est pas éditable
        viewModelDecompte.set("isEditable", false);
        // Gestion des boutons Toobar de la GridCompteurDetail
        setGridDecompteToolbar("READ");
        // Rendre visible la zone détails
        $("div#decompteDetail").fadeIn();
        BindDossierArchiveDecompte();
    }
}
function BindDossierArchiveDecompte() {
    $.post({
        url: urlDossierArchiveDecompte,
        data: viewModelDecompte.getJSON(),
        success: function (response) {
            if (response.success == false) {
                generateWithModal(response.errors, "error");
            } else {
                let dataItem = response.data;
                let viewModel = cloneObject(dataItem);
                viewModelContext.bindViewModel_DossierArchiveDec(viewModel);
            }
        }
    });
}
function newDecompte(vmClause) {
    //à compléter
    let item = {
        //  DECO_RANG : vmClause.CLAU_DECO_RANG,
        DECO_ID: 0,
        CLAU_ID: vmClause.CLAU_ID,
        AFFA_ID: vmClause.AFFA_ID,
        SOCI_CODE: vmClause.SOCI_CODE,
        CPTR_ID: vmClause.CPTR_ID,
        DECO_CLAU_REGL_AUTO: vmClause.CLAU_REGL_AUTO,
        CMPT_RANG: null,
        TYPE_REMU_CODE: vmClause.TYPE_REMU_CODE,
        DECO_DATE: null,
        DECO_NOMB: vmClause.CLAU_DECO_NOMB,
        DECO_BASE: null,
        DECO_REFE: null,
        DECO_BENE: null,
        DECO_COMM: "",
        DECO_CLAU_TEXT: vmClause.CLAU_TEXT,
        DECO_CLAU_MON1: vmClause.CLAU_MON1,
        DECO_CLAU_MON2: vmClause.CLAU_MON2,
        DECO_CLAU_MON3: vmClause.CLAU_MON3,
        DECO_CLAU_MON4: vmClause.CLAU_MON4,
        DECO_CLAU_MON5: vmClause.CLAU_MON5,
        DECO_CLAU_MON6: vmClause.CLAU_MON6,
        DECO_CLAU_MON7: vmClause.CLAU_MON7,
        DECO_CLAU_MON8: vmClause.CLAU_MON8,
        DECO_CLAU_SEU1: vmClause.CLAU_SEU1,
        DECO_CLAU_SEU2: vmClause.CLAU_SEU2,
        DECO_CLAU_SEU3: vmClause.CLAU_SEU3,
        DECO_CLAU_SEU4: vmClause.CLAU_SEU4,
        DECO_CLAU_SEU5: vmClause.CLAU_SEU5,
        DECO_CLAU_SEU6: vmClause.CLAU_SEU6,
        DECO_CLAU_SEU7: vmClause.CLAU_SEU7,
        DECO_CLAU_SEU8: vmClause.CLAU_SEU8,
        DECO_CLAU_VUN1: vmClause.CLAU_VUN1,
        DECO_CLAU_VUN2: vmClause.CLAU_VUN2,
        DECO_CLAU_VUN3: vmClause.CLAU_VUN3,
        DECO_CLAU_VUN4: vmClause.CLAU_VUN4,
        DECO_CLAU_VUN5: vmClause.CLAU_VUN5,
        DECO_CLAU_VUN6: vmClause.CLAU_VUN6,
        DECO_CLAU_VUN7: vmClause.CLAU_VUN7,
        DECO_CLAU_VUN8: vmClause.CLAU_VUN8,
        DECO_REMU_APPE: null,
        DECO_REMU_TALE: vmClause.CLAU_DECO_REMU_TALE,
        DECO_COMM_MONT: vmClause.CLAU_DECO_COMM_MONT,
        DECO_COMM_MODE: 'I',
        DECO_COMM_TAUX: null,
        DECO_COMM_APPE: null,
        DECO_ECHE_FAIT: 'N',
        DECO_ECHE_RANG: null,
        DECO_SUPP: 'N',
        TYCT_CODE: vmClause.TYCT_CODE,
        DECO_OPER_CODE: currentUserProfile.UserLogin,
        DECO_DATE_CREA: new Date(),
        DECO_DATE_MODI: new Date(),
        IsNewDecompte: true
    }
    return item;
}

function fnAjouterDecompte() {

    //currentClauseGlobal est recupérer dés le show de
    //la list de decompte 
    let currentStatutClause = currentClauseGlobal.STCL_CODE;

    if (currentStatutClause == "TER") {
        let msgError = "Vous ne pouvez pas ajouter un décompte sur une clause terminée</br>";
        showDialogOk(msgError)
        return
    }
    else {
        // Créer une nouvelle instance du decompte
        let model = newDecompte(currentClauseGlobal);
        // Binding MVVM
        viewModelContext.bindViewModel_Decompte(model);
        // Le viewModel devient éditable
        viewModelDecompte.set("isEditable", true);
        // Gestion des boutons Toobar de la GridCompteurDetail
        setGridDecompteToolbar("ADD");
        // Rendre visible la zone détails
        $("div#decompteDetail").fadeIn();
        scrollToDiv("decompteDetail");
        //div = decompteView not decompteDetail
        //La clause est non terminée
        //Si cette condition est validée 
        //Il faut récupérer le mode de commissionnement 
        //de l’affaire et le type de rémunération de la 
        //clause s informations suivantes depuis la clause.

        viewModelDecompte.set("DECO_COMM_TAUX", currentClauseGlobal.AFFA_COMM_TAUX);
        viewModelDecompte.set("TYPE_REMU_CODE", currentClauseGlobal.TYPE_REMU_CODE);

        // scroller au début de la liste
        let grid = $("#GridDecompte").data("kendoGrid");
        grid.content.scrollTop(grid.tbody.height());
    }
}

function fnModifierDecompte() {
    // Sélection obligatoire d'une ligne
    let idComptage = currentDataField("GridDecompte", "DECO_ID");
    if (idComptage == null)
        return;
    // Le viewModel devient éditable
    viewModelDecompte.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridDecompteToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#decompteDetail").fadeIn();
    scrollToDiv("decompteDetail");

}

function fnSupprimerDecompte() {
    let idComptage = currentDataField("GridDecompte", "DECO_ID");
    if (idComptage == null)
        return;
    if (viewModelDecompte.DECO_SUPP_BOOL == false) {
        showDialogYesNo("Voulez-vous supprimer ce décompte ?", fnDecompteModifiable_CallBack);
    }
    else {
        showDialogYesNo("Voulez vous annuler la suppression logique ?", fnAnnulerSuppLogi_CallBack);
    }
}

function fnDecompteModifiable_CallBack(response) {
    if (response == false) { // l'utilisateur a répondu par non, on sort
        return;

    }
    $.post({
        url: urlDecompteBeforeDestroy,
        data: viewModelDecompte.getJSON(),
        success: function (rules) {
            if (rules && rules.length > 0) {
                let rulesSummary = "";
                rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                showDialogOkCancel(rulesSummary, SuppressionLogique_CallBack);
            } else {
                RefreshGrid("GridDecompte");
                DeleteDecompte();
            }
        }
    });


}
function SuppressionLogique_CallBack(response) {
    if (response == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    setElemProgress("decompteView", true);
    $.post({
        url: urlDecompteSuppLogique,
        data: viewModelDecompte.getJSON(),
        success: function (response) {
            setElemProgress("decompteView", false);
            let dataItem = response.data;
            if (response.success == false) {
                //displaySaveErrors(response.errors);
                generateWithModal(dataItem.dataRule.Message, "error");
            } else {

                viewModelDecompte.set('DECO_SUPP_BOOL', dataItem.DECO_SUPP_BOOL);
                viewModelDecompte.set('DECO_DATE_MODI', dataItem.DECO_DATE_MODI);
                viewModelDecompte.set('DECO_OPER_CODE', dataItem.DECO_OPER_CODE);
                viewModelDecompte.set('DECO_ECHE_RANG', dataItem.DECO_ECHE_RANG);
                viewModelDecompte.set('DECO_ECHE_FAIT_BOOL', dataItem.DECO_ECHE_FAIT_BOOL);
                RefreshGrid("GridDecompte");
            }
        }
    });


}
function fnAnnulerSuppLogi_CallBack(response) {

    if (response == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    /*    tDecompte.Supp = STI_NON
        tDecompte.DateModif = Now
        tDecompte.Operateur = Operateur.Code
        Call cDecompte.ModifDecompte(tDecompte)
        Call ChargeListe
        Call AfficheSelection
      */
    setElemProgress("decompteView", true);
    viewModelDecompte.set('DECO_SUPP_BOOL', false);
    viewModelDecompte.set('DECO_DATE_MODI', new Date());
    //voir avec SST
    //viewModelDecompte.set('DECO_OPER_CODE', );

    $.post({
        url: urlDecompteSave,
        data: viewModelDecompte.getJSON(),
        success: function (response) {
            setElemProgress("decompteView", false);
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                let dataItem = response.data;
            }
        }
    });
}
function DeleteDecompte() {
    $.post({
        url: urlDecompteDestroy,
        data: viewModelDecompte.getJSON(),
        success: function (response) {
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("GridDecompte");
                $('#decompteDetail').fadeOut();
            }
        }
    });
}
function fnFermerDecompte(e) {
    // Fermer la pipup decompte
    navigationContext.closeKendoWindow(2);
}
function fnVisualiserDecompte() {

}
function fnClasserDecompte() {

    // Sélection obligatoire d'une ligne
    let idDecompte = currentDataField("GridDecompte", "DECO_ID");
    if (idDecompte == null)
        return;

    // Cacher la liste des décomptes 
    $("div#decompteListContainer").slideUp();
    // Cacher le détail décomptes 
    $("div#decompteDetail").slideUp();
    //Cacher la tabstrip decompte
    $("div#DecompteTabstrip").hide();
    // Montrer la liste des documents archive decompte
    $("div#archiveDecompte").slideDown();
    // Charger la liste des doc archive decompte
    RefreshGrid("GridDocumentArchiveDec");
}
function saveDecompteData(rules) {
    viewModelDecompte.save(rules);
}
function fnEcheance_MenuDecompte(actionName) {
    //viewModelDecompte.set('NewCreatedEcheanceFromMenu', null);
    switch (actionName) {
        case 'CreerEcheance':
            let itemDecompte = currentDataItem("GridDecompte");
            setElemProgress("decompteListContainer", true);
            $.get({
                url: urlWebApiRefDataBaseUrl + "/GetDecompte",
                data: { idClause: itemDecompte.CLAU_ID, rang: itemDecompte.DECO_RANG },
                success: function (data) {
                    setElemProgress("decompteListContainer", false);
                    if (data.DECO_ECHE_FAIT == 'O') {
                        let message = 'Une échéance a déjà été créée pour ce décompte';
                        showDialogOk(message);
                        return;
                    } else {
                        MAJDecompteAfterCreateEcheance(viewModelDecompte.getJSON());
                    }

                }
            });



            break;
        case 'AnnulerEcheance':
            //aucune echeance n'est crée
            //Appeler la fonction contrepasserEchenace 
            setElemProgress("decompteListContainer", true);
            $.post({
                url: urlAnnulerEcheanceFromDecompte,
                data: { itemDecompte: viewModelDecompte.getJSON() },
                success: function (data) {
                    setElemProgress("decompteListContainer", false);
                    if (data.dataRule.IsValid == false) {
                        generateWithModal(data.dataRule.Message, "success");
                        return;
                    } else {
                        viewModelDecompte.set('DECO_ECHE_RANG', data.DECO_ECHE_RANG);
                        viewModelDecompte.set('DECO_ECHE_FAIT_BOOL', data.DECO_ECHE_FAIT_BOOL);
                        generateWithModal("échéance annulé avec succés", "success");
                        return true;
                    }
                }
            });



            break;
    }

}
function MAJDecompteAfterCreateEcheance(itemDecompte) {
    setElemProgress("decompteListContainer", true);
    $.post({
        url: urlCreateEcheanceFromDecompte,
        data: { itemDecompte: itemDecompte },
        success: function (data) {
            setElemProgress("decompteListContainer", false);
            viewModelDecompte.set('DECO_ECHE_RANG', data.data.ECHE_RANG);
            viewModelDecompte.set('DECO_ECHE_FAIT_BOOL', true);
            generateWithModal(data.dataRule.Message, "success");
            return true;

        }

    });
}
function onSelectDecompteTabStrip(e) {
    var item = currentDataItem("GridDecompte");
    if (item == null) {
        e.preventDefault();
        return;
    }
    if ($(e.item).find("> .k-link").text() == "Archives") {
        if (viewModelDossierArchiveDecompte.IsNewDoss_Archive)
            showDialogOk("Pas de dossier archive Decompte crée !");
    }

}