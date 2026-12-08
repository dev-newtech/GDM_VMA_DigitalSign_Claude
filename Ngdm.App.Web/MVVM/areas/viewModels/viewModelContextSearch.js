viewModelContextSearch = {

    ecranAppelant: function () {
        let tabContent = getCurentTabDiv();
        if (!tabContent)
            return "";
        if (tabContent.length == 0)
            return "";
        return tabContent.attr("id");
    },

    getGridName(gridName, listMode) {
        if (listMode.indexOf("Selector_") == 0 || listMode.indexOf("MvvmSelector_") == 0) {
            return kendo.format("{0}Popup", gridName);
        } else {
            return gridName;
        }
    },
    getDivContainer(searchContainerId, listMode) {
        if (listMode.indexOf("Selector_") == 0 || listMode.indexOf("MvvmSelector_") == 0) {
            // Comme on risque d'avoir la même grille 
            // que celle affichée en Flat en popup 
            // exemple : oeuvre de regoupement
            // on doit décpécifier avec le parent (k-window)
            return kendo.format("div.k-widget.k-window #{0}", searchContainerId);
        } else {
            return kendo.format("#{0}", searchContainerId);
        }
    },
    // binding MVVM du ctrl search de la liste des clauses
    bindViewModel_SearchCritereAffaire(listMode, dataItem) {
        let gridName = this.getGridName("GridAffaire", listMode);
        let divSearch = "divSearchCritereAffaire";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchBaseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },

    // binding MVVM du ctrl search de la liste des clauses
    bindViewModel_SearchCritereClause(listMode, dataItem) {
        let gridName = this.getGridName("GridClause", listMode);
        let divSearch = "divSearchCritereClause";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchClauseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },

    // binding MVVM du ctrl search de la liste des compteurs
    bindViewModel_SearchCritereCompteur(listMode, dataItem) {
        let useCase = listMode.replace("List", "");
        let gridName = kendo.format("Grid{0}", useCase);
        let divSearch = kendo.format("divSearchCritere_{0}", listMode);
        gridName = this.getGridName(gridName, listMode);
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchCompteurClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
    // binding MVVM du ctrl search de la liste des Talent
    bindViewModel_SearchCritereTalent(listMode, dataItem) {
        let gridName = this.getGridName("GridTalent", listMode);
        let divSearch = "divSearchCritereTalent";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchBaseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },

    // binding MVVM du ctrl search de la liste des Contractants
    bindViewModel_SearchCritereContractant(listMode, dataItem) {
        let gridName = this.getGridName("GridContractant", listMode);
        let divSearch = "divSearchCritereContractant";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchBaseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },

    // binding MVVM du ctrl search de la liste des Agents
    bindViewModel_SearchCritereAgent(listMode, dataItem) {
        let gridName = this.getGridName("GridAgent", listMode);
        let divSearch = "divSearchCritereAgent";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchBaseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },

    // binding MVVM du ctrl search de la liste des Oeuvre
    bindViewModel_SearchCritereOeuvre(listMode, dataItem) {
        let gridName = this.getGridName("GridOeuvre", listMode);
        let divSearch = "divSearchCritereOeuvre";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchBaseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
    // binding MVVM du ctrl search de la liste des Echeance
    bindViewModel_SearchCritereEcheance(listMode, dataItem) {
        let gridName = this.getGridName("GridEcheance", listMode);
        let divSearch = "divSearchCritereEcheance";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchEcheanceClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
    // binding MVVM du ctrl search de la liste des Planning
    bindViewModel_SearchCriterePlanning(listMode, dataItem) {
        let gridName = this.getGridName("GridPlanning", listMode);
        let divSearch = "divSearchCriterePlanning";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchBaseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
    // binding MVVM du ctrl search de la liste des encaissements commission
    bindViewModel_SearchCritereEncaComm(listMode, dataItem) {
        let gridName = this.getGridName("GridEncaComm", listMode);
        let divSearch = "divSearchCritereEncaComm";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchBaseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
    // binding MVVM du ctrl search de la liste des encaissements talent
    bindViewModel_SearchCritereEncaTalent(listMode, dataItem) {
        let gridName = this.getGridName("GridEncaTalent", listMode);
        let divSearch = "divSearchCritereEncaTalent";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchBaseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
    // binding MVVM du ctrl search de la liste des MvtFond
    bindViewModel_SearchCritereMvtFond(listMode, dataItem) {
        let gridName = this.getGridName("GridMvtFond", listMode);
        let divSearch = "divSearchCritereMvtFond";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchMvtFondClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
    bindViewModel_SearchCritereRemiseDeCheques(listMode, dataItem) {
        let gridName = this.getGridName("GridRemiseDeCheques", listMode);
        let divSearch = "divSearchCritereRemiseDeCheques";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchRemiseDeChequesClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
    // binding MVVM du ctrl search de la liste des clauses
    bindViewModel_SearchCritereModeleContrat(listMode, dataItem) {
        let gridName = this.getGridName("GridModeleContrat", listMode);
        let divSearch = "divSearchCritereModeleContrat";
        let searchContainer = $(this.getDivContainer(divSearch, listMode));
        let viewModelClass = viewModelSearchClauseClass.extend();
        this[listMode] = new viewModelClass(listMode, dataItem, gridName);
        kendo.bind(searchContainer, this[listMode]);
    },
}
