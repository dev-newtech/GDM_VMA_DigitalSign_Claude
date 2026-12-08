//**********************************************************************************************************
// ************************    Evènement DataBind de la grid  ********************************
// ************************    se déclenche au chargement
//**********************************************************************************************************
function fnSetRemiseDeChequesGrid(e) {
    let gridName = "GridRemiseDeCheques"
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let contentTitle = "Bordereaux de remise de chèques";
    let contentSubTitle = "";
    elemTitleSelector = kendo.format("<div class='pull-left col-md-4' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);

    setGridRemiseDeChequesToolbar("READ")
}

// Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
function setGridRemiseDeChequesToolbar(mode) {

    let btnAjouter = GridToolbarBtnAction("GridRemiseDeCheques", "Ajouter");
    let btnSupprimer = GridToolbarBtnAction("GridRemiseDeCheques", "Supprimer");
    let btnModifier = GridToolbarBtnAction("GridRemiseDeCheques", "Modifier");
    let btnVisualiser = GridToolbarBtnAction("GridRemiseDeCheques", "Visualiser");
    let btnImprimer = GridToolbarBtnAction("GridRemiseDeCheques", "Imprimer");
    let btnComptabiliser = GridToolbarBtnAction("GridRemiseDeCheques", "Comptabiliser");
    let btnFermer = GridToolbarBtnAction("GridRemiseDeCheques", "Fermer");
    switch (mode) {
        case "READ":
            if (btnAjouter)
                btnAjouter.enable(true);

            btnSupprimer.enable(true);
            btnModifier.enable(true);
            btnImprimer.enable(true);
            btnComptabiliser.enable(true);
            btnVisualiser.enable(true);

            break;
        case "ADD":
        case "UPDATE":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnImprimer.enable(false);
            btnComptabiliser.enable(false);
            btnVisualiser.enable(false);
            break;

    }

}
function SelectRemiseDeCheques(e) {
    let grid = $("#GridRemiseDeCheques").data("kendoGrid");
    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_RemiseDeCheques(viewModel);
    // Le viewModel initialement n'est pas éditable
    //viewModelRemiseDeCheques.set("isEditable", false);
    //DEBUG
    viewModelRemiseDeCheques.set("isEditable", false);
    // Gestion des boutons Toobar 
    setGridRemiseDeChequesToolbar("READ");
    // Rendre visible la zone détails
    $("div#BorderauDetail").fadeIn();

}
function fnFermerRemiseDeCheques() {
    // Cacher le formulaire détail
    $("div#BorderauDetail").fadeOut();
    // Cacher la liste synthèse des compteurs
    $("div#BordereauList").fadeOut();
}


function fnAjouterRemiseDeCheques() {
    // Créer une nouvelle instance de clause
    let model = newBordereau();
    // Binding MVVM
    viewModelContext.bindViewModel_RemiseDeCheques(model);
    // Le viewModel devient éditable
    viewModelRemiseDeCheques.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridRemiseDeChequesToolbar("ADD");
    // Rendre visible la zone détails
    $("div#BorderauDetail").fadeIn();
    // scroller au début de la liste
    let grid = $("#GridRemiseDeCheques").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());
}

