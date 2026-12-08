function setGridModelRecapRevenuToolbar(mode) {
    let grid = getKendoGrid("GridModelRecapRevenu");
    if (grid == null) {
        return;
    }
    let btnAjouter = $("#btnAjouterModelRecap")
    let btnModifier = $("#btnModifierModelRecap");
    let btnSupprimer = $("#btnSupprimerModelRecap");

    // Cas des selector
    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            //if ($("#GridModelRecapRevenu").data("kendoGrid").dataSource.total() == 0) {
            //    btnAjouter.attr('disabled', false);
            //    btnModifier.attr('disabled', true);
            //    btnSupprimer.attr('disabled', true);
            //}
            //else 

            btnAjouter.attr('disabled', false);
            btnModifier.attr('disabled', false);
            btnSupprimer.attr('disabled', false);

            break;
        case "ADD":
        case "UPDATE":
            btnAjouter.attr('disabled', true);
            btnModifier.attr('disabled', true);
            btnSupprimer.attr('disabled', true);
            break;
    }
}

function fnAjouterModelRecapRevenu() {
    if (viewModelRecapRevenuList.TYPE_REMU_CODE == null) {
        showDialogOk("Veuillez sélectionner un type de rémuneration !")
        return;
    }
    // Créer une nouvelle instance 
    let model = newModeleRecapRevenu();
    // Binding MVVM
    viewModelContext.bindViewModel_ModeleRecapRevenu(model);
    // Le viewModel devient éditable
    viewModelRecapRevenu.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    //setGridModeleRecapRevenuToolbar("ADD");
    // Rendre visible la zone détails
    $("div#ModeleRecapRevenuDetail").fadeIn();
    setGridModelRecapRevenuToolbar("ADD");
    //Scroller vers la div detail
    scrollToDiv("ModeleRecapRevenuDetail");
}
function fnModifierModeleRecapRevenu() {
    if (viewModelRecapRevenuList.TYPE_REMU_CODE == null) {
        showDialogOk("Veuillez sélectionner un type de rémuneration !")
        return;
    }
    // Sélection obligatoire d'une ligne
    let selectedItem = currentDataItem("GridModelRecapRevenu");
    if (selectedItem == null)
        return;
    // Le viewModel devient éditable
    viewModelRecapRevenu.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    //setGridModeleRecapRevenuToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#ModeleRecapRevenuDetail").fadeIn();
    setGridModelRecapRevenuToolbar("UPDATE");
    //Scroller vers la div detail
    scrollToDiv("ModeleRecapRevenuDetail");
}

function fnSupprimerModeleRecapRevenu() {
    let selectedItem = currentDataItem("GridModelRecapRevenu");
    if (selectedItem == null)
        return;
    showDialogYesNo("Voulez-vous supprimer ce modéle ?", fnSupprimerModeleRecap_CallBack);
}
function fnSupprimerModeleRecap_CallBack(response) {
    if (response == false)
        return;
    // Sélection obligatoire d'une ligne
    let selectedItem = currentDataItem("GridModelRecapRevenu");
    if (selectedItem == null)
        return;
    setElemProgress("ModeleRecapRevenuList", true);
    $.get({
        url: urlWebApiRecapRevenuBaseUrl + "/ModeleRecapRevenu_Delete",
        //data: selectedItem,
        data: { idModeleRevenu: selectedItem.MORE_ID },
        success: function (response) {
            setElemProgress("ModeleRecapRevenuList", false);
            if (!response) {
                generateWithModal("Probleme lors de la suppression!", "error");
            }
            else {
                DataDeleted();
                RefreshGrid("GridModelRecapRevenu")
                $("div#ModeleRecapRevenuDetail").fadeOut();
                setGridModelRecapRevenuToolbar("READ");

            }
        }
    });
}
function newModeleRecapRevenu() {
    let newItem = {
        MORE_ID: 0,
        TYPE_REMU_CODE: viewModelRecapRevenuList.TYPE_REMU_CODE,
        MORE_DATE_CREA: new Date(),
        MORE_DATE_MODI: new Date(),
        MORE_OPER_CODE: currentUserProfile.UserLogin
    };
    return newItem;
}