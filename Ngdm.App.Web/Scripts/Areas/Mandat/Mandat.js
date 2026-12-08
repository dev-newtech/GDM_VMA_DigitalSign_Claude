//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridMandat ********************************
// ************************    se déclenche au 1er chargement
//**********************************************************************************************************
function fnSetMandatGrid(e) {
    console.log("fnSetMandatGrid e", e)
}

function fnVisualiserMandat(e) {
    let dataItem = currentDataItem("GridMandat");
    if (dataItem == null)
        return;

    let grid = $("#GridMandat").data("kendoGrid");
    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_Mandat(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelMandat.set("isEditable", false);
    viewModelMandat.databind();
    viewModelMandat.showDetail();
}
