bindReportAffaTermineNonValideViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "DateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "DateFin", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "SansAucuneEcheance", paramValue: this.paramSansEch },
                { paramName: "SansEcheanceDepuis", paramValue: this.paramSansEchDepuis },
                { paramName: "SansSaisieOperateurDepuis", paramValue: this.paramSansSaisieOp },
                { paramName: "DateSansEcheanceDepuis", paramValue: this.paramDateSansSaisieOpDepuis },
                { paramName: "TalentDCDToutesAffaires", paramValue: this.paramAffaTaleDecede && this.paramAffaCriteria == "AffaTous" },
                { paramName: "TalentDCDSansEcheances", paramValue: this.paramAffaTaleDecede && this.paramAffaCriteria == "AffaSansEch" },
                { paramName: "TalentDCDEcheanceNonFacturees", paramValue: this.paramAffaTaleDecede && this.paramAffaCriteria == "AffaEchNonFact"},
                { paramName: "Tri", paramValue: this.paramSansEch }
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "ListAffairesValideesNonTerminees",
                reportKendoTitle: "Liste des affaires validées non terminées",
                reportParams: paramArray
            };
            return objReportConfig;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramSansEch: false,
        paramSansEchDepuis: false,
        paramDateSansEchDepuis: null,
        paramSansSaisieOp: false,
        paramDateSansSaisieOpDepuis: null,
        paramAffaTaleDecede:false,
        paramAffaCriteria: 'AffaTous',
        paramTriAgent: false,
        paramTriComptable: false,
        paramTriTalentDecede:false,

        isTalDcdDisabled() {
           
            if (this.get('paramSansEch') || this.get('paramSansEchDepuis')) {
                return true
            }
           
            return false;
           
        },
        isAucuneEchDisabled() {
            if (this.get('paramSansEchDepuis') || this.get('paramAffaTaleDecede')) {
                return true
            }

            return false;
        },
        isSansEchDepuisDisabled() {
            if (this.get('paramSansEch') || this.get('paramAffaTaleDecede')) {
                return true
            }

            return false;
        },

        getTriParam() {
            if (this.get('paramTriAgent') == true)
                return "MAJAGENT"
            else if (this.get('paramTriComptable') == true)
                return "MAJCOMP"
            else if (this.get('paramTriTalentDecede') == true)
                return "MAJTALE";
            return "";
        },
        changed() {
            this.set('paramSansSaisieOp', false);
        },
        isDateEcheanceInputValid: function () {
           
            if (this.paramDateSansEchDepuis && kendo.parseDate(this.paramDateSansEchDepuis)) {
                if (kendo.parseDate(this.paramDateSansEchDepuis) > kendo.parseDate(new Date())) {
                    this.validationMessage = "La date d'échéance doit être antérieure à la date du jour";
                return false;
                }
                else {
                    return true;
                }
        }
          
        },
        isDateSaisieInputValid() {
            if (this.paramDateSansSaisieOpDepuis && kendo.parseDate(this.paramDateSansSaisieOpDepuis)) {
                if (kendo.parseDate(this.paramDateSansSaisieOpDepuis) > kendo.parseDate(new Date())) {
                    this.validationMessage = "La date de saisie doit être antérieure à la date du jour";
                    return false;
                }
                else {
                    return true;
                }
            }
        },
     isInputValid: function () {

         if (this.isDateEcheanceInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return false;
            }
            if (this.isDateSaisieInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return false;
            }

            return true;
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportAffaTermineNonValide");

}

