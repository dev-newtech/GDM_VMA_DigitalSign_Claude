
//***********************************************************************************************
// ************************    Crée une nouvelle instance du compteur  ******************************
//***********************************************************************************************

// Crée une nouvelle instance du compteur
function newCompteur(categorieOeuvre, typeCompteur, sousTypeCompteur, oeuvreId, oeuvreTitre, dateEffet) {
    let item = {
        CATE_OEUV_CODE: categorieOeuvre
        , CATE_OEUV_LIBE: ""
        , CONT_NOM: null
        , CPTR_ACTI: "O"
        , CPTR_APPE_COMP: "N"
        , CPTR_APPE_COMP_BOOL: false
        , CPTR_APPE_COUT: "N"
        , CPTR_APPE_COUT_BOOL: false
        , CPTR_APPE_DATE: null
        , CPTR_CUMU_BENE: 0
        , CPTR_CUMU_COUT: 0
        , CPTR_CUMU_ENTR: 0
        , CPTR_CUMU_HERT: 0
        , CPTR_CUMU_MONT_HERT: 0
        , CPTR_CUMU_MONT_NHER: 0
        , CPTR_CUMU_NHER: 0
        , CPTR_CUMU_RESU: 0
        , CPTR_CUMU_SIGN: null
        , CPTR_DATE_COUT: null
        , CPTR_DATE_CREA: new Date()
        , CPTR_DATE_DERN_CMPT: null
        , CPTR_DATE_DERN_HERT: null
        , CPTR_DATE_DERN_NHER: null
        , CPTR_DATE_MODI: new Date()
        , CPTR_DATE_SORT: dateEffet
        , CPTR_DESI: ""
        , CPTR_ID: 0
        , CPTR_OPER_CODE: currentUserProfile.UserLogin
        , CPTR_TITR: oeuvreTitre
        , DATE_APPEL_PROCHAINE: null
        , OEUV_ID: oeuvreId
        , PERI_CODE: null
        , PERI_LIBE: null
        , STCO_CODE: sousTypeCompteur
        , TYCT_CODE: typeCompteur
        , CPTR_NBR_CLAUSES: 0
        , IsNewCompteur: true
    }
    return item;
}

//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridCompteurDetail ********************************
// ************************    se déclenche au 1er chargement mais égalemet à chaque  **********************
// ************************    soumission de filtre search RefreshGrid("GridCompteurDetail") *******************
//**********************************************************************************************************
function fnSetCompteurGridDetail(e) {
    // Affichage initial des boutons toolbar de la grid compteurDetails
    setGridCompteurDetailToolbar("READ")
    // Gestion des critères de recherche de la GridCompteurDetail
    setGridCompteurDetailSearchCriteres("READ");

    // Si aucun item caher le detail
    let grid = $("#GridCompteurDetail").data("kendoGrid");
    if (grid.dataSource.total() == 0) {
        // Cacher le formulaire détail de compteur
        $("div#compteurDetail").fadeOut();
    }


}

