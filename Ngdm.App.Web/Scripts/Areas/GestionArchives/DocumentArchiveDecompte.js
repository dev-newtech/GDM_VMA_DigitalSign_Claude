function fnSetDocumentArchiveDecGrid(e) {

    let gridName = "GridDocumentArchiveDec";
    let dataItem;
    if (viewModelContext.ecranAppelant() == "TabAffaireClauses")
        dataItem = currentDataItem("GridClauseAffaire", true);
    else
        if (viewModelContext.ecranAppelant() == "TabClauseListe") {
            dataItem = currentDataItem("GridClause", true);
        }
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();

    let contentTitle;
    let contentSubTitle;
    if (dataItem) {
        contentTitle = kendo.format("Décomptes : Liste ({0}) ({1} {2})", dataItem.OEUV_TITR, dataItem.AFFA_ID, dataItem.SOCI_CODE);
        contentSubTitle = kendo.format("<div class=\"col-md-12\"><div class=\"col-md-4\"><div class=\"form-group\">{0} ({1})</div><div class=\"form-group\">Catégorie d'oeuvre: {2}</div></div><div class=\"col-md-4\"><div class=\"form-group\">Date de sortie :{3}</div><div class=\"form-group\">{4}</div></div><div class=\"col-md-3\"><div class=\"form-group\">Activité: {5}</div></div></div>  "
                                       , dataItem.AFFA_TALE_NOM
                                        , dataItem.TALE_ID
                                        , dataItem.CATE_OEUV_CODE
                                         , kendo.format("{0:dd/MM/yyyy}", dataItem.OEUV_DATE_SORTIE)
                                        , dataItem.CLAU_DESI
                                        , dataItem.ACTI_CODE
                                        );

    }
    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);
    // Affichage initial des boutons toolbar de la grid agent
    setGridDocumentArchiveDecToolbar("READ")
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGridDocumentArchiveDecToolbar(mode) {
    let grid = getKendoGrid("GridDocumentArchiveDec");
    if (grid == null) {
        return;
    }
    //let btnClasser = GridToolbarBtnAction("GridDocumentArchiveDec", "Classer");
    let btnAjouter = GridToolbarBtnAction("GridDocumentArchiveDec", "Ajouter");
    let btnModifier = GridToolbarBtnAction("GridDocumentArchiveDec", "Modifier");
    let btnImportCindoc = GridToolbarBtnAction("GridDocumentArchiveDec", "ImportCindoc");
    let btnVisualiser = GridToolbarBtnAction("GridDocumentArchiveDec", "Visualiser");
    let btnSupprimer = GridToolbarBtnAction("GridDocumentArchiveDec", "Supprimer");
    let btnNumeriser = GridToolbarBtnAction("GridDocumentArchiveDec", "Numeriser");
    let btnFermer = GridToolbarBtnAction("GridDocumentArchiveDec", "Fermer");
    let btnUploader = GridToolbarBtnAction("GridDocumentArchiveDec", "Uploader");
    // Cas des selector
    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if ($("#GridDocumentArchiveDec").data("kendoGrid").dataSource.total() == 0) {
                btnAjouter.enable(true);
                btnModifier.enable(false);
                btnVisualiser.enable(false);
                btnNumeriser.enable(false);
                btnSupprimer.enable(false);
                btnUploader.enable(false);
                btnImportCindoc.enable(false);
            } else {
                btnAjouter.enable(true);
                btnModifier.enable(true);
                if (viewModelDocumentArchiveDecompte != null) {
                    if (viewModelDocumentArchiveDecompte.DOAA_NUME_STAT == 'O' || viewModelDocumentArchiveDecompte.DOAA_NUME_STAT == "E") {
                        btnVisualiser.enable(true);
                        btnNumeriser.enable(false);
                        btnUploader.enable(false);
                        if (viewModelDocumentArchiveDecompte.DOAA_NUME_STAT == 'O') {
                            btnImportCindoc.enable(true);
                        } else {
                            btnImportCindoc.enable(false);
                        }
                    } else {
                        btnVisualiser.enable(false);
                        btnImportCindoc.enable(false);
                        btnNumeriser.enable(true);
                        btnUploader.enable(true);
                    }
                }
                //btnVisualiser.enable(true);
                //btnNumeriser.enable(true);
                btnSupprimer.enable(true);
            }
            break;
        case "ADD":
        case "UPDATE":
            btnAjouter.enable(false);
            btnModifier.enable(false);
            btnImportCindoc.enable(false);
            btnVisualiser.enable(false);
            btnNumeriser.enable(false);
            btnSupprimer.enable(false);
            btnUploader.enable(false);
            break;
    }
}
function SetViewEditable() {
    // Le viewModel devient éditable
    viewModelDocumentArchiveDecompte.set("isEditable", true);
    // Gestion des boutons Toobar de la GridDocumentDecompte
    setGridDocumentArchiveDecToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#DocumentArchiveDecompteDetail").fadeIn();
    scrollToDiv("DocumentArchiveDecompteDetail");
}


