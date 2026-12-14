var ASYNC_TIME_OUT_CALL = 1500; // 1 seconde et demi

function isKendoGridPopup(idGrid) {
    return getKendoGrid(idGrid).getOptions().editable.mode == "popup";
}

function getKendoGrid(idGrid, jqueryElement) {
    let gridElement = $("#" + idGrid);

    if ($("#" + idGrid + "Popup").length == 1) {
        let listModeAttr = $("#" + idGrid + "Popup").attr("listmode");
        if (listModeAttr.indexOf("Selector_") == 0 || listModeAttr.indexOf("MvvmSelector_") == 0) {
            // Id de grid sera popupxxxx
            gridElement = $("#" + idGrid + "Popup");
        }
    }

    if (gridElement.length == 0) {
        return null;
    }
    if (jqueryElement == true) {
        return gridElement;
    } else {
        let grid = gridElement.data("kendoGrid");
        return grid;

    }
}

function GridShowTop(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return;
    }
    grid.content.scrollTop(-1 * grid.tbody.height());
}


function GridShowBottom(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return;
    }
    grid.content.scrollTop(grid.tbody.height());
}


// Récupère tous les boutons actions de la toolBar d'une Grid Kendo
function GridToolbarButtons(idGrid) {
    let grid = getKendoGrid(idGrid, true);
    if (grid == null) {
        return null;
    }
    return grid.find(".k-grid-toolbar button.k-button[btn-action-id]");
}


// Récupère un bouton action de la toolBar d'une Grid Kendo
function GridToolbarBtnAction(idGrid, action) {
    let grid = getKendoGrid(idGrid, true);
    if (grid == null) {
        return null;
    }

    if (!action) {
        return null;
    }

    let $btn = grid.find(".k-grid-toolbar button.k-button[btn-action-id='" + action + "']");
    if ($btn && $btn.length == 1) {
        $btn.kendoButton();
        return $btn.data("kendoButton");
    }
}

// Récupère un bouton action de la toolBar d'une Grid Kendo
function GridToolbarBtnMenu(idGrid, action) {
    let grid = getKendoGrid(idGrid, true);
    if (grid == null) {
        return null;
    }

    if (!action) {
        return null;
    }

    let $btn = grid.find(".k-grid-toolbar .btn-menu-container ul[btn-action-id='" + action + "']");
    if ($btn && $btn.length == 1) {
        $btn.kendoMenu({
            openOnClick: true
        });
        // afficher le btn menu de la grile
        $(".btn-menu-container").css("display", "inline-block");
        return $btn.data("kendoMenu");
    }
}

// Sélectionner la première ligne d'une grid Kendo
function selectGridFirstRow(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return;
    }
    // si la dataSource de la grile contioent des dataItems
    if (grid.dataSource.total() > 0) {
        let trFirst = $("#" + idGrid + " tbody").find("tr:eq(0)");
        // Eviter la ligne de groupement (exemple, échéance, commission)
        // si la grille possède des groupements
        if (trFirst.hasClass("k-grouping-row")) {
            trFirst = $("#" + idGrid + " tbody").find("tr:eq(1)");
        }
        if (trFirst) {
            grid.select(trFirst);
        }
    }
}


// Sélectionner une dataRow d'une grid Kendo se basant sur un ID fonctionnel
// ATTENTION  : SI LA GRID EST PAGINEE, CETTE FONCTION PEUT NE PAS FONCTIONNER
// SI le dataItem EN QUESTION SE TROUVE SUR UNE AUTRE PAGE
// DANS CE CAS IL FAUT PASSER PAR asyncSelectDataRowByItemId
// ceci ne marche que si la column definition en Razor de cette grille
// a été fabriquée avec la template client ClientTemplate_ID 
// car c'est cette template qui génère le span (fils du ID) qui possède l'id métier
// exemple : .ClientTemplate(NeoGridUtils.ClientTemplate_ID("CPTR_ID"));
function selectDataRowByItemId(idGrid, IdFieldValue) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return;
    }
    //grid wants a html element. tr:eq(x) by itself searches in the first grid!    
    //let row = grid.tbody.find("tr:eq(" + targetIndex + ")");
    // si la dataSource de la grile contioent des dataItems
    if (grid.dataSource.total() > 0) {
        let row = grid.tbody.find("span#item_" + IdFieldValue).parent("td").parent("tr");
        if (row) {
            grid.select(row);
            scrollToSelectedRow(idGrid);
        }
    }
}

