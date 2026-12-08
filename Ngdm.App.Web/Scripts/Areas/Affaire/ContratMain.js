//var previewFile = true;
function fnSetAffaireContratsGrid(e) {
    setGridAffaireContratsToolbar("READ")
    let dataItems = e.sender.dataSource.data()
    console.log("dataItems", dataItems)
    dataItems.forEach((elem, index) => {
        console.log("elem.COTR_NOM_FICH", elem.COTR_NOM_FICH)
        if (!elem.COTR_NOM_FICH) {
            $("input#ctrCheckBoxToSend[cotrId='" + elem.COTR_ID + "']").attr("disabled", "");
        }
    });
}
function setGridAffaireContratsToolbar(mode) {
    let btnAjouter = GridToolbarBtnAction("GridAffaireContrats", "Ajouter");
    let btnModifier = GridToolbarBtnAction("GridAffaireContrats", "Modifier");
    let btnSupprimer = GridToolbarBtnAction("GridAffaireContrats", "Supprimer");
    let btnVisualiserContrat = GridToolbarBtnAction("GridAffaireContrats", "VisualiserContrat");
    let btnCindoc = GridToolbarBtnAction("GridAffaireContrats", "Cindoc");
    let btnImprimer = GridToolbarBtnAction("GridAffaireContrats", "ImprimerContratResultat");
    let btnMail = GridToolbarBtnAction("GridAffaireContrats", "Mail");
    let btnVoirLaSource = GridToolbarBtnAction("GridAffaireContrats", "VoirLaSource");
    let btnImportCindoc = GridToolbarBtnAction("GridAffaireContrats", "ImportCindoc");


    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/282
    // changer le libellé du bouton cindoc et mettre a la place "Contrat en pdf"
    btnCindoc.element.html("<i class=\"fa fa-file-pdf-o\">&nbsp;&nbsp;</i>Contrat en pdf");

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if (btnAjouter)
                btnAjouter.enable(true);
            if (viewModelAffaireContrats != null) {
                if (viewModelAffaireContrats.COTY_CODE == "RES") {
                    $("button[btn-action-id='ImprimerContratResultat']").show();
                    $("button[btn-action-id='Cindoc']").hide();
                    $("button[btn-action-id='ImportCindoc']").hide();
                } else {
                    $("button[btn-action-id='Cindoc']").show()
                    $("button[btn-action-id='ImportCindoc']").show();
                    $("button[btn-action-id='ImprimerContratResultat']").hide()
                    if (viewModelAffaireContrats.COTR_DATE_NUME == null) {
                        btnCindoc.enable(false);
                        btnImportCindoc.enable(false);
                    } else {
                        btnCindoc.enable(true);
                        btnImportCindoc.enable(true);
                    }
                    //btnImprimer.visible(false);
                }
            }

            btnSupprimer.enable(true);
            btnModifier.enable(true);
            btnVisualiserContrat.enable(true);
            btnMail.enable(true);
            btnVoirLaSource.enable(true);
            break;
        case "ADD":
        case "UPDATE":
            if (btnAjouter)
                btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnVisualiserContrat.enable(false);
            btnCindoc.enable(false);
            btnMail.enable(false);
            btnVoirLaSource.enable(false);
            btnImportCindoc.enable(false);
            break;
    }
}
function SelectContratAffaire(e) {
    let grid = $("#GridAffaireContrats").data("kendoGrid");
    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_AffaireContrats(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelAffaireContrats.set("isEditable", false);
    viewModelAffaireContrats.databind();
    // Gestion des boutons Toobar 
    setGridAffaireContratsToolbar("READ");
    if (viewModelAffaireContrats.COTR_NOM_FICH != null) {
        let idTalent = currentDataItem("GridAffaire").TALE_ID;
        // Test existance fichier
        $.post({
            url: urlTalentMandatContratDocExist,
            data: { fileName: viewModelAffaireContrats.COTR_NOM_FICH, idTalent: idTalent },
            success: function (response) {
                viewModelAffaireContrats.set("FICHIER_CONTRAT_EXIST", response.success);
                if (response.success) {
                    viewModelAffaireContrats.set("Doc_Virtual_Path", response.FullVirtualPathDoc);
                }
            }
        });
    }
    // Rendre visible la zone détails
    $("div#ContratDetail").fadeIn();
}
function newContrat(affaId, taleID) {
    let item = {
        COTR_ID: 0,
        AFFA_ID: affaId,
        TALE_ID: taleID,
        COTR_REDA: "Interne",
        STTU_CODE: "ENC",
        COTR_OPER_CODE: currentUserProfile.UserLogin,
        COTR_DATE_CREA: new Date(),
        COTR_DATE_MODI: new Date(),
        IsNewContrat: true
    }
    return item;
}
function fnAjouterAffaireContrats(e) {
    // Créer une nouvelle instance du comptage
    let model = newContrat(currentDataField("GridAffaire", "AFFA_ID"), currentDataField("GridAffaire", "TALE_ID"));
    // Binding MVVM
    viewModelContext.bindViewModel_AffaireContrats(model);
    // Le viewModel devient éditable
    viewModelAffaireContrats.set("isEditable", true);
    $("#filesContrat").data("kendoUpload").enable(false);
    viewModelAffaireContrats.set("contratAction", "CreationContrat");
    viewModelAffaireContrats.set("isModeleContratEnabled", true);

    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridAffaireContratsToolbar("ADD");
    // scroller au début de la liste
    $("div#ContratDetail").fadeIn();
    let grid = $("#GridAffaireContrats").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());
    //Scroller vers la div detail
    scrollToDiv("ContratDetail");
}
function fnModifierAffaireContrats(e) {
    // Sélection obligatoire d'une ligne
    let idContrat = currentDataField("GridAffaireContrats", "COTR_ID");
    if (idContrat == null)
        return;
    // Le viewModel devient éditable
    viewModelAffaireContrats.set("isEditable", true);
    $("#filesContrat").data("kendoUpload").enable();
    viewModelAffaireContrats.set("contratAction", "ModificationContrat");
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridAffaireContratsToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#ContratDetail").fadeIn();
    //Scroller vers la div detail
    scrollToDiv("ContratDetail");
}
function fnTraiterContrat(item) {
    if (item.COTY_CODE != "RES" && item.COTY_CODE != "CTN") {
        if (item.cheminFichierLocal != null) {
            showDialogYesNo("Souhaitez-vous remplacer le fichier réseau avec votre version locale ?", fn_RemplaceFichier_CallBack, item);
        }
        else {
            //tester l'existance du contrat
            if (item.FICHIER_CONTRAT_EXIST)
                showDialogYesNo("Souhaitez-vous modifier le contrat ?", fn_OuvrirContrat_CallBack, item);
                //sinon on propose de le recréer
            else
                showDialogYesNo("Souhaitez-vous recréer le contrat ?", fn_GenererContrat_CallBack, item);
        }
    }
}
function fn_RemplaceFichier_CallBack(response, item) {
    if (response == false) {
        txtCheminFichierLocal.Text = ""
        //si le fichier word existe, on propose de le modifier
        //voir avec sst FSo.FileExists(item)
        if (item.FICHIER_CONTRAT_EXIST)
            showDialogYesNo("Souhaitez-vous modifier le contrat ?", fn_OuvrirContrat_CallBack, item);
            //sinon on propose de le recréer
        else
            showDialogYesNo("Souhaitez-vous recréer le contrat ?", fn_GenererContrat_CallBack, item);
    }
    else {
        fnRemplaceFichier();
    }
}
function fn_OuvrirContrat_CallBack(response, item) {
    if (response == false) {
        return
    }
    // ' on ouvre un contrat word si on n'a pas un résumé ou si c'est en interne
    if (!(item.COTR_REDA == "Externe" || item.COTY_CODE == "RES"))
    { fnVisualiserContratAffaireContrats(); }
    DataSaved();
    RefreshGridWithArgs("GridAffaireContrats", "SelectDataRowOnLoad", "COTR_ID", item.COTR_ID);

}
function fn_GenererContrat_CallBack(response, item) {
    if (response == false) {
        RefreshGrid("GridAffaireContrats");
        viewModelAffaireContrats.set("isEditable", false);
        return
    }
    setElemProgress("DocumentArchiveAffView", true);
    $.post({
        url: urlGenererContrat,
        data: item,
        success: function (response) {
            setElemProgress("DocumentArchiveAffView", false);
            if (response.success) {
                RefreshGrid("GridAffaireContrats");
                DataSaved();
            }
            else {
                RefreshGrid("GridAffaireContrats");
                viewModelAffaireContrats.set("isEditable", false);
                DataSaved();
                generateWithModal("Contrat Non géneré!", "warning");
            }
        }
    });
}
function fnRemplaceFichier() {
    viewModelAffaireContrats.remplacerFichier();
}
function fnSupprimerAffaireContrats(e) {
    let currentItem = currentDataItem("GridAffaireContrats");
    if (currentItem == null) {
        return;
    }
    console.log("currentItem = ", currentItem);
    let contratAffaire = cloneObject(currentItem);
    ShowSpinner();
    $.post({
        url: urlIsContratExisteDansGda,
        data: { contratAffaire: contratAffaire },
        success: function (response) {
            HideSpinner();
            if (!response.success) {
                //ContratExisteDansGda
                showDialogYesNo("Voulez-vous supprimer le contrat sélectionné ?", fnSuppression_callBack, contratAffaire);
            }
            else {
                showDialogOk("La suppression du contrat est impossible car un document de la Gda lui correspond.");
            }
        }
    });
}
function fnSuppression_callBack(response, item) {
    if (response == false) {
        return;
    }
    ShowSpinner();
    $.post({
        url: urlDestroyContrat,
        data: item,
        success: function (response) {
            HideSpinner();
            RefreshGrid("GridAffaireContrats");
            DataDeleted();
        }
    });

}
function fnCindocAffaireContrats() {
    let currentItemContrat = currentDataItem("GridAffaireContrats");
    let currentItemAffaire = currentDataItem("GridAffaire")
    if (currentItemContrat == null) {
        return;
    }

    //var data = { id: currentItemContrat.AFFA_ID };
    ShowSpinner();
    $.post({
        url: urlGetDossierArchiveAffaire,
        data: { id: currentItemContrat.AFFA_ID },
        success: function (response) {
            HideSpinner();
            let dossierRawDataItem = response.dataItem;
            dossierRawDataItem.TALE_ARCH_NOM = currentItemAffaire.AFFA_TALE_NOM;
            //pour la visualisation du document en plein ecran sans les details 
            //On utilise l'use case PREVIEW_FILE
            let appContext;
            //Declaré dans le fichier js ArtGedExternal.js 
            //Centralisé pour tout les use case :"PREVIEW_DOCUMENT"
            if (previewFile == true) {
                appContext = ToGedAppContext("PREVIEW_FILE", dossierRawDataItem, currentItemContrat);
            } else {
                //sinon use_case:PREVIEW_DOCUMENT pour la visualisation de document avec les details.
                appContext = ToGedAppContext("PREVIEW_DOCUMENT", dossierRawDataItem, currentItemContrat);
            }
            ViewGedAction(appContext);
        }
    });
}

