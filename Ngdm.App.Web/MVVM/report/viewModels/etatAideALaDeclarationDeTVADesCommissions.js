bindReportEtatAideALaDeclarationDeTVADesCommissionsViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramCodeTVA", stiParam: "CodeTVA", paramValue: this.paramCodeTVA },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "A_D_TVA_C",
                reportKendoTitle: "Etat d'Aide à la Déclaration de TVA Commissions",
                reportName: 'EditAideDeclarationTVACommissions',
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
        TVADataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiServiceBaseUrl + "/GetListTVA",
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
            //add one Month to end date
            this.paramDateFin.setDate(01);
            this.paramDateFin.setMonth(this.paramDateFin.getMonth()+1);
            //retvire one day from the end date
            this.paramDateFin.setDate(this.paramDateFin.getDate() - 1);
            //the start date
            this.set('paramDateDebut',new Date(this.paramDateDebut.getFullYear(), this.paramDateDebut.getMonth(), 01));
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportEtatAideALaDeclarationDeTVADesCommissions");
}