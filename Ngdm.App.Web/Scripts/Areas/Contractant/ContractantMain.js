function GetCurrentContractant() {
    return { idContractant: currentDataField("GridContractant", "CONT_ID") }
}

function DisplayData_Contractant(zone) {
    if (zone == "TabContractantListe") {
        navigationContext.fnSetTabContentGridTitle(zone, "GridContractant");
        return;  // Ne pas recharger la liste
    }

    let idContractant = GetCurrentContractant().idContractant;
    if (idContractant == null)
        return;

    // La div liste est toujours le premier enfant exemple TabContractantListe > contractantList
    let targetDivListSelector = "div#" + zone + " > div:eq(0)";
    // La div details est toujours le deuxième enfant exemple TabContractantListe > contractantDetails
    let targetDivDetailSelector = "div#" + zone + " > div:eq(1)";
    // Si pas de div liste imbriquée, le rendu sera directement  dans la zone
    if ($(targetDivListSelector).length == 0)
        targetDivListSelector = "div#" + zone;

    let serviceName = zone.replace("Tab", "");
    let urlList = eval("url" + serviceName);

    console.log("zone", zone);
    console.log("urlList", urlList);
    ShowSpinner();
    $.get(
        url = urlList,
        data = { idContractant: idContractant },
        success = function (data) {
            HideSpinner();
            $(targetDivListSelector).html(data);
        });
}


function fnVisualiserContractant(e) {
    let gridName = "";
    if (e != null) {
        gridName = e.sender.element.attr('id');
    } else {
        gridName = "GridContractant";
    }
    let idContractant = currentDataField(gridName, "CONT_ID");
    if (idContractant == null)
        return;
    FnEdit_Contractant(idContractant)
}
function fnModifierContractant(e) {
    let idContractant = currentDataField("GridContractant", "CONT_ID");
    if (idContractant == null)
        return;
    FnEdit_Contractant(idContractant)
}

function FnEdit_Contractant(idContractant) {
    var data = { id: idContractant };
    ShowSpinner();
    $.ajax({
        url: urlContractantData,
        data: data,
        success: function (contractantRawDataItem) {
            // Cacher la zone liste
            $("div#contractantList").slideUp();
            // Binding MVVM
            viewModelContext.bindViewModel_Contractant(contractantRawDataItem);
            // Autres intialisation des données aprés le bind
            viewModelContractant.dataBind();
            // Montrer la zone Détails
            $("div#contractantDetails").slideDown();
            HideSpinner();
        }
    });
}
function fnAjouterContractant(e) {
    FnEdit_Contractant(0); //Contractant id=0 => ajout

}

function fnSupprimerContractant() {
    let item = currentDataItem("GridContractant");
    if (item == null)
        return;
    let actionDroit = $(event.target).attr("btn-action-droit");
    if (hasDroit(parseInt(actionDroit)) == false) {
        generateWithModal("Vous n'avez pas le droit d'effectuer cette action.", "error");
        return;
    }
    showDialogYesNo("Voulez-vous supprimer le contractant sélectionné ?", fnSupprimerContractantCheckRules_CallBack);
}
function fnSupprimerContractantCheckRules_CallBack(userResponse) {
    if (userResponse == false)
        return;

    ShowSpinner()
    let idContractant = currentDataField("GridContractant", "CONT_ID");
    if (idContractant == null)
        return;
    $.post({
        url: urlContractantBeforeDestroy,
        data: { idContractant: idContractant },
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
                fnSupprimerContractant_CallBack(idContractant);
            }
        }
    });
}

function fnSupprimerContractant_CallBack(contractantID) {
    ShowSpinner()
    $.post({
        url: urlContractantDestroy,
        data: { idContractant: contractantID },
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log(response.message)
                generateWithModal("Erreur lors de la suppression du contractant !", "error");
            } else {
                DataDeleted();
                //Effacer le filter
                GridResetFilter("GridContractant");
                // Rafraîchir la liste
                RefreshGrid("GridContractant");
            }
        }
    });
}

//************************************************ FIN : Popup parcours prof
function btn_contractantadre_fisc_copier_onclick(e) {
    copyMvvmProp('#divContractantAdrFiscale', viewModelContractant);
}
//***************************************************

function fbox_Contractantadrfisc_ADRE_INTE_onchange(elm) {
    fnCopyUrlFromTextBoxToLink("#CONT_ADRE_FISC_ADRE_INTE", "#CONT_ADRE_FISC_ADRE_INTE_LINK");
}
function fbox_Contractantadrcorr_ADRE_INTE_onchange(elm) {
    fnCopyUrlFromTextBoxToLink("#CONT_ADRE_CORR_ADRE_INTE", "#CONT_ADRE_CORR_ADRE_INTE_LINK");
}
function onSelectContractant_TabStrip(e) {
    viewModelContractant.selectTab(e);
}
//Doublons
function fnFermerDoublonsContractant() {
    $("div#selector-content").data("kendoWindow").close();
}
function fnVisualiserDoublonsContractant() {
    let idContractant = currentDataField("GridContractant", "CONT_ID");
    if (idContractant == null)
        return;
    PreviewItemUtils.fnPreviewItemDetails("Contractant", idContractant, 2);
}
function cont_supp_onclick(e) {
    if (e.checked)
        viewModelContractant.set("CONT_SUPP_EFFE", moment(new Date, "dd/MM/YYYY").toDate());
    else
        viewModelContractant.set("CONT_SUPP_EFFE", null);
}