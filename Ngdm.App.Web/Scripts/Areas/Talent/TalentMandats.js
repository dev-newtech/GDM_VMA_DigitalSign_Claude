var isPopupWarningPreviewDocNotVisible = false;

/// <reference path="D:\Projets\NGDM\Ngdm.App\Ngdm.App.Web\Areas/Talent/Views/Shared/Popoup_Warning_Preview_Doc.cshtml" />
/// <reference path="D:\Projets\NGDM\Ngdm.App\Ngdm.App.Web\Areas/Talent/Views/Shared/Popoup_Warning_Preview_Doc.cshtml" />
function fnSetMandatTalent() {
    let gridName = "GridTalentMandats";
    let dataItemTalent = currentDataItem("GridTalent");
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();

    let contentTitle;
    if (dataItemTalent) {
        contentTitle = kendo.format("MANDATS de {0} {1} {2}", dataItemTalent.TALE_NOM, dataItemTalent.TALE_PREN);
    }
    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-6' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);
    // Affichage initial des boutons toolbar de la grid mandat talent
    setGridTalentMandatToolbar("READ")
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGridTalentMandatToolbar(mode) {
    let grid = getKendoGrid("GridTalentMandats");
    if (grid == null) {
        return;
    }

    let btnAjouterMdt = GridToolbarBtnAction("GridTalentMandats", "AjouterMandat");
    let btnAjouterAvt = GridToolbarBtnAction("GridTalentMandats", "AjouterAvenant");
    let btnModifier = GridToolbarBtnAction("GridTalentMandats", "Modifier");
    let btnSupprimer = GridToolbarBtnAction("GridTalentMandats", "Supprimer");
    let btnCindoc = GridToolbarBtnAction("GridTalentMandats", "Cindoc");
    let btnVisualiser = GridToolbarBtnAction("GridTalentMandats", "Visualiser");
    let btnVoirSource = GridToolbarBtnAction("GridTalentMandats", "VoirLaSource");

    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/282
    // changer le libellé du bouton cindoc et mettre a la place "Mandat en pdf"
    btnCindoc.element.html("<i class=\"fa fa-file\">&nbsp;&nbsp;</i>Mandat en pdf");

    // En cas de création, désactiver les boutons de la toolbar
    //let mandatSelected = currentDataItem("GridTalentMandats");
    switch (mode) {
        case "READ":
            if (hasDroit(CST_Droits.STI_DROIT_MAJ_REF)) {
                btnAjouterMdt.enable(true);
                btnSupprimer.enable(true);
                btnModifier.enable(true);
                if (viewModelMandat != null && (viewModelMandat.TYMA_CODE == "AAV" || viewModelMandat.TYMA_CODE == "NOR"))
                    btnAjouterAvt.enable(true);
                else
                    btnAjouterAvt.enable(false);

            }
            else {
                btnAjouterAvt.enable(false);
                btnAjouterMdt.enable(false);
                btnSupprimer.enable(false);
                btnModifier.enable(false);

            }
            if (hasDroit(CST_Droits.STI_DROIT_LIEN_CINDOC)) {
                btnCindoc.enable(true);
            }
            else {
                btnCindoc.enable(false);
            }
            if (viewModelMandat != null && (viewModelMandat.MAND_NOM_FICH != null))
                btnVisualiser.enable(true);
            else
                btnVisualiser.enable(false);
            if (viewModelMandat != null)
                btnVoirSource.enable(true);
            break;
        case "ADD":
            btnAjouterMdt.enable(false);
            btnAjouterAvt.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnCindoc.enable(false);
            btnVisualiser.enable(false);
            btnVoirSource.enable(false);
            break;
        case "UPDATE":
            btnAjouterMdt.enable(false);
            btnAjouterAvt.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnCindoc.enable(false);
            btnVisualiser.enable(false);
            btnVoirSource.enable(false);

            break;
    }
}


function fnSelectMandatTalent() {
    let model = currentDataItem("GridTalentMandats");
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_Mandat(viewModel);
    viewModelMandat.set("isEditable", false);
    viewModelMandat.databind();
    setGridTalentMandatToolbar("READ");
    if (viewModelMandat.MAND_NOM_FICH != null) {
        // Test existance fichier
        $.post({
            url: urlTalentMandatContratDocExist,
            data: { fileName: viewModelMandat.MAND_NOM_FICH, idTalent: viewModelMandat.TALE_ID },
            success: function (response) {
                viewModelMandat.set("FICHIER_CONTRAT_EXIST", response.success);
                if (response.success) {
                    viewModelMandat.set("Doc_Virtual_Path", response.FullVirtualPathDoc);
                }
            }
        });
    }
    // Rendre visible la zone détails
    $("div#TalentMandatDetail").fadeIn();
}

function fnAjouterMandatTalentMandats() {
    let model = newMandatTalent();
    // Binding MVVM
    viewModelContext.bindViewModel_Mandat(model);
    viewModelMandat.set("isEditable", true);
    viewModelMandat.set("MandatAction", "CreationMandat");
    $("div#TalentMandatDetail").fadeIn();
    scrollToDiv("TalentMandatDetail");
    setGridTalentMandatToolbar("ADD");
}
function newMandatTalent() {
    let dataItemTalent = currentDataItem("GridTalent");
    let item = {
        MAND_ID: 0,
        TALE_ID: dataItemTalent.TALE_ID,
        TALE_PSEU_NOM: dataItemTalent.TALE_PSEU_NOM,
        TALE_PSEU_PREN: dataItemTalent.TALE_PSEU_PREN,
        TALE_DCD_BOOL: dataItemTalent.TALE_DCD == "O" ? true : false,
        //SOCIETE_CODE: currentUserProfile.UserSocieteCode,
        SOCIETE_CODE: currentUserProfile.UserSocieteLoginCode,
        //MAND_SOCI_ORIG: currentUserProfile.UserSocieteCode,
        MAND_DATE_CREA: new Date(),
        MAND_DATE_MODI: new Date(),
        MAND_OPER_CODE: currentUserProfile.UserLogin,
    }
    return item
}
function fnAjouterAvenantTalentMandats() {
    let model = currentDataItem("GridTalentMandats");
    let modelAV = newMandatTalent();
    modelAV.MandatAction = "CreationAvenant";
    // Binding MVVM
    viewModelContext.bindViewModel_Mandat(modelAV);
    viewModelMandat.set("MandatAction", "CreationAvenant");
    viewModelMandat.set("isEditable", true);
    viewModelMandat.set("METI_CODE", model.METI_CODE);
    viewModelMandat.set("TYMA_CODE", "ATS");
    //viewModelMandat.set("MAND_SOCI_ORIG", currentUserProfile.UserSocieteCode);

    $.post({
        url: urlTalentMandatsGetDateTransfere,
        data: { codeSoci: model.MAND_SOCI_ORIG, idTalent: model.TALE_ID },
        success: function (data) {
            HideSpinner();
            if (data.success == true) {
                viewModelMandat.set("MAND_DATE_DEBU", data.dateTransfere);
            }
            else {
                displaySaveErrors(data.errors);
            }
        }
    })
    $("div#TalentMandatDetail").fadeIn();
    setGridTalentMandatToolbar("ADD");

}

function fnModifierTalentMandats() {
    // Sélection obligatoire d'une ligne
    let idMandat = currentDataField("GridTalentMandats", "MAND_ID");
    if (idMandat == null)
        return;
    // Le viewModel devient éditable
    viewModelMandat.set("isEditable", true);
    viewModelMandat.set("MandatAction", "ModificationMandat");

    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridTalentMandatToolbar("UPDATE");
    $("#fileLocalMandat").data("kendoUpload").enable();
    scrollToDiv("TalentMandatDetail");
    //// Rendre visible la zone détails
    //$("div#TalentMandatDetail").fadeIn();
}


function fnSupprimerTalentMandats() {
    showDialogYesNo("Voulez-vous supprimer le mandat sélectionné ?", fnSupprimerMandat_CallBack);
}

function fnSupprimerMandat_CallBack(userResponse) {
    if (userResponse == false)
        return;
    setElemProgress("mandatList", true);
    $.post({
        url: urlTalentMandatsDestroy,
        data: viewModelMandat.getJSON(),
        success: function (response) {
            setElemProgress("mandatList", false);
            if (response.success == false) {
                console.log("Talent Mandat displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("GridTalentMandats");
                $("div#TalentMandatDetail").fadeOut();
            }
        }
    });
}
function fnCindocTalentMandats() {
    if (viewModelMandat.MAND_DATE_SCAN != null) {
        //'Recup IdDocument à partir de Document_Archive_Mandat
        setElemProgress("mandatList", true);
        let model = currentDataItem("GridTalentMandats");
        $.post({
            url: urlTalentMandatArchive,
            data: { codeSoci: model.SOCI_CODE, idMandat: model.MAND_ID },
            success: function (response) {
                setElemProgress("mandatList", false);
                if (response.success == false) {
                    console.log("Talent Mandat Archive displayErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    let documentArchive = response.dataItem;
                    let appContext = {
                        UseKendoWindow: false,
                        ClientApp: 'GDM',
                        OPER_CODE_GDM: currentUserProfile.UserLogin,
                        OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
                        TenantID: currentUserProfile.UserSocieteLoginId,
                        UseCase: "PREVIEW_DOCUMENT",
                        dIdTal: documentArchive.TALE_ARCH_ID,
                        dType: documentArchive.DOSS_TYPE,
                        dRang: documentArchive.DOSS_RANG,
                        aType: documentArchive.TYDM_CODE,
                        aIDDoc: documentArchive.DOAR_ID
                    };
                    ViewGedAction(appContext);
                }
            }
        });
    } else {
        generateWithModal("Document non scanné!", "warning");
    }

}
function fnVisualiserTalentMandats() {
    if (isPopupWarningPreviewDocNotVisible == false) {
        fnOpenPopupWarningPreviewDoc(fnVisualiserTalentMandats_Callback);
    }
    else
        fnVisualiserTalentMandats_Callback();
}
function fnClosePopupWarningShowDoc() {
    if ($('#NotShowMsgAgain').is(':checked')) {
        isPopupWarningPreviewDocNotVisible = true;
    }
    $("#divOpenWordSetting").data("kendoWindow").close();
}

//Function affichage Popup warning Info lors de la visualisation d'un document pour mandat et  contrat 
function fnOpenPopupWarningPreviewDoc(CallbackFnClose) {
    $("#divOpenWordSetting").kendoWindow({
        width: "600px",
        title: "Attention",
        visible: false,
        actions: ["Close"],
        close: CallbackFnClose
    }).data("kendoWindow").center().open();
}
function fnVisualiserTalentMandats_Callback() {
    if (viewModelMandat.FICHIER_CONTRAT_EXIST) {
        let urlFichier = viewModelMandat.Doc_Virtual_Path;
        //let urlFichier = 'DEPARDIEUge/GD-2001-12-73601-Contrat A.doc';
        //let url = kendo.format("http://GDM_DocContrats/NGDM/Talents/ARTMEDIA/{0}", urlFichier);
        //window.open(url, "contratWord");
        //window.open(urlFichier, "_self");
        navigationContext.downloadFile(urlFichier);

    } else
        generateWithModal("Fichier Inexistant!", "warning");
}

function fnVoirLaSourceTalentMandats() {
    navigationContext.loadUrlPopup(urlChampFusionMandat, { listMode: "ListChampFusionMandat" }, "Visualisation des données", 600, 450);
}


function TalentMandat_RemplacerFichierConfirm(rep, callBackParams) {
    viewModelMandat.remplacerFichierConfirm(rep, callBackParams);
}
function TalentMandat_ModifierFichierConfirm(rep, callBackParams) {
    viewModelMandat.modifierFichierConfirm(rep, callBackParams);
}
function TalentMandat_RecreerFichierConfirm(rep, callBackParams) {
    viewModelMandat.recreerFichierConfirm(rep, callBackParams);
}

function onSelectLocalMandatFich(e) {
    let fileTypeLocalMandat = e.files[0].extension.toLowerCase();
    if (fileTypeLocalMandat != ".docx") {
        generateWithModal("Uniquement les fichiers .docx sont autorisés", "error");
        e.preventDefault();
        return false;
    }
    let nomFichLocal = $.map(e.files, function (file) { return file.name; }).join(", ");
    viewModelMandat.set("MAND_FICH_LOCAL", nomFichLocal);
}
function onUploadLocalMandatFich(e) {
    e.data = { idTalent: viewModelMandat.TALE_ID, nomFichierReseau: viewModelMandat.MAND_NOM_FICH }
}
function onRemoveLocalFich(e) {
    viewModelMandat.set("MAND_FICH_LOCAL", null)
}
function onFileLocalMandatSuccess(e) {
    DataSaved();
    if (e.response.data == false) {
        generateWithModal("Upload failed", "information");
    }
    RefreshGridWithArgs("GridTalentMandats", "SelectDataRowOnLoad", "MAND_ID", viewModelMandat.MAND_ID);
}