function fnSetDocumentArchiveMandatMandatGrid(e) {
    let gridName = "GridDocumentArchiveMandat"
    let dataItem = currentDataItem("GridGDATalent", true);
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let contentTitle = "Documents Mandats: Liste ";
    let contentSubTitle
    if (dataItem)
        contentSubTitle = kendo.format("{0} {1}  ", dataItem.TALE_ARCH_PREN, dataItem.TALE_ARCH_NOM);
    // Insérer le titre                                                            
    elemTitleSelector = kendo.format("<div class='pull-left col-md-4' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);
    // Affichage initial des boutons toolbar de la grid agent
    setGridDocumentArchiveMandatToolbar("READ")
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGridDocumentArchiveMandatToolbar(mode) {
    let grid = getKendoGrid("GridDocumentArchiveMandat");
    if (grid == null) {
        return;
    }
    let btnClasser = GridToolbarBtnAction("GridDocumentArchiveMandat", "Classer");
    let btnModifier = GridToolbarBtnAction("GridDocumentArchiveMandat", "Modifier");
    let btnVisualiser = GridToolbarBtnAction("GridDocumentArchiveMandat", "VisualiserDossier");
    let btnImportCindoc = GridToolbarBtnAction("GridDocumentArchiveMandat", "ImportCindoc");
    let btnNumeriser = GridToolbarBtnAction("GridDocumentArchiveMandat", "Numeriser");
    //let btnConfigScan = GridToolbarBtnAction("GridDocumentArchiveMandat", "ConfigScan");
    let btnSupprimer = GridToolbarBtnAction("GridDocumentArchiveMandat", "Supprimer");
    let btnFermer = GridToolbarBtnAction("GridDocumentArchiveMandat", "Fermer");
    let btnImporter = GridToolbarBtnAction("GridDocumentArchiveMandat", "Uploader");

    // Cas des selector
    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if ($("#GridDocumentArchiveMandat").data("kendoGrid").dataSource.total() == 0) {
                btnClasser.enable(true);
                btnModifier.enable(false);
                btnVisualiser.enable(false);
                btnNumeriser.enable(false);
                btnImporter.enable(false);
                btnSupprimer.enable(false);
                btnImportCindoc.enable(false);
            }
            else {
                btnClasser.enable(true);
                btnModifier.enable(true);
                if (viewModelDocumentArchiveMandat && viewModelDocumentArchiveMandat.DOAA_NUME_STAT == "O") {
                    btnVisualiser.enable(true);
                    btnImportCindoc.enable(true);
                    btnNumeriser.enable(false);
                    btnImporter.enable(false);
                }
                else {
                    btnVisualiser.enable(false);
                    btnImportCindoc.enable(false);
                    btnNumeriser.enable(true);
                    btnImporter.enable(true);

                }
                //btnConfigScan.enable(true);
                btnSupprimer.enable(true);

                break;
            }
        case "ADD":
        case "UPDATE":
            btnClasser.enable(false);
            btnModifier.enable(false);
            btnVisualiser.enable(false);
            btnImportCindoc.enable(false);
            btnNumeriser.enable(false);
            btnImporter.enable(false);
            //btnConfigScan.enable(false);
            btnSupprimer.enable(false);

            break;
    }
}
function SelectDocumentArchiveMandat(e) {
    //let gridName = e.sender.element.attr('id');
    let grid = getKendoGrid("GridDocumentArchiveMandat");

    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_DocumentArchiveMandat(viewModel);
    viewModelDocumentArchiveMandat.set("isEditable", false);
    switch (viewModelDocumentArchiveMandat.TYDM_CODE) {
        case "LR1":
            viewModelDocumentArchiveMandat.set("isDateResiEnabled", true);
            $("#dateManAResiler").text("Date mandat à résilier");
            viewModelDocumentArchiveMandat.set("isDateMandatAResiEnabled", true);
            break;
        case "AVT":
            viewModelDocumentArchiveMandat.set("isDateMandatAResiEnabled", true);
            $("#dateManAResiler").text("Date mandat attaché");
            break;
    }
    setGridDocumentArchiveMandatToolbar("READ");
    // Rendre visible la zone détails
    $("div#DocumentArchiveMandatDetail").fadeIn();
}
function fnModifierDocumentArchiveMandat() {
    let idDocMan = currentDataField("GridDocumentArchiveMandat", "DOAR_ID");
    if (idDocMan == null)
        return;
    viewModelDocumentArchiveMandat.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridDocumentArchiveMandatToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#DocumentArchiveMandatDetail").fadeIn();
}
function fnSupprimerDocumentArchiveMandat() {
    let currentItem = currentDataItem("GridDocumentArchiveMandat")
    if (currentItem.DOAA_NUME_STAT == 'O') {
        showDialogYesNo("Attention ce document GDA a été numérisé(ou repris)!!!" +
            "Si vous supprimez ce document GDA le document numérisé(cindoc) sera supprimé." +
            "Voulez-vous vraiment supprimer le document sélectionné ?", fnSupprimerDocMAN_CallBack)

    }
    else {
        showDialogYesNo("Voulez-vous supprimer le document sélectionné ?", fnSupprimerDocMAN_CallBack);
    }
}
function fnSupprimerDocMAN_CallBack(userResponse) {
    if (userResponse == false) {
        return;
    }
    let appContext = ToGedAppContextDocumentMandat("DELETE_DOCUMENT", viewModelDossierArchiveMandat, viewModelDocumentArchiveMandat);
    //callged 
    let result = CallGedAction(appContext);
    if (result) {
        setElemProgress("DocumentArchiveMandatView", true);
        $.post({
            url: urlDocumentArchiveMandatDestroy,
            data: viewModelDocumentArchiveMandat.getJSON(),
            success: function (response) {
                setElemProgress("DocumentArchiveMandatView", false);
                if (response.success == false) {
                    console.log("document Archive displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    DataDeleted();
                    RefreshGrid("GridDocumentArchiveMandat")
                    $("div#DocumentArchiveMandatDetail").fadeOut();
                }
            }
        });
    }
    else {
        return
    }
}
//fnVisualiserDossierDocumentArchiveMandat
function fnVisualiserDossierDocumentArchiveMandat() {

    let currentItem = currentDataItem("GridDocumentArchiveMandat")
    let appContext = ToGedAppContextDocumentMandat("PREVIEW_DOCUMENT", viewModelDossierArchiveMandat, currentItem);
    ViewGedAction(appContext);
}
function fnFermerDocumentArchiveMandat() {
    $("div#DossierArchiveMandatView").fadeOut();
    $("div#DocumentArchiveMandatListDetail").fadeOut();
    // RefreshGrid("GridDocumentArchiveMandat");
    $("div#DossierArchiveMandatView").slideDown();
}
function UpdateDocumentMandatScanned_CallBack() {
    ShowSpinner();
    let currentSelectionId = viewModelDocumentArchiveMandat.DOAR_ID;
    $.post({
        url: urlUpdateDocumentMandatScanned,
        data: { item: viewModelDocumentArchiveMandat.getJSON() },
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log("document Archive displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {
                RefreshGridWithArgs("GridDocumentArchiveMandat", "SelectDataRowOnLoad", "DOAR_ID", currentSelectionId);
                generateWithModal("Le Scan/Upload a été effectué avec succès  ", 'success');
            }
        }
    });
}
function fnNumeriserDocumentArchiveMandat() {
    let currentItem = currentDataItem("GridDocumentArchiveMandat")
    let appContext = ToGedAppContextDocumentMandat("SCAN_DOCUMENT", viewModelDossierArchiveMandat, currentItem);
    ViewGedAction(appContext);
}


function fnUploaderDocumentArchiveMandat() {
    let currentItem = currentDataItem("GridDocumentArchiveMandat")
    let appContext = ToGedAppContextDocumentMandat("UPLOAD_DOCUMENT", viewModelDossierArchiveMandat, currentItem);
    appContext.aScanne = "E";
    ViewGedAction(appContext);
}
function newDocumentArchiveMandat() {
    let item = {
        DOAR_ID:0,
        TALE_ID: viewModelTalentArchive.TALE_ID,
        TALE_ARCH_ID: viewModelDossierArchiveMandat.TALE_ARCH_ID,
        DOSS_TYPE: viewModelDossierArchiveMandat.DOSS_TYPE,
        DOSS_RANG: viewModelDossierArchiveMandat.DOSS_RANG,
        DOAA_NUME_STAT: 'N',
        DOAA_DATE_CLASS: new Date(),
        DOAA_OPER_CODE: currentUserProfile.UserLogin,
        DOAA_DATE_MODI: new Date(),
        DOAA_DATE_CREA: new Date(),
        IsNewDocMandat: true
    }
    return item;
}
function fnClasserDocumentArchiveMandat() {

    let model = newDocumentArchiveMandat();
    // Binding MVVM
    viewModelContext.bindViewModel_DocumentArchiveMandat(model);
    // Le viewModel devient éditable
    viewModelDocumentArchiveMandat.set("isEditable", true);

    setGridDocumentArchiveMandatToolbar("ADD");
    // Rendre visible la zone détails
    $("div#DocumentArchiveMandatDetail").fadeIn();
    // scroller au début de la liste
    let grid = $("#GridDocumentArchiveMandat").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());

    if (viewModelTalentArchive.TALE_ID != null) {
        let nbEnregistrement = GetNbreContratPourArchiveMandat();
        if (nbEnregistrement > 0) {
            // ouvrir frmListeMandatPourArchive
            MvvmListSelector_Picker(
                viewModelDocumentArchiveMandat
                , urlMandatsPourUnTalentList
                , "MvvmSelector_ListMandatsPourUnTalent"
                , "Mandats à classer  : Liste",
                "1150px",
                "400px",
                false,
                false,
                {
                    DataMember: "DOAA_DATE_DOCU",
                    DataText: "DOAA_DATE_DOCU",
                    DataSelectionMember: "MAND_DATE_DEBU",
                    DataSelectionText: "MAND_DATE_DEBU"
                });
        }
    }
}