// SST & YTR 27/07/2018
// Sur les listes non paginées, scroller automatiquement vers la 
// dataRow sélectionnée
function scrollToSelectedRow(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return;
    }
    if (getGridSelectedItemIndex(idGrid) != -1) {
        // https://stackoverflow.com/questions/17453481/kendo-grid-scroll-to-selected-row
        // https://docs.telerik.com/kendo-ui/knowledge-base/grid-scroll-selected-row
        var scrollContentOffset = $("#" + idGrid + " tbody").offset().top;
        var selectContentOffset = grid.select().offset().top;
        var distance = selectContentOffset - scrollContentOffset;

        $("#" + idGrid + " > .k-grid-content").animate({  // use $('html, body') if you want to scroll the body and not the k-grid-content div
            scrollTop: distance  //  scroll to the selected row given by 'this.select()'
        }, 1000);
    }

}

// SST 26/04/2018
// Sélection par UID
function selectDataRowByUid(idGrid, uid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return;
    }
    grid.select(grid.tbody.children("[data-uid='" + uid + "']"));
}

// renvoyer le dataItem d'une grid Kendo se basant sur un ID fonctionnel
// ceci ne marche que si la column definition en Razor de cette grille
// a été fabriquée avec la template client ClientTemplate_ID 
// car c'est cette template qui génère le span (fils du ID) qui possède l'id métier
// exemple : .ClientTemplate(NeoGridUtils.ClientTemplate_ID("CPTR_ID"));
function getGridDataItemById(idGrid, IdFieldValue) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    //grid wants a html element. tr:eq(x) by itself searches in the first grid!    
    //let row = grid.tbody.find("tr:eq(" + targetIndex + ")");
    // si la dataSource de la grile contioent des dataItems
    if (grid.dataSource.total() > 0) {
        let trItem = grid.tbody.find("span#item_" + IdFieldValue).parent("td").parent("tr");
        if (trItem) {
            let dataItem = grid.dataItem(trItem);
            return dataItem;
        }
    }
    return null;
}

function getGridRowsCount(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    return grid.dataSource.total();
}

// Appelle SelectDataRowByItemId en setTimeOut
function asyncSelectGridFirstRow(idGrid, IdFieldValue) {
    let grid = getKendoGrid(idGrid);
    // Si la grid pagine côté serveur on doit attendre la récupération des données
    // et attendre également la fin du dataBind
    // ce paramètre C# est NEO_DefaultGridServerOperation
    // dans Ngdm.App.Enums\Core\CST_Kendo.cs
    if (grid.dataSource.options.serverSorting) {
        setTimeout(kendo.format("selectGridFirstRow('{0}')", idGrid), ASYNC_TIME_OUT_CALL);
    } else {
        // Sinon (si serverOperation = false cad 
        // pagination, grouping, filtring, sorting, aggregating
        // effectués tous côté client, appeler la fonction en séquentiel (synchrone)
        selectGridFirstRow(idGrid);
    }
}

// Appelle SelectDataRowByItemId en setTimeOut
// NECESSITE LA PRESENCE D'UNE ACTION MVC XXXXX_Read_DataSourceQuery
// Voir \Areas\Compteur\Controllers\CompteurDetailController.cs
function asyncSelectDataRowByItemId(idGrid, IdFieldValue) {
    let grid = getKendoGrid(idGrid);
    // Si la grid pagine côté serveur on doit attendre la récupération des données
    // et attendre également la fin du dataBind
    // ce paramètre C# est NEO_DefaultGridServerOperation
    // dans Ngdm.App.Enums\Core\CST_Kendo.cs
    if (grid.dataSource.options.serverSorting) {
        setTimeout(kendo.format("selectDataRowByItemId('{0}', {1})", idGrid, IdFieldValue), ASYNC_TIME_OUT_CALL);
    } else {
        // Sinon (si serverOperation = false cad 
        // pagination, grouping, filtring, sorting, aggregating
        // effectués tous côté client, appeler la fonction en séquentiel (synchrone)
        selectDataRowByItemId(idGrid, IdFieldValue);
    }
}

