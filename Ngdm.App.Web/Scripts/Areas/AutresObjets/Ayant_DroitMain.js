var tabLoaded = [1, 0, 0, 0, 0, 0, 0, 0];
function ayantDroitTabStrip_OnSelect(e) {
    var tabLoaded = [1, 1, 1, 1, 1, 1, 1, 1];

}

function OnCustomEditPopupGridItem_AyantDroit(dataItem) {

    $("input#SS_PREFIX").bind("change", function () { NRCSAyanDroitChanged(dataItem); }
    );
    fnFillTVAHistory(dataItem.AYAN_ID);
    if (dataItem.isNew()) {

        $("button#btn_ayantdroit_generermotcle").disable(false);
        setInputDisabled("input#AYAN_BANC_NOM", false);
        $("#AYAN_DROI_HIST_TVA").data("kendoDropDownList").enable(false)
        //$("#AYAN_DROI_HIST_TVA").data("kendoDropDownList").wrapper.hide()
        //set checked when ADD
        $("#AYAN_RESI_FRAN_BOOL").prop("checked", true);
    }
    else {
        $.post({
            url: urlAyantDroitGetOne,
            //async: false,
            data: { id: dataItem.AYAN_ID, loadExtra: true },
            success(data) {
                dataItem.set("AYAN_DROIT_ADRE_CORR", data.AYAN_DROIT_ADRE_CORR)
                dataItem.set("AYAN_DROIT_ADRE_FISC", data.AYAN_DROIT_ADRE_FISC)
                console.log("dataitem AyantDroitGetone:", dataItem);
                //kendo parse date pour les dates imbriqués
                fnParseDateImbrique(dataItem);
            }
        });

        $("button#btn_ayantdroit_generermotcle").disable(true);
        //MCA : 02/07/2018  FICHE 537
        //setInputDisabled("input#AYAN_BANC_NOM", true);
        //fnFillTVAHistory(dataItem.AYAN_ID);
        if ($("#AYAN_RESI_FISC_PAYS").val() == "") {
            $("#AYAN_RESI_FRAN_BOOL").prop("checked", true);
        }
        if (dataItem.AYAN_BANC_RIB != null && dataItem.AYAN_BANC_RIB.trim() != "") {
            let rib = dataItem.AYAN_BANC_RIB.split(' ');
            dataItem.set("BANQUE", rib[0]);
            dataItem.set("GUICHET", rib[1]);
            dataItem.set("COMPTE", rib[2]);
            dataItem.set("CLE", rib[3]);

        }
        if (dataItem.AYAN_NUM_SS != null && dataItem.AYAN_NUM_SS.trim() != "") {
            let pref = dataItem.AYAN_NUM_SS.substring(0, dataItem.AYAN_NUM_SS.length - 2);
            let suff = dataItem.AYAN_NUM_SS.substring(dataItem.AYAN_NUM_SS.length - 2);
            let suff_num = kendo.parseInt(suff);
            if (suff_num != null) {
                suff = kendo.toString(suff_num, "00")
            }
            dataItem.set("SS_PREFIX", pref);
            dataItem.set("SS_SUFFIX", suff);
        }
        //  btn_ayantdroitadre_fisc_copier_onclick(dataItem);
    }

    fnSetControlsResidFiscFR();
    //if (typeof (DataGridPopupEditingItems.GridAyantDroit) != "undefined") {
    //    DataGridPopupEditingItems.GridAyantDroit["AYAN_RESI_FRAN_BOOL"] = $("#AYAN_RESI_FRAN_BOOL").val();
    //    DataGridPopupEditingItems.GridAyantDroit.dirty = true;
    //}


}
function fnParseDateImbrique(dataItem) {
    //kendo parse date pour les dates  de correspondance imbriqués
    if (dataItem.AYAN_DROIT_ADRE_CORR.ADRE_EFFE) {
        dataItem.AYAN_DROIT_ADRE_CORR.ADRE_EFFE = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_CORR.ADRE_EFFE);
    }

    if (dataItem.AYAN_DROIT_ADRE_CORR.ADRE_FIN) {
        dataItem.AYAN_DROIT_ADRE_CORR.ADRE_FIN = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_CORR.ADRE_FIN);
    }

    if (dataItem.AYAN_DROIT_ADRE_CORR.ADRE_NOTE_DATE) {
        dataItem.AYAN_DROIT_ADRE_CORR.ADRE_NOTE_DATE = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_CORR.ADRE_NOTE_DATE);
    }

    if (dataItem.AYAN_DROIT_ADRE_CORR.ADRE_DATE_FIN) {
        dataItem.AYAN_DROIT_ADRE_CORR.ADRE_DATE_FIN = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_CORR.ADRE_DATE_FIN);
    }
    if (dataItem.AYAN_DROIT_ADRE_CORR.ADRE_CREA) {
        dataItem.AYAN_DROIT_ADRE_CORR.ADRE_CREA = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_FISC.ADRE_CREA);
    }
    // SST & MCA  16/05/17
    if (dataItem.AYAN_DROIT_ADRE_CORR.ADRE_MODI) {
        dataItem.AYAN_DROIT_ADRE_CORR.ADRE_MODI = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_CORR.ADRE_MODI);
    }
    //kendo parse pour les dates fisc imbriqués

    if (dataItem.AYAN_DROIT_ADRE_FISC.ADRE_EFFE) {
        dataItem.AYAN_DROIT_ADRE_FISC.ADRE_EFFE = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_FISC.ADRE_EFFE);
    }
    if (dataItem.AYAN_DROIT_ADRE_FISC.ADRE_FIN) {
        dataItem.AYAN_DROIT_ADRE_FISC.ADRE_FIN = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_FISC.ADRE_FIN);
    }
    if (dataItem.AYAN_DROIT_ADRE_FISC.ADRE_NOTE_DATE) {
        dataItem.AYAN_DROIT_ADRE_FISC.ADRE_NOTE_DATE = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_FISC.ADRE_NOTE_DATE);
    }
    if (dataItem.AYAN_DROIT_ADRE_FISC.ADRE_DATE_FIN) {
        dataItem.AYAN_DROIT_ADRE_FISC.ADRE_DATE_FIN = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_FISC.ADRE_DATE_FIN);
    }
    if (dataItem.AYAN_DROIT_ADRE_FISC.ADRE_CREA) {
        dataItem.AYAN_DROIT_ADRE_FISC.ADRE_CREA = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_FISC.ADRE_CREA);
    }
    // SST & MCA  16/05/17
    if (dataItem.AYAN_DROIT_ADRE_FISC.ADRE_MODI) {
        dataItem.AYAN_DROIT_ADRE_FISC.ADRE_MODI = kendo.parseDate(dataItem.AYAN_DROIT_ADRE_FISC.ADRE_MODI);
    }

}
function fnAjouterAyantDroit(editArgs) {

}
function btn_ayantdroitadre_fisc_copier_onclick(editArgs) {
    copyMvvmPropGridItem('#divADAdrFisc', DataGridPopupEditingItems.GridAyantDroit);
}

