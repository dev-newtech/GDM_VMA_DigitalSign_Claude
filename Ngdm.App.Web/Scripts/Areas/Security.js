function NeoPageLoad() {
    console.log("NeoPageLoad")

    $("input#btnLogin").click(function () {
        fnLogin();
    });
}

function fnLogin() {
    if (NeoValidate("div.login-container")) {
        ShowSpinner();
        var inputData = $("form#frmLogin").serialize();
        var url = urlSecurityLogin;
        $.post(
                url,
                data = inputData,
                success = function (data) {
                    HideSpinner();
                    if (!data.success) {
                        generateWithModal(data.error, 'error');
                    } else {
                        window.location.href = data.urlTo;
                    }
                });
    }
}