// en écrivant dans le dataSource de la Grid un objet d'échange
// actionOnDatabindArgs, ceci permet dans l'event dataBind de la grid
// cet évènement est commun à toutes les kendoGrid du pojet 
// et est codé dans function FnKendoGridDataBound(e) {du gridEvents.js)
// d'effectuer  une action juste aprés que le grid s'est bien affichée et bindée ses donnée
// (Voir par exemple le dataBing de la liste des compteurs détails
// qui doit sélectionner le compteur en cours de s"élection dans la grid des compteur
// ne pas oublier de faire le reset (côté dataBind) de l'objet d'échange une fois 
// l'action exécutée
// reset de l'objet d'échange entre grid source et grid destination
// e.sender.dataSource.actionOnDatabindArgs = null;
function RefreshGridWithArgs(idGrid, actionOnDatabind, paramName, paramValue) {
    let grid = getKendoGrid(idGrid);
    // Récupérer le param data de base de la grid
    //let paramRead = grid.dataSource.options.transport.read.data();
    // Ajouter dessus les arguments supplementaires
    grid.dataSource.actionOnDatabindArgs = {
        action: actionOnDatabind,
        paramName: paramName,
        paramValue: paramValue
    };
    // Effectuer une opération read avec l'objet param ainsi enrichi
    RefreshGrid(idGrid);
}


// SST : 30/06/2017
// fonction findSelectGridDataItemById pour sélectionner un rowItem d'une grille
// paginée (et c'est là toute la difficulté) en fonction de son ID métier. 
// NECESSITE LA PRESENCE D'UNE ACTION MVC XXXXX_Read_DataSourceQuery
// Voir \Areas\Compteur\Controllers\CompteurDetailController.cs
// (Sert par exemple à sélectionner un compteur dans la liste des détails 
// ouverte depuis la liste des compteurs et de se mettre sur la bonne page et
// d'aller vers le item et le sélectionner 
function SelectGridDataItemById(idGrid, IdFieldName, IdFieldValue) {

    if (!IdFieldValue || IdFieldValue == 0) {
        // dans ce cas pas besoin de chercher le numéro de page
        // avec un nouveau dataSource query non paginé
        // puisqu'on est déjà sur la 1ère page donc juste
        // Sélectionner 1er enregistrement (en async pour laissser le temps de dessiner la liste)
        asyncSelectGridFirstRow(idGrid);
        return;
    }

    let grid = getKendoGrid(idGrid);
    if (!grid) {
        return;
    }

    var ds = grid.dataSource;
    // SST : 22/03/2018
    // Si la grid n'est pas paginable, appeler directement 
    // selectDataRowByItemId(idGrid,  IdFieldValue);
    if (grid.options.pageable == false) {
        selectDataRowByItemId(idGrid, IdFieldValue);
    }
        // SST : MCA / SST 26/04/2018
        // Grid paginée sans "_DataSourceQuery",
        // selectionOnlyCurrentPage si à true
        // c'est à dire on peut se positionner sur
        // la page en cours uniquement
        // pour appliquer la sélection
        // C'est le cas de toutes les grid 
        // qui n'ont pas d'action MVC
        // XXXXXXXXXXXXX_DataSourceQuery
    else if ((typeof ds.selectionContext != "undefined") && ds.selectionContext.selectionOnlyCurrentPage) {
        selectDataRowByItemId(idGrid, IdFieldValue);
    }
    else {
        //get grid datasource
        let dsr = new kendo.data.DataSource({
            transport: {
                read: {
                    url: ds.options.transport.read.url + "_DataSourceQuery",
                    dataType: "json",
                    data: ds.options.transport.read.data().critere
                }
            },
            change: function (data) {
                PaginateAndSelectDataRow(data.items, idGrid, IdFieldName, IdFieldValue)
            },
            error: function (xhr, error) {
                console.debug(error);
            },
            schema: ds.schema
        });

        dsr.query({
            sort: ds.sort(), // EXTREMEMENT IMPORTANT DE FAIRE LA QUERY SERVEUR
            // AVEC LE MËME ORDRE DE TRI ACTUEL DE LA GRID
            // SINON, LE CALCUL DE LA PAGE CIBLE NE DONNERA
            // PAS NE BON RESULTAT
            filter: ds.filter()
        });
        // Non --> dsr.transport.read();
    }
}