function fnMailAffaireContrats() {
    let nbChecked = $("input#ctrCheckBoxToSend:checked").length;
    let ctrIds = [];
    if (nbChecked == 0) {
        generateWithModal("Vous devez sélectionner au moins 1 contrat.", 'error');
        return;
    }
    $("input#ctrCheckBoxToSend:checked").each((index, elem) => {
        let ctrId = $(elem).attr("cotrID");
        ctrIds.push(ctrId);
    });

    console.log("ctrIds", ctrIds);
    ShowSpinner();
    $.post({
        url: urlContratMail,
        data: { lstIds: ctrIds },
        success: function (data) {
            HideSpinner();
            if (data)
                generateWithModal("Email envoyé avec succès .", "success")
            else
                generateWithModal("Echec de l'envoi du mail .", "error")
        }

    });



}
function fnVisualiserContratAffaireContrats() {
    if (viewModelAffaireContrats.FICHIER_CONTRAT_EXIST == false) {
        showDialogOk("Fichier Inexistant!");
        return;
    }
    if (isPopupWarningPreviewDocNotVisible == false) {
        fnOpenPopupWarningPreviewDoc(fnVisualiserContratAffaireContrats_Callback);
    }
    else
        fnVisualiserContratAffaireContrats_Callback();
}
function fnVisualiserContratAffaireContrats_Callback() {
    if (viewModelAffaireContrats.FICHIER_CONTRAT_EXIST) {
        let urlFichier = viewModelAffaireContrats.Doc_Virtual_Path;
        //let urlFichier = 'DEPARDIEUge/GD-2001-12-73601-Contrat A.doc';
        //let url = kendo.format("http://GDM_DocContrats/NGDM/Talents/ARTMEDIA/{0}", urlFichier);
        //window.open(url, "contratWord");
        //window.open(urlFichier, "_self");
        navigationContext.downloadFile(urlFichier);
    } else
        showDialogOk("Fichier Inexistant!");
}
function fnImprimerContratResultatAffaireContrats() {
    let itemAffaire = currentDataItem('GridAffaire');
    let param = [{ paramName: 'IdAffaire', stiParam: 'IdAffaire', paramValue: itemAffaire.AFFA_ID },
    { paramName: 'CodeAgent', stiParam: 'CodeAgent', paramValue: itemAffaire.AFFA_AGIN_COUR_COD1 }];
    fnGetCrystalReport('ReportGeneral', 'ResumeTalent', 'ED_RES_TAL', 'Résumés ' + currentDataField('GridAffaire', 'AFFA_TALE_NOM'), param);
}

