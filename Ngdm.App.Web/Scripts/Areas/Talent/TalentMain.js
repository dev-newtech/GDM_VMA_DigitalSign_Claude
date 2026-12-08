function GetCurrentTalent() {
    return { idTalent: currentDataField("GridTalent", "TALE_ID") }

}
function GetTalentName() {
    console.log("Nom talent : ", currentDataField("GridTalent", "TALE_PSEU_NOM"))
    return { nomTalent: currentDataField("GridTalent", "TALE_PSEU_NOM"), prenTalent: currentDataField("GridTalent", "TALE_PSEU_PREN") }
}


function DisplayData_Talent(zone) {

    if (zone == "TabTalentListe") {
        navigationContext.fnSetTabContentGridTitle(zone, "GridTalent");
        return;  // Ne pas recharger la liste
    }

    let idTalent = GetCurrentTalent().idTalent;
    if (idTalent == null)
        return;

    // La div liste est toujours le premier enfant exemple TabOeuvreListe > oeuvreList
    let targetDivListSelector = "div#" + zone + " > div:eq(0)";
    // La div details est toujours le deuxième enfant exemple TabOeuvreListe > oeuvreDetails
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
    data = { idTalent: idTalent },
    success = function (data) {
        HideSpinner();
        $("#TabTalentAffaires > #affaireList").html(""); // FRJ, SST et MMA le 12/04/17 pour ne pas avoir une 
        // combo serachCriteria chargée en double
        $(targetDivListSelector).html(data);
    });
}

function fnAjouterTalent(e) {
    FnEdit_Talent(0);
}
function fnVisualiserTalent(e) {
    let idTalent = currentDataField("GridTalent", "TALE_ID");
    if (idTalent == null)
        return;
    FnEdit_Talent(idTalent);
}
function fnModifierTalent(e) {
    let idTalent = currentDataField("GridTalent", "TALE_ID");
    if (idTalent == null)
        return;
    FnEdit_Talent(idTalent)
}


function FnEdit_Talent(idTalent) {

    var data = { id: idTalent };
    ShowSpinner();
    $.ajax({
        url: urlTalentData,
        data: data,
        success: function (resultat) {
            // Cacher la zone liste
            $("div#talentList").slideUp();
            // Binding MVVM
            viewModelContext.bindViewModel_Talent(resultat);
            // Autres intialisation des données aprés le bind
            viewModelTalent.dataBind();
            // Montrer la zone Détails
            $("div#talentDetails").slideDown();
            HideSpinner();
        }
    });
}

function SaveTalent() {

    viewModelTalent.save();
}
function SaveTalentWithOtherSoc(saveOtherSoc, existantId) {

    console.log("function SaveTalent(existantId)", existantId);
    viewModelTalent.save(existantId);
}

function SaveTransfert() {
    $('#window').data("kendoWindow").center().open();
}
function onSelectTalentTabStrip(e) {
    viewModelTalent.selectTab(e);
}

function OnCustomEditPopupGridItem_Historique_Transfere(dataItem) {
    // Au moment de création d'une nouvelle historique, initialiser cetains champs
    if (dataItem.HIST_TRAN_ID == 0) { // Création
        dataItem.set("HIST_TRAN_DATE", new Date());
        dataItem.set("SOCI_CODE", currentUserProfile.UserSocieteLoginCode);
        dataItem.set("TALE_PSEU_NOM", viewModelTalent.TALE_PSEU_NOM);
        dataItem.set("TALE_PSEU_PREN", viewModelTalent.TALE_PSEU_PREN);
    } else {
        fn_fill_agent_combo("#AGENT_SOCI_ORIG", DataGridPopupEditingItems.GridTalentHistorique_Transfere.SOCI_CODE);
        fn_fill_agent_combo("#AGENT_SOCI_RECE", DataGridPopupEditingItems.GridTalentHistorique_Transfere.SOCI_CODE_RECE);
    }
}
function fnAjouterTalentHistorique_Transfere(e)
{ }

function fnVisualiserTalentHistorique_Transfere(e) {
    var grid = $("#GridTalent").data("kendoGrid");
    var selectedItem = grid.dataItem(grid.select());
    if (selectedItem == null) {
        generateWithModal('Veuillez sélectionner une ligne', 'information');
        return;
    }
}


function fn_soci_code_talent_onchanged() {
    fn_fill_agent_combo("#AGENT_SOCI_ORIG", DataGridPopupEditingItems.GridTalentHistorique_Transfere.SOCI_CODE);
}

function fn_soci_code_rece_talent_onchanged() {
    fn_fill_agent_combo("#AGENT_SOCI_RECE", DataGridPopupEditingItems.GridTalentHistorique_Transfere.SOCI_CODE_RECE);
}

