//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridCompteur ********************************
// ************************    se déclenche au 1er chargement mais égalemet à chaque  **********************
// ************************    soumission de filtre search RefreshGrid("GridCompteur") *******************
//**********************************************************************************************************
function fnSetClauseGrid(e) {
    let gridName = e.sender.element.attr('id');

    // extraire l'objet de recherche
    let vmSearch = getGridSearchViewModel(gridName);

    let grid = $("#" + gridName).data("kendoGrid");

    // Gestion dynamique de visibilité de certaines colonnes de la grille
    // en fonction du type de compteur 
    if (grid) {
        switch (vmSearch.CritereType) {
            case "ENT": //  Entrées - Grid IdxColumn 1
                // Cachée : Entrées
                grid.showColumn(7);
                grid.showColumn(8);
                // Cachée : Passages
                grid.hideColumn(9);
                // Visible : Résultats
                grid.hideColumn(10);
                grid.hideColumn(11);
                break;
            case "PAS": //  Passages - Grid IdxColumn 2
                // Cachée : Entrées
                grid.hideColumn(7);
                grid.hideColumn(8);
                // Cachée : Passages
                grid.showColumn(9);
                // Visible : Résultats
                grid.hideColumn(10);
                grid.hideColumn(11);
                break;
            case "RES": //  Résultats - Grid IdxColumn 3
                // Cachée : Entrées
                grid.hideColumn(7);
                grid.hideColumn(8);
                // Cachée : Passages
                grid.hideColumn(9);
                // Visible : Résultats
                grid.showColumn(10);
                grid.showColumn(11);
                break;
        }

        // Gestion dynamique de visibilité de certaines colonnes de la grille
        // en fonction du statut de la clause
        switch (vmSearch.CritereEtat) {
            case null: //  cad toutes
                grid.showColumn(1); // Visible : Entrées 
                break;
            case "TER": //  Passages - Grid IdxColumn 2
            case "COU": //  Résultats - Grid IdxColumn 3
            default:
                grid.hideColumn(1); // Cachée : Entrées
                break;
        }

        // Ouverture depuis la cloche « Alertes Bonus entrées » : sélectionner la clause et ouvrir son détail
        if (gridName == "GridClause" && typeof fnAlerteBonusApresChargementClauses === "function") {
            fnAlerteBonusApresChargementClauses(grid);
        }
    }
}

function DisplayData_Clause(zone) {

    if (zone == "TabClauseListe") {
        navigationContext.fnSetTabContentGridTitle(zone, "GridClause");
        return;  // Ne pas recharger la liste
    }

    let idClause = currentDataField("GridClause", "CLAU_ID");
    if (idClause == null)
        return;

    // La div liste est toujours le premier enfant exemple TabOeuvreListe > oeuvreList
    let targetDivListSelector = "div#" + zone + " > div:eq(0)";
    // La div details est toujours le deuxième enfant exemple TabOeuvreListe > oeuvreDetails
    let targetDivDetailSelector = "div#" + zone + " > div:eq(1)";
    // Si pas de div liste imbriquée, le rendu sera directement  dans la zone
    if ($(targetDivListSelector).length == 0)
        targetDivListSelector = "div#" + zone;


    let serviceName = zone.replace("Tab", "");
    let targetDiv = $("div#" + zone);
    let urlList = eval("url" + serviceName);

    console.log("zone", zone);
    console.log("urlList", urlList);
    ShowSpinner();
    $.get(
    url = urlList,
    data = { idClause: idClause },
    success = function (data) {
        HideSpinner();
        $(targetDivListSelector).html(data);
    });
}



function fnDetailDeLaClauseClause() {
    //Tester d'abord si on a une clause sélectionnée dans la grid source (GridClause)
    let sourceDataItem = currentDataItem("GridClause", true);
    // Si on a une clause source sélectionné et aucun dataItem destination sélectionné
    if (sourceDataItem) {
        // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
        // faire une sélection de dataRow une fois la grille chargée
        RefreshGridWithArgs("GridClauseAffaire", "SelectDataRowOnLoad", "CLAU_ID", sourceDataItem.CLAU_ID);
    } else {
        // Effectuer un refresh (read) en spécifiant null dans le ID
        // RefreshGridWithArgs gère de son côté ce cas de figure
        // Remarquer bien que le 4ème argument n'est pas passé
        RefreshGridWithArgs("GridClauseAffaire", "SelectDataRowOnLoad", "CLAU_ID");
    }

    // Cacher la liste synthèse des clauses
    $("div#Clauses").slideUp();
    // Montrer la liste des clauses affaire
    $("div#AffaireClauses").slideDown();


}


function fnDecompteClause() {
    let currentClause = currentDataItem("GridClause");
    if (currentClause == null)
        return;

    showListDecompte(currentClause);
}

function fnFermerClauseAffaire() {
    // Montrer la liste synthèse des clauses
    $("div#Clauses").slideDown();
    // Cacher la liste des clauses affaire
    $("div#AffaireClauses").slideUp();

}

function fnCumulsClause() {
    let itemId = currentDataField("GridClause", "CLAU_ID");
    showListCumulsClause(itemId);
}



