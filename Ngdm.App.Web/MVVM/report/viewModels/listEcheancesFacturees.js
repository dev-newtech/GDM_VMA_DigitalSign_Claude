bindReportListEcheancesFactureesViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramComptable", stiParam: "CodeComptable", paramValue: this.paramComptable },
                { paramName: "paramTypeEcheance", stiParam: "TypeEcheance", paramValue: this.paramTypeEcheance },
                { paramName: "paramContractantDebut", stiParam: "DebutContractant", paramValue: this.paramContractantDebut },
                { paramName: "paramContractantFin", stiParam: "FinContractant", paramValue: this.paramContractantFin },
                { paramName: "paramAffaireDebut", stiParam: "DebutAffaire", paramValue: this.paramAffaireDebut },
                { paramName: "paramAffaireFin", stiParam: "FinAffaire", paramValue: this.paramAffaireFin },
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTalentDebut", stiParam: "DebutTalent", paramValue: this.paramTalentDebut },
                { paramName: "paramTalentFin", stiParam: "FinTalent", paramValue: this.paramTalentFin },
                { paramName: "paramAgentDebut", stiParam: "DebutAgent", paramValue: this.paramAgentDebut },
                { paramName: "paramAgentFin", stiParam: "FinAgent", paramValue: this.paramAgentFin },
                { paramName: "paramTri", stiParam: "tri", paramValue: this.getTriIntValue(this.paramTri) },
                { paramName: "paramTriMajeurComptable", stiParam: "TriComptable", paramValue: this.boolToIntValue(this.paramTriMajeurComptable) },
                { paramName: "paramTotalisationsSeulement", stiParam: "Total", paramValue: this.boolToIntValue(this.paramTotalisationsSeulement) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "ECHE_FACT",
                reportKendoTitle: "Etat des Echéances Facturées",
                reportParams: paramArray
            };
            objReportConfig.reportName = kendo.format("EditEcheFacture{0}", this.getTriIntValue(this.paramTri) + 1);
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {

        paramComptable: null,
        paramTypeEcheance: null,
        paramContractantDebut: null,
        paramContractantFin: null,
        paramAffaireDebut: null,
        paramAffaireFin: null,
        paramTalentDebut: null,
        paramTalentFin: null,
        paramAgentDebut: null,
        paramAgentFin: null,
        paramTri: "ECHE_CONT_AFFA_AGEN_TALE",
        comptableDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractantComptable",
                    dataType: "json"
                }
            }
        }),
        typeEcheanceDataSource: [
        { ItemCode: null, ItemLabel: 'Tout' },
        { ItemCode: 'MG et V%', ItemLabel: 'MG et V%' },
        { ItemCode: '%', ItemLabel: '%' }
        ],
        isDateEcheanceInterval() {
            this.resetDate();
            return this.get('typeDateEcheance').toUpperCase() == 'INTERVAL';
        },
        paramTriMajeurComptable: false,
        paramTotalisationsSeulement: false,

        getTriIntValue(paramTri) {
            switch (paramTri.toUpperCase()) {
                case 'ECHE_CONT_AFFA_AGEN_TALE':
                    return 0;
                case 'AFFA_TALE_ECHE_CONT_AGEN':
                    return 1;
                case 'CONT_AFFA_ECHE_TALE_AGEN':
                    return 2;
                case 'AGEN_TALE_AFFA_ECHE_CONT':
                    return 3;
            }
        },
        boolToIntValue(TriMajeurComptable) {
            switch (TriMajeurComptable) {
                case false:
                    return 0;
                case true:
                    return 1;
            }
        },
        isInputValid() {
            // Validation de l'intervale du contractant
            if (!this.paramContractantDebut) {
                this.set('paramContractantFin', null);
            }
            else if (!this.paramContractantFin) {
                this.validationMessage = "Veuillez saisir un intervalle de fin pour le contractant";
                return false;
            }
            else if (this.paramContractantFin < this.paramContractantDebut) {
                this.validationMessage = "La borne de fin de l'intervalle du contractant est forcément plus grande que la borne du début";
                this.set('paramContractantFin', null);
                this.set('paramContractantDebut', null);
                return false;
            }

            // Validation de l'intervale de l'affaire
            if (!this.paramAffaireDebut) {
                this.set('paramAffaireFin', null);
            }
            else if (!this.paramAffaireFin) {
                this.validationMessage = "Veuillez saisir un intervalle de fin pour l'affaire";
                return false;
            }
            else if (this.paramAffaireFin < this.paramAffaireDebut) {
                this.validationMessage = "La borne de fin de l'intervalle de l'affaire est forcément plus grande que la borne du début";
                this.set('paramAffaireFin', null);
                this.set('paramAffaireDebut', null);
                return false;
            }

            // Validation de l'intervale de la date d'échéance
            if (this.isDateValueInputValid() == false) {
                return false;
            }

            // Validation de l'intervale du talent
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

            // Validation de l'intervale du agent
            if (!this.paramAgentDebut) {
                this.set('paramAgentFin', null);
            }
            else if (!this.paramAgentFin) {
                this.validationMessage = "Veuillez saisir un intervalle de fin pour l'agent";
                return false;
            }
            else if (this.paramAgentFin < this.paramAgentDebut) {
                this.validationMessage = "La borne de fin de l'intervalle de l'agent est forcément plus grande que la borne du début";
                this.set('paramAgentFin', null);
                this.set('paramAgentDebut', null);
                return false;
            }

            return true;
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListEcheancesFacturees");
}