function fn_fill_agent_combo(agentCombo, sociCombo) {
    // var value = $(sociCombo).val();
    var value = sociCombo;
    //MCA : 20/04/2018 http://nbconseil-helpdesk.com/cockpit/tickets/edit/375
    $.ajax({
        url: urlWebApiAgentBaseUrl + "/ListeAgentBySociete",
        data: { sociCode: value },
        success: function (response) {
            $(agentCombo).kendoDropDownList({
                dataSource: response,
                dataTextField: "Text",
                dataValueField: "Value",
                optionLabel: "..."
            });
        }
    });
}

//************************************************ FIN : Popup parcours prof
function btn_talentadre_fisc_copier_onclick(e) {
    copyMvvmProp('#divTalentAdrFiscale', viewModelTalent);
}
//***************************************************

function GetSelectedSocieteFromCombo() {
    let combo = $("#SOCI_CODE").data("kendoDropDownList");
    let SelectedSteCode = combo.value();
    if (SelectedSteCode == null || SelectedSteCode == "") {
        generateWithModal('Veuillez sélectionner une société.', 'information');
        return null;
    }
    let SelectedSteName = combo.text().split(" : ")[1];
    return { SelectedSteCode: SelectedSteCode, SelectedSteName: SelectedSteName };
}


function btn_talentchoix_societe_recep_ok_onclick(e) {
    SelectedSte = GetSelectedSocieteFromCombo();
    if (SelectedSte == null)
        return;

    let selectedTalent = currentDataItem("GridTalent");
    var data = { nomTalent: selectedTalent.TALE_PSEU_NOM, prenomTalent: selectedTalent.TALE_PSEU_PREN, codeSte: SelectedSte.SelectedSteCode };
    ShowSpinner();
    if (transfTalent) {
        $.ajax({
            url: urlTalentExisteDansSte,
            data: data,
            success: function (resultat) {
                $('#windowSocietesRecep').data("kendoWindow").close();
                HideSpinner();
                if (resultat.existantId != 0) {
                    generateWithModal(resultat.msg, 'information');
                    generateWithModalWithTwoButton('Voulez-vous copier tous les informations de ce talent vers la société ' + SelectedSte.SelectedSteName + '?', 'information', fnDataCopyConfirmationResult);
                } else {
                    fnDataCopyContinuetionResult('Ok');
                }
            }
        });
    } else {
        $.ajax({
            url: urlTalentExisteDansSteCV,
            data: data,
            success: function (resultat) {
                $('#windowSocietesRecep').data("kendoWindow").close();
                HideSpinner();
                if (resultat.existantId == 0) {
                    generateWithModal(resultat.msg, 'error');
                } else {
                    fnContinueTransfertCV(resultat.existantId);
                }
            }
        });
    }
}

function fnContinueTransfertCV(existantId) {
    ShowSpinner();
    generateWithModal('Copie en cours....', 'information');
    let selectedTalent = currentDataItem("GridTalent");
    var data = { newSociete: SelectedSte.SelectedSteCode, IdTalentSocieteReceptrice: existantId, IdTalentSocieteOrigine: selectedTalent.TALE_ID };
    $.ajax({
        url: urlTalentCopyCVData,
        data: data,
        success: function (resultat) {
            HideSpinner();
            generateWithModal(resultat.msg, resultat.etat);
        }
    });
}

function fnDataCopyConfirmationResult(btnText) {
    if (btnText != 'Ok')
        return;
    generateWithModalWithTwoButton('Un talent avec le même nom et le même prénom existe déjà chez ' + SelectedSte.SelectedSteName + '. Voulez-vous continuer la copie ?', 'information', fnDataCopyContinuetionResult);
}
function fnDataCopyContinuetionResult(btnResult) {
    if (btnResult != 'Ok')
        return;
    ShowSpinner();
    generateWithModal('Copie en cours....', 'information');
    var grid = $("#GridTalent").data("kendoGrid");
    var selectedItem = grid.dataItem(grid.select());
    var data = { talentId: selectedItem.TALE_ID, codeSte: SelectedSte.SelectedSteCode };
    $.ajax({
        url: urlTalentCopyData,
        data: data,
        success: function (resultat) {
            HideSpinner();
            generateWithModal(resultat.msg, resultat.etat);
        }
    });
}
function noActionMethod(btnTxt) {
    //MMA: cette méthode ne fait rien dans ce cas.
}
function btn_talentchoix_societe_recep_annuler_onclick(e) {

}



//*****************************
var SelectedSte = {};
var transfTalent = true;
function fnTransfertTalent(e) {
    transfTalent = true;
    SelectNewSocieteForTransfert();
}

function fnTransfertCVTalent(e) {
    transfTalent = false;
    SelectNewSocieteForTransfert();
}

function SelectNewSocieteForTransfert() {
    var selectedItem = currentDataItem("GridTalent");
    if (selectedItem == null)
        return;
    // Reset Ste infos
    SelectedSte = {};
    // On garde en local la statut du talent
    var statutCode = selectedItem.STAT_TALE_CODE;
    ShowSpinner();
    $.ajax({
        url: urlTalentSocietesRecep,
        data: { codeStatut: statutCode, transfTalent: transfTalent },
        success: function (resultat) {
            HideSpinner();
            //console.log(resultat);
            if (resultat.transfert) {
                $('#windowSocietesRecep').data("kendoWindow").center().open();
            } else {
                generateWithModal(resultat.erreur, 'error');
            }
        }
    });
}