// Crée une nouvelle instance de la Bordereau
function newBordereau() {
    let item = {
        //BORD_PLAC: 'S',
        BORD_OPER_CODE: currentUserProfile.UserLogin,
        BORD_DATE_CREA: new Date(),
        BORD_DATE_MODI: new Date(),
        IsNewBordereau: true
    }
    return item;
}
function VerrouillageBordereau(item) {
    ShowSpinner();
    $.post({
        url: urlVerrouillageBordereau,
        data: { bordID: item.BORD_ID },
        success: function (response) {
            HideSpinner();
            if (!response.verrouillageBordereau) {
                let msgForçage = "Cette remise de chèque est en cours de modification, souhaitez-vous forcer sa modication ?";
                showDialogYesNo(msgForçage, VerrouillageForce_callBack, item);
            }
        }
    });
}
function VerrouillageForce_callBack(response, item) {
    if (!response)
        return;
    ShowSpinner();
    $.post({
        url: urlVerrouillageForce,
        data: { bordID: item.BORD_ID },
        success: function (response) {
            HideSpinner();
            fnGetBordereauListVisible();
        }
    });
}
function fnModifierRemiseDeCheques() {
    let item = currentDataItem("GridRemiseDeCheques");
    if (item == null)
        return;
    if (item.BORD_COMP_RDC == "O") {
        let msgError = "Vous ne pouvez pas modifier un bordereau comptabilisé";
        showDialogOk(msgError);
        return;
    } else {
        //vu avec sst 10/04/2018 : enlever tous les verrouillages
       // VerrouillageBordereau(item);
        fnGetBordereauListVisible();
    }
}
function fnGetBordereauListVisible() {
    //let bordID = currentDataItem("GridRemiseDeCheques").BORD_ID;
    //if (bordID == null)
    //    return;

    $("div#BordereauDetailListView").fadeOut();
    $("div#BordereauList").slideUp();
    $("div#BorderauDetail").slideUp();
    // Charger la grille des GridBordereauDetail
    // pour faire le read Ajax car maintenant on connaît 
    RefreshGrid("GridBordereauDetail");
    // Montrer la liste des mvtFond(bordereau detail)
    $("div#BorderauDetailList").slideDown();
}
function fnSupprimerRemiseDeCheques() {
    ShowSpinner();
    $.post({
        url: urlRemiseDeChequesBeforeDestroy,
        data: viewModelRemiseDeCheques.getJSON(),
        success: function (rules) {
            HideSpinner();
            if (rules && rules.length > 0) {
                // S'il y a certaines règles de validation de suppression, 
                // il faut les faire accepter toutes par l'utilisateur
                // avant de procéder à la supression
                let rulesSummary = "";
                rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                showDialogOk(rulesSummary);
                return;
            } else {
                // Si aucune règle de validation de suppression n'a été renvoyée
                // Appeler le traitement d'écriture dans la base de données
                let msgValidation = "Etes-vous sûr de vouloir supprimer ce bordereau ?</br>";
                showDialogYesNo(msgValidation, fnSupprimerRemiseDeCheques_CallBack)
            }
        }
    });
}
function fnSupprimerRemiseDeCheques_CallBack(reponse) {
    if (reponse == false) { // L'utilisateur a répondu par Non, on sort
        return;
    }
    ShowSpinner()
    $.post({
        url: urlDestroyRemiseDeCheques,
        data: viewModelRemiseDeCheques.getJSON(),
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("GridRemiseDeCheques");
                $('#BorderauDetail').hide();
            }
        }
    });
}
function fnVisualiserRemiseDeCheques() {
    let item = currentDataItem("GridRemiseDeCheques");
    if (item == null)
        return;
    //alert("hello");
    viewModelRemiseDeCheques.set("isCallFromVisualiser", true)
    fnGetBordereauListVisible();
}
function fnImprimerRemiseDeCheques() {
    let bordItem = currentDataItem("GridRemiseDeCheques");
    if (bordItem == null)
        return;
    if (bordItem.BORD_NB_CHQ > 0) 
    {
        showDialogYesNo("Etes-vous sûr de vouloir imprimer ce bordereau ?", fnRemiseChequesPourUnBordereau_CallBack, bordItem);
    }
    else {
        let msgError = "Aucun chèque n'a été remis sur ce bordereau";
        showDialogOk(msgError);
        return;
    }
}
function fnRemiseChequesPourUnBordereau_CallBack(response, bordItem) {
    //   function fnGetCrystalReport(reportFolder, reportName, reportAppCode, reportKendoTitle, reportParams, remplirTamponMethodName, windowName, exportFormat) {
    let reportParams = [{ paramName: "paramNumBordereau", stiParam: "NumBordereau", paramValue: bordItem.BORD_ID}];
    fnGetCrystalReport('ReportGeneral', 'EditRemiseCheque', 'ED_REM_CH', 'Remise de Chèques', reportParams);
}
function fnComptabiliserRemiseDeCheques() {
    let bordItem = currentDataItem("GridRemiseDeCheques");
    if (bordItem == null)
        return;
    if (bordItem.BORD_ETAT_COMP == "O") {
        let msgError = "Ce bordereau est déjà transférer vous ne pouvez plus le comptabliliser";
        showDialogOk(msgError);
        return;
    }
    if (bordItem.BORD_NB_CHQ > 0) {
        if (bordItem.BORD_COMP_RDC == "O")
        { showDialogYesNo("Etes-vous sûr de vouloir décomptabiliser ce bordereau ?", fnDecomptabiliserBordereau_CallBack, bordItem.BORD_ID); }
        else
        { showDialogYesNo("Etes-vous sûr de vouloir comptabiliser ce bordereau ?", fnComptabiliserBordereau_CallBack, bordItem.BORD_ID); }
    }
    else {
        let msgError = "Aucun chèque n'a été remis sur ce bordereau";
        showDialogOk(msgError);
        return;
    }
}
function fnDecomptabiliserBordereau_CallBack(response, bordID) {
    if (!response) {
        return;
    }
    ShowSpinner()
    $.post({
        url: urlDecomptabiliserBordereau,
        data: { bordID: bordID },
        success: function (response) {
            HideSpinner();
            RefreshGrid("GridRemiseDeCheques");
        }
    });
}
function fnComptabiliserBordereau_CallBack(response, bordID) {
    if (!response) {
        return;
    }
    ShowSpinner()
    $.post({
        url: urlComptabiliserBordereau,
        data: { bordID: bordID },
        success: function (response) {
            HideSpinner();
            MAJbordereau(bordID);
            RefreshGrid("GridRemiseDeCheques");
        }
    });
}
