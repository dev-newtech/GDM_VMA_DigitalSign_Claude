
function fnSetOeuvreArchiveGrid(e) {
    let gridName = e.sender.element.attr('id');
    //if (viewModelOeuvre && viewModelOeuvre.isEditable == false) {
    setGridOeuvreArchiveToolbar('READ');
    //}
}
// Gestion des boutons toolBar de la grid GridOeuvreArchive en fonction du mode
function setGridOeuvreArchiveToolbar(mode) {
    let grid = getKendoGrid("GridOeuvreArchive");
    if (grid == null) {
        return;
    }
    let btnAjouter = GridToolbarBtnAction("GridOeuvreArchive", "Ajouter");
    let btnModifier = GridToolbarBtnAction("GridOeuvreArchive", "Modifier");
    let btnVisualiser = GridToolbarBtnAction("GridOeuvreArchive", "Visualiser");
    let btnSupprimer = GridToolbarBtnAction("GridOeuvreArchive", "Supprimer");
    let btnNumeriser = GridToolbarBtnAction("GridOeuvreArchive", "Numeriser");
    let btnUploader = GridToolbarBtnAction("GridOeuvreArchive", "Uploader");



    if (viewModelOeuvre && viewModelOeuvre.isEditable == false) {
        btnAjouter.enable(false);
        btnModifier.enable(false);
        btnVisualiser.enable(false);
        btnNumeriser.enable(false);
        btnSupprimer.enable(false);
        btnUploader.enable(false);
        return;
    }

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if ($("#GridOeuvreArchive").data("kendoGrid").dataSource.total() == 0) {
                btnAjouter.enable(true);
                btnModifier.enable(false);
                btnVisualiser.enable(false);
                btnNumeriser.enable(false);
                btnUploader.enable(false);
                btnSupprimer.enable(false);
            } else {
                btnAjouter.enable(true);
                btnModifier.enable(true);
                if (viewModelDocumentArchiveFinance != null) {
                    if ((viewModelDocumentArchiveFinance.DOAR_NUME_STAT == 'O') ||
                        (viewModelDocumentArchiveFinance.DOAR_NUME_STAT == 'E')) {
                        btnVisualiser.enable(true);
                        btnNumeriser.enable(false);
                        btnUploader.enable(false);
                    } else {
                        btnVisualiser.enable(false);
                        btnNumeriser.enable(true);
                        btnUploader.enable(true);
                    }
                }
                btnSupprimer.enable(true);

            }
            break;
        case "ADD":
        case "UPDATE":
            btnAjouter.enable(false);
            btnModifier.enable(false);
            btnVisualiser.enable(false);
            btnNumeriser.enable(false);
            btnUploader.enable(false);
            btnSupprimer.enable(false);
            break;
    }
}

function SelectDocumentArchiveFinance() {
    let dataItem = currentDataItem("GridOeuvreArchive")
    let model = cloneObject(dataItem);
    viewModelContext.bindViewModel_OeuvreArchive(model);
    viewModelDocumentArchiveFinance.set("isEditable", false);
    setGridOeuvreArchiveToolbar("READ");
    // Rendre visible la zone détails
    $("div#DocumentArchiveFinanceDetail").fadeIn();
}

function newDocumentArchiveFinancement() {
    let item = {
        OEUV_ID: viewModelOeuvre.OEUV_ID,
        DOSS_RANG: viewModelOeuvre.Dossier_Archive_Financement.DOSS_RANG,
        DOSS_TYPE: viewModelOeuvre.Dossier_Archive_Financement.DOSS_TYPE,
        DOAR_NUME_STAT: 'N',
        DOAR_DATE_DOCU: new Date(),
        DOAR_DATE_CLASS: new Date(),
        DOAR_OPER_CODE: currentUserProfile.UserLogin,
        DOAR_DATE_MODI: new Date(),
        DOAR_DATE_CREA: new Date(),
        IsNewDoc_Archive_FIN: true
    }
    return item
}
function fnAjouterOeuvreArchive() {
    let model = newDocumentArchiveFinancement();
    // Binding MVVM
    viewModelContext.bindViewModel_OeuvreArchive(model);
    // Le viewModel devient éditable
    viewModelDocumentArchiveFinance.set("isEditable", true);
    //viewModelDocumentArchiveDecompte.set("isTypeDocAFFEnabled", true);
    setGridOeuvreArchiveToolbar("ADD");
    // Rendre visible la zone détails
    $("div#DocumentArchiveFinanceDetail").fadeIn();
}

function fnModifierOeuvreArchive() {
    // Sélection obligatoire d'une ligne
    let currentItem = currentDataItem("GridOeuvreArchive")
    if (currentItem == null)
        return;
    // Le viewModel devient éditable
    viewModelDocumentArchiveFinance.set("isEditable", true);
    // Gestion des boutons Toobar de la GridOeuvreArchive
    setGridOeuvreArchiveToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#DocumentArchiveFinanceDetail").fadeIn();
}