function onUploadLocalFichContrat(e) {
    e.data = { idTalent: viewModelAffaireContrats.TALE_ID, nomFichierReseau: viewModelAffaireContrats.COTR_NOM_FICH }
}
function onSelectLocalFichContrat(e) {
    let fileType = e.files[0].extension.toLowerCase();
    if (fileType != ".docx") {
        generateWithModal("Uniquement les fichiers .docx sont autorisés", "error");
        e.preventDefault();
        return false;
    }
    let nomFichLocal = $.map(e.files, function (file) { return file.name; }).join(", ");
    viewModelAffaireContrats.set("cheminFichierLocal", nomFichLocal);
}
function onFileLocalSuccessContrat(e) {
    DataSaved();
    if (e.response.data == false) {
        generateWithModal("Upload failed", "information");
    }
    RefreshGridWithArgs("GridAffaireContrats", "SelectDataRowOnLoad", "COTR_ID", viewModelAffaireContrats.COTR_ID);

}
function fnVoirLaSourceAffaireContrats() {
    navigationContext.loadUrlPopup(urlChampFusionMandat, { listMode: "ListChampFusionContrat" }, "Visualisation des données", 600, 450, 2);
}

//Bouton "Import Cindoc"
//Reconvertir le document tiff en pdf dans NBC_GED
function fnImportCindocAffaireContrats() {
    showDialogOkCancel("Voulez-vous reconvertir le contrat .tiff en .pdf", fnImportCindocAffaireContrats_Callback);
}

function fnImportCindocAffaireContrats_Callback(response) {
    if (response == false) {
        return;
    }
    let currentItemContrat = currentDataItem("GridAffaireContrats");
    let currentItemAffaire = currentDataItem("GridAffaire")
    if (currentItemContrat == null) {
        return;
    }
    let result = false;
    ShowSpinner();
    $.post({
        url: urlGetDossierArchiveAffaire,
        data: { id: currentItemContrat.AFFA_ID },
        //async: false,
        success: function (response) {
            HideSpinner();
            let dossierRawDataItem = response.dataItem;
            dossierRawDataItem.TALE_ARCH_NOM = currentItemAffaire.AFFA_TALE_NOM;
            let appContext = ToGedAppContext("IMPORT_TIFF", dossierRawDataItem, currentItemContrat);
            result = CallGedAction(appContext);
            if (result == true) {
                generateWithModal("Contrat reconverti en 'pdf' avec succès!", "success");
            }
        }
    });

}