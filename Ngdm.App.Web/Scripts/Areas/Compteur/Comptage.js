
//***********************************************************************************************
// ************************    Crée une nouvelle instance du compteur  ******************************
//***********************************************************************************************

// Crée une nouvelle instance du compteur
function newComptage(idCompteur, typeCompteur) {
    let item = {
        CPTR_TYCT_CODE: typeCompteur
        , CPTR_ID: idCompteur
        , CMPT_RANG: 0
        , CONT_NOM: null
        , CHAI_CODE: null
        , CMPT_DATE: null
        , CMPT_ENTR: 0
        , CMPT_PASS_MONT_CESS: 0
        , CMPT_COUT_FILM: 0
        , CMPT_REVE_PROD: 0
        , CMPT_BENE: 0
        , CMPT_SALL: 0
        , CMPT_EXPT: 0
        , CMPT_TV: 0
        , CMPT_SFIN: 0
        , CMPT_VIDE: 0
        , CMPT_AUTR: 0
        , CMPT_VERI: "N"
        , CMPT_VERI_BOOL: false
        , CMPT_COMM: ""
        , CMPT_OPER_CODE: currentUserProfile.UserLogin
        , CMPT_DATE_CREA: new Date()
        , CMPT_DATE_MODI: new Date()

        , IsNewComptage: true
    }

    switch (typeCompteur) {
        case "ENT":
        case "PAS":
            item.CMPT_SIGN = null;
            break;
        case "RES":
            item.CMPT_SIGN = "P";
            break;
    }

    return item;
}


//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridComptage ********************************
// ************************    se déclenche au 1er chargement
//**********************************************************************************************************
function fnSetComptageGrid(e) {
    let gridName = "GridComptage"
    // Supprimer le titre s'il existe
    let elemTitleSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div#GridTitle", gridName);
    let titleDiv = $(elemTitleSelector);
    titleDiv.remove();
    let dataItem = currentDataItem("GridCompteur", true);
    let contentTitle = "";
    let contentSubTitle = "";

    if (dataItem) {
        contentTitle = kendo.format("Comptes : Liste  ( {0} )", dataItem.CPTR_TITR);
        contentSubTitle = kendo.format("<div class=\"col-md-12\"><div class=\"col-md-8\"><div class=\"form-group\">Catégorie d'oeuvre: {0}</div><div class=\"form-group\">Compteur :{1}</div></div><div class=\"col-md-3\"><div class=\"form-group\">Date sortie: {2}</div></div></div><div class=\"col-md-12\"><div class=\"form-group\">Désignation : {3} </div></div>"
                            , viewModelCompteurDetail.CATE_OEUV_LIBE
                             , dataItem.CPTR_ID
                             , kendo.format("{0:dd/MM/yyyy}", dataItem.CPTR_DATE_SORT)
                              , dataItem.CPTR_DESI
                             );
    } else {
        contentSubTitle = "";
    }
    // Insérer le titre
    elemTitleSelector = kendo.format("<div class='pull-left col-md-5' id='GridTitle'><h4>{0}</h4>{1}</div>", contentTitle, contentSubTitle);
    let elemTitleBeforeSelector = kendo.format("div.k-widget.k-grid#{0} > div.k-header.k-grid-toolbar.k-grid-top >  div.pull-right", gridName);
    $(elemTitleSelector).insertBefore(elemTitleBeforeSelector);
    console.log("fnSetComptageGrid e", e)
    // Affichage initial des boutons toolbar de la grid compteurDetails
    setGridComptageToolbar("READ")
}