// Gestion des boutons toolBar de la gridCompteurDetail en fonction du mode
function setGridCompteurDetailToolbar(mode) {
    let droitMajPrct = hasDroit(CST_Droits.STI_DROIT_MAJ_POURCENTAGE);
    // if (viewModelClause) {
    let callingPageBool;
    //"TabCompteurListe"
    //
    if (viewModelContext.ecranAppelant() == "TabClauseListe" || viewModelContext.ecranAppelant() == "TabAffaireClauses") {
        let btnAjouter = GridToolbarBtnAction("GridCompteurDetail", "Ajouter");
        let btnModifier = GridToolbarBtnAction("GridCompteurDetail", "Modifier");
        switch (mode) {
            case "READ":
                let compteurType = viewModelClause.TYCT_CODE;
                switch (compteurType) {
                    case "ENT":
                    case "PAS":
                        btnAjouter.enable(droitMajPrct);
                        break;
                    case "RES":
                        btnAjouter.enable(false);
                        break;
                }
                btnModifier.enable(droitMajPrct);
                break;
            case "ADD":
                btnAjouter.enable(false);
                btnModifier.enable(false);
                break;
            case "UPDATE":
                btnAjouter.enable(false);
                btnModifier.enable(false);
                break;
        }
    } else {
        let btnAjouter = GridToolbarBtnAction("GridCompteurDetail", "Ajouter");
        let btnSupprimer = GridToolbarBtnAction("GridCompteurDetail", "Supprimer");
        let btnModifier = GridToolbarBtnAction("GridCompteurDetail", "Modifier");
        let btnLettre = GridToolbarBtnAction("GridCompteurDetail", "Lettre");
        let btnDateAppel = GridToolbarBtnAction("GridCompteurDetail", "DateAppel");
        let btnListeDesComptes = GridToolbarBtnAction("GridCompteurDetail", "ListeDesComptes");
        let btnFermer = GridToolbarBtnAction("GridCompteurDetail", "Fermer");



        // En cas de création, désactiver les boutons de la toolbar
        switch (mode) {
            case "READ":
                let compteurType = viewModelContextSearch.ListCompteurDetail.CritereType;
                switch (compteurType) {
                    case "ENT":
                    case "PAS":
                        btnAjouter.enable(droitMajPrct);
                        btnSupprimer.enable(droitMajPrct);
                        break;
                    case "RES":
                        btnAjouter.enable(false);
                        btnSupprimer.enable(false);
                        break;
                }
                btnModifier.enable(droitMajPrct);
                btnLettre.enable(true);
                btnDateAppel.enable(true);
                btnListeDesComptes.enable(droitMajPrct);
                btnFermer.enable(true);
                break;
            case "ADD":
                btnAjouter.enable(false);
                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnLettre.enable(false);
                btnDateAppel.enable(false);
                btnListeDesComptes.enable(false);
                btnFermer.enable(false);
                break;
            case "UPDATE":
                btnAjouter.enable(false);
                btnSupprimer.enable(false);
                btnModifier.enable(false);
                btnLettre.enable(false);
                btnDateAppel.enable(false);
                btnListeDesComptes.enable(false);
                btnFermer.enable(false);
                break;
        }
    }
}

// Gestion des critères de filtre de la gridCompteurDetail en fonction du mode
function setGridCompteurDetailSearchCriteres(mode) {
    // sst  27/07 pas de critereSearch popur detail, c'est le même quie listCompteur
    // donc on appelle getGridSearchJQDropDown avec GridCompteurn et non pas avec GridCompteurDetail
    if (viewModelContext.ecranAppelant() == "TabClauseListe" || viewModelContext.ecranAppelant() == "TabAffaireClauses")
    { return; }
    let dropDownCompteurEtat = getGridSearchJQDropDown("GridCompteur", "CritereEtat");
    let dropDownCategorieOeuvre = getGridSearchJQDropDown("GridCompteur", "CritereFiltre");
    let dropDownCompteurType = getGridSearchJQDropDown("GridCompteur", "CritereType");
    let dropDownCompteurSousType = getGridSearchJQDropDown("GridCompteur", "CritereSousType");

    let btnSearchOk = $("#btn_compteurlistcompteurdetail_ok").data("kendoButton");

    // En cas de création, désactiver les boutons de la toolbar
    switch (mode) {
        case "READ":
            dropDownCompteurEtat.enable(true);
            dropDownCategorieOeuvre.enable(true);
            dropDownCompteurType.enable(true);
            dropDownCompteurSousType.enable(true);
            btnSearchOk.enable(true);
            break;
        case "ADD":
        case "UPDATE":
            dropDownCompteurEtat.enable(false);
            dropDownCategorieOeuvre.enable(false);
            dropDownCompteurType.enable(false);
            dropDownCompteurSousType.enable(false);
            btnSearchOk.enable(false);
            break;
    }


}


function SelectCompteurDetails(e) {
    let grid = $("#GridCompteurDetail").data("kendoGrid");
    var model = grid.dataItem(grid.select());
    // viewModelContext.bindViewModel_CompteurDetail(model);
    // Binding MVVM
    // SST 28/06/2017 : trés important : ne pas travailler avec le model
    // cad viewModelContext.bindViewModel_CompteurDetail(model);
    // sinon, n'importe quelle modification dans le viewModelCompteurDetail
    // par la suite déclenche à chaque fois l'event dataBind sur la grid
    // GridCompteurDetail --> Travailler donc sur un nouvel objet créé par simple copie
    let viewModel = cloneObject(model);
    viewModelContext.bindViewModel_CompteurDetail(viewModel);
    // Le viewModel initialement n'est pas éditable
    viewModelCompteurDetail.set("isEditable", false);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridCompteurDetailToolbar("READ");
    // Gestion des critères de recherche de la GridCompteurDetail
    setGridCompteurDetailSearchCriteres("READ");
    // Rendre visible la zone détails
    $("div#compteurDetail").fadeIn();


}

