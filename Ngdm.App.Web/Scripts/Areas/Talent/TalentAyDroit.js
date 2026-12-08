var talentAyantDroitViewModel = null;

function fnAjouterTalentAyDroit() {

}


function showAyantDroit(id) {
    navigationContext.loadUrlPopupMvvm(urlAyantDroitViewOne + "/" + id, "PreviewAyantDroit",
      null, "Visualiser l'ayant Droit N° : " + id, 1200, 550, 2);
}
function selectAyantDroitFromHerite() {
    serviceName = "Selector_AyantDroitTalent";
    dataBindings = { DataMember: "AYAN_ID", DataText: "AYAN_ID", DataSelectionMember: "AYAN_ID", DataSelectionText: "AYAN_ID" };
    ListDataItem_Picker(serviceName, 'Ayant droit : Sélection',
                                    '1150px', '450px', false, true, dataBindings, true); //this.isEditable


}