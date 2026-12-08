function fnSetDossierArchiveGrid(e) {
    // Affichage initial des boutons toolbar de la grid agent
    setGridDossierArchiveToolbar("READ")
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGridDossierArchiveToolbar(mode) {
    let grid = getKendoGrid("GridDossierArchive");
    if (grid == null) {
        return;
    }
    let btnAjouter = GridToolbarBtnAction("GridDossierArchive", "Ajouter");
    let btnSupprimer = GridToolbarBtnAction("GridDossierArchive", "Supprimer");
    let btnModifier = GridToolbarBtnAction("GridDossierArchive", "Modifier");
    let btnReprise = GridToolbarBtnAction("GridDossierArchive", "Reprise");
    let btnDocuments = GridToolbarBtnAction("GridDossierArchive", "Documents");
    let btnEtiquette = GridToolbarBtnAction("GridDossierArchive", "Etiquette");
    let btnVisualiser = GridToolbarBtnAction("GridDossierArchive", "VisualiserDossier");
    // Cas des selector

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if ($("#GridDossierArchive").data("kendoGrid").dataSource.total() == 0) {
                if (viewModelTalentArchive.TALE_ARCH_AUTO == "O")
                    btnAjouter.enable(true);
                else
                    btnAjouter.enable(false);
                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnReprise.enable(true);
                btnDocuments.enable(false);
                btnEtiquette.enable(false);
                btnVisualiser.enable(false);
            } else {
                if (viewModelTalentArchive.TALE_ARCH_AUTO == "O")
                    btnAjouter.enable(true);
                else
                    btnAjouter.enable(false);
                btnSupprimer.enable(true);
                btnModifier.enable(true);
                btnReprise.enable(true);
                btnDocuments.enable(true);
                btnEtiquette.enable(true);
                btnVisualiser.enable(true);
            }
            break;
        case "ADD":
        case "UPDATE":
            btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnReprise.enable(false);
            btnDocuments.enable(false);
            btnEtiquette.enable(false);
            btnVisualiser.enable(false);
            break;
    }
}

function SelectDossierArchive(e) {
    //let gridName = e.sender.element.attr('id');
    let grid = getKendoGrid("GridDossierArchive");

    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_DossierArchive(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelDossierArchive.set("isEditable", false);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridDossierArchiveToolbar("READ");

    // Rendre visible la zone détails
    $("div#DossierArchiveAffDetail").fadeIn();
}
function newDossierArchive(TaleArchItem) {
    let item = {
        DOSS_ID:0,
        DOSS_AFFA_GDM: "O",
        DOSS_RANG_STAT: "O",
        DOSS_TYPE: "AFF",
        TALE_ARCH_ID: TaleArchItem.TALE_ARCH_ID,
        TALE_ARCH_NOM: TaleArchItem.TALE_ARCH_NOM,
        TALE_ARCH_PREN: TaleArchItem.TALE_ARCH_PREN,
        DOSS_POUR: "N",
        DOSS_ARCH_STAT: "N",
        DOSS_RANG_ARMO: "",
        DOSS_RANG_MOUV: " ",
        DOSS_ARCH_MOUV: " ",
        DOSS_TITR_OEUV_REGR: " ",
        BOIT_CODE: "",
        DOSS_OPER_CODE: currentUserProfile.UserLogin,
        DOSS_DATE_MODI: new Date(),
        IsNewDoss_Archive: true
    }
    return item;
}
function fnAjouterDossierArchive() {
    let TaleArchItem = currentDataItem("GridGDATalent");
    if (TaleArchItem == null)
        return;
    let model = newDossierArchive(TaleArchItem);
    // Binding MVVM
    viewModelContext.bindViewModel_DossierArchive(model);
    // Le viewModel devient éditable
    viewModelDossierArchive.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridDossierArchiveToolbar("ADD");
    // scroller au début de la liste
    $("div#DossierArchiveAffDetail").fadeIn();
    let grid = $("#GridDossierArchive").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());
}
function fnModifierDossierArchive() {
    // Sélection obligatoire d'une ligne
    let dossArchID = currentDataItem("GridDossierArchive").DOSS_ID
    if (dossArchID == null)
        return;
    // Le viewModel devient éditable
    viewModelDossierArchive.set("isEditable", true);
    viewModelDossierArchive.set("DossierArchiveAction", "ModificationDossierArchive");
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridDossierArchiveToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#DossierArchiveAffDetail").fadeIn();
}
function fnSupprimerDossierArchive() {
    //    recListeDocumentArchive
    /*If Not recListeDocuments.EOF Or Not recListeDocuments.BOF Then
        Call MessageStatus("Suppression impossible des documents sont rattachés au dossier")
    Else
        If MsgBox("Voulez-vous supprimer le dossier sélectionné ?", vbYesNo + vbQuestion, App.ProductName) = vbYes Then Suppression
    End If*/
    setElemProgress("DossierArchiveMandatView", true);
    $.post({
        url: urlListeDocumentArchive,
        data: viewModelDossierArchive.getJSON(),
        success: function (response) {
            setElemProgress("DossierArchiveMandatView", false);
            if (response.list.length == 0) {
                showDialogYesNo("Voulez-vous supprimer le dossier sélectionné ?", fnSupprimerDossArch_CallBack);
            }
            else {
                generateWithModal("Suppression impossible des documents sont rattachés au dossier", 'error');
            }
        }
    });
}