function GetNbreContratPourArchiveMandat(docArchive) {
    let param = JsParamListRead_MvvmSelector_ListMandatsPourUnTalent();
    let result;
    ShowSpinner();
    $.post({
        url: GetNbreContratPourUnTalentList,
        data: { critere: param.critere },
        async: false,
        success: function (response) {
            HideSpinner();
            result = response.nbContratPourUnTalent
        }
    });
    return result;
}

//Bouton "Import Cindoc"
//Reconvertir le document tiff en pdf dans NBC_GED
function fnImportCindocDocumentArchiveMandat() {
    showDialogOkCancel("Voulez-vous reconvertir le document .tiff en .pdf", fnImportCindocDocumentArchiveMandat_Callback);
}


function fnImportCindocDocumentArchiveMandat_Callback(response) {
    if (response == false) {
        return;
    }
    let currentItemDocMandat = currentDataItem("GridDocumentArchiveMandat");
    if (currentItemDocMandat == null) {
        return;
    }

    let result = false;
    let appContext = ToGedAppContextDocumentMandat("IMPORT_TIFF", viewModelDossierArchiveMandat, currentItemDocMandat);

    result = CallGedAction(appContext);
    if (result == true) {
        generateWithModal("Document Mandat reconverti en 'pdf' avec succès!", "success");
    }

}