function tale_tran_web_onclick(fld) {
    var statutCombo = $("#STAT_TALE_CODE").data("kendoDropDownList");
    if (fld.checked && statutCombo.value() != "EFF") {
        generateWithModal("Impossible de demander le transfert sur le web pour un talent avec le statut '" + statutCombo.text() + "'.", 'error');
        fld.checked = false;
    }
}


function fbox_Talentadrfisc_ADRE_INTE_onchange(elm) {
    fnCopyUrlFromTextBoxToLink("#TALE_ADRE_FISC_ADRE_INTE", "#TALE_ADRE_FISC_ADRE_INTE_LINK");
}
function fbox_Talentadrcorr_ADRE_INTE_onchange(elm) {
    fnCopyUrlFromTextBoxToLink("#TALE_ADRE_CORR_ADRE_INTE", "#TALE_ADRE_CORR_ADRE_INTE_LINK");
}

function onUploadPhotoTalent(e) {
    e.data = { idTalent: viewModelTalent.TALE_ID }
}
function onSelectPhotoTalent(e) {
    let imageType = e.files[0].extension.toLowerCase();
    if (imageType != ".jpg") {
        generateWithModal("Uniquement les photos de type '.jpg' sont autorisés", "error");
        e.preventDefault();
        return false;
    }
}

function onPhotoTalentUploadSuccess(e) {
    if (e.response.result == false) {
        generateWithModal("Erreur d'upload de la photo", "error");
    }
    generateWithModal("photo uploadé avec succés", "success");
    viewModelTalent.set("TALE_PHOTO_PATH", e.response.data + "?ts=" + new Date().getTime());
}
// appeler on change du num ss dans talent et ayant droit 
function NumSSChange(viewModel) {
    console.log(" prefixe = ", viewModel.SS_PREFIX);
    if (viewModel.SS_PREFIX == "" || viewModel.SS_PREFIX == null) {
        viewModel.set("SS_SUFFIX", null);
        return;
    }
    if (viewModel.SS_PREFIX.length == 13) {
        let NumSS = viewModel.SS_PREFIX;

        // Renvoie un nombre spécifié de caractères à partir d'une chaîne
        //Mid(String, Start As Long, [Length])
        if (NumSS.substring(6, 7).toUpperCase() == "B") {
            NumSS = NumSS.toUpperCase().Replace("B", "0");
            NumSS = toDecimalValue(NumSS) - 2000000;
        }
        else {
            if (NumSS.substring(6, 7).toUpperCase() == "A") {
                NumSS = NumSS.toUpperCase().Replace("A", "0");
                NumSS = toDecimalValue(NumSS) - 1000000
            }
        }
        let NumSSCle = calculCleSecu(NumSS);
        let suff_num = kendo.parseInt(NumSSCle);
        if (suff_num != null) {
            suff = kendo.toString(suff_num, "00")
        }
        viewModel.set("SS_SUFFIX", suff);
    }
    else
        viewModel.set("SS_SUFFIX", null);
}
function calculCleSecu(NumeroSecu) {
    if (NumeroSecu.length == 13) {
        let n1 = toDecimalValue(NumeroSecu.substring(0, 7));
        let n2 = toDecimalValue(NumeroSecu.substring(NumeroSecu.length - 6));
        let p = (n1 % 97) * 27 + n2 % 97;
        p = p % 97;
        p = 97 - p;
        return p;
    }

}

function fnSupprimerTalent() {
    let item = currentDataItem("GridTalent");
    if (item == null)
        return;
    let actionDroit = $(event.target).attr("btn-action-droit");
    if (hasDroit(parseInt(actionDroit)) == false) {
        generateWithModal("Vous n'avez pas le droit d'effectuer cette action.", "error");
        return;
    }
    showDialogYesNo("Etes vous sur de vouloir supprimer ce talent ?", fnSupprimerTalentCheckRules_CallBack);
}
function fnSupprimerTalentCheckRules_CallBack(userResponse) {
    if (userResponse == false)
        return;

    ShowSpinner();
    let idTalent = currentDataField("GridTalent", "TALE_ID");
    if (idTalent == null)
        return;
    $.post({
        url: urlTalentBeforeDestroy,
        data: { idTalent: idTalent },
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
                fnSupprimerTalent_CallBack(idTalent);
            }
        }
    });
}

function fnSupprimerTalent_CallBack(talentID) {
    ShowSpinner()
    $.post({
        url: urlTalentDestroy,
        data: { idTalent: talentID },
        success: function (response) {
            HideSpinner();
            if (response.success == false) {
                console.log(response.message)
                displaySaveErrors("Erreur lors du suppression du talent!");
            } else {
                DataDeleted();
                // Rafraîchir la liste
                GridResetFilter("GridTalent");
                RefreshGrid("GridTalent");
            }
        }
    });
}