// Permet de trouver la page qui contient la dataRoow à rechercher
// Une fois la page trouvée, séletione la grille
function PaginateAndSelectDataRow(dataItems, idGrid, IdFieldName, IdFieldValue) {

    if (!IdFieldValue || IdFieldValue == 0) {
        // Ne rien faire dan ce cas
        return;
    }
    let index = -1;
    let grid = getKendoGrid(idGrid);
    // cad existe et on n'est pas en mode création
    // find the index of the matching dataItem
    for (let x = 0; x < dataItems.length; x++) {
        if (dataItems[x][IdFieldName] == IdFieldValue) {
            index = x;
            break;
        }
    }

    if (index >= 0) {
        let page = Math.floor(index / grid.dataSource.pageSize());
        //page is 1-based index    
        // YTR  / SST  : 06/08/2018
        // Si page en cours = la page cible ne pas changer de page
        let currentPage = grid.dataSource.page();
        let targetPage = ++page;
        if (currentPage != targetPage) {
            grid.dataSource.page(targetPage);
        }

        //grid.dataSource.page(++page);
        // Sélectionner le dataRow (en async pour laissser le temps de dessiner la liste)
        asyncSelectDataRowByItemId(idGrid, IdFieldValue);
    }

}


function RefreshGrid(idGrid, urlListAction) {
    if (idGrid == null)
        idGrid = "Grid";

    if (urlListAction != null && urlListAction != "") {
        idGrid = "Grid" + idGrid
    }
    let grid = getKendoGrid(idGrid);

    if (grid == null) { // L'action List n'a jamais été appelée
        $.get(
          url = urlListAction,
          success = function (data) {
              $("div#" + idGrid.replace("Grid", "div")).html(data);
          });
    } else { // L'action List a déjà été appelée, on appelle que le read
        grid.dataSource.read();
    }
}



function currentDataItem(idGrid, silent) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    let dataItem = grid.dataItem(grid.select());
    let idDataItem = (dataItem == null) ? 0 : dataItem.id;
    if ((dataItem == null || idDataItem == 0) && silent == null) {
        showDialogOk("Veuillez sélectionner un enregistrement !")
        return;
    }
    return dataItem;
}

function selectGridFirstRowAndHide(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    let trNew = $("#" + idGrid + " tbody").find("tr:first");
    grid.select(trNew);
    // cacher cette ligne
    trNew.hide();
}



function filterGridByItemId(idGrid, itemId) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return;
    }
    // Récupérer le champ Id unique de la grille
    let ModelId = getGridModelId(idGrid); // Exemple : TALE_ID, OEUV_ID, AFFA_ID, ....
    if (!ModelId) {
        let message = "There is no DataSource Model Id property specified for Kendo Grid \"" + idGrid + "\". ";
        generateWithModal(message, 'error');
        return;
    }

    // Filtrer selon l'id Item sélectionné 
    grid.dataSource.filter({
        field: ModelId,
        operator: "eq",
        value: itemId
    });
}

function getGridModelId(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    let idField = grid.dataSource.options.schema.model.id;
    return idField;
}

function currentDataItemClicked(e, idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    var trItem = $(e.target).parent().closest("tr")
    let dataItem = grid.dataItem(trItem);
    if (dataItem == null) {
        showDialogOk("Veuillez sélectionner un enregistrement !")
        return null;
    }
    return dataItem;
}

function currentDataRowClicked(e, idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    var trItem = $(e.target).parent().closest("tr")
    let dataItem = grid.dataItem(trItem);
    if (dataItem == null) {
        showDialogOk("Veuillez sélectionner un enregistrement !")
        return null;
    }
    return trItem;
}


