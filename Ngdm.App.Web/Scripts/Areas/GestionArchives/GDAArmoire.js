
function GetCurrentGDAArmoireId() {

    return { idArmoire: currentDataField("GridTableItemListTableItem", "id") }
}

function DisplayData_GestionArchives_Armoire(zone) {

    if (zone == "TabGDAArmoireList") {
        //navigationContext.fnSetTabContentGridTitle(zone, "GridGDABoite");
        return;  // Ne pas recharger la liste
    }
    let idItem = GetCurrentGDAArmoireId().idArmoire;
    if (idItem == null)
        return;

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
        //case "GDAArmoireMandat":
        //    urlService = urlGdaListArmoire;
        //    break;
    }

    ShowSpinner();
    $.get(
    url = urlService,
    data = { idArmoire: idItem },
    success = function (data) {
        HideSpinner();
        $(targetDivListSelector).html(data);
    });
}