function fnFillTVAHistory(idAD) {
    $.ajax({
        url: urlAyantDroitHistTva,
        data: { idAD: idAD },
        success: function (response) {
            //listData = lst, montAnneeM = montAnnee1, montAnneeN = montAnnee2
            let jsonResult = JSON.parse(response);
            $("#AYAN_DROI_HIST_TVA").kendoDropDownList({
                dataSource: jsonResult.listData,
                dataTextField: "TVAAYAN_DROI_LIBE",
                dataValueField: "TVAAYAN_DROI_CLE",
                optionLabel: "..."
            });
            $("#AD_COMP_TVA_M").data("kendoNumericTextBox").value(jsonResult.montAnneeM);//2017
            $("#AD_COMP_TVA_N").data("kendoNumericTextBox").value(jsonResult.montAnneeN);//2016
        }
    });
}
function ayan_supp_onclick(editArgs) {

    $("#AYAN_SUPP_BOOL").click(function (e) {
        fnSetControls(editArgs);

    })

    fnSetControls(editArgs);
}

function fnSetControls(editArgs) {
    //test en cas ou la case supp et la date de suppression 
    //ne vont pas etre affichés dans pop up

    // Si la case supp. est cochée alors activer la zone date de suppression

    if ($("#AYAN_SUPP_BOOL").length != 0) {


        if ($("#AYAN_SUPP_BOOL").is(":checked")) {
            $("#AYAN_SUPP_EFFE").data("kendoDatePicker").enable(true);
            // On affecte la date du jour
            let toDay = new Date();
            $("#AYAN_SUPP_EFFE").data("kendoDatePicker").value(toDay);

        }
        else {
            //déactiver la zone date de suppression
            $("#AYAN_SUPP_EFFE").data("kendoDatePicker").enable(false);
            // Vider la date 
            $("#AYAN_SUPP_EFFE").data("kendoDatePicker").value("");
        }

    }

    if (typeof (DataGridPopupEditingItems.GridAyantDroit) != "undefined") {
        DataGridPopupEditingItems.GridAyantDroit["AYAN_SUPP_EFFE"] = $("#AYAN_SUPP_EFFE").data("kendoDatePicker").value();
        DataGridPopupEditingItems.GridAyantDroit.dirty = true;
    }

}

