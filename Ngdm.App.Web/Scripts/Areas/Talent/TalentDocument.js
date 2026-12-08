function fnSetTalentDocument(e) {

    let gridName = "GridTalentDocuments"
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let contentTitle = "Documents Talent : Liste de " + currentDataField("GridTalent", "TalentFullName");
    let contentSubTitle = "";
    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);

    setGridTalentDocumentsToolbar("READ")
}
function setGridTalentDocumentsToolbar(mode) {
    let grid = getKendoGrid("GridTalentDocuments");
    if (grid == null) {
        return;
    }
    let btnAjouter = GridToolbarBtnAction("GridTalentDocuments", "plus");
    let btnModifier = GridToolbarBtnAction("GridTalentDocuments", "Modifier");
    let btnTelecharger = GridToolbarBtnAction("GridTalentDocuments", "Telecharger");
    let btnSupprimer = GridToolbarBtnAction("GridTalentDocuments", "Supprimer");
    let btnMail = GridToolbarBtnAction("GridTalentDocuments", "Mail");


    switch (mode) {
        case "READ":
            btnAjouter.enable(true);
            btnSupprimer.enable(true);
            btnModifier.enable(true);
            btnTelecharger.enable(true);
            //MCA : mail de sst :Module talent document 
            btnMail.enable(true);
            //   $("button[btn-action-id='Mail']").hide()
            break;
        case "ADD":
            btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnTelecharger.enable(false);
            btnMail.enable(false);
            //   $("button[btn-action-id='Mail']").hide()
            break;
        case "UPDATE":
            btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnTelecharger.enable(false);
            btnMail.enable(false);
            // $("button[btn-action-id='Mail']").hide()
            break;
    }
    scrollUp();
}
function fnSelectTalentDocument(e) {
    //let gridName = e.sender.element.attr('id');
    let grid = getKendoGrid("GridTalentDocuments");
    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_TalentDocument(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelTalentDocument.set("isEditable", false);
    setGridTalentDocumentsToolbar("READ");
    // Rendre visible la zone détails
    $("div#talentDocumentDetail").fadeIn();
}
function newTalentDocument() {
    let item = {
        TaleDoc_Nom: '',
        TaleDoc_Type: '',
        TALE_ID: currentDataField("GridTalent", "TALE_ID"),
        TaleDoc_ContentType: '',
        TaleDoc_ContentLength: '',
        TaleDoc_OPER_CODE: currentUserProfile.UserLogin,
        TaleDoc_DATE_CREA: new Date(),
        TaleDoc_DATE_MODI: new Date(),
        SOCI_CODE: currentUserProfile.UserSocieteLoginCode,
        IsNewTalentDocument: true
    }
    return item;
}
function fnplusTalentDocuments() {
    // Créer une nouvelle instance du comptage
    let model = newTalentDocument();
    // Binding MVVM
    viewModelContext.bindViewModel_TalentDocument(model);
    // Le viewModel devient éditable
    viewModelTalentDocument.set("isEditable", true);
    viewModelTalentDocument.set("isModeModif", false);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridTalentDocumentsToolbar("ADD");
    // scroller au début de la liste
    $("div#talentDocumentDetail").fadeIn();
    let grid = $("#GridTalentDocuments").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());
    scrollToDiv("talentDocumentDetail");
}
function fnModifierTalentDocuments() {
    // Sélection obligatoire d'une ligne
    let idTalentDocuments = currentDataField("GridTalentDocuments", "TaleDoc_ID");
    if (idTalentDocuments == null)
        return;
    // Le viewModel devient éditable
    viewModelTalentDocument.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridTalentDocumentsToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#talentDocumentDetail").fadeIn();
    scrollToDiv("talentDocumentDetail");
}
function fnSupprimerTalentDocuments() {
    showDialogYesNo("Voulez-vous supprimer le document sélectionné ?", fnSupprimerTalentDocument_CallBack);
}
function fnSupprimerTalentDocument_CallBack(response) {
    if (response == false) {
        return;
    }
    //let item = currentDataItem("GridTalentDocuments");
    let idTalentDocuments = currentDataField("GridTalentDocuments", "TaleDoc_ID");
    if (idTalentDocuments == null)
        return;
    ShowSpinner();
    $.post({
        url: urlTalentDocumentDelete,
        data: viewModelTalentDocument.getJSON(),
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                generateWithModal(response.errors, "error");
            } else {
                RefreshGrid("GridTalentDocuments");
                DataSaved();
                $("div#talentDocumentDetail").fadeOut();
                scrollToDiv("talentDocumentDetail");
            }
        }
    });
}
function fnTelechargerTalentDocuments() {
    let idTalentDocuments = currentDataField("GridTalentDocuments", "TaleDoc_ID");
    if (idTalentDocuments == null)
        return;
    let grid = getKendoGrid("GridTalentDocuments");
    if (grid == null) {
        return;
    }
    // si la dataSource de la grile contioent des dataItems
    if (grid.dataSource.total() == 0) {
        generateWithModal("Pas de Document à télécharger pour ce talent!", "warning");
        return;
    }
    //Recuperer le fichier pdf du serveur
    window.open(kendo.format("{0}?idTalentDocs={1}", urlTelechargerTalentDocument, idTalentDocuments), '_blank');
}
function onUploadTalentDocumentLocalFich(e) {
    if (viewModelTalentDocument.IsNewTalentDocument) {
        e.data = { idTalent: currentDataField("GridTalent", "TALE_ID") };
    } else {
        e.data = {
            idTalent: currentDataField("GridTalent", "TALE_ID"),
            previousFileName: currentDataField("GridTalentDocuments", "TaleDoc_Nom")
        }
    }
}

function onSelectLocalFichTalentDocument(e) {
    let fileType = e.files[0].extension.toLowerCase();
    if (fileType != ".png" && fileType != ".jpg" && fileType != ".pdf" && fileType != ".bmp") {
        generateWithModal("Uniquement les fichiers .png , .jpg , .pdf , .bmp sont autorisés", "error");
        e.preventDefault();
        return false;
    }
    let nomFichLocal = getKendoUploadFileName(e);
    viewModelTalentDocument.set("TaleDoc_Nom", nomFichLocal);
    console.log("e.files[0].size==> " + e.files[0]);
    viewModelTalentDocument.set("TaleDoc_ContentType", e.files[0].rawFile.type);
    viewModelTalentDocument.set("TaleDoc_ContentLength", e.files[0].size);
}
function onFileTalentDocumentLocalSuccess(e) {
    if (e.response.result == false) {
        generateWithModal("Upload failed", "information");
    } else {
        viewModelTalentDocument.set("TaleDoc_ContentLength", e.files[0].size)
        viewModelTalentDocument.set("TaleDoc_ContentType", e.files[0].rawFile.type)
    }
}
function fnMailTalentDocuments() {
    let talentDocuments = currentDataItem("GridTalentDocuments");
    if (talentDocuments == null) {
        return;
    }
    ShowSpinner();
    $.post({
        url: urlTalentDocumentSendMail,
        data: viewModelTalentDocument.getJSON(),
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                // GenerateWithModal au lieu de displaySaveErrors
                generateWithModal(response.errors, "error");
            } else {
                generateWithModal("Un mail a été envoyé avec succès", "success");
            }
        }
    });

}