function currentDataField(idGrid, fieldName, silent) {
    let dataItem = currentDataItem(idGrid, silent);
    if (dataItem != null) {
        return dataItem[fieldName];
    }
    return null;
}

function getGridSelectedItemIndex(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return -1;
    }
    if (grid.select().length == 0) {
        return -1;
    }
    let dataRows = grid.items();
    let rowIndex = dataRows.index(grid.select());
    return rowIndex;
}

function getGridSelectedItemIndexPrevious(idGrid) {
    let rowIndex = getGridSelectedItemIndex(idGrid);
    return rowIndex >= 0 ? rowIndex - 1 : -1;
}
function getGridSelectedItemIndexNext(idGrid) {
    let rowIndex = getGridSelectedItemIndex(idGrid);
    return rowIndex >= 0 ? rowIndex + 1 : -1;
}

function getGridDataItemPrevious(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    let rowIndex = getGridSelectedItemIndexPrevious(idGrid);
    if (rowIndex == -1)
        return null;
    var trItem = grid.tbody.find(kendo.format("tr:eq({0})", rowIndex));
    if (!rowIndex || trItem.length == 0)
        return null;
    return grid.dataItem(trItem);
}
function getGridDataItemNext(idGrid) {
    let grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }
    let rowIndex = getGridSelectedItemIndexNext(idGrid);
    if (rowIndex == -1)
        return null;
    var trItem = grid.tbody.find(kendo.format("tr:eq({0})", rowIndex));
    if (!rowIndex || trItem.length == 0)
        return null;
    return grid.dataItem(trItem);
}



// SST  / MCA 27/07
// ATTENTION NE MARCHE QUE SI LA GRID KENDO
// A PASSE LE LIST MODE
/*
@(Html.NeoMvcControls().NeoGrid<VM, string>(sortWith: a => a.XX,
......        , listMode: ((EnumListMode)ViewBag.ListMode)
*/
function getGridListMode(idGrid) {
    var grid = getKendoGrid(idGrid, true);
    if (grid.length == 0) {
        return null;
    }
    return grid.attr("listMode");
}

// idGrid : id de la grid kendo
// propName : propriété du searchControl, exemple : CritereEtat, CritereType, CritereSousType, .....
function getGridSearchJQElement(idGrid, propName) {
    var grid = getKendoGrid(idGrid, true);
    if (grid.length == 0) {
        return null;
    }
    let listMode = getGridListMode(idGrid);
    let area = GetMvcAreaGrid(idGrid);
    let selector = kendo.format("#{0}_{1}_{2}", propName, area, listMode);
    return $(selector);
}


function getGridSearchJQDropDown(idGrid, propName) {
    return getGridSearchJQElement(idGrid, propName).data("kendoDropDownList");
}


// SST  / MCA 27/07 : la grille peut savoir l'objet javascript bindé au searchCriteria dessus 
// idGrid : id d ela grid kendo
// propName : propriété du searchControl, exemple : CritereEtat, CritereType, CritereSousType, .....
function getGridSearchViewModel(idGrid) {
    var grid = getKendoGrid(idGrid, true);
    if (grid == null) {
        return null;
    }
    let listMode = getGridListMode(idGrid);
    return viewModelContextSearch[listMode];
}

function filterDataSource(dataSource, fieldName, fieldValue) {

    if (!dataSource) {
        return null;
    }

    if (dataSource.total() == 0) {
        return null;
    }

    dataSource.filter({ field: fieldName, operator: "eq", value: fieldValue });
    var view = dataSource.view();
    if (view.length > 0) {
        let dataItem = view[0];
        return dataItem;
    }

    return null;
}

