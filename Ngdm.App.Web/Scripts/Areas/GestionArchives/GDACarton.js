
function GetCurrentGDACartonId() {

    return { idCarton: currentDataField("GridTableItemListTableItem", "id") }
}

function DisplayData_GestionArchives_Carton(zone) {

    //if (zone == "TabGDACartonList") {
    //    //navigationContext.fnSetTabContentGridTitle(zone, "GridGDABoite");
    //    return;  // Ne pas recharger la liste
    //}
    //let idItem = GetCurrentGDACartonId().idCarton;
    //if (idItem == null)
    //    return;

    let urlService = "";
    let tableName = "";
    let listTitle = "";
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
        case "GDACartonList":
            // Eviter les boublons d'ID Kendo Grid
            $("div#cartonList").html("cartonMandatList");
            tableName = "Carton",
            listTitle = "Cartons Liste",
            urlService = urlGdaListCarton;
            break;
        case "GDACartonMandat":
            // Eviter les boublons d'ID Kendo Grid
            $("div#cartonList").html("");
            tableName = "Carton_Mandat",
            listTitle = "Cartons Mandat Liste",
            urlService = urlGdaListCarton
            break;

    }
    /* @{
                Html.RenderAction("TableItemList", "TableItemList", new
                {
                    Area = "RefData",
                    Controller = "TableItemList",
                    tableName = "Carton",
                    listTitle = "Cartons Liste"
                });
            }*/
    ShowSpinner();
    $.get(
    url = urlService,
    data = { tableName: tableName, listTitle: listTitle },
    success = function (data) {
        HideSpinner();
        $(targetDivListSelector).html(data);
    });
}