function fnAjouterCompteurDetail() {
    // Créer une nouvelle instance du compteur
    var model = null;
    //if (viewModelContext.ecranAppelant() == "TabClauseListe" || viewModelContext.ecranAppelant() == "TabAffaireClauses") {
    //    model = newCompteur(viewModelClause.CATE_OEUV_CODE, viewModelClause.TYCT_CODE, viewModelClause.STCO_CODE, viewModelClause.OEUV_ID, viewModelClause.OEUV_TITR, viewModelClause.CLAU_DATE_EFFE)
    //}
    //else {
    //    model = newCompteur(viewModelContextSearch.ListCompteurDetail.CritereFiltre, viewModelContextSearch.ListCompteurDetail.CritereType, viewModelContextSearch.ListCompteurDetail.CritereSousType);
    //}
    // MCA 23/01/2018
    //Ticket N° 151 du 22-01-2018 :Création Clause dans Affaire
    // en cas de TabAffaireClauses: la categorie d'ouevre et le titre ne sont pas remplis
    let item;

    //  MCA 08/02/2018 
    // NavigationIsNewTab : gestion des compteur sur un nouvel onglet
    // ouvert depuis la liste des compteurs de l'area oeuvre
    if (viewModelContextSearch.ListCompteur) {
        if (viewModelContextSearch.ListCompteur.NavigationIsNewTab == true) {
            //   function newCompteur(categorieOeuvre, typeCompteur, sousTypeCompteur, oeuvreId, oeuvreTitre, dateEffet)
            model = newCompteur(viewModelContextSearch.ListCompteur.CritereFiltre, viewModelContextSearch.ListCompteur.CritereType
                , viewModelContextSearch.ListCompteur.CritereSousType, viewModelContextSearch.ListCompteur.CritereItemCode,
                viewModelContextSearch.ListCompteur.CritereSelection);
        }
    } else {
        // On est dans ce cas dans l'onglet principal de l'app
        switch (viewModelContext.ecranAppelant()) {
            case "TabClauseListe":
                model = newCompteur(viewModelClause.CATE_OEUV_CODE, viewModelClause.TYCT_CODE, viewModelClause.STCO_CODE, viewModelClause.OEUV_ID, viewModelClause.OEUV_TITR, viewModelClause.CLAU_DATE_EFFE)
                break;
            case "TabAffaireClauses":
                item = currentDataItem("GridAffaire")
                model = newCompteur(item.CATE_OEUV_CODE, viewModelClause.TYCT_CODE, viewModelClause.STCO_CODE, item.OEUV_ID, item.OEUV_TITR, viewModelClause.CLAU_DATE_EFFE)
                break;
            default:
                model = newCompteur(viewModelContextSearch.ListCompteurDetail.CritereFiltre, viewModelContextSearch.ListCompteurDetail.CritereType, viewModelContextSearch.ListCompteurDetail.CritereSousType);
                break;

        }
    }
    // Binding MVVM
    viewModelContext.bindViewModel_CompteurDetail(model);
    // Le viewModel devient éditable
    viewModelCompteurDetail.set("isEditable", true);
    // mise a blanc partielle que dans le cas de l'appelle de 
    // compteur depuis clause%
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridCompteurDetailToolbar("ADD");
    // Gestion des critères de recherche de la GridCompteurDetail
    setGridCompteurDetailSearchCriteres("ADD");
    // Rendre visible la zone détails
    $("div#compteurDetail").fadeIn();
    scrollToDiv("compteurDetail");
    // scroller au début de la liste
    let grid = $("#GridCompteurDetail").data("kendoGrid");
    grid.content.scrollTop(grid.tbody.height());

}

