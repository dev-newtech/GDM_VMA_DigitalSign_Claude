function setGridRecapRevenuDetailToolbar(mode) {
    let grid = getKendoGrid("GridRecapRevenuDetail");
    if (grid == null) {
        return;
    }
    let btnAjouter = $("#btnAjouterDetailModel")
    let btnModifier = $("#btnModifierDetailModel");
    let btnSupprimer = $("#btnSupprimerDetailModel");

    // Cas des selector
    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            if ($("#GridRecapRevenuDetail").data("kendoGrid").dataSource.total() == 0) {
                btnAjouter.attr('disabled', false);
                btnModifier.attr('disabled', true);
                btnSupprimer.attr('disabled', true);
            }
            else {
                btnAjouter.attr('disabled', false);
                btnModifier.attr('disabled', false);
                btnSupprimer.attr('disabled', false);
            }
            break;
        case "ADD":
        case "UPDATE":
            btnAjouter.attr('disabled', true);
            btnModifier.attr('disabled', true);
            btnSupprimer.attr('disabled', true);
            break;
    }
}

function fnAjouterModelRecapDetail() {
    // Créer une nouvelle instance 
    let model = newModeleDetail();
    // Binding MVVM
    viewModelContext.bindViewModel_ModeleRecapRevenuRubrique(model);
    // Le viewModel devient éditable
    viewModelRecapRevenuRubrique.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    //setGridModeleRecapRevenuToolbar("ADD");
    // Rendre visible la zone détails
    $("div#RecapModeleRevenuRubrique").fadeIn();
    setGridRecapRevenuDetailToolbar("ADD");

}
function fnModifierModeleRecapDetail() {
    // Sélection obligatoire d'une ligne
    let selectedItem = currentDataItem("GridRecapRevenuDetail");
    if (selectedItem == null)
        return;
    // Le viewModel devient éditable
    viewModelRecapRevenuRubrique.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    //setGridModeleRecapRevenuToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#RecapModeleRevenuRubrique").fadeIn();
    setGridRecapRevenuDetailToolbar("UPDATE");
}

function fnSupprimerModeleRecapDetail() {
    let selectedItem = currentDataItem("GridRecapRevenuDetail");
    if (selectedItem == null)
        return;
    showDialogYesNo("Voulez-vous supprimer ce détail modéle ?", fnSupprimerModeleRecapDetail_CallBack);
}

function fnSupprimerModeleRecapDetail_CallBack(response) {
    if (response == false)
        return;
    // Sélection obligatoire d'une ligne
    let selectedItem = currentDataItem("GridRecapRevenuDetail");
    if (selectedItem == null)
        return;
    setElemProgress("ModeleRevenuDetailView", true);
    $.get({
        url: urlWebApiRecapRevenuBaseUrl + "Detail/ModeleRecapRevenuDetail_Delete",
        //data: selectedItem,
        data: { idModelDetail: selectedItem.DEMO_ID },
        success: function (response) {
            setElemProgress("ModeleRevenuDetailView", false);
            if (!response) {
                generateWithModal("Probleme lors de la suppression!", "error");
            }
            else {
                DataDeleted();
                RefreshGrid("GridRecapRevenuDetail")
                $("div#RecapModeleRevenuRubrique").fadeOut();
                setGridRecapRevenuDetailToolbar("READ");
            }
        }
    });
}

function newModeleDetail() {
    let newItem = {
        DEMO_ID: 0,
        MORE_ID: viewModelRecapRevenu.MORE_ID,
        DEMO_RANG_DETA: viewModelRecapRevenu.DEMO_RANG
    };
    return newItem;
}

function fnFermerModeleRecapDetail() {
    navigationContext.closeKendoWindow();
}