
function GetCurrentGDABoiteId() {

    return { idBoite: currentDataField("GridGDABoite", "BOIT_ID") }
}

function DisplayData_GestionArchives_Boite(zone) {

    //if (zone == "TabGDABoiteList") {
    //    navigationContext.fnSetTabContentGridTitle(zone, "GridGDABoite");
    //    return;  // Ne pas recharger la liste
    //}
    //let idItem = GetCurrentGDABoiteId().idBoite;
    //if (idItem == null)
    //    return;

    let urlService = "";

    // La div liste est toujours le premier enfant exemple TabOeuvreListe > oeuvreList
    let targetDivListSelector = "div#" + zone + " > div:eq(0)";
    // La div details est toujours le deuxième enfant exemple TabOeuvreListe > oeuvreDetails
    let targetDivDetailSelector = "div#" + zone + " > div:eq(1)";
    // Si pas de div liste imbriquée, le rendu sera directement  dans la zone
    if ($(targetDivListSelector).length == 0)
        targetDivListSelector = "div#" + zone;

    let serviceName = zone.replace("Tab", "");
    let targetDiv = $("div#" + zone);

    switch (serviceName) {
        case "GDABoiteMandat":
            listMode = "ListGDABoiteMandat"
            urlService = urlGdaListBoite;
            break;
        case "GDABoiteList":
            
            listMode = "ListGDABoite"
            urlService = urlGdaListBoite;
            break;
    }

    ShowSpinner();
    $.get(
    url = urlService,
    data = { listMode: listMode },
    success = function (data) {
        HideSpinner();
        $(targetDivListSelector).html(data);
    });
}

function fnSetGDABoiteGrid(e) {
    // Affichage initial des boutons toolbar de la grid agent
    setGridBoiteToolbar("READ")
    // Sélectionner toujours la dernière LIGNE
    let grid = $("#GridGDABoite").data("kendoGrid");
    //si undefined
    if (!grid.dataSource.aggregates().BOIT_CODE)
    { }
    else {
        let maxiID = grid.dataSource.aggregates().BOIT_CODE.max;
        selectDataRowByItemId("GridGDABoite", maxiID);
        // On scrolle en bas de liste
        GridShowBottom("GridGDABoite");
    }
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGridBoiteToolbar(mode) {
    let grid = getKendoGrid("GridGDABoite");
    if (grid == null) {
        return;
    }

    let btnAjouter = GridToolbarBtnAction("GridGDABoite", "Ajouter");
    let btnSupprimer = GridToolbarBtnAction("GridGDABoite", "Supprimer");
    let btnModifier = GridToolbarBtnAction("GridGDABoite", "Modifier");

    // Cas des selector

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            btnAjouter.enable(true);
            btnSupprimer.enable(true);
            btnModifier.enable(true);
            break;
        case "ADD":
            btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            break;
        case "UPDATE":
            btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            break;
    }
}

function SelectBoite(e) {
    //let gridName = e.sender.element.attr('id');
    let grid = getKendoGrid("GridGDABoite");

    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_GDABoite(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelBoite.set("isEditable", false);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridBoiteToolbar("READ");

    // Rendre visible la zone détails
    $("div#BoiteDetail").fadeIn();
}
function newBoite() {
    let item = {
        BOIT_CODE: 0,
        CART_CODE: null,
        BOIT_OPER_CODE: currentUserProfile.UserLogin,
        BOIT_DATE_CREA: new Date(),
        BOIT_DATE_MODI: new Date(),

        IsNewBoite: true
    }
    return item;
}
function fnAjouterGDABoite() {
    // Créer une nouvelle instance du comptage
    let model = newBoite();
    // Binding MVVM
    viewModelContext.bindViewModel_GDABoite(model);
    // Le viewModel devient éditable
    viewModelBoite.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridBoiteToolbar("ADD");
    // scroller au début de la liste
    $("div#BoiteDetail").fadeIn();
    let grid = $("#GridGDABoite").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());
}

function fnModifierGDABoite() {
    // Sélection obligatoire d'une ligne
    let codeBoit = currentDataField("GridGDABoite", "BOIT_CODE");
    if (codeBoit == null)
        return;
    // Le viewModel devient éditable
    viewModelBoite.set("isEditable", true);

    setGridBoiteToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#BoiteDetail").fadeIn();
}
function fnSupprimerGDABoite() {
    showDialogYesNo("Voulez-vous supprimer la boite sélectionnée ?", fnSupprimerBoite_CallBack);
}
function fnSupprimerBoite_CallBack(userResponse) {
    if (userResponse == false) { // l'utilisateur a répondu par non, on sort
        return;
    }
    setElemProgress("BoiteView", true);
    $.post({
        url: urlBoiteDestroy,
        data: viewModelBoite.getJSON(),
        success: function (response) {
            setElemProgress("BoiteView", false);
            DataDeleted();
            // Rafraîchir la liste
            RefreshGrid("GridGDABoite");
          //  $('#BoiteView').hide();
            $("div#BoiteDetail").fadeOut();
        }
    });
}