function SelectDocumentArchiveDecompte(e) {
    //let gridName = e.sender.element.attr('id');
    let grid = getKendoGrid("GridDocumentArchiveDec");
    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_DocumentArchiveDecompte(viewModel);
    viewModelDocumentArchiveDecompte.databind();
    viewModelDocumentArchiveDecompte.set("isEditable", false);
    setGridDocumentArchiveDecToolbar("READ");
    // Rendre visible la zone détails
    $("div#DocumentArchiveDecompteDetail").fadeIn();
    //viewModelDocumentArchiveDecompte.set("OptTypeDoc", "Tous");
}

function fnFermerDocumentArchiveDec() {
    $("div#DocumentArchiveDecompteDetail").fadeOut();
    $("div#archiveDecompte").fadeOut();
    RefreshGrid("GridDecompte");
    $("div#DecompteTabstrip").show();
    $("div#decompteListContainer").slideDown();
}

function fnAjouterDocumentArchiveDec() {
    let model = newDocumentArchiveDecompte();
    // Binding MVVM
    viewModelContext.bindViewModel_DocumentArchiveDecompte(model);
    // Le viewModel devient éditable
    viewModelDocumentArchiveDecompte.set("isEditable", true);
    //viewModelDocumentArchiveDecompte.set("isTypeDocAFFEnabled", true);
    setGridDocumentArchiveDecToolbar("ADD");
    // Rendre visible la zone détails
    $("div#DocumentArchiveDecompteDetail").fadeIn();
    scrollToDiv("DocumentArchiveDecompteDetail");
}

function fnModifierDocumentArchiveDec(e) {
    // Sélection obligatoire d'une ligne
    let idDocDecompte = currentDataField("GridDocumentArchiveDec", "DOAR_ID");
    if (idDocDecompte == null)
        return;
    SetViewEditable();
}

//onclick button Uploader (NBC_GED)
function fnUploaderDocumentArchiveDec() {
    let currentItem = viewModelDocumentArchiveDecompte;
    currentItem.DOAA_DATE_NUME = new Date();
    let appContext = ToGedAppContextDocumentDecompte("UPLOAD_DOCUMENT", viewModelDossierArchiveDecompte, currentItem.getJSON());
    appContext.aScanne = "E";
    ViewGedAction(appContext);
}

//onclick button Numeriser (NBC_GED)
function fnNumeriserDocumentArchiveDec() {
    //let currentItem = currentDataItem("GridDocumentArchiveDec")
    let currentItem = viewModelDocumentArchiveDecompte.getJSON();
    let appContext = ToGedAppContextDocumentDecompte("SCAN_DOCUMENT", viewModelDossierArchiveDecompte, currentItem);
    ViewGedAction(appContext);
}

//Update upload Call_Back
function UpdateDocumentDecompteUploaded_CallBack() {
    let document = viewModelDocumentArchiveDecompte;
    //let document = currentDataItem("GridDocumentArchiveDec");
    document.DOAA_NUME_STAT = "E";
    document.DOAA_DATE_NUME = new Date();
    document.DOAA_NOM_FICHIER_ELECRONIQUE = kendo.format("{0}_{1}.pdf", document.DOAR_ID, document.TALE_ARCH_ID);
    document.DOAA_TYPE_FICHIER_ELECRONIQUE = "pdf";
    UpdateDocumentDecompte_CallBack(document.getJSON());
}

//Update Scan Call_Back
function UpdateDocumentDecompteScanned_CallBack() {
    let document = viewModelDocumentArchiveDecompte;
    document.DOAA_NUME_STAT = "O";
    document.DOAA_DATE_NUME = new Date();
    UpdateDocumentDecompte_CallBack(document.getJSON());
}