// Gestion des boutons toolBar de la grid comptage en fonction du mode
function setGridComptageToolbar(mode) {
    let grid = getKendoGrid("GridComptage");
    /*
          AFA, SST et MCA le 15/08/2017
          Correction bug important du selector des comptages sur un décompte
          les boutons ne sont pas à sécuriser. Et d'ailleurs n'existent pas.
          Seul le bouton "Sélectionner" est présent et 
          doit être toujours disponible
            Donc grid sera null sur la GridComptagePopup
    */
    if (grid == null) {
        return;
    }
    if (viewModelContext.ecranAppelant() == "TabClauseListe" || viewModelContext.ecranAppelant() == "TabAffaireClauses"
        || viewModelContext.ecranAppelant() == "TabCompteurClauses") {
        let btnAjouter = GridToolbarBtnAction("GridComptage", "Ajouter");
        let btnModifier = GridToolbarBtnAction("GridComptage", "Modifier");
        switch (mode) {
            case "READ":
                btnAjouter.enable(true)
                btnModifier.enable(true);
                break;
            case "ADD":
            case "UPDATE":
                btnAjouter.enable(false);
                btnModifier.enable(false);
                break;
        }
    } else {
        let btnAjouter = GridToolbarBtnAction("GridComptage", "Ajouter");
        let btnSupprimer = GridToolbarBtnAction("GridComptage", "Supprimer");
        let btnModifier = GridToolbarBtnAction("GridComptage", "Modifier");
        let btnFermer = GridToolbarBtnAction("GridComptage", "Fermer");

        // Cas des selector

        // En cas de création, désactiver les boutons de la toolbar
        switch (mode) {
            case "READ":
                btnAjouter.enable(true);
                btnSupprimer.enable(true);
                btnModifier.enable(true);
                btnFermer.enable(true);
                break;
            case "ADD":
                btnAjouter.enable(false);
                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnFermer.enable(false);
                break;
            case "UPDATE":
                btnAjouter.enable(false);
                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnFermer.enable(false);
                break;
        }
    }
}


