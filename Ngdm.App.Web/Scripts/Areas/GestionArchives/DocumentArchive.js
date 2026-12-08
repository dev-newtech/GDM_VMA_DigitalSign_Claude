function fnSetDocumentArchiveGrid(e) {

    let gridName = "GridDocumentArchive"
    let dataItem = currentDataItem("GridDossierArchive", true);
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let contentTitle = "Documents : Liste ";
    let contentSubTitle
    if (dataItem)
        contentSubTitle = kendo.format("{0} {1}   ,Index= {2}     , Cat : {3}    , Act : {4}   ,{5}", dataItem.TALE_ARCH_PREN, dataItem.TALE_ARCH_NOM, dataItem.DOSS_RANG, dataItem.CATE_OEUV_CODE, dataItem.ACTI_CODE, dataItem.DOSS_CONT_LIBE);
    // Insérer le titre                                                            
    elemTitleSelector = kendo.format("<div class='pull-left col-md-4' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);
    // Affichage initial des boutons toolbar de la grid agent
    setGridDocumentArchiveToolbar("READ")
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGridDocumentArchiveToolbar(mode) {
    let grid = getKendoGrid("GridDocumentArchive");
    if (grid == null) {
        return;
    }
    let btnClasser = GridToolbarBtnAction("GridDocumentArchive", "Classer");
    let btnModifier = GridToolbarBtnAction("GridDocumentArchive", "Modifier");
    let btnVisualiser = GridToolbarBtnAction("GridDocumentArchive", "VisualiserDossier");
    let btnReprise = GridToolbarBtnAction("GridDocumentArchive", "Reprise");
    let btnNumeriser = GridToolbarBtnAction("GridDocumentArchive", "Numeriser");
    //let btnConfigScan = GridToolbarBtnAction("GridDocumentArchive", "ConfigScan");
    let btnSupprimer = GridToolbarBtnAction("GridDocumentArchive", "Supprimer");
    let btnFermer = GridToolbarBtnAction("GridDocumentArchive", "Fermer");
    let btnImporter = GridToolbarBtnAction("GridDocumentArchive", "Uploader");
    let btnImportCindoc = GridToolbarBtnAction("GridDocumentArchive", "ImportCindoc");
    
    // Cas des selector
    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if ($("#GridDocumentArchive").data("kendoGrid").dataSource.total() == 0) {
                btnClasser.enable(true);
                btnModifier.enable(false);
                btnVisualiser.enable(false);
                btnReprise.enable(false);
                btnNumeriser.enable(false);
                btnImporter.enable(false);
                //     btnConfigScan.enable(false);
                btnSupprimer.enable(false);
                btnImportCindoc.enable(false);

            } else {
                btnClasser.enable(true);
                btnModifier.enable(true);
                if (viewModelDocumentArchive != null) {
                    if (viewModelDocumentArchive.DOAR_NUME_STAT == 'O') {
                        btnVisualiser.enable(true);
                        btnReprise.enable(false);
                        btnNumeriser.enable(false);
                        btnImporter.enable(false);
                        btnImportCindoc.enable(true);
                    } else {
                        btnVisualiser.enable(false);
                        btnImportCindoc.enable(false);
                        btnReprise.enable(true);
                        btnNumeriser.enable(true);
                        btnImporter.enable(true);
                    }
                }
                //btnVisualiser.enable(true);
                //btnReprise.enable(true);
                //btnNumeriser.enable(true);
                //   btnConfigScan.enable(true);
                btnSupprimer.enable(true);

            }
            break;
        case "ADD":
        case "UPDATE":
            btnClasser.enable(false);
            btnModifier.enable(false);
            btnVisualiser.enable(false);
            btnReprise.enable(false);
            btnNumeriser.enable(false);
            btnSupprimer.enable(false);
            btnImporter.enable(false);
            btnImportCindoc.enable(false);
            break;
    }
}
function fnModifierDocumentArchive(e) {
    // Sélection obligatoire d'une ligne
    let idDocArch = currentDataField("GridDocumentArchive", "DOAR_ID");
    if (idDocArch == null)
        return;
    /* If tDossier.IdAffaire <> "" Then
        If cContrat.DocGdm(CStr(tDossier.IdAffaire), CStr(tDocument.TypeDocument)) Then
            cboRef.Enabled = False
            cboRef.ToolTipText = "Impossible de modifier le type de document car un document Word lui correspond dans la Gdm."
        Else
            cboRef.Enabled = True
            cboRef.ToolTipText = ""
        End If
    Else
        cboRef.Enabled = True
        cboRef.ToolTipText = ""
    End If*/
    if (viewModelDossierArchive.DOSS_AFFA_ID != null)
        isDocExisteInGDM(viewModelDossierArchive.DOSS_AFFA_ID, viewModelDocumentArchive.COTY_CODE)
    else {
        viewModelDocumentArchive.set("isContratExisteInGDM", true);
        SetViewEditable();
    }

}
function isDocExisteInGDM(idAffaire, typeDocument) {
    setElemProgress("DocumentArchiveAffView", true);
    $.post({
        url: urlGetContrat,
        data: { idAffaire: idAffaire, typeDocument: typeDocument },
        success: function (response) {
            setElemProgress("DocumentArchiveAffView", false);
            if (response.dataItem == null) {
                viewModelDocumentArchive.set("isContratExisteInGDM", true);
            }
            else {
                if (response.dataItem.AFFA_ID != null || response.dataItem.COTR_NOM_FICH != null)
                    viewModelDocumentArchive.set("isContratExisteInGDM", false);
                else
                    viewModelDocumentArchive.set("isContratExisteInGDM", true);
            }
            SetViewEditable()
        }
    });

}
function SetViewEditable() {
    // Le viewModel devient éditable
    viewModelDocumentArchive.set("isEditable", true);
    viewModelDocumentArchive.set("DocumentArchiveAction", "ModificationDocumentArchive");
    viewModelDocumentArchive.set("AncienTypeDocument", viewModelDocumentArchive.COTY_CODE);

    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridDocumentArchiveToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#DocumentArchiveAffaireDetail").fadeIn();
}
function SelectDocumentArchiveAffaire(e) {
    //let gridName = e.sender.element.attr('id');
    let grid = getKendoGrid("GridDocumentArchive");

    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_DocumentArchive(viewModel);
    viewModelDocumentArchive.set("isEditable", false);
    setGridDocumentArchiveToolbar("READ");
    // Rendre visible la zone détails
    $("div#DocumentArchiveAffaireDetail").fadeIn();
}


function fnVisualiserDossierDocumentArchive() {
    //en cas update
    //Object.assign(viewModelDocumentArchive, viewModelDossierArchive);
    let currentItem = currentDataItem("GridDocumentArchive")
    let appContext = ToGedAppContext("PREVIEW_DOCUMENT", viewModelDossierArchive, currentItem);
    //let appContext = {
    //    UseKendoWindow: false,
    //    ClientApp: 'GDM',
    //    OPER_CODE_GDM: currentUserProfile.UserLogin,
    //    OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
    //    TenantID: currentUserProfile.UserSocieteLoginId,
    //    UseCase: "PREVIEW_DOCUMENT",
    //    dIdTal: currentItem.TALE_ARCH_ID,
    //    dType: viewModelDossierArchive.DOSS_TYPE,
    //    dRang: currentItem.DOSS_RANG,
    //    aType: currentItem.COTY_CODE
    //};
    ViewGedAction(appContext);

}
function fnNumeriserDocumentArchive() {

    let currentItem = currentDataItem("GridDocumentArchive")
    let appContext = ToGedAppContext("SCAN_DOCUMENT", viewModelDossierArchive, currentItem);
    ViewGedAction(appContext);
}
function fnUploaderDocumentArchive() {
    let currentItem = currentDataItem("GridDocumentArchive");
    let appContext = ToGedAppContext("UPLOAD_DOCUMENT", viewModelDossierArchive, currentItem);
    appContext.aScanne = "E";
    ViewGedAction(appContext);
}
function fnFermerDocumentArchive() {
    $("div#DocumentArchiveAffaireDetail").fadeOut();
    $("div#DocumentArchiveAffaireList").fadeOut();
    RefreshGrid("GridDossierArchive");
    $("div#DossierArchiveAffList").slideDown();
}
function fnSupprimerDocumentArchive() {
    /*Call cDocument.SupprimeDocument(Id)
    Call cCindoc.SupprimeFiche(tDocument)
    If frmDossier.txtAffaId <> "" Then
        Call cCindoc.SupprimeDateClassDateNume(CStr(tDocument.TypeDocument), frmDossier.txtAffaId)
    End If*/
    let currentItem = currentDataItem("GridDocumentArchive")
    if (currentItem.DOAR_NUME_STAT == 'O') {
        showDialogYesNo("Attention ce document GDA a été numérisé(ou repris)!!!" +
            "Si vous supprimez ce document GDA le document numérisé(cindoc) sera supprimé." +
            "Voulez-vous vraiment supprimer le document sélectionné ?", fnSupprimerDocArch_CallBack)

    }
    else {
        showDialogYesNo("Voulez-vous supprimer le document sélectionné ?", fnSupprimerDocArch_CallBack);
    }
}
function fnSupprimerDocArch_CallBack(userResponse) {
    if (userResponse == false) {
        return;
    }
    //setElemProgress("divDialog", true);    
    let appContext = ToGedAppContext("DELETE_DOCUMENT", viewModelDossierArchive, viewModelDocumentArchive);
    //callged 
    let result = CallGedAction(appContext);
    //setElemProgress("divDialog", false);
    let item = viewModelDocumentArchive.getJSON();
    if (result) {
        setElemProgress("DocumentArchiveAffView", true);
        $.post({
            url: urlDocumentArchiveDestroy,
            data: item,
            success: function (response) {
                setElemProgress("DocumentArchiveAffView", false);
                if (response.success == false) {
                    console.log("document Archive displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {

                    if (viewModelDossierArchive.DOSS_AFFA_ID != null) {
                        SupprimeDateClassDateNume_CallBack();
                    }
                    else {
                        DataDeleted();
                        RefreshGrid("GridDocumentArchive")
                        $("div#DocumentArchiveAffaireDetail").fadeOut();
                        // $('#DocumentArchiveAffView').hide();

                    }
                }
            }
        });
    }
    else {
        return
    }
}
function SupprimeDateClassDateNume_CallBack() {
    /*    SupprimeDateClassDateNume(typeDocument As String, idAffaire As String)
'Mise à jour Base NGDM

On Error GoTo Gestion_Err


Dim i As Integer

    
    SQL = "UPDATE Contrat SET COTR_DATE_CLAS = NULL, COTR_DATE_NUME= NULL " & _
          " WHERE AFFA_ID='" & idAffaire & "' AND COTY_CODE='" & typeDocument & "' AND SOCI_CODE ='" & gtSociete.Code & "'"
    
*/   setElemProgress("DocumentArchiveAffView", true);
    $.post({
        url: urlSupprimeDateClassDateNume,
        data: { idAffaire: viewModelDossierArchive.DOSS_AFFA_ID, typeDocument: viewModelDocumentArchive.COTY_CODE },
        success: function (response) {
            setElemProgress("DocumentArchiveAffView", false);
            if (response.success == false) {
                console.log("document Archive displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {
                DataDeleted();
                RefreshGrid("GridDocumentArchive")
                $("div#DocumentArchiveAffaireDetail").fadeOut();
                //  $('#DocumentArchiveAffView').hide();
            }
        }
    });

}
function newDocumentArchive() {
    let item = {
        TALE_ARCH_ID: viewModelDossierArchive.TALE_ARCH_ID,
        DOSS_RANG: viewModelDossierArchive.DOSS_RANG,
        TALE_ID: viewModelTalentArchive.TALE_ID,
        DOAR_NUME_STAT: 'N',
        DOSS_AFFA_ID: viewModelDossierArchive.DOSS_AFFA_ID,
        DOSS_OEUV_ID: viewModelDossierArchive.DOSS_OEUV_ID,
        DOAR_DATE_CLASS: new Date(),
        DOAR_OPER_CODE: currentUserProfile.UserLogin,
        DOAR_DATE_MODI: new Date(),
        DOAR_DATE_CREA: new Date(),
        DOAR_ID:0,
        IsNewDoc_Archive: true
    }
    return item
}
function fnClasserDocumentArchive() {
    /*
    If frmDossier.optGDM(0) = True Then
    'Recup Liste document GDM de l'affaire
        Call RecupdocumentGDM
    Else
        Call cboRef.SetFocus
    End If*/

    let model = newDocumentArchive();
    // Binding MVVM
    viewModelContext.bindViewModel_DocumentArchive(model);
    // Le viewModel devient éditable
    viewModelDocumentArchive.set("isEditable", true);
    //viewModelDocumentArchive.set("isContratExisteInGDM", true);
    viewModelDocumentArchive.set("isTypeDocAFFEnabled", true);
    viewModelDocumentArchive.set("DocumentArchiveAction", "CreationDocumentArchive");

    setGridDocumentArchiveToolbar("ADD");
    // Rendre visible la zone détails
    $("div#DocumentArchiveAffaireDetail").fadeIn();
    // scroller au début de la liste
    let grid = $("#GridDocumentArchive").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());

    if (viewModelDossierArchive.DOSS_AFFA_GDM == "O") {
        let nbEnregistrement = GetNbreContratPourArchive();
        if (nbEnregistrement > 0) {
            // ouvrir frmListeContratPourArchive
            MvvmListSelector_Picker(
                viewModelDocumentArchive
                , urlContratPourArchiveList
                , "MvvmSelector_ListContratPourArchive"
                , "Document à classer  : Liste",
                "1150px",
                "600px",
                false,
                false,
                {
                    DataMember: "COTY_CODE",
                    DataText: "COTY_CODE",
                    DataSelectionMember: "COTY_CODE",
                    DataSelectionText: "COTY_CODE"
                });
        }
    }
}
function GetNbreContratPourArchive(docArchive) {
    let param =JsParamListRead_MvvmSelector_ListContratPourArchive();
    let result;
    ShowSpinner();
    $.post({
        url: GetNbreContratPourArchiveList,
        data: { critere: param.critere },
        async: false,
        success: function (response) {
            HideSpinner();
            result = response.nbContratPourArchive
        }
    });
    return result;
}
function UpdateDocumentArchiveScanned_CallBack() {
    ShowSpinner();
    let currentSelectionId = viewModelDocumentArchive.DOAR_ID;
    $.post({
        url: urlUpdateDocumentArchiveScanned,
        data: { item: viewModelDocumentArchive.getJSON() },
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log("document Archive displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {
                RefreshGridWithArgs("GridDocumentArchive", "SelectDataRowOnLoad", "DOAR_ID", currentSelectionId);
                generateWithModal("Le Scan/Upload a été effectué avec succès ", 'success');
            }
        }
    });
}

//Bouton "Import Cindoc"
//Reconvertir le document tiff en pdf dans NBC_GED
function fnImportCindocDocumentArchive() {
    showDialogOkCancel("Voulez-vous reconvertir le document .tiff en .pdf", fnImportCindocDocumentArchive_Callback);
}


function fnImportCindocDocumentArchive_Callback(response) {
    if (response == false) {
        return;
    }
    let currentItemDoc = currentDataItem("GridDocumentArchive");
      if (currentItemDoc == null) {
        return;
    }

    let result = false;
    let appContext = ToGedAppContext("IMPORT_TIFF", viewModelDossierArchive, currentItemDoc);

    result = CallGedAction(appContext);
    if (result == true) {
        generateWithModal("Document reconverti en 'pdf' avec succès!", "success");
    }

}