function fnVisualiserOeuvreArchive() {
    let currentItem = currentDataItem("GridOeuvreArchive")
    let appContext = ToGedAppContextDocumentFinance("PREVIEW_DOCUMENT", viewModelOeuvre.Dossier_Archive_Financement, currentItem);
    ViewGedAction(appContext);
}

function fnSupprimerOeuvreArchive() {
    let currentItem = currentDataItem("GridOeuvreArchive")
    if (currentItem.DOAR_NUME_STAT == 'O' || currentItem.DOAR_NUME_STAT == 'E') {
        showDialogYesNo("Attention ce document a été numérisé(ou repris)!!!" +
      "Si vous supprimez ce document le document numérisé(NBC GED) sera supprimé." +
        "Voulez-vous vraiment supprimer le document sélectionné ?", fnSupprimerDocArchFIN_CallBack);
    }
    else {
        showDialogYesNo("Voulez-vous supprimer le document sélectionné ?", fnSupprimerDocArchFIN_CallBack);
    }
}

//Supprimer le document numérisé dans NBC_GED
function fnSupprimerDocArchFIN_CallBack(userResponse) {
    setElemProgress("divDialog", true);
    if (userResponse == false) {
        return;
    }
    ShowSpinner();
    let appContext = ToGedAppContextDocumentFinance("DELETE_DOCUMENT", viewModelOeuvre.Dossier_Archive_Financement, viewModelDocumentArchiveFinance);
    //callged 
    let result = CallGedAction(appContext);
    let item = viewModelDocumentArchiveFinance.getJSON();
    if (result) {
        $.post({
            url: urlOeuvreArchiveDelete,
            data: item,
            success: function (response) {
                HideSpinner();
                setElemProgress("divDialog", false);
                if (response.success == false) {
                    console.log("document Archive Financement displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    DataDeleted();
                    RefreshGrid("GridOeuvreArchive")
                    $("div#DocumentArchiveFinanceDetail").fadeOut();
                }
            }
        })
    }
    else {
        return;
    }
}
function fnNumeriserOeuvreArchive() {
    if (viewModelDocumentArchiveFinance == null) {
        showDialogOk("Veuillez sélectionner un enregistrement !")
        return;
    }
    let dataItem = viewModelDocumentArchiveFinance.getJSON();   
    let appContext = ToGedAppContextDocumentFinance("SCAN_DOCUMENT", viewModelOeuvre.Dossier_Archive_Financement, dataItem);
    ViewGedAction(appContext);
}

//onclick button Uploader (NBC_GED)
function fnUploaderOeuvreArchive() {
    let currentItem = viewModelDocumentArchiveFinance;
    if (currentItem == null) {
        showDialogOk("Veuillez sélectionner un enregistrement !")
        return;
    }
    currentItem.DOAR_DATE_NUME = new Date();
    let appContext = ToGedAppContextDocumentFinance("UPLOAD_DOCUMENT", viewModelOeuvre.Dossier_Archive_Financement, currentItem.getJSON());
    appContext.aScanne = "E";
    ViewGedAction(appContext);
}

//Update upload Call_Back from NBC GED 
function UpdateDocumentFinanceUploaded_CallBack() {
    let document = viewModelDocumentArchiveFinance;
    //let document = currentDataItem("GridDocumentArchiveDec");
    document.DOAR_NUME_STAT = "E";
    document.DOAR_DATE_NUME = new Date();
    document.DOAR_NOM_FICHIER_ELECRONIQUE = kendo.format("{0}_{1}.pdf", document.DOAR_ID, document.TALE_ARCH_ID);
    DOAR_TYPE_FICHIER_ELECRONIQUE = "pdf";
    UpdateDocumentFinance_CallBack(document.getJSON());
}

//Update Scan Call_Back from NBC GED 
function UpdateDocumentFinanceScanned_CallBack() {
    let document = viewModelDocumentArchiveFinance;
    document.DOAR_NUME_STAT = "O";
    document.DOAR_DATE_NUME = new Date();
    UpdateDocumentFinance_CallBack(document.getJSON());
}
//Update Scan GDM 
function UpdateDocumentFinance_CallBack(doc) {
    //let document = viewModelDocumentArchiveFinance;
    //document.DOAR_NUME_STAT = "O";
    //document.DOAR_DATE_NUME = new Date();
    //item = document.getJSON(),
    item = doc;
    ShowSpinner();
    $.post({
        url: urlOeuvreArchiveSave,
        data: item,
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log("document Archive Financement displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {
                // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                // faire une sélection de dataRow une fois la grille chargée
                RefreshGridWithArgs("GridOeuvreArchive", "SelectDataRowOnLoad", "DOAR_ID", doc.DOAR_ID);
                //RefreshGrid("GridOeuvreArchive");
                generateWithModal("le Scan a été effectué avec succès ", 'success');
            }
        }
    });
}