//Update Document GDM
function UpdateDocumentDecompte_CallBack(doc) {
    //let item = cloneObject(doc);
    let item = doc;
    setElemProgress("DocumentArchiveDecList", true);
    $.post({
        url: urlDocumentArchiveDecSave,
        data: item,
        success: function (response) {
            setElemProgress("DocumentArchiveDecList", false);
            if (response.success == false) {
                console.log("document Archive displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {
                // En cas de création : 
                // Récupérer le nouvel ID crée par la couche base de données
                // et renvoyée dans lea couche Business
                //if (self.DOAR_ID == 0) {
                //    self.DOAR_ID = item.DOAR_ID;
                //}
                // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                // faire une sélection de dataRow une fois la grille chargée
                RefreshGridWithArgs("GridDocumentArchiveDec", "SelectDataRowOnLoad", "DOAR_ID", doc.DOAR_ID);
                RefreshGrid("GridDocumentArchiveDec");
                if (doc.DOAA_NUME_STAT == "E")
                    generateWithModal("l'Upload du document a été effectué avec succès ", 'success');
                else
                    generateWithModal("le Scan a été effectué avec succès ", 'success');
            }
        }
    });
}

function fnVisualiserDocumentArchiveDec() {
    let currentItem = currentDataItem("GridDocumentArchiveDec")
    let appContext = ToGedAppContextDocumentDecompte("PREVIEW_DOCUMENT", viewModelDossierArchiveDecompte, currentItem);
    ViewGedAction(appContext);
}


function fnSupprimerDocumentArchiveDec() {
    let currentItem = currentDataItem("GridDocumentArchiveDec")
    if (currentItem.DOAA_NUME_STAT == 'O' || currentItem.DOAA_NUME_STAT == 'E') {
        showDialogYesNo("Attention ce document GDA a été numérisé(ou repris)!!!" +
      "Si vous supprimez ce document GDA le document numérisé(cindoc) sera supprimé." +
        "Voulez-vous vraiment supprimer le document sélectionné ?", fnSupprimerDocArchDec_CallBack)

    }
    else {
        showDialogYesNo("Voulez-vous supprimer le document sélectionné ?", fnSupprimerDocArchDec_CallBack);
    }
}
function fnSupprimerDocArchDec_CallBack(userResponse) {
    if (userResponse == false) {
        return;
    }
    let appContext = ToGedAppContextDocumentDecompte("DELETE_DOCUMENT", viewModelDossierArchiveDecompte, viewModelDocumentArchiveDecompte);
    //callged 
    let result = CallGedAction(appContext);
    let item = viewModelDocumentArchiveDecompte.getJSON();
    if (result) {
        setElemProgress("DocumentArchiveDecList", true);
        $.post({
            url: urlDocumentArchiveDecDestroy,
            data: item,
            success: function (response) {
                setElemProgress("DocumentArchiveDecList", false);
                if (response.success == false) {
                    console.log("document Archive Decompte displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    DataDeleted();
                    RefreshGrid("GridDocumentArchiveDec")
                    $("div#DocumentArchiveDecompteDetail").fadeOut();
                }
            }
        })
    }
    else {
        return;
    }
}

function newDocumentArchiveDecompte() {
    let item = {
        CLASS_ID: viewModelDossierArchiveDecompte.CLASS_ID,
        DOSS_RANG: viewModelDossierArchiveDecompte.DOSS_RANG,
        DOSS_TYPE: viewModelDossierArchiveDecompte.DOSS_TYPE,
        TALE_ARCH_ID: viewModelDecompte.TALE_ARCH_ID,
        CLAUSE_ID: viewModelDecompte.CLAU_ID,
        AFFA_ID: viewModelDecompte.AFFA_ID,
        DECO_RANG: viewModelDecompte.DECO_RANG,
        DOAA_NUME_STAT: 'N',
        DOAA_DATE_DOCU: viewModelDecompte.DECO_DATE,
        DOAA_DATE_CLASS: new Date(),
        DOAA_OPER_CODE: currentUserProfile.UserLogin,
        DOAA_DATE_MODI: new Date(),
        DOAA_DATE_CREA: new Date(),
        DOAA_A_COMPLEMENT: "N",
        IsNewDoc_Archive_DEC: true
    }
    return item
}
function fnImportCindocDocumentArchiveDec() {
    showDialogOkCancel("Voulez-vous reconvertir le document .tiff en .pdf", fnImportCindocDocumentArchiveDec_Callback);
}
function fnImportCindocDocumentArchiveDec_Callback(response) {
    if (response == false) {
        return;
    }
    if (viewModelDocumentArchiveDecompte == null || viewModelDocumentArchiveDecompte.DOAR_ID == 0) {
        generateWithModal("Veuillez selectionner un document!", "warning");
        return;
    }
    let appContext = ToGedAppContextDocumentDecompte("IMPORT_TIFF", viewModelDossierArchiveDecompte, viewModelDocumentArchiveDecompte);
    let result = CallGedAction(appContext);
    if (result == true) {
        generateWithModal("Document reconverti en 'pdf' avec succès!", "success");
    }
}