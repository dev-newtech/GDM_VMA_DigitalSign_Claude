function fnShowSamplePopup(sampleName) {

    // Récuprér le config de la popuo
    let popupSampleConfig = fnGetSampleDialogConfig(sampleName);

    // Valider la config
    if (!popupSampleConfig) {
        generateWithModal("Sample popup config missing", 'error');
        return;
    }

    // Ouvrir la template MVVM
    let popupReportUrl = kendo.format("{0}/{1}.html", urlMvvmViewsSampleBaseUrl, sampleName);
    console.log("popupUrl", popupReportUrl);
    let KendoWindowPopup = $("div#divKendoWindow").kendoWindow({
        content: {
            url: popupReportUrl,
            type: "GET",
            error: function (xhr, status, error) {
                AjaxError(xhr, status, error);
                KendoWindowPopup.data("kendoWindow").center().close();
            },
            refresh: function (data) {
            }
        },
        close: function () {
            $("div#divKendoWindow").html("");
        },
        draggable: true,
        //height: popupSampleConfig.popupHeight,
        modal: true,
        resizable: false,
        //width: popupSampleConfig.popupWidth,
        visible: false /*don't show it yet*/
    });
    $("div#divKendoWindow").data("kendoWindow").title(popupSampleConfig.popupTitle)
        .setOptions({
            width: popupSampleConfig.popupWidth,
            height: popupSampleConfig.popupHeight
        });

    // A l'ouverture de la popup
    $("div#divKendoWindow").data("kendoWindow").bind("refresh", popupSampleConfig.bindingHandler);

    // Montrer la zone pour sélectionner
    $("div#divKendoWindow").removeClass("hidden");

    // Ouvrir la fenêtre
    KendoWindowPopup.data("kendoWindow").center().open();
}


function fnGetSampleDialogConfig(sampleName) {
    let configPopupItem = {};
    switch (sampleName.toLowerCase()) {

        case "widget":
            configPopupItem.popupTitle = "widget";
            configPopupItem.popupWidth = 1450;
            configPopupItem.popupHeight = 750;
            configPopupItem.bindingHandler = bindSampleWidgetViewModel;
            break;
        case "propget":
            configPopupItem.popupTitle = "property get";
            configPopupItem.popupWidth = 580;
            configPopupItem.popupHeight = 860;
            configPopupItem.bindingHandler = bindSamplePopGetViewModel;
            break;
        case "listview":
            configPopupItem.popupTitle = "listView SSt et YTR proto";
            configPopupItem.popupWidth = 580;
            configPopupItem.popupHeight = 860;
            configPopupItem.bindingHandler = bindSampleListViewViewModel;
            break;

      
    }
    return configPopupItem;
}