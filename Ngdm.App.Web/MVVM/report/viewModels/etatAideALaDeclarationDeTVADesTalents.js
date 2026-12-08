bindReportEtatAideALaDeclarationDeTVADesTalentsViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramCodeTVA", stiParam: "CodeTVA", paramValue: this.paramCodeTVA },
                { paramName: "paramTalentDebut", stiParam: "DebutTalent", paramValue: this.paramTalentDebut },
                { paramName: "paramTalentFin", stiParam: "FinTalent", paramValue: this.paramTalentFin },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "A_D_TVA_T",
                reportKendoTitle: "Etat d'Aide à la Déclaration de TVA Commissions",
                reportName: 'EditAideDeclarationTVATalent',
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramCodeTVA: null,
        paramDateDebut: new Date((new Date()).getFullYear(), (new Date()).getMonth(), 01),
        paramDateFin: new Date((new Date()).getFullYear(), (new Date()).getMonth(), 01),
        paramTalentDebut: null,
        paramTalentFin: null,
        TVADataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiTalentBaseUrl + "/ListeTVATalent",
                    data: { colonneTri: 'TTVA_LIBE' },
                    dataType: "json"
                }
            }
        }),
        isInputValid() {
            // Validation de l'intervale de la date
            if (!this.paramDateDebut) {
                this.validationMessage = "Veuillez saisir une date de début";
                return false;
            }
            if (!this.paramDateFin) {
                this.validationMessage = "Veuillez saisir une date de fin";
                return false;
            }
            if (this.isDateValueInputValid() == false) {
                return false;
            }
            if (this.paramDateDebut.getFullYear() != this.paramDateFin.getFullYear()) {
                this.validationMessage = "Le début et la fin de la période doivent être sur la même année.";
                return false;
            }
            //validation de l'intervalle du talent 
            if (!this.paramTalentDebut) {
                this.set('paramTalentFin', null);
            }
            else if (!this.paramTalentFin) {
                this.validationMessage = "Veuillez saisir un intervalle de fin pour le talent";
                return false;
            }
            else if (this.paramTalentFin < this.paramTalentDebut) {
                this.validationMessage = "La borne de fin de l'intervalle du talent est forcément plus grande que la borne du début";
                this.set('paramTalentFin', null);
                this.set('paramTalentDebut', null);
                return false;
            }
            //add one Month to end date
            this.paramDateFin.setDate(01);
            this.paramDateFin.setMonth(this.paramDateFin.getMonth() + 1);
            //retvire one day from the end date
            this.paramDateFin.setDate(this.paramDateFin.getDate() - 1);
            //the start date
            this.set('paramDateDebut', new Date(this.paramDateDebut.getFullYear(), this.paramDateDebut.getMonth(), 01));
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportEtatAideALaDeclarationDeTVADesTalents");
}