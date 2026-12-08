function fnAjouterOperateur() {

}


function OnCustomEditPopupGridItem_Operateur(dataItem) {

    let viewModel = $("#OPER_TYPE")[0].kendoBindingTarget.source;
    viewModel.groupEnabled = true;
    viewModel.setGroupEnabled = function (e) {
        console.log("setGroupEnabled")
        //console.log("this groupEnabled before", this.groupEnabled);
        //this.set("groupEnabled", this.isNew() || (this.get("OPER_TYPE") != "HPR"));
        //console.log("this groupEnabled after", this.groupEnabled);
    }
    //viewModel = Object.assign(viewModel, viewModelOperateur)

    console.log("OPER_TYPE data-bind", $("#OPER_TYPE").attr("data-bind"));
    console.log("OPER_GROU  data-bind", $("#OPER_GROU").attr("data-bind"));



    //$("#OPER_TYPE").attr("data-bind", "value:OPER_TYPE, events:{change:setGroupEnabled}")
    //$("#OPER_GROU").attr("data-bind", "value:OPER_GROU, enabled:groupEnabled")

    //kendo.bind($("#OPER_TYPE"), dataItem);
    //kendo.bind($("#OPER_GROU"), dataItem);

    //$("#OPER_CODE").attr("data-bind", "enabled:isNew")


    // NGDM Opérateur Détail : En mode modification ces champs doivent être désactivés
    // - code , mdp et mdp confirm
    //setInputDisabled("input#OPER_CODE", !dataItem.isNew());

    ////  En mode modification Si type  = HYP alors combo group est désactivée
    //if (!dataItem.isNew()) {
    //    let operType = $("#OPER_TYPE").data("kendoDropDownList").dataItem().Value;
    //    $("#OPER_GROU").data("kendoDropDownList").enable(operType != "HPR");
    //}
}


function setWebPassword(e) {
    var grid = $("#GridOperateur").data("kendoGrid");
    var trItem = $(e.target).parent().closest("tr");
    let selectedItem = grid.dataItem(trItem);
    setUserPassword(selectedItem.OPER_ID, selectedItem.OperateurFullName);
}

function setCurrentUserPassword() {
    setUserPassword(currentUserProfile.OPER_ID, currentUserProfile.UserFullName);
}


function setUserPassword(id_oper, oper_FullName) {
    let windowTitle = "Changement mot de passe de : " + oper_FullName;

    console.log("id_oper", id_oper);

    let win = $("#popupPwdReset").kendoWindow({
        content: {
            url: urlSecurityResetPassword,
            data: { operateurId: id_oper }
        },
        draggable: true,
        height: "175px",
        modal: true,
        resizable: false,
        width: "480px",
        visible: false /*don't show it yet*/
    });

    win.data("kendoWindow").title(windowTitle);
    win.data("kendoWindow").center().open();

}


function userpassworddisplay_onclick(e) {
    if ($("#UserPasswordDisplay").is(":checked")) {
        $("input#UserPassword.k-textbox").attr("type", "text");
        $("input#UserPasswordConfirm.k-textbox").attr("type", "text");
    } else {
        $("input#UserPassword.k-textbox").attr("type", "password");
        $("input#UserPasswordConfirm.k-textbox").attr("type", "password");
    }
}

function btn_security_enregistrer_onclick(e) {
    if (NeoValidate("div#popupPwdReset")) {
        ShowSpinner();
        var inputData = $("form#frmResetPwd").serialize();
        $.post(
                url = urlSecurityResetPassword,
                data = inputData,
                success = function (data) {
                    HideSpinner();
                    if (!data.success) {
                        generateWithModal(data.error, 'error');
                    } else {
                        generateWithModal(data.message, 'success');
                        // Fermer la popup
                        $("#popupPwdReset").data("kendoWindow").close();
                    }
                });
    }
}

function btn_security_fermer_onclick(e) {
    // Fermer la popup
    $("#popupPwdReset").data("kendoWindow").close();
}

function btn_security_pwdgenerer_onclick(e) {
    // Générer un nouveau mot de passe aléatoirement
    var url = urlSecurityGeneratePassword;
    $.get(
            url = urlSecurityGeneratePassword,
            success = function (data) {
                if (!data.success) {
                    generateWithModal(data.error, 'error');
                } else {
                    $("input#UserPassword.k-textbox").val(data.item);
                    $("input#UserPasswordConfirm.k-textbox").val(data.item);
                }
            });

}