function GridInitData(idGrid) {
    var grid = getKendoGrid(idGrid);
    if (grid == null) {
        return null;
    }

    // Reset de filtres supplémentaires
    switch (idGrid) {
        case "GridAffaire":
            if (typeof (viewModelRechercheAffaire.reset) == 'function') {
                viewModelRechercheAffaire.reset();
            }
            break;
    }

    // Effacer tous les filtres de colonnes kendo Grid
    grid.dataSource.filter({});
    // Exécuter la recherche côté serveur
    // Grid view read
    //grid.dataSource.read();
}
function getKendoListView(idListView) {
    let listViewElement = $("#" + idListView);
    if (listViewElement.length == 0) {
        return null;
    }
    let lstView = listViewElement.data("kendoListView");
    return lstView;
}
function currentListViewDataItem(idListView, silent) {
    let listView = getKendoListView(idListView);
    if (listView == null) {
        return null;
    }
    let dataItem = listView.dataItem(listView.select());
    if (dataItem == null) {
        return null;
    }
    return dataItem;
}

/**
 * Nombre d'éléments par page d'une liste selon la hauteur de l'écran, sans défilement vertical.
 * Mesure la hauteur réelle d'une ligne et la place disponible entre le haut des lignes et le bas de la fenêtre
 * (barre de pages, défilement horizontal et pied de page GDM déduits), puis ajuste la taille de page de la grille.
 * Recalcule au redimensionnement de la fenêtre tant que la liste est affichée.
 * À utiliser avec la règle CSS « #conteneur .k-grid, #conteneur .k-grid-content { height: auto !important; } ».
 * @param {string} idConteneur id de l'élément qui contient la grille (ex. "talentList")
 */