function fnSupprimerDossArch_CallBack(userResponse) {
    if (userResponse == false) { // l'utilisateur a répondu par non, on sort
        return;
    }
    setElemProgress("DossierArchiveAffView", true);
    $.post({
        url: urlDestroyDossArchive,
        data: viewModelDossierArchive.getJSON(),
        success: function (response) {
            setElemProgress("DossierArchiveAffView", false);

            DataDeleted();
            // Rafraîchir la liste
            RefreshGrid("GridDossierArchive");
            $("div#DossierArchiveAffDetail").fadeOut();
            //    $('#DossierArchiveAffView').hide();
        }
    });


}
function fnVisualiserDossierDossierArchive() {
    //"CallGedAction('ODBCMireille', 'V2BGlu1/IpxnPhi9UM5nUw==', 'PREVIEW_FOLDER', 800466, 1, 'WAGON', 'Virginie', 'Le Secret (ex : Que la lumière soit)', null, 'AFF')
    // CallGedAction(useCase, idDocType, idtalent, rang, nomTal, prenTal, titOeuv, Type, dtype)
    var currentItem = currentDataItem("GridDossierArchive")
    let appCtx = ToGedAppContext('PREVIEW_FOLDER', currentItem)
    ViewGedAction(appCtx);
    //let appContext = {
    //    UseKendoWindow: false,
    //    ClientApp: 'GDM',
    //    OPER_CODE_GDM: currentUserProfile.UserLogin,
    //    OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
    //    TenantID: currentUserProfile.UserSocieteLoginId,
    //    UseCase: "PREVIEW_FOLDER",
    //    dIdTal: currentItem.TALE_ARCH_ID,
    //    dType: currentItem.DOSS_TYPE,
    //    dRang: currentItem.DOSS_RANG,
    //    dNomTal: currentItem.TALE_ARCH_NOM,
    //    dPrenTal: currentItem.TALE_ARCH_PREN

    //};
    // ViewGedAction(appContext);
}

function fnRepriseDossierArchive() {
    //activer l input indexe
    viewModelDossierArchive.set("isDossRangEnabled", true);
    fnAjouterDossierArchive()

}
function fnDocumentsDossierArchive() {

    let dossArchID = currentDataItem("GridDossierArchive").DOSS_ID
    if (dossArchID == null)
        return;
    // cacher la zone détails  de DocumentArchiveAffaireDetail car si jamais le liste des DocumentArchiveAffaire 
    // s'ouvre et qu'il y ait aucune ligne on va avoir la partie
    // basse remplie sans qu'aucune ligne ne soit sélectionnée'
    $("div#DocumentArchiveAffaireDetail").fadeOut();

    // Cacher la liste synthèse des DossierArchiveAffList
    $("div#DossierArchiveAffList").slideUp();
    // Cacher la liste des détails des DossierArchiveAffDetail
    $("div#DossierArchiveAffDetail").slideUp();

    // Charger la grille des DocumentArchiveAffaireList 
    // pour faire le read Ajax car maintenant on connaît 
    // pas encore le dossier Archive sélectionné
    // car dans ListComptage.cshtml on a .AutoBind(false) 
    RefreshGrid("GridDocumentArchive");
    // Montrer la liste des comptes
    $("div#DocumentArchiveAffaireList").slideDown();

}
function fnBindDossierArchiveMandat(DossArchiveMandatRawDataItem) {
    viewModelContext.bindViewModel_DossierArchiveMandat(DossArchiveMandatRawDataItem);
    viewModelDossierArchiveMandat.set('isEditable', false)
}