var currentModeleContratListMode = null;
//***********************************************************************************************
// ************************    Crée une nouvelle instance du compteur  ******************************
//***********************************************************************************************

function showModeleContratList(listMode) {
    if (!listMode) {
        listMode = "ListModeleContrat";
    }
    currentModeleContratListMode = listMode;
    //.CLAU_ID
    if (!listMode) {
        generateWithModal("Aucune listMode.", 'error');
        return;
    }
    let popupTitle = "Modèles de contrat";
    navigationContext.loadUrlPopup(urlModeleContratList, { listMode: currentModeleContratListMode }, popupTitle, 920, 620, 2);
}

function newModeleContrat() {
    let newItem = {
        IsNewModeleContrat: true,
        MOCO_IS_SELECTED: false,
        MOCO_ID: 0,
        MOCO_NOM: "",
        METI_CODE: "",
        SEAC_CODE: "",
        MOCO_ORIG: "",
        MOCO_MAND: "N",
        MOCO_SUPP: "N",
        MOCO_DATE_CREA: new Date(),
        MOCO_DATE_MODI: new Date(),
        MOCO_OPER_CODE: currentUserProfile.UserLogin
    };
    return newItem;
}

//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridModeleContrat ********************************
// ************************    se déclenche au 1er chargement
//**********************************************************************************************************
function fnSetModeleContratGrid(e) {
    let gridName = e.sender.element.attr('id');

    // extraire l'objet de recherche
    let vmSearch = getGridSearchViewModel(gridName);

    let grid = $("#" + gridName).data("kendoGrid");

    // Affichage initial des boutons toolbar de la grid compteurDetails
    setGridModeleContratToolbar("READ")
}

// Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
function setGridModeleContratToolbar(mode) {
    let btnAjouter = GridToolbarBtnAction("GridModeleContrat", "Ajouter");
    let btnModifier = GridToolbarBtnAction("GridModeleContrat", "Modifier");
    let btnVisualiser = GridToolbarBtnAction("GridModeleContrat", "Visualiser");
    let btnSupprimer = GridToolbarBtnAction("GridModeleContrat", "Supprimer");
    let btnSelectionner = GridToolbarBtnAction("GridModeleContrat", "SelectModeleContrat");
    let btnFermer = GridToolbarBtnAction("GridModeleContrat", "Fermer");

    // En cas de création, désactiver les boutons de la toolbar
    switch (currentModeleContratListMode) {
        case "ListModeleContratMandat":
        case "ListModeleContratAffaire":
            switch (mode) {
                case "READ":
                    btnModifier.enable(true);
                    btnVisualiser.enable(true);
                    btnSelectionner.enable(true);
                    btnFermer.enable(true);
                    break;
                case "ADD":
                case "UPDATE":
                    btnModifier.enable(false);
                    btnVisualiser.enable(false);
                    btnSelectionner.enable(false);
                    btnFermer.enable(false);
                    break;
            }
            break;
        case "ListModeleContrat":
            switch (mode) {
                case "READ":
                    btnAjouter.enable(true);
                    btnModifier.enable(true);
                    btnSupprimer.enable(true);
                    btnVisualiser.enable(true);
                    btnFermer.enable(true);
                    break;
                case "ADD":
                case "UPDATE":
                    btnAjouter.enable(false);
                    btnModifier.enable(false);
                    btnSupprimer.enable(false);
                    btnVisualiser.enable(false);
                    btnFermer.enable(false);
                    break;
            }
            break;

    }

}

function SelectModeleContrat(e) {
    let grid = $("#GridModeleContrat").data("kendoGrid");
    var model = grid.dataItem(grid.select());

    //Binding MVVM
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_ModeleContrat(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelModeleContrat.set("isEditable", false);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridModeleContratToolbar("READ");
    if (viewModelModeleContrat.MOCO_NOM != null) {
        // Test existance fichier
        $.post({
            url: urlModeleContratDocExist,
            data: { item: viewModelModeleContrat.getJSON() },
            success: function (response) {
                viewModelModeleContrat.set("FICHIER_MODELE_CONTRAT_EXIST", response.success);
                if (response.success) {
                    viewModelModeleContrat.set("Doc_Virtual_Path", response.FullVirtualPathDoc);
                }
            }
        });
    }
    // Rendre visible la zone détails
    $("div#modeleContratDetail").fadeIn();


}

function fnAjouterModeleContrat() {

    // Créer une nouvelle instance du ModeleContrat
    let model = newModeleContrat();
    // Binding MVVM
    viewModelContext.bindViewModel_ModeleContrat(model);
    // Le viewModel devient éditable
    viewModelModeleContrat.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridModeleContratToolbar("ADD");
    // Rendre visible la zone détails
    $("div#modeleContratDetail").fadeIn();
    // scroller au début de la liste
    let grid = $("#GridModeleContrat").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());
    //Scroller vers la div detail
    scrollToDiv("modeleContratDetail");
}

function fnModifierModeleContrat() {
    // Sélection obligatoire d'une ligne
    let idComptage = currentDataField("GridModeleContrat", "MOCO_ID");
    if (idComptage == null)
        return;
    // Le viewModel devient éditable
    viewModelModeleContrat.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridModeleContratToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#modeleContratDetail").fadeIn();
    //Scroller vers la div detail
    scrollToDiv("modeleContratDetail");
}

