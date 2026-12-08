function GetCurrentGDATalentId() {

    return { idTalent: currentDataField("GridGDATalent", "TALE_ARCH_ID") }
}

function DisplayData_GestionArchives_Talent(zone) {

    if (zone == "TabGDATalentList") {
        navigationContext.fnSetTabContentGridTitle(zone, "GridGDATalent");
        return;  // Ne pas recharger la liste
    }
    let idItem = GetCurrentGDATalentId().idTalent;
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
        case "GDATalentAffaire":
            urlService = urlGdaListDossAffaire;
            break;
        case "GDATalentMandat":
            urlService = urlGdaDossMandat;
            break;
    }

    ShowSpinner();
    $.get(
    url = urlService,
    data = { idTalent: idItem },
    success = function (data) {
        HideSpinner();
        $(targetDivListSelector).html(data);
    });
}
function fnSetGDATalentGrid(e) {
    // Affichage initial des boutons toolbar de la grid agent
    setGDATalentToolbar("READ")
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGDATalentToolbar(mode) {
    let grid = getKendoGrid("GridGDATalent");
    if (grid == null) {
        return;
    }

    let btnAjouter = GridToolbarBtnAction("GridGDATalent", "Ajouter");
    let btnSupprimer = GridToolbarBtnAction("GridGDATalent", "Supprimer");
    let btnModifier = GridToolbarBtnAction("GridGDATalent", "Modifier");
    let btnDossier = GridToolbarBtnAction("GridGDATalent", "ListeDossier");
    // Cas des selector

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            btnAjouter.enable(true);
            btnSupprimer.enable(true);
            btnModifier.enable(true);
            btnDossier.enable(true);
            break;
        case "ADD":
        case "UPDATE":
            btnAjouter.enable(false);
            btnSupprimer.enable(false);
            btnModifier.enable(false);
            btnDossier.enable(false);
            break;
    }
}

function SelectGDATalent(e) {
    //let gridName = e.sender.element.attr('id');
    let grid = getKendoGrid("GridGDATalent");

    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_GDTalentArchive(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelTalentArchive.set("isEditable", false);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGDATalentToolbar("READ");

    // Rendre visible la zone détails
    $("div#TalentArchiveDetail").fadeIn();
}
function newGDATalent() {
    let item = {
        TALE_ARCH_ID: 0,
        TALE_ARCH_STAT: "N",
        TALE_ARCH_AUTO: "N",
        TALE_ARCH_OPER_CODE: currentUserProfile.UserLogin,
        TALE_ARCH_DATE_CREA: new Date(),
        TALE_ARCH_DATE_MODI: new Date(),
        IsNewTalent_Archive: true
    }
    return item;
}
function fnAjouterGDATalent() {
    // Créer une nouvelle instance du comptage
    let model = newGDATalent();
    // Binding MVVM
    viewModelContext.bindViewModel_GDTalentArchive(model);
    // Le viewModel devient éditable
    viewModelTalentArchive.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGDATalentToolbar("ADD");
    // scroller au début de la liste
    $("div#TalentArchiveDetail").fadeIn();
    let grid = $("#GridGDATalent").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());

}
function fnModifierGDATalent() {
    // Sélection obligatoire d'une ligne
    let idTalentArch = currentDataField("GridGDATalent", "TALE_ARCH_ID");
    if (idTalentArch == null)
        return;
    // Le viewModel devient éditable
    viewModelTalentArchive.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGDATalentToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#TalentArchiveDetail").fadeIn();
}



function fnSupprimerGDATalent() {
    showDialogYesNo("Voulez-vous supprimer le Talent sélectionné ?", fnSupprimerTalentArch_CallBack);
}
function fnSupprimerTalentArch_CallBack(userResponse) {
    if (userResponse == false) { // l'utilisateur a répondu par non, on sort
        return;
    }
    setElemProgress("TalentArchiveView", true);
    $.post({
        url: urlTalentArchiveDestroy,
        data: viewModelTalentArchive.getJSON(),
        success: function (response) {
            setElemProgress("TalentArchiveView", false);
            DataDeleted();
            // Rafraîchir la liste
            RefreshGrid("GridGDATalent");
            $("div#TalentArchiveDetail").fadeOut();
          //  $('#TalentArchiveView').hide();
        }
    });

}
function fnListeDossierGDATalent() {
  
    let currentItem =currentDataItem("GridGDATalent");
    if(currentItem==null)
        return;

    // SST : 10/04/2023 Corretion BUG  VMA
    //selectTab(1);
    //return;

    let reportDefintion = getReportConfig(currentItem);
    fnGetCrystalReport(reportDefintion.reportFolder, reportDefintion.reportName, reportDefintion.reportAppCode, reportDefintion.reportKendoTitle, reportDefintion.reportParams)

}

function getReportConfig(currentItem) {
    let reportName="EditListeDossier";
    let reportAppCode="ED_LISDOSS";
    let reportKendoTitle="Index";

    let paramArray = [
            { paramName: "idTalentArchive", stiParam: "idTalentArchive", paramValue: currentItem.TALE_ARCH_ID }];

    let objReportConfig = {
        reportName: reportName,
        reportKendoTitle: reportKendoTitle,
        reportFolder: "ReportCompta",
        reportAppCode: reportAppCode,
        reportParams: paramArray
    };
    return objReportConfig;
}


function fnEtiquetteDossierArchive() {
   
    let currentItem = currentDataItem("GridDossierArchive");


    if (currentItem == null)
        return;
    
    // SST : 10/04/2023 Corretion BUG  VMA
    //selectTab(1);
    //return;

    let reportDefintion = getReportConfigEtiquette(currentItem);
    fnGetCrystalReport(reportDefintion.reportFolder, reportDefintion.reportName, reportDefintion.reportAppCode, reportDefintion.reportKendoTitle, reportDefintion.reportParams)
    
}

function getReportConfigEtiquette(currentItem) {
    
    let reportName = "EditEtiquette";
    let reportAppCode = "ED_ETIQUET";
    let reportKendoTitle = "Index";
    
    let paramArray = [
            { paramName: "idTalentArchive", stiParam: "idTalentArchive", paramValue: currentItem.TALE_ARCH_ID },
            { paramName: "rangDossier", stiParam: "rangDossier", paramValue: currentItem.DOSS_RANG }, ];
   // { paramName: "rangDossier", stiParam: "rangDossier", paramValue: currentItem.DOSS_RANG }, ];

    


    let objReportConfig = {
        reportName: reportName,
        reportKendoTitle: reportKendoTitle,
        reportFolder: "ReportCompta",
        reportAppCode: reportAppCode,
        reportParams: paramArray
    };
    
    return objReportConfig;
}

