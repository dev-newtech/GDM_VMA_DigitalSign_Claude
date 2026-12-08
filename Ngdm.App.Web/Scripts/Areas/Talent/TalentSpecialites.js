function fnAjouterTalentSpecialites() {

}
function fnMonterTalentSpecialites()
{
    console.log("fnMonterTalentSpecialites")

    let dataItem = currentDataItem("GridTalentSpecialites");
    if (dataItem == null)
        return;
    console.log(dataItem);

    setItemRangSpecialite(dataItem.SPTA_ID, "UP");

}
function  fnDescendreTalentSpecialites () {

    console.log("fnDescendreTalentSpecialites")

    let dataItem = currentDataItem("GridTalentSpecialites");
    if (dataItem == null)
        return;
    console.log(dataItem);

    setItemRangSpecialite(dataItem.SPTA_ID, "DOWN");
}


function setItemRangSpecialite(sptaId, direction) {
    ShowSpinner();
    $.post(
              url = urlTalentSpecialiteSetRang,
              data = { id: sptaId, operation: direction },
              success = function (data) {
                  HideSpinner();
                  if (!data.success) {
                      generateWithModal(data.error, 'error');
                  } else {
                      // refreshGrid
                      RefreshGrid("GridTalentSpecialites");
                  }
              });

}