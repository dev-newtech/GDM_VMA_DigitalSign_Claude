PreviewItemUtils = {

    fnPreviewItemDetails: (itemType, itemId, popupLevel) => {
        if (itemType == null || itemId == 0) {
            return;
        }
        let urlData;
        let popupDetailsName = "";
        let popupDetailTitle = kendo.format("Details {0}:{1}", itemType, itemId);
        let divDetail = "";
        switch (itemType) {
            case "Talent":
                urlData = urlTalentData;
                popupDetailsName = "PopupTalentDetails";
                divDetail = "detailTalentItem";
                //$("#talentDetails").empty();
                break;
            case "Contractant":
                urlData = urlContractantData;
                popupDetailsName = "PopupContractantDetails";
                divDetail = "detailContractantItem";
                //$("#contractantDetails").empty();
                break;
            case "Oeuvre":
                urlData = urlOeuvreDetail;
                popupDetailsName = "PopupOeuvreDetails";
                divDetail = "detailOeuvreItem";
                break;
            case "Affaire":
                urlData = urlAffaireData;
                popupDetailsName = "PopupAffaireDetails";
                divDetail = "detailAffaireItem";
                $("#affaireDetails").empty();
                break;
        }
        // SST & YTR : 24/07/2018
        // Juste avant la réuo. du html, vider les div divDetail
        // sinon doublons input Kendo  et affichage cassé
        //$("#talentDetails").empty();
        //$("#talentDetails").empty();
        //$("#talentDetails").empty();
        //$("#talentDetails").empty();

        let divDialogSelector = kendo.format("div#divKendoWindow[popupLevel='{0}']", popupLevel);
        let KendoWindowPopup = $(divDialogSelector).kendoWindow({
            content: {
                url: urlPreviewItem,
                type: "GET",
                error: function (xhr, status, error) {
                    AjaxError(xhr, status, error);
                    KendoWindowPopup.data("kendoWindow").center().close();
                },
            },
            draggable: true,
            modal: true,
            resizable: false,
            visible: false /*don't show it yet*/
        });
        $(divDialogSelector).data("kendoWindow").title(popupDetailTitle)
            .setOptions({
                width: 1200,
                height: 600
            });

        // Au chargement de la popup --> Binding MVVM
        $(divDialogSelector).data("kendoWindow").bind("refresh", function (e) {
            PreviewItemUtils.fnBindPopupPreviewItem(divDetail, urlData, itemType, itemId);
        });

        // Montrer la zone pour sélectionner
        $(divDialogSelector).removeClass("hidden");
        // Ouvrir la fenêtre
        KendoWindowPopup.data("kendoWindow").center().open();
    },

    fnBindPopupPreviewItem: (divDetail, urlData, itemType, itemId) => {
        let data = { id: itemId };
        setElemProgress("PreviewDetailItemDiv", true);
        $.ajax({
            url: urlData,
            data: data,
            success: function (dataItem) {
                switch (itemType) {
                    case "Talent":
                        viewModelContext.bindViewModel_Talent(dataItem);
                        viewModelTalent.dataBind();
                        break;
                    case "Contractant":
                        viewModelContext.bindViewModel_Contractant(dataItem);
                        viewModelContractant.dataBind();
                        break;
                    case "Affaire":
                        viewModelContext.bindViewModel_Affaire(dataItem);
                        viewModelAffaire.dataBind();
                        break;
                    case "Oeuvre":
                        viewModelContext.bindViewModel_Oeuvre(dataItem);
                        break;
                }
                setElemProgress("PreviewDetailItemDiv", false);
                $("#" + divDetail).show();
            }
        });
    }
}