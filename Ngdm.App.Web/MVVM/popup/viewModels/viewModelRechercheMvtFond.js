var viewModelRechercheMvtFond = {};
var viewModelRechercheMvtFondClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    //initialisation des valeur
    CritereEtat:'T',
    CritereDateStart:null,
    CritereDateEnd: null,
    //CritereDateEnd: date(),
    valider: function ()
    {
        if (NeoValidate("div#panelRechercheMvtFond")) {
            var fieldArray = new Array("MVTF_DATE_OPER", "MVTF_DATE_OPER");

            var fieldvalueArray = null;
            var fieldoperation = null;
            // SST 15/05/2018
            // http://nbconseil-helpdesk.com/cockpit/tickets/edit/432
            // pour les toutes recherches par période exemple dans les mouvements de fond lorsqu'on n'introduit 
            // pas la date fin il faut prendre en considération la date du jour comme date fin
            if (viewModelRechercheMvtFond.get("CritereDateEnd")) {
                fieldvalueArray = new Array(viewModelRechercheMvtFond.get("CritereDateStart"), viewModelRechercheMvtFond.get("CritereDateEnd"));
                fieldoperation = new Array("ge", "le");
            } else {
                fieldvalueArray = new Array(viewModelRechercheMvtFond.get("CritereDateStart"));
                fieldoperation = new Array("ge");
            }

        if (viewModelRechercheMvtFond.get("CritereEtat") != "T") {
            fieldArray.push("MVTF_ETAT_CPTA");
            fieldvalueArray.push(viewModelRechercheMvtFond.get("CritereEtat"));
            fieldoperation.push("eq");
        }
        GridSetFilters("GridMvtFond", fieldArray, fieldvalueArray, fieldoperation);

        navigationContext.closeKendoWindow();
        } else {
            // Afficher les erreurs de validation standard
            showPopupValidationErrors(validator._errors);
        }
        
    },
    close: function () {
        navigationContext.closeKendoWindow();
    }
});

