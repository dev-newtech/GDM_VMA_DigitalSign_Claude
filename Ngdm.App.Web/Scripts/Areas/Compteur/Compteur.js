function GetCurrentCompteur() {
    return { idCompteur: currentDataField("GridCompteur", "CPTR_ID") }
}

function DisplayData_Compteur(zone) {

    if (zone == "TabCompteurListe") {
        navigationContext.fnSetTabContentGridTitle(zone, "GridCompteur");
        return;  // Ne pas recharger la liste
    }

    // Diff. TV : liste des diffusions TV (ne dépend pas du compteur sélectionné), voir _DiffusionTvList.cshtml
    if (zone == "TabCompteurDiffTV") {
        dtvAfficher();
        return;
    }

    // Relance diff. TV (hyperviseur) : table temporaire DIFFUSION_TV_TEMP, voir _DiffusionTvRelance.cshtml
    if (zone == "TabCompteurDiffTVRelance") {
        dtrAfficher();
        return;
    }

    let idCompteur = currentDataField("GridCompteur", "CPTR_ID");
    if (idCompteur == null)
        return;

    // La div liste est toujours le premier enfant exemple TabOeuvreListe > oeuvreList
    let targetDivListSelector = "div#" + zone + " > div:eq(0)";
    let serviceName = zone.replace("Tab", "");
    let urlList = eval("url" + serviceName);

    ShowSpinner();
    $.get(
        url = urlList,
        data = { idCompteur: idCompteur },
        success = function (data) {
            HideSpinner();
            $(targetDivListSelector).html(data);
        });
}

