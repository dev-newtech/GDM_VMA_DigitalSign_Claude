function showDetails(data) {
    $("div#SocieteDetails").html(data);
    $("div#SocieteDetails").show();
}
function hideDetails() {
    $("div#SocieteDetails").html("");
    $("div#SocieteDetails").hide();
}
function fnVisualiserSociete() {
    let societeCode = currentDataField("GridSociete", "SOCI_CODE");
    if (societeCode == null)
        return;
    fnEditSociete(societeCode);
}
function fnModifierSociete() {
    let societeCode = currentDataField("GridSociete", "SOCI_CODE");
    if (societeCode == null)
        return;
    fnEditSociete(societeCode);
}

function fnEditSociete(societeCode) {
    var data = { id: societeCode };
    ShowSpinner();
    $.ajax({
        url: urlParametrageSocieteDetail,
        data: data,
        success: function (response) {
            showDetails(response)
            HideSpinner();
        }
    });
}

function fnEnregistrerSociete(e) {
    if (NeoValidate("form#frmFicheSociete")) {
        var inputData = $("form#frmFicheSociete").serialize();
        ShowSpinner();
        $.post({
            url: urlParametrageSocieteSave,
            data: inputData,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    DataSaved();
                    RefreshGrid("GridSociete", "");
                    hideDetails();
                }
            }
        });
    }
}
function fnAnnulerSociete(e) {
    let societeCode = currentDataField("GridSociete", "SOCI_CODE");
    if (societeCode != null) {
        //fnEditSociete(societeCode);
         hideDetails();
    }
}


function soci_supp_onclick(fld) {
    var date = new Date();
    console.log(fld.checked);
    var NewDate = kendo.toString(date, 'dd/MM/yyyy');
    if (fld.checked) {
        $("#SOCI_SUPP_EFFE").data('kendoDatePicker').value(NewDate);
    } else {
        $("#SOCI_SUPP_EFFE").data('kendoDatePicker').value("");
    }
}


function FnEnableFormFields() {
    $("#frmFicheSociete :input").prop('disabled', false);
    $("#frmFicheSociete :button").prop('disabled', false);
}

function fnAjouterSociete() {
    var data = {};
    $.ajax({
        url: urlParametrageSocieteCreate,
        data: data,
        success: function (response) {
            showDetails(response)
        }
    });
}
