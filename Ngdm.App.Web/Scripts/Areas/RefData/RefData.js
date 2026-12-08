function GetTableName() {
    return { tableName: paramTableName }

}


function OnCustomEditPopupGridItem_TableItemList(dataItem) {
    $("#IsDeleted").click(function (e) {
        fnSetControls_TableItemList();
        // SST et MCH  : 17/04/2017
        // Correction BUG "La date postée côté serveur arrive ne valeur null"
        if (typeof (DataGridPopupEditingItems.GridTableItemListTableItem) != "undefined") {
            DataGridPopupEditingItems.GridTableItemListTableItem["DeleteDate"] = $("#DeleteDate").data("kendoDatePicker").value();
            DataGridPopupEditingItems.GridTableItemListTableItem.dirty = true;
        }
    })

    fnSetControls_TableItemList();
}


function fnSetControls_TableItemList() {
    //test en cas ou la case supp et la date de suppression 
    //ne vont pas etre affichés dans pop up

    // Si la case supp. est cochée alors activer la zone date de suppression

    if ($("#IsDeleted").length != 0) {

        //tester si la case n'est pas coché
        if (!($("#IsDeleted").is(":checked"))) { //déactiver la zone date de suppression
            console.log("from uncheked", !($("#IsDeleted").is(":checked")))
            $("#DeleteDate").data("kendoDatePicker").enable(false);
            // Vider la date 
            $("#DeleteDate").data("kendoDatePicker").value("");
        }
            //s'il y a déja une valeur dans le deleteDate datepiker et la case déja coché: ne rien faire
         else if ($("#DeleteDate").data("kendoDatePicker").value()!=null) {
            console.log("la valeur from test ", $("#DeleteDate").data("kendoDatePicker").value())
         }
             //on affecte la date du jour si on coche Supp.
        else if ($("#IsDeleted").is(":checked")) {
            $("#DeleteDate").data("kendoDatePicker").enable(true);
            // On affecte la date du jour
            let toDay = new Date();
            $("#DeleteDate").data("kendoDatePicker").value(toDay);
        }
        
    }

}
function fnAjouterTableItemListTableItem() {

}
function fnImprimerTableItemListTableItem() {
    // SST et MCA extraire en jQuery depuis 
    // le titre  de la liste (voir \Areas\RefData\Views\TableItemList\TableItemList.cshtml)
    let reportTitle = $("h3#refDataListTitle").text();

    // paramTableName extrait depuis le viewBag de TableItemList.cshtml
    fnShowRefDataReport(paramTableName, reportTitle);
}