//**********************************************************************************************************
// ************************    Evènement DataBind de la grid GridCompteur ********************************
// ************************    se déclenche au 1er chargement mais égalemet à chaque  **********************
// ************************    soumission de filtre search RefreshGrid("GridCompteur") *******************
//**********************************************************************************************************
function fnSetCompteurGrid(e) {

    let gridName = e.sender.element.attr('id');

    // extraire l'objet de recherche
    let vmSearch = getGridSearchViewModel(gridName);

    let grid = $("#" + gridName).data("kendoGrid");

    // Gestion dynamique de visibilité de certaines colonnes de la grille
    // en fonction du type de compteur 
    if (grid) {
        switch (vmSearch.CritereType) {
            case "ENT": //  Entrées - Grid IdxColumn 1
                grid.showColumn(1); // Visible : Entrées 
                grid.hideColumn(2); // Cachée : Passages
                grid.hideColumn(3); // Cachée : Résultats
                break;
            case "PAS": //  Passages - Grid IdxColumn 2
                grid.hideColumn(1); // Cachée : Entrées
                grid.showColumn(2); // Visible : Passages
                grid.hideColumn(3); // Cachée : Résultats
                break;
            case "RES": //  Résultats - Grid IdxColumn 3
                grid.hideColumn(1); // Cachée : Entrées
                grid.hideColumn(2); // Cachée : Passages
                grid.showColumn(3); // Visible : Résultats
                break;
        }
        //console.log("viewModelContextSearch.ListCompteur.CritereItemCode",
        //    viewModelContextSearch.ListCompteur.CritereItemCode
        //    , viewModelContextSearch.ListCompteur.NavigationIsNewTab)
        // MAC / SST : 14/02/2018
        // si on vient des oeuvres, aprés le refresh de la liste des compteurs
        // simuler le click sur "Vers les compteurs"
        if (viewModelContextSearch.ListCompteur.NavigationIsNewTab == true
            && viewModelContextSearch.ListCompteur.CritereItemCode != "") {
            //  Directement ouvrir la liste détails
            fnVersLesCompteursCompteur();
        }
    }

    // Gestion dynamique de l'accessibilité à certains boutons de la Grid ToolBar 
    // en fonction du type de compteur 
    //accès au détail des compteurs que si type du compteur <> "Résultats"

    let btnListeDesComptes = GridToolbarBtnAction("GridCompteur", "ListeDesComptes");
    let btnVersLesCompteurs = GridToolbarBtnAction("GridCompteur", "VersLesCompteurs");

    let droitMajPrct = hasDroit(CST_Droits.STI_DROIT_MAJ_POURCENTAGE);
    btnListeDesComptes.enable(droitMajPrct);

    switch (vmSearch.CritereType) {
        case "ENT":
        case "PAS":
            btnVersLesCompteurs.enable(droitMajPrct);
            break;
        case "RES":
            btnVersLesCompteurs.enable(false);
            break;
    }
}
function fnVersLesCompteursCompteur() {

    // Dans listCompteurDetail Il faut récupérer les critères de filtre issus
    // de listCompteur (au moment du click sur « vers les compteurs »
    //viewModelContextSearch.ListCompteurDetail.set("CritereEtat", viewModelContextSearch.ListCompteur.CritereEtat);
    //YTR 06/09/2018: choisir par default Tous
    viewModelContextSearch.ListCompteurDetail.set("CritereEtat", null);
    viewModelContextSearch.ListCompteurDetail.set("CritereFiltre", viewModelContextSearch.ListCompteur.CritereFiltre);
    viewModelContextSearch.ListCompteurDetail.set("CritereType", viewModelContextSearch.ListCompteur.CritereType);
    viewModelContextSearch.ListCompteurDetail.set("CritereSousType", viewModelContextSearch.ListCompteur.CritereSousType);

    //Tester d'abord si on a un compteur sélectionné
    // dans la grid source (GridCompteur)
    let sourceDataItem = currentDataItem("GridCompteur", true);
    // Si on a un compteur source sélectionné et aucun dataItem destination sélectionné
    if (sourceDataItem) {
        // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
        // faire une sélection de dataRow une fois la grille chargée
        RefreshGridWithArgs("GridCompteurDetail", "SelectDataRowOnLoad", "CPTR_ID", sourceDataItem.CPTR_ID);
    } else {
        // Effectuer un refresh (read) en spécifiant null dans le ID
        // RefreshGridWithArgs gère de son côté ce cas de figure
        // Remarquer bien que le 4ème argument n'est pas passé
        RefreshGridWithArgs("GridCompteurDetail", "SelectDataRowOnLoad", "CPTR_ID");
    }

    // Cacher la liste synthèse des compteurs
    $("div#compteurList").slideUp();
    // Montrer la liste des détails des compteurs
    $("div#compteurDetailList").slideDown();
    // Cacher la liste des comptes
    $("div#compteurCompteList").slideUp();


}
// Afficher la liste des comptages depusi la liste des compteurs normales (Area Compteur ou ceux des oeuvres)
function fnListeDesComptesCompteur() {
    // Il faut avoir un compteur sélectionnée
    // pour pouvoir afficher ses détails
    let sourceDataItem = currentDataItem("GridCompteur");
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

// SST 19/07/2017
// Sert à récupérer le compteur en cours dans toute l'application
// Pour JsParamsListRead_Compteur_ListComptage 
// Pour fnAjouterComptage
// ..
function GetCurrentCompteur() {
    // Si on est en mode compteurDetails
    if ($("div#compteurDetailList").is(":visible")) {
        // test si on a un compteur sélectionné pas en mode création
        if (viewModelCompteurDetail && viewModelCompteurDetail.IsNewCompteur == false) {
            return viewModelCompteurDetail;
        } else {
            return null;
        }
    } else {
        // On est alors en affichage liste des compteurs normales
        //Tester d'abord si on a un compteur sélectionné
        // dans la grid source (GridCompteur)
        let sourceDataItem = currentDataItem("GridCompteur", true);
        // Si on a un compteur source sélectionné et aucun dataItem destination sélectionné
        if (sourceDataItem) {
            return sourceDataItem;
        } else {
            return null;
        }
    }
}


function fnTrtDiffusionTvCompteur() {
    generateWithModal("Ce traitement a été remmplacé par un batch automatique journalier", "warning");
}
function fnEffacerLesFiltresCompteur() {
    $("#GridCompteur").data("kendoGrid").dataSource.filter([]);
}