function pageSizeSelonEcran(idConteneur) {
    var grille = $("#" + idConteneur).find(".k-grid").data("kendoGrid");
    if (!grille) { return; }

    var MIN_LIGNES = 5, MAX_LIGNES = 50;
    var HAUTEUR_PIED_DE_PAGE = 48;  // barre « Copyright » fixée en bas + marge
    var evenement = "resize.pageSizeSelonEcran_" + idConteneur;
    var minuterie = null;

    function lignesQuiTiennent() {
        var premiereLigne = grille.tbody.children("tr:visible").first();
        var zoneLignes = grille.content;
        if (premiereLigne.length === 0 || !zoneLignes || zoneLignes.length === 0) { return null; }
        var hauteurLigne = premiereLigne.outerHeight();
        if (!hauteurLigne) { return null; }

        var hautDesLignes = zoneLignes[0].getBoundingClientRect().top;
        var hauteurPager = grille.pager ? grille.pager.element.outerHeight(true) : 0;
        var barreHorizontale = zoneLignes[0].offsetHeight - zoneLignes[0].clientHeight;
        var disponible = window.innerHeight - hautDesLignes - hauteurPager - barreHorizontale - HAUTEUR_PIED_DE_PAGE;
        return Math.max(MIN_LIGNES, Math.min(MAX_LIGNES, Math.floor(disponible / hauteurLigne)));
    }

    // Dernier nombre de lignes réellement calculé pour cette liste et cette taille de fenêtre (navigateur local) :
    // réutilisé pour la première lecture de l'ouverture suivante, plus fiable qu'une mesure avant chargement.
    var cleMemoire = "pageSizeSelonEcran_" + idConteneur;
    function memoriser(nombre) {
        try {
            window.localStorage.setItem(cleMemoire, JSON.stringify({ h: window.innerHeight, l: window.innerWidth, n: nombre }));
        } catch (e) { /* stockage indisponible : sans conséquence */ }
    }
    function nombreMemorise() {
        try {
            var m = JSON.parse(window.localStorage.getItem(cleMemoire) || "null");
            if (m && m.h === window.innerHeight && m.l === window.innerWidth && m.n >= MIN_LIGNES && m.n <= MAX_LIGNES) {
                return m.n;
            }
        } catch (e) { /* stockage indisponible ou valeur illisible */ }
        return null;
    }

    // augmenter = false (premier affichage) : ne relit la page que si les lignes lues ne tiennent pas.
    // S'il reste de la place pour d'autres lignes, on garde la page telle quelle (une seule lecture à l'ouverture) ;
    // le nombre exact est mémorisé et servira dès l'ouverture suivante.
    function ajuster(augmenter) {
        var nombre = lignesQuiTiennent();
        if (nombre !== null) { memoriser(nombre); }
        if (nombre !== null && augmenter === false && nombre > grille.dataSource.pageSize()) { return; }
        if (nombre !== null && nombre !== grille.dataSource.pageSize()) {
            grille.dataSource.pageSize(nombre); // relit la page courante avec la nouvelle taille
        }
    }

    // Grille sans chargement automatique (autoBind: false) : calculer le nombre de lignes AVANT la première
    // lecture, avec une ligne témoin, pour n'appeler le serveur qu'une seule fois à l'ouverture de la liste.
    function premiereLecture() {
        var nombre = nombreMemorise();
        if (nombre !== null) {
            if (nombre !== grille.dataSource.pageSize()) { grille.dataSource.pageSize(nombre); } else { grille.dataSource.read(); }
            return;
        }
        var ligneTemoin = null;
        try {
            // Ligne témoin construite avec le vrai modèle de ligne de la grille (badges, montants…) et un élément vide
            var Modele = grille.dataSource.reader && grille.dataSource.reader.model;
            var elementVide = Modele ? new Modele() : new kendo.data.ObservableObject({});
            // Texte non vide dans les champs texte : un badge vide (.label:empty) serait masqué et la ligne trop basse
            var champs = (Modele && Modele.fields) || {};
            for (var nomChamp in champs) {
                if (champs.hasOwnProperty(nomChamp) && champs[nomChamp].type === "string" && !elementVide[nomChamp]) {
                    elementVide[nomChamp] = "X";
                }
            }
            ligneTemoin = $(grille.rowTemplate(elementVide));
        } catch (e) {
            ligneTemoin = null;
        }
        if (!ligneTemoin || ligneTemoin.length === 0) {
            var colonnes = Math.max(1, grille.thead ? grille.thead.find("th:visible").length : 1);
            var cellules = "";
            for (var i = 0; i < colonnes; i++) { cellules += "<td>&nbsp;</td>"; }
            ligneTemoin = $("<tr class='k-master-row'>" + cellules + "</tr>");
        }
        ligneTemoin.appendTo(grille.tbody);
        try { nombre = lignesQuiTiennent(); } finally { ligneTemoin.remove(); }
        // Estimation prudente (10 % de lignes en moins, au moins une) : les vraies lignes sont souvent un peu plus
        // hautes que la ligne témoin ; sans cette marge, la grille relirait la page avec moins de lignes juste après
        // l'affichage. Les lignes en trop sont seulement de la place vide, et l'ouverture suivante utilise le nombre exact.
        if (nombre !== null) { nombre = Math.max(MIN_LIGNES, Math.min(nombre - 1, Math.floor(nombre * 0.9))); }

        if (nombre !== null && nombre !== grille.dataSource.pageSize()) {
            grille.dataSource.pageSize(nombre); // lance la première lecture avec la bonne taille
        } else {
            grille.dataSource.read();
        }
    }

    // Recalcul dès que des lignes réelles sont affichées (hauteur exacte d'une ligne) : ne relit la page
    // que si le nombre calculé diffère de celui de la ligne témoin.
    grille.one("dataBound", function () { setTimeout(function () { ajuster(false); }, 0); });
    if (grille.options.autoBind === false && grille.dataSource.data().length === 0) {
        // Attendre la mise en page définitive (polices d'icônes des boutons et du pager, widgets des critères) :
        // mesurée trop tôt, la place disponible est surestimée et la grille relit la page une seconde fois.
        var lectureLancee = false;
        var lancerPremiereLecture = function () {
            if (lectureLancee) { return; }
            lectureLancee = true;
            window.requestAnimationFrame ? window.requestAnimationFrame(premiereLecture) : premiereLecture();
        };
        if (document.fonts && document.fonts.ready) {
            document.fonts.ready.then(lancerPremiereLecture, lancerPremiereLecture);
            setTimeout(lancerPremiereLecture, 1000); // sécurité si une police ne se charge pas
        } else {
            setTimeout(lancerPremiereLecture, 0);
        }
    } else if (grille.tbody.children("tr").length > 0) {
        ajuster();
    }

    $(window).off(evenement).on(evenement, function () {
        if ($("#" + idConteneur).length === 0) { $(window).off(evenement); return; }
        clearTimeout(minuterie);
        minuterie = setTimeout(ajuster, 250);
    });
}
