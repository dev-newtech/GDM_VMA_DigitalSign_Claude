//***Bouton Visualiser ACN***

function btn_talent_visualiseractenot_onclick() {
    ShowSpinner();
    $.post({
        url: urlTalentGetDocActNotorite,
        data: { idTalent: viewModelTalent.TALE_ID },
        async: false,
        success: function (response) {
            if (response.success == false) {
                console.log("Visualiser Document ACN displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {

                fnVisualiserDocumentACN(response.dossierItem, response.docItem);
            }
            HideSpinner();
        }
    });
}

function fnVisualiserDocumentACN(dossierACN, documentACN) {
    let appContext = {
        UseKendoWindow: false,
        ClientApp: 'GDM',
        OPER_CODE_GDM: currentUserProfile.UserLogin,
        OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
        TenantID: currentUserProfile.UserSocieteLoginId,
        UseCase: "PREVIEW_DOCUMENT",
        dIdTal: dossierACN.TALE_ARCH_ID,
        dType: dossierACN.DOSS_TYPE,
        dRang: dossierACN.DOSS_RANG,
        dNomTal: viewModelTalent.TALE_PSEU_NOM,
        dPrenTal: viewModelTalent.TALE_PSEU_PREN,
        dTitOeuv: documentACN.DOAR_COMM,
        aType: documentACN.TYDA_CODE
    };
    ViewGedAction(appContext);
}

//***Bouton Supprimer ACN***

function btn_talent_supprimeractenot_onclick() {
    showDialogYesNo("Attention ce document GDA a été numérisé!!!" +
  "Si vous supprimez ce document le document numérisé(NBC_GED) sera supprimé." +
    "Voulez-vous vraiment supprimer le document sélectionné ?", fnSupprimerDocACN_CallBack)

}

function fnSupprimerDocACN_CallBack(userResponse) {
    if (userResponse == false) {
        return;
    }
    $.post({
        url: urlTalentGetDocActNotorite,
        data: { idTalent: viewModelTalent.TALE_ID },
        async: false,
        success: function (response) {
            if (response.success == false) {
                console.log("Supprimer Document ACN displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {
                fnSupprimerACN(response.dossierItem, response.docItem);
            }
            HideSpinner();
        }
    })
}
function fnSupprimerACN(dossierACN, docACN) {
    let appContext = ToGedAppContext("DELETE_DOCUMENT", dossierACN, docACN);
    //callged 
    let result = CallGedAction(appContext);
    if (result) {
        ShowSpinner();
        $.post({
            url: urlDocumentACNDestroy,
            data: docACN,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("document ACN displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    DataDeleted();
                    SetDocumentActeNotarieButtons(false);
                }
            }
        })
    }
    else {
        return;
    }
}

//***Bouton Archive ACN***
function fnNumeriserDocumentActNotorite(dossierItem, docItem) {
    let dossierACN = toJsonDates(dossierItem);
    let documentACN = toJsonDates(docItem);
    let appContext = ToGedAppContext("SCAN_DOCUMENT", dossierACN, documentACN);
    appContext.dNomTal = viewModelTalent.TALE_PSEU_NOM;
    appContext.dPrenTal = viewModelTalent.TALE_PSEU_PREN;
    appContext.dGDM = "O";
    ViewGedAction(appContext);
}

function UpdateDocumentActeNotoriteScanned_CallBack(sourceDocument) {
    $.post({
        url: urlUpdateActeNotoriteScanned,
        data: { item: sourceDocument },
        async: false,
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log("document Acte Notarié displaySaveErrors", response.errors);
                displaySaveErrors(response.errors);
            }
            else {
                generateWithModal("Le Scan a été effectué avec succès  ", 'success');
                SetDocumentActeNotarieButtons(true);
            }

        }
    });
}

function SetDocumentActeNotarieButtons(scanSucceeded) {
    viewModelTalent.set("hasDocumentActNotorite", scanSucceeded);
}