function fnModifierCompteurDetail() {
    // Sélection obligatoire d'une ligne
    let idCompteur = currentDataField("GridCompteurDetail", "CPTR_ID");
    if (idCompteur == null)
        return;
    // Le viewModel devient éditable
    viewModelCompteurDetail.set("isEditable", true);
    // Gestion des boutons Toobar de la GridCompteurDetail
    setGridCompteurDetailToolbar("UPDATE");
    // Gestion des critères de recherche de la GridCompteurDetail
    setGridCompteurDetailSearchCriteres("UPDATE");
    // Rendre visible la zone détails
    $("div#compteurDetail").fadeIn();
    scrollToDiv("compteurDetail");
}
function fnLettreCompteurDetail() {
    let itemCptr = viewModelCompteurDetail.getJSON();
    let urlPopup = urlMvvmViewsReportBaseUrl + "/lettreDuCompteur.html";
    $.post({
        url: urlLettreDeCompteurFromBTN,
        data: { item: itemCptr },
        success: function (response) {
            //navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupLettreDuCompteur', response, 'Lettre du compteur', 1150, 635);
            fnShowDialogReport('lettreDuCompteur', 1, response);
        }
    });
}

function fnSupprimerCompteurDetail() {
    showDialogYesNo("Voulez-vous supprimer le compteur sélectionné ?", fnExiste_Clause_CallBack);
}
function fnExiste_Clause_CallBack(response) {
    if (response == false) { // l'utilisateur a répondu par non, on sort
        return;
    }
    setElemProgress("compteurDetailView", true);
    $.post({
        url: urlExisteClause,
        data: viewModelCompteurDetail.getJSON(),
        success: function (data) {
            setElemProgress("compteurDetailView", false);
            if (data.dataValue == true) {
                showDialogOk("Tant que le compteur est lié à une clause,il ne peut être supprimé!")
            }
            else {
                showDialogYesNo("Voulez-vous vraiment supprimer l'historique des comptages", fnSupp_Histo_Cptage_CallBack);
            }
        }
    });
}
function fnSupp_Histo_Cptage_CallBack(response) {
    if (response == false) { // l'utilisateur a répondu par non, on sort
        return;
    }
    showDialogYesNo("Voulez-vous vraiment supprimer ce compteur?", fnSupp_CallBack);
}
function fnSupp_CallBack(response) {
    if (response == false) { // l'utilisateur a répondu par non, on sort
        return;
    }
    setElemProgress("compteurDetailView", true);
    $.post({
        url: urlSuppCptr_Cptage,
        data: viewModelCompteurDetail.getJSON(),
        success: function (item) {
            setElemProgress("compteurDetailView", false);
            DataDeleted();
            // Rafraîchir la liste
            RefreshGrid("GridCompteurDetail");
            $('#compteurDetail').hide();
        }
    });
}

function fnFermerCompteurDetail(e) {

    // MAC / SST : 14/02/2018
    // si on vient des oeuvres, on doit fermer complètement la popup
    if (viewModelContextSearch.ListCompteur.NavigationIsNewTab == true) {
        //  Directement ouvrir la liste détails
        top.navigationContext.closeAreaPopup();
    }

    // Cacher le formulaire détail
    $("div#compteurDetail").fadeOut();
    // Montrer la liste synthèse des compteurs
    $("div#compteurList").slideDown();
    // Cacher la liste des détails des compteurs
    $("div#compteurDetailList").slideUp();
    // Enlever la sélection de la grille pour que si on l'affiche de nouveau
    // il n'y a pas de sélection et que les data seront fraîchement récupérées
    // depuis le serveur
    RefreshGrid("GridCompteurDetail");
    // Cacher la liste des comptes
    $("div#compteurCompteList").slideUp();
}

// Afficher la liste des comptages depusi la liste des compteurs détails
function fnListeDesComptesCompteurDetail() {
    // Il faut avoir un compteur sélectionnée
    // pour pouvoir afficher ses détails
    let sourceDataItem = currentDataItem("GridCompteurDetail");
    if (!sourceDataItem)
        return;

    // cacher la zone détails  de comptage car si jamais le liste des comptage 
    // s'ouvre et qu'il y ait aucune ligne on va avoir la partie
    // basse remplie sans qu'aucune ligne ne soit sélectionnée'
    $("div#comptageDetail").fadeOut();

    // Cacher la liste synthèse des compteurs
    $("div#compteurList").slideUp();
    // Cacher la liste des détails des compteurs
    $("div#compteurDetailList").slideUp();
    // Cacher le formulaire détail de compteur
    $("div#compteurDetail").fadeOut();
    // Charger la grille des comptages 
    // pour faire le read Ajax car maintenant on connaît 
    // pas encore le compteur sélectionné
    // car dans ListComptage.cshtml on a .AutoBind(false) 
    RefreshGrid("GridComptage");
    // Montrer la liste des comptes
    $("div#compteurComptes").slideDown();


}