function SelectComptage(e) {
    /*
        SST 15/08/20147 - trés importantt ne pas se baser sur le nom de la kendo
        GRID en dur mais celui véhiculé par l'eventArg car tantôt 
        on a "GridComptage" tantôt "GridComptagePopup"
    */
    let gridName = "";
    if (e != null) {
        gridName = e.sender.element.attr('id');
    } else {
        gridName = "GridComptage";
    }
    let grid = getKendoGrid("GridComptage");

    var model = grid.dataItem(grid.select());
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_Comptage(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelComptage.set("isEditable", false);
    //**** MCA : 22/01/2018
    //2.	Modifier compte Passage : Positif / négatif pas mappé
    /*
                If !CMPT_SIGN = STI_POSITIF Then
                    optResultat(0).Value = True
                Else
                    optResultat(1).Value = True
                End If
    */
    if (viewModelComptage.CMPT_SIGN == null)
        viewModelComptage.set("CMPT_SIGN", "N");
    //****end
    //***MCA : 22/0/2018
    //1.	Modifier compte Passage : Combo chaine (Passage sur) vide (doit être  = TF1)
    viewModelComptage.databind();
    //*****end
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridComptageToolbar("READ");
    // Rendre visible la zone détails
    $("div#comptageDetail").fadeIn();


}

function fnAjouterComptage() {
    let currentItem;
    if (viewModelContext.ecranAppelant() == "TabClauseListe" || viewModelContext.ecranAppelant() == "TabAffaireClauses") {
        currentItem = viewModelDecompte;
    }
    else {
        currentItem = GetCurrentCompteur(); // Codée dans Compteur.js
        if (!currentItem) {
            return;
        }
    }
    // Récupérer le compteur en cours

    // Créer une nouvelle instance du comptage
    let model = newComptage(currentItem.CPTR_ID, currentItem.TYCT_CODE);
    // Binding MVVM
    viewModelContext.bindViewModel_Comptage(model);
    // Le viewModel devient éditable
    viewModelComptage.set("isEditable", true);
    //  viewModelComptage.databind();
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridComptageToolbar("ADD");
    // Rendre visible la zone détails
    $("div#comptageDetail").fadeIn();
    //Scroller vers la div detail
    scrollToDiv("comptageDetail");
    // scroller au début de la liste
    let grid = getKendoGrid("GridComptage");
    grid.content.scrollTop(grid.tbody.height());

}

function fnModifierComptage() {
    // Sélection obligatoire d'une ligne
    let idComptage = currentDataField("GridComptage", "CMPT_RANG");
    if (idComptage == null)
        return;
    // Le viewModel devient éditable
    viewModelComptage.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridComptageToolbar("UPDATE");
    // Rendre visible la zone détails
    $("div#comptageDetail").fadeIn();
    // Scroller vers la div detail
    scrollToDiv("comptageDetail");
}

function fnSupprimerComptage() {
    setElemProgress("comptageView", true);
    $.post({
        url: urlComptageGetCptrForDeleteCpte,
        data: viewModelComptage.getJSON(),
        success: function (response) {
            setElemProgress("comptageView", false);
            let rules = response.dataRule;
            let dataItem = response.data;
            if (rules.Message) {
                generateWithModal(rules.Message, "error");
            }
            else {
                showDialogYesNo("Voulez-vous vraiment supprimer le compte sélectionné ?", fnSupprimerComptage_CallBack);
            }
        }
    });

}
function fnSupprimerComptage_CallBack(userResponse) {
    if (userResponse == false) { // l'utilisateur a répondu par non, on sort
        return;

    }
    setElemProgress("comptageView", true);
    $.post({
        url: urlComptageDestroy,
        data: viewModelComptage.getJSON(),
        success: function (response) {
            setElemProgress("comptageView", false);
            // Rafraîchir la liste
            let rules = response.dataRule;
            if (rules.Message) {
                generateWithModal(rules.Message, "error");
            }
            else {
                RefreshGrid("GridComptage");
                DataDeleted();
                //$('#comptageView').hide();
                $("div#comptageDetail").fadeOut();
            }
        }
    });
}
function fnFermerComptage(e) {
    // Cacher la zone comptages (liste et détails)
    $("div#compteurComptes").fadeOut();
    // Montrer la liste des compteurs (synthèse ou détails)
    if ($("div#compteurList").length == 1) {
        $("div#compteurList").slideDown();
    } else if ($("div#compteurDetailList").length == 1) {
        $("div#compteurDetailList").slideDown();
    }
}
function fnListeDesComptesComptage() {
    fnListeComptage();
}
function fnListeComptage() {
    let item = currentDataItem("GridComptage");
    if (item == null)
        return;

    let reportParams = [{ paramName: "paramIdCompteur", stiParam: "IdCompteur", paramValue: item.CPTR_ID }];
    fnGetCrystalReport('ReportGeneral', 'EditionListeComptes', 'ED_CMPT', 'Détails du compteur', reportParams);
}
function GetLastCumulEntreeDuComptage() {
    let grid = getKendoGrid("GridComptage");
    // Dernier ID de compte (c'est à dire la dernière compte créée).
    let maxiID = 0;
    let dernCumulEntree = 0;
    // Est ce qu'on a déjà des compte  ?
    if (grid.dataSource.total() > 0) {
        // Récupérer l'identifiant correspondant à la dernière facture crée sur cette échéance
        maxiID = grid.dataSource.aggregates().CMPT_RANG.max;
        if (maxiID != 0) {
            // Récupérer le dataItem correspondant à la dernière facture
            let lastCompteItem = getGridDataItemById("GridComptage", maxiID);
            if (lastCompteItem) {
                maxiRang = lastCompteItem.CMPT_RANG;
                dernCumulEntree = lastCompteItem.CMPT_ENTR;
            }
        }
    }
    return dernCumulEntree;
}
function GetPreviousCumulEntreeDuComptage() {
    let currentCumul = currentDataField("GridComptage", "CMPT_ENTR")
    let grid = getKendoGrid("GridComptage");
    let previousCumulEntree = currentCumul;
    let dataCompte = grid.dataSource._data;
    let i = 0;
    while (dataCompte[i].CMPT_ENTR != currentCumul) {
        previousCumulEntree = dataCompte[i].CMPT_ENTR;
        i++;
    }
    if (previousCumulEntree == currentCumul)
        previousCumulEntree = 0;
    console.log("previousCumulEntree = ", previousCumulEntree)
    return toDecimalValue(previousCumulEntree);
}