var viewModelDossierArchiveDecompte = null;
var viewModelDossierArchiveDecompteClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    typeClasseurListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListClasseur",
                dataType: "json"
            }
        }
    }),

    isBtnArchiveDecEnabled() {
        return (!this.IsNewDoss_Archive);
    },

    previewArchiveFolderDec() {
        //If Decompte = True Then
        //                 Set recCindoc = cCindoc.RecupListeArchiveDecompte(IdTalent, Rang, IDDocument, AffaireGdm)
        let appContext = ToGedAppContext("PREVIEW_FOLDER",this);
        ViewGedAction(appContext);
    },
    getJSON: function () {

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        return item; //return the copy to be serialized
    }

});