function fnSupprimerModeleContrat() {


}


function DeleteModeleContrat() {
    $.post({
        url: urlModeleContratDestroy,
        data: viewModelModeleContrat.getJSON(),
        success: function (response) {
            if (response.success == false) {
                displaySaveErrors(response.errors);
            } else {
                DataDeleted();
                // Rafraîchir la liste
                RefreshGrid("GridModeleContrat");
                $('#modeleContratDetail').fadeOut();
            }
        }
    });
}
function fnFermerModeleContrat(e) {
    // Fermer la pipup ModeleContrat
    navigationContext.closeKendoWindow(2);
}
function onUploadModeleContratLocalFich(e) {
    e.data = viewModelModeleContrat.getJSON();
}

function onSelectLocalFichModeleContrat(e) {
    let fileType = e.files[0].extension.toLowerCase();
    if (fileType != ".docx") {
        generateWithModal("Uniquement les fichiers .docx sont autorisés", "error");
        e.preventDefault();
        return false;
    }
    let nomFichLocal = getKendoUploadFileName(e);
    viewModelModeleContrat.set("MODELE_FICH_LOCAL", nomFichLocal);
}
function onFileModeleContratLocalSuccess(e) {
    if (e.response.data == false) {
        generateWithModal("Upload failed", "information");
    } else {
        DataSaved();
        RefreshGridWithArgs("GridModeleContrat", "SelectDataRowOnLoad", "MOCO_ID", viewModelModeleContrat.MOCO_ID);
        // Le modèle devient non modifiable
        viewModelModeleContrat.set("isEditable", false);
    }
}

function ModeleContrat_RemplacerFichierConfirm(rep, callBackParams) {
    viewModelModeleContrat.remplacerFichierConfirm(rep, callBackParams);
}
function ModeleContrat_VisuFichierConfirm(rep, callBackParams) {
    viewModelModeleContrat.visuFichierConfirm(rep, callBackParams);
}
function fnVisualiserModeleContrat() {
    let urlFichier = viewModelModeleContrat.Doc_Virtual_Path;
    navigationContext.downloadFile(urlFichier);
}

// SST : 03/2018 Fonctiob de sélection pour association dans l'un 
// des écrans appelants : AffaireContrat  ou TalentMandat

function modeleContratCheck(event) {
    let checkElement = $(event.srcElement);
    let idxMaxCheck = 0;
    $("input#modelCheckBox").each((index, elem) => {
        if ($(elem).is(":checked")) {
            idxMaxCheck++;
        }
    });

    if (checkElement.is(":checked")) {
        checkElement.attr("indexSelection", idxMaxCheck);
        checkElement.next("span").text(idxMaxCheck);
    } else {

        let currentIndex = parseInt(checkElement.attr("indexSelection"));
        checkElement.attr("indexSelection", -1);
        checkElement.next("span").empty();

        for (let idxHigh = currentIndex + 1; idxHigh <= idxMaxCheck + 1; idxHigh++) {
            console.log("idxHigh", idxHigh)
            let elementHigher = $("input#modelCheckBox[indexSelection='" + idxHigh + "']:checked");
            elementHigher.attr("indexSelection", idxHigh - 1);
            elementHigher.next("span").text(idxHigh - 1);
        }
    }

}


function fnSelectModeleContratModeleContrat() {

    let nbChecked = $("input#modelCheckBox:checked").length;

    if (nbChecked == 0) {
        generateWithModal("Vous devez sélectionner au moins 1 modèle.", 'error');
        return;
    }

    switch (currentModeleContratListMode) {
        case "ListModeleContratMandat":
            if (nbChecked > 2) {
                generateWithModal("Vous devez sélectionner entre 1 et 2 modèles.", 'error');
                return;
            }
            break;

        case "ListModeleContratAffaire":
            if (nbChecked > 4) {
                generateWithModal("Vous devez sélectionner entre 1 et 4 modèles.", 'error');
                return;
            }
            break;

    }

    let MOCO_ID = $("input#modelCheckBox[indexSelection='1']").attr("mocoID");
    let COTR_ANN1 = $("input#modelCheckBox[indexSelection='2']").attr("mocoID");
    let COTR_ANN2 = $("input#modelCheckBox[indexSelection='3']").attr("mocoID");
    let COTR_ANN3 = $("input#modelCheckBox[indexSelection='4']").attr("mocoID");


    // En cas de création, désactiver les boutons de la toolbar
    switch (currentModeleContratListMode) {
        case "ListModeleContratMandat":
            let MOCO_NOM = "";
            if (MOCO_ID) {
                MOCO_NOM = getGridDataItemById("GridModeleContrat", MOCO_ID).MOCO_NOM;
            }
            viewModelMandat.ValeurModeleMandat(MOCO_ID, MOCO_NOM, COTR_ANN1);
            break;

        case "ListModeleContratAffaire":
            viewModelAffaireContrats.ValeurModeleAffaire(MOCO_ID, COTR_ANN1, COTR_ANN2, COTR_ANN3);
            break;

    }

    console.log(MOCO_ID, COTR_ANN1, COTR_ANN2, COTR_ANN3)
    fnFermerModeleContrat();

}