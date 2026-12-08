var viewModelSearchBaseClass = kendo.data.ObservableObject.extend({
    init: function (listMode, rawDataItem, gridName) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.gridName = gridName;
        this.listMode = listMode;
    },
    gridName: "",
    listMode: "",
    refreshData: function () {
        RefreshGrid(this.gridName);
    },
    filtrerAffaire: function () {
        viewModelRechercheAffaire = null;
        let urlPopup = urlMvvmViewsPopupBaseUrl + "/rechercheAffaire.html";
        navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupRechercheAffaire',
            viewModelRechercheAffaire, 'Recherche Affaire', 400, 230);
    }
});

var viewModelSearchClauseClass = kendo.data.ObservableObject.extend({
    init: function (listMode, rawDataItem, gridName) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.gridName = gridName;
        this.listMode = listMode;
    },
    gridName: "",
    listMode: "",
    refreshData: function () {
        RefreshGrid(this.gridName);
    },
    changeCompteurType: function () {
        // Systématiquement quand on va remplir de nouveau 
        // la combobox (suite au changement du type), il faut mettre 
        // le sous-type à null
        this.set("CritereSousType", null);
        this.refreshData();
    },
    sousTypeDataSource: function () {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSousTypeCompteurByType",
                    dataType: "json",
                    data: { typeCompteur: this.get("CritereType") }
                }
            }
        });
    }
});

var viewModelSearchCompteurClass = kendo.data.ObservableObject.extend({
    init: function (listMode, rawDataItem, gridName) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.gridName = gridName;
        this.listMode = listMode;
    },
    gridName: "",
    listMode: "",
    refreshData: function () {
        RefreshGrid(this.gridName);
    },
    isCritereVisible() {
        return this.listMode != "MvvmSelector_ListCompteurClause";
    },
    changeCompteurType: function () {
        // Systématiquement quand on va remplir de nouveau 
        // la combobox (suite au changement du type), il faut mettre 
        // le sous-type à null
        this.set("CritereSousType", null);
        this.refreshData();
    },
    sousTypeDataSource: function () {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSousTypeCompteurByType",
                    dataType: "json",
                    data: { typeCompteur: this.get("CritereType") }
                }
            }
        });
    }
});

var viewModelSearchEcheanceClass = kendo.data.ObservableObject.extend({
    init: function (listMode, rawDataItem, gridName) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.gridName = gridName;
        this.listMode = listMode;
    },
    gridName: "",
    listMode: "",
    refreshData: function () {
        RefreshGrid(this.gridName);
    },
    changeCritereMois: function () {
        // Systématiquement quand le critere Mois est renseigné, on vide Trimestre
        this.set("CritereTrimestre", null);
        this.refreshData();
    },
    changeCritereTrimestre: function () {
        // Systématiquement quand le critere Trimestre est renseigné, on vide Mois
        this.set("CritereMois", null);
        this.refreshData();
    }
});

var viewModelSearchMvtFondClass = kendo.data.ObservableObject.extend({
    init: function (listMode, rawDataItem, gridName) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.gridName = gridName;
        this.listMode = listMode;
    },
    gridName: "",
    listMode: "",
    refreshData: function () {
        RefreshGrid(this.gridName);
    },
    filreDataSource() {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListFiltreByType",
                    dataType: "json",
                    data: { typeMvtFond: this.get("CritereType") }
                }
            }
        });
    },
    selectCritereFiltre: function (e) {
        let gridName = e.sender.element.attr('id');
        if (gridName != "CritereFiltre_MvtFond_MvvmSelector_MvtFondCHA")
            $("div#MvtFondDetail").fadeOut();
        if (e.dataItem.ItemCode == 'Période') {
            // MCA : reste du VMRecherche : ne pas garger le meme recherche
            // dans la tentative suivante du recherche sur la période
            viewModelRechercheMvtFond = null;
            let urlPopup = urlMvvmViewsPopupBaseUrl + "/rechercheMvtFond.html";
            navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupRechercheMvtFond',
                viewModelRechercheMvtFond, 'Recherche', 400, 230);
        }
        else {
            //MCA : 09/01/2017 : supprimer le filtre aprés la recherche avec la période 
            //Critère reste caché
            //Le scénario est le suivant : 
            //    -	On décide de travailler sur les virements donc Sélectionner « VIR »
            //    -	Sélectionner sur la période 

            if (getKendoGrid("GridMvtFond").dataSource.filter()) {
                var currentFilters = getKendoGrid("GridMvtFond").dataSource.filter().filters[0];
                if (currentFilters.field == "MVTF_DATE_OPER") {
                    //getKendoGrid("GridMvtFond").dataSource.filter({
                    //})
                    //YTR 08/08/2018:supprimer le filtre sans refraichir la grid  
                    GridResetFilter("GridMvtFond");
                    $('a.k-grid-filter').removeClass('k-state-active')
                }
            }
            //  var currentFilters2 = getKendoGrid("GridMvtFond").dataSource.filter().filters[1];
            //  if (currentFilters2.field == "MVTF_DATE_OPER") {
            //      getKendoGrid("GridMvtFond").dataSource.filter({
            //      })
            //      $('a.k-grid-filter').removeClass('k-state-active')
            //  }
            this.set("CritereFiltre", e.dataItem.ItemCode)
            this.refreshData();
        }
    },
    changeCritereType: function () {
        this.set("CritereFiltre", "Standard");
        $("div#MvtFondDetail").fadeOut();
        this.refreshData();
    },

});


var viewModelSearchRemiseDeChequesClass = kendo.data.ObservableObject.extend({
    init: function (listMode, rawDataItem, gridName) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.gridName = gridName;
        this.listMode = listMode;
    },
    gridName: "",
    listMode: "",
    refreshData: function () {
        RefreshGrid(this.gridName);
    },
    changeCritereMois: function () {
        this.refreshData();
    }

});


var viewModelSearchClauseClass = kendo.data.ObservableObject.extend({
    init: function (listMode, rawDataItem, gridName) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
        this.gridName = gridName;
        this.listMode = listMode;
    },
    gridName: "",
    listMode: "",
    refreshData: function () {
        RefreshGrid(this.gridName);
    },
    //changeCritereMois: function () {
    //    this.refreshData();
    //},

});