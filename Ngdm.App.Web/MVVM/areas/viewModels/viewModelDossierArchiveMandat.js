var viewModelDossierArchiveMandat = null;
var viewModelDossierArchiveMandatClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    formTitle: function () {
        return kendo.format("Dossier de {0} {1}", this.TALE_ARCH_PREN, this.TALE_ARCH_NOM);
    },
    isDossRangEnabled() {
        return (viewModelTalentArchive.TALE_ARCH_AUTO == "N" && this.IsNewDoss_Archive == true)
    },
    armoireListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListArmoire",
                dataType: "json"
            }
        }
    }),
    boiteMandatListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListBoiteMandat",
                dataType: "json"
            }
        }
    }),
    isRangement() {
        return this.get('isEditable') && this.get('DOSS_RANG_STAT') == "O"
    },
    isArchive() {
        return this.get('isEditable') && this.get('DOSS_RANG_STAT') == "N"
    },
    isTaleGDM() {
        return this.get('isEditable') && this.get('DOSS_AFFA_GDM') == "N"
    },
    isSelectorAffEnabled() {
        return this.get('isEditable') && this.get('DOSS_AFFA_GDM') == "O"
    },
    visualiserDossMandat() {
        //MCA && YTR : 16/01/2018: voir avec sst : 
        // exception si on utilise cette focntion car 
        // dés le binding il ya un probléme de formatage des dates 
        //let appCtx = ToGedAppContext('PREVIEW_FOLDER', this.getJSON())
        //let appCtx = {
        //    UseKendoWindow: false,
        //    ClientApp: 'GDM',
        //    OPER_CODE_GDM: currentUserProfile.UserLogin,
        //    OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
        //    TenantID: currentUserProfile.UserSocieteLoginId,
        //    UseCase: 'PREVIEW_FOLDER',
        //    dNomTal: this.TALE_ARCH_NOM,
        //    dPrenTal: this.TALE_ARCH_PREN,
        //    dIdTal: this.TALE_ARCH_ID,
        //    dRang: this.DOSS_RANG,
        //    dType: this.DOSS_TYPE,
        //};
         let appCtx = ToGedAppContext('PREVIEW_FOLDER', this)
        ViewGedAction(appCtx);
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#DossierArchiveMandatView")) {
            if (this.controleSaisie()) {
                this.save();
            }
        } 
    },
    controleSaisie() {
        if (this.DOSS_RANG_STAT == "O") {
            if (this.DOSS_RANG_ARMO == null) {
                showValidationError('L\'armoire est obligatoire');
                return false;
            }
            if (this.DOSS_RANG_DATE == null) {
                showValidationError('La date de rangement est obligatoire');
                return false;
            }
        } else {
            if (this.BOIT_CODE == null) {
                showValidationError('La boite est obligatoire');
                return false;
            }
            if (this.DOSS_ARCH_DATE == null) {
                showValidationError('La date d\'archivage est obligatoire');
                return false;
            }
        }
        return true
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        $.post({
            url: urlDossierArchiveSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("Talent Archive displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    self.set("isEditable", false);
                    //self.set("IsNewDoss_Archive", false);
                    DataSaved();
                }
            }
        });
    },
    modifierDossMandat() {
        this.set("isEditable", true)
    },
    supprimerDossMandat() {
        let self = this;
        setElemProgress("DossierArchiveMandatView", true);
        $.post({
            url: urlListeDocumentArchiveMandat,
            data: this.getJSON(),
            success: function (response) {
                setElemProgress("DossierArchiveMandatView", false);
                if (response.list.length == 0) {
                    showDialogYesNo("Voulez-vous supprimer le dossier sélectionné ?", self.supprimerDossArch_CallBack);
                }
                else {
                    generateWithModal("Suppression impossible des documents sont rattachés au dossier", 'error');
                }
            }
        });
    },
    supprimerDossArch_CallBack(userResponse) {
        if (userResponse == false) { // l'utilisateur a répondu par non, on sort
            return;
        }
        setElemProgress("DossierArchiveMandatView", true);
        $.post({
            url: urlDestroyDossArchive,
            data: viewModelDossierArchiveMandat.getJSON(),
            success: function (response) {
                setElemProgress("DossierArchiveMandatView", false);
                DataDeleted();
            }
        });
    },
    visualiserDocuments() {

    //        $("div#DocumentArchiveMandatDetail").fadeOut();
    //$("div#DocumentArchiveMandatList").fadeOut();
        //let appCtx = ToGedAppContext('PREVIEW_DOCUMENT', this.getJSON())
        //ViewGedAction(appContext);
        //JsParamsListRead_GDA_ListDocumentMandat
        $("div#DossierArchiveMandatView").fadeOut();
        $("div#DocumentArchiveMandatListDetail").fadeIn();
    },
    etiquetteMandat() {
        
        let currentItem = currentDataItem("GridDocumentArchiveMandat");
        if (currentItem == null)
            return;

    let reportName = "EditEtiquetteMandat";
    let reportAppCode = "ED_ETQ_MAN";
    let reportKendoTitle = "Index";

    let paramArray = [
            { paramName: "idTalentArchive", stiParam: "idTalentArchive", paramValue: currentItem.TALE_ARCH_ID },
            { paramName: "rangDossier", stiParam: "rangDossier", paramValue: currentItem.DOSS_RANG }];

    

    let objReportConfig = {
        reportName: reportName,
        reportKendoTitle: reportKendoTitle,
        reportFolder: "ReportCompta",
        reportAppCode: reportAppCode,
        reportParams: paramArray
    };

    fnGetCrystalReport(objReportConfig.reportFolder, objReportConfig.reportName, objReportConfig.reportAppCode, objReportConfig.reportKendoTitle, objReportConfig.reportParams)

    },
    gestionBtn() {
        return !(this.DOSS_ID == 0)
    },
    cancel: function () {
        fnBindDossierArchiveMandat(DossArchiveMandatRawDataItem)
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