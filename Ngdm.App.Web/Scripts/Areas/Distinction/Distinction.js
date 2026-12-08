function fnAjouterDistinction() {

}
function fnMonterDistinction()
{
    let dataItem = currentDataItem("GridDistinction");
    if (dataItem == null)
        return;

    let dataItemPrev = getGridDataItemPrevious("GridDistinction");
    // Si dataItemPrev == null, on ne peut pas monter plus haut
    if (!dataItemPrev) {
        generateWithModal("Impossible de monter cette distinction.", 'warning');
        return;
    }
    // Si pas la m^peme année avec le dataItem au dessus, on ne peut pas monter plus haut
    if (dataItemPrev.DIST_ANNE != dataItem.DIST_ANNE) {
        generateWithModal("Impossible de monter cette distinction.", 'warning');
        return;
    }
    //console.log(dataItem);
    setItemRangDistinction(dataItem.DIST_ID, "UP");
}
function  fnDescendreDistinction () {
    let dataItem = currentDataItem("GridDistinction");
    if (dataItem == null)
        return;
    
    let dataItemNext = getGridDataItemNext("GridDistinction");
    // Si dataItemPrev == null, on ne peut pas monter plus haut
    if (!dataItemNext) {
        generateWithModal("Impossible de descendre cette distinction.", 'warning');
        return;
    }
    // Si pas la m^peme année avec le dataItem au dessus, on ne peut pas monter plus haut
    if (dataItemNext.DIST_ANNE != dataItem.DIST_ANNE) {
        generateWithModal("Impossible de descendre cette distinction.", 'warning');
        return;
    }

    setItemRangDistinction(dataItem.DIST_ID, "DOWN");
}

function setItemRangDistinction(itemId, direction) {
    ShowSpinner();
    $.post(
              url = urlDistinctionSetRang,
              data = { id: itemId, operation: direction },
              success = function (data) {
                  HideSpinner();
                  if (!data.success) {
                      generateWithModal(data.error, 'error');
                  } else {
                      // refreshGrid
                      RefreshGrid("GridDistinction");
                  }
              });

}