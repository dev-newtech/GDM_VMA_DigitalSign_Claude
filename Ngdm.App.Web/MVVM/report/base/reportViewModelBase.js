// L'instance d'objet sur laquelle sont bindées les popup de paramétrage d'édition
var bindingReportViewModelObject = {};

/// SST, SDA et AFA 05/06/2017
/// bindReportToViewModel est responsable de binder 
/// le viewModel sur la vue des popup des rapport
// Binding MVVM Kendo [HTML Container]  <----->   [ViewModel]
bindReportToViewModel = function (reportDefintion, viewModel, viewId) {
    // extend la classe viewModel prédéfinie avec l'interface reportDefinition
    var bindingViewModelClass = viewModelReportBaseClass.extend(reportDefintion);
    bindingReportViewModelObject = new bindingViewModelClass(viewModel);

    // SST 09/06/2017  :  Activer au besoin 
    bindingReportViewModelObject.bind("change", function (e) {
        this.onChange()

    });
    // bind panel datail to viewModel
    kendo.bind($(kendo.format("div#{0}", viewId)), bindingReportViewModelObject);
}





// Classe de base pour bindingReportViewModelObject
var viewModelReportBaseClass = kendo.data.ObservableObject.extend({
    init: function (reportDefinition) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, reportDefinition));
    },
    getReportConfig: function () {
        // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
        let paramArray = [
            { paramName: "param1", paramValue: "paramValue1" },
            //....
            { paramName: "paramn", paramValue: "paramValuen" },
        ];
        let objReportConfig = {
            // Définition des membres de base
            reportName: "REPORT_NAME",
            reportParams: paramArray
        };
        return objReportConfig;
    },
    paramDateDebut: null,
    paramDateFin: null,
    paramDateDebutCompte: null,
    paramDateFinCompte: null,
    paramDateDebutDroit: '',
    paramDateFinDroit: null,
    CONT_ID: "",
    CONT_NOM: "",
    TALE_ID: "",
    TALE_NOM: "",
    OEUV_ID: "",
    OEUV_TITR: "",
    AFFA_ID: "",
    AFFA_LIBE: "",
    isDateValueInputValid: function () {
        if (this.paramDateDebut && !kendo.parseDate(this.paramDateDebut)) {
            this.validationMessage = "Date de début invalide";
            return false;
        }

        if (this.paramDateDebut && !this.paramDateFin) {
            this.validationMessage = "Veuillez saisir une date de fin";
            return false;
        }

        if (this.paramDateFin && !this.paramDateDebut) {
            this.validationMessage = "Veuillez saisir une date de début";
            return false;
        }

        if (this.paramDateFin && !kendo.parseDate(this.paramDateFin)) {
            this.validationMessage = "Date de fin invalide";
            return false;
        }
        if (this.paramDateDebut && this.paramDateFin) {
            if (kendo.parseDate(this.paramDateDebut) > kendo.parseDate(this.paramDateFin)) {
                this.validationMessage = "La date de début doit être antérieure à la date de fin";
                return false;
            }
        }

        return true;
    },
    isInputValid: function () {

        return true;
    },
    selectAffaire: function (dataMember, dataText) {
        /*
  viewModel, urlList, listMode, popupTitle,
popupWidth, popupHeight, selectionDisabled,
showSelectionText, dataItemSelector_Bindings           
        */
        if (!dataMember) {
            dataMember = "AFFA_ID",
            dataText = "AFFA_LIBE"
        }
        MvvmListSelector_Picker(
              this
            , urlAffaireList
            , "MvvmSelector_Affaire"
            , "Affaire : Sélection",
            "1150px",
            "600px",
            false,
            true,
            {
                DataMember: dataMember,
                DataText: dataText,
                DataSelectionMember: "AFFA_ID",
                DataSelectionText: "AFFA_LIBE"
            });
    },
    selectTalent: function () {
        /*
  viewModel, urlList, listMode, popupTitle,
popupWidth, popupHeight, selectionDisabled,
showSelectionText, dataItemSelector_Bindings           
        */
        MvvmListSelector_Picker(
              this
            , urlTalentListe
            , "MvvmSelector_Talent"
            , "Talent : Sélection",
            "1150px",
            "600px",
            false,
            true,
            {
                DataMember: "TALE_ID",
                DataText: "TALE_NOM",
                DataSelectionMember: "TALE_ID",
                DataSelectionText: "TalentFullName"
            });
    },
    selectOeuvre: function () {
        /*
  viewModel, urlList, listMode, popupTitle,
popupWidth, popupHeight, selectionDisabled,
showSelectionText, dataItemSelector_Bindings           
        */
        MvvmListSelector_Picker(
              this
            , urlOeuvreListe
            , "MvvmSelector_Oeuvre"
            , "Oeuvres : Sélection",
            "1150px",
            "600px",
            false,
            true,
            {
                DataMember: "OEUV_ID",
                DataText: "OEUV_TITR",
                DataSelectionMember: "OEUV_ID",
                DataSelectionText: "OEUV_TITR"
            });
    },
    selectContractant: function () {
        /*
  viewModel, urlList, listMode, popupTitle,
popupWidth, popupHeight, selectionDisabled,
showSelectionText, dataItemSelector_Bindings           
        */
        MvvmListSelector_Picker(
              this
            , urlContractantListe
            , "MvvmSelector_Contractant"
            , "Contractants : Sélection",
            "1150px",
            "600px",
            false,
            true,
            {
                DataMember: "CONT_ID",
                DataText: "CONT_NOM",
                DataSelectionMember: "CONT_ID",
                DataSelectionText: "CONT_NOM"
            });
    },

    paramIdContractant() {
        if (this.CONT_ID != "") {
            return this.CONT_ID;
        } else {
            return "0";
        }
    },
    paramContractantName() {
        if (this.CONT_ID != "") {
            return this.CONT_NOM;
        } else {
            return "";
        }
    },
    paramIdTalent: function () {
        if (this.TALE_ID != "") {
            return this.TALE_ID;
        } else {
            return "0";
        }
    },
    paramTalentName: function () {
        if (this.TALE_ID != "") {
            return this.TALE_NOM;
        } else {
            return "";
        }
    },
    paramIdOeuvre: function () {
        if (this.OEUV_ID != "") {
            return this.OEUV_ID;
        } else {
            return "0";
        }
    },
    paramOeuvreTitre: function () {
        if (this.OEUV_ID != "") {
            return this.OEUV_TITR;
        } else {
            return "0";
        }
    },

    onChange() {
        console.log("current values : ", bindingReportViewModelObject);
    },
    validationMessage: '',
    annulerReport: function () {
        navigationContext.closeKendoWindow();
    },
    processReport: function () {

        if (this.isDateValueInputValid() == false) {
            generateWithModal(this.validationMessage, 'error');
            return;
        }

        if (this.isInputValid() == false) {
            generateWithModal(this.validationMessage, 'error');
            return;
        }

        // Ouverture de la fenêtre dans un nouvel onglet du navigateur 
        window.open("about:blank", "editionWindow");

        // Post fixer ReportGeneral
        let reportConfig = this.getReportConfig();

        // Récupérer les params du viewModel
        let reportConfigItem = JSON.stringify(reportConfig);

        //Alimenter le chamsp hidden
        $("#frmPostReportParam  input#reportParam").val(reportConfigItem);

        $("#frmPostReportParam")[0].target = "editionWindow";
        $("#frmPostReportParam")[0].method = "POST";
        $("#frmPostReportParam")[0].action = urlReportBaseViewGeneral;
        $("#frmPostReportParam")[0].submit();
    },

    closeDialog() {
        // Fermer la boîte de dialogue
        navigationContext.closeKendoWindow();
    }

    , processReportCrystal: function (e,exportFormat) {

        if (this.isDateValueInputValid() == false) {
            generateWithModal(this.validationMessage, 'error');
            return;
        }

        if (this.isInputValid() == false) {
            generateWithModal(this.validationMessage, 'error');
            return;
        }

        // Post fixer ReportGeneral
        let reportConfig = this.getReportConfig();

        // AFA & SST : 19/01/2018
        // Si l'appelant a demandé l'export (par exemple Excel)
        // on n'ouvre pas de fenêtre
        let targetFrame = null;
        if (!exportFormat) {
            // Ouverture de la fenêtre dans un nouvel onglet du navigateur 
            targetFrame = "editionWindowCrystal";
            window.open("about:blank", targetFrame);
        } else {
            reportConfig.reportExportFormat = exportFormat;
            // frame cachée
            targetFrame = "fraDownload";
        }

        // Récupérer les params du viewModel
        let reportConfigItem = JSON.stringify(reportConfig)

        //Alimenter le chamsp hidden
        $("#frmPostReportParam  input#reportParam").val(reportConfigItem);
        $("#frmPostReportParam")[0].target = targetFrame;
        $("#frmPostReportParam")[0].method = "POST";
        $("#frmPostReportParam")[0].action = urlReportCrystalRender;
        $("#frmPostReportParam")[0].submit();
    },

    //AFA 21/11/2017
    ///affiche directement les editions et SANS REMPLIR LA TABLE TAMPON
    displayReportCrystal(reportConfigItem, windowTitle) {
        //AFA 21/11/2017
        fnDisplayReportCrystal( reportConfigItem, windowTitle);
    },

    closeDialog() {
        // Fermer la boîte de dialogue
        navigationContext.closeKendoWindow();
    }
});


function openAsyncReport(idAffaire, windowName, reportName, appCode, timeOffset) {

    let fn = () => bindingReportViewModelObject.loadReport(idAffaire, windowName, reportName, appCode);
    window.setTimeout(fn, timeOffset);
    console.log("exec bindingReportViewModelObject, offset " + timeOffset);
}