function ayan_resi_fran_onclick(editArgs) {
    fnSetControlsResidFiscFR(editArgs);
}

function fnSetControlsResidFiscFR(editArgs) {

    if ((($("#AYAN_RESI_FISC_PAYS").data("kendoDropDownList").value() == "") && ($("#AYAN_RESI_FRAN_BOOL").is(":checked"))) || ($("#AYAN_RESI_FRAN_BOOL").is(":checked"))) { //déactiver la zone 

        $("#AYAN_RESI_FISC_PAYS").data("kendoDropDownList").enable(false);

    }
    else {
        $("#AYAN_RESI_FISC_PAYS").data("kendoDropDownList").enable(true);
    }
}

function GetCiviSexe(civiCode) {
    ShowSpinner();
    //civiCode = $("#CIVI_CODE").data("kendoDropDownList").dataItem().Value;
    if (civiCode == null || civiCode == "") {
        HideSpinner();
        generateWithModal('La civilité est obligatoire pour la création du mot-clé', 'error');
        return;
    }
    $.ajax({
        url: urlAyantDroitGetCiviSexe,
        data: { civiCode: civiCode },
        success: function (resultat) {

            // return { civiSexe: resultat.civiSexe };
        }
    });
}
function btn_ayantdroit_generermotcle_onclick(e) {
    //ShowSpinner();
    setElemProgress("divAyantDroitPopup", true);

    let selected_Civi_Code = $("#CIVI_CODE").data("kendoDropDownList").dataItem();
    //console.log("selected_Civi_Code :", selected_Civi_Code);
    //YTR 17/01/2019 http://nbconseil-helpdesk.com/cockpit/tickets/edit/700
    if (selected_Civi_Code == null) {
        setElemProgress("divAyantDroitPopup", false);
        generateWithModal('Veuillez choisir une civilité pour la création du mot-clé', 'error');
        return;
    }
    var civi_Code = $("#CIVI_CODE").data("kendoDropDownList").dataItem().Value;
    if (civi_Code == null || civi_Code == "") {
        setElemProgress("divAyantDroitPopup", false);
        generateWithModal('La civilité est obligatoire pour la création du mot-clé', 'error');
        return;
    }

    //var civi_Code = $("#CIVI_CODE").data("kendoDropDownList").dataItem().Value;
    var nom = $("#AYAN_NOM").val();
    if (nom == null || nom == "") {
        setElemProgress("divAyantDroitPopup", false);
        generateWithModal('Le Nom est obligatoire pour la création du mot-clé', 'error');
        return;
    }
    var pren = $("#AYAN_PREN").val();

    $.ajax({
        url: urlAyantDroitCreerMotCle,
        data: { nom: nom, pren: pren, civi_Code: civi_Code },
        success: function (resultat) {
            //HideSpinner();
            setElemProgress("divAyantDroitPopup", false);

            if (!resultat.motValide) {
                generateWithModal(resultat.erreur, 'error');
            } else {
                //YTR 
                //http://nbconseil-helpdesk.com/cockpit/tickets/edit/700
                $("#AYAN_MOT_CLE").val(resultat.motCle);
                SetMotCle();
            }
        }
    });
}

function SetMotCle() {
    let dataItem = DataGridPopupEditingItems.GridAyantDroit;
    if (dataItem && dataItem.AYAN_ID == 0) {
        let mc = $("#AYAN_MOT_CLE").val();
        DataGridPopupEditingItems.GridAyantDroit.set("AYAN_MOT_CLE", mc);
    }
}

function OnAyantDroitSave(e) {
    SetMotCle();
}
function visualiserDetailAyantDroit() {
    alert("test here !")
}
function NRCSAyanDroitChanged() {
    NumSSChange(DataGridPopupEditingItems.GridAyantDroit);
}



