function fnSetAgentResumesGrid(e) {

    // Affichage initial des boutons toolbar de la grid clauseDetails
    setGridAgentResumesToolbar("READ")
}
function setGridAgentResumesToolbar(mode) {
    let grid = getKendoGrid("GridAgentResumes");
    if (grid == null) {
        return;
    }
    let btnListe = GridToolbarBtnAction("GridAgentResumes", "Liste");
    btnListe.enable(true);
}
function SelectContrat(e) {
    setGridAgentResumesToolbar("READ");
}
function fnListeAgentResumes() {

    //let dataCount = $("#GridAgentResumes").data("kendoGrid").dataSource.total();
    //for (var i = 0; i < dataCount+1; i++) {
        //currentdataItemAgentResumes = $("#GridAgentResumes").data("kendoGrid").dataSource.data()[0];
        fnShowReport('ResumeAgent');
  //  }

}