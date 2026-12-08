bindReportListEcheancesFactureesImpayeesViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramStatut", stiParam: "Statut", paramValue: this.getStatutIntValue(this.paramStatut) },
                { paramName: "paramComptable", stiParam: "CodeComptable", paramValue: this.paramComptable },
                { paramName: "paramTypeEcheance", stiParam: "TypeEcheance", paramValue: this.paramTypeEcheance },
                { paramName: "paramContractantDebut", stiParam: "DebutContractant", paramValue: this.paramContractantDebut },
                { paramName: "paramContractantFin", stiParam: "FinContractant", paramValue: this.paramContractantFin },
                { paramName: "paramAffaireDebut", stiParam: "DebutAffaire", paramValue: this.paramAffaireDebut },
                { paramName: "paramAffaireFin", stiParam: "FinAffaire", paramValue: this.paramAffaireFin },
                { paramName: "paramOeuvreDebut", stiParam: "DebutOeuvre", paramValue: this.paramOeuvreDebut },
                { paramName: "paramOeuvreFin", stiParam: "FinOeuvre", paramValue: this.paramOeuvreFin },
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTalentDebut", stiParam: "DebutTalent", paramValue: this.paramTalentDebut },
                { paramName: "paramTalentFin", stiParam: "FinTalent", paramValue: this.paramTalentFin },
                { paramName: "paramAgentDebut", stiParam: "DebutAgent", paramValue: this.paramAgentDebut },
                { paramName: "paramAgentFin", stiParam: "FinAgent", paramValue: this.paramAgentFin },
                { paramName: "paramTriMajeur", stiParam: "TriMajeur", paramValue: this.getTriMajeur() },
                { paramName: "paramTotalisationsSeulement", stiParam: "Total", paramValue: this.boolToIntValue(this.paramTotalisationsSeulement) },
                { paramName: "paramEtatEcheance", stiParam: "Etat", paramValue: this.paramEtatEcheance },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "ECFACTIMP",
                reportKendoTitle: this.getReportKendoTitle(),
                reportParams: paramArray
            };
            objReportConfig.reportName = this.getReportName();
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramStatut: "COM_TAL",
        paramComptable: null,
        paramTypeEcheance: null,
        paramContractantDebut: null,
        paramContractantFin: null,
        paramAffaireDebut: null,
        paramAffaireFin: null,
        paramOeuvreDebut: null,
        paramOeuvreFin: null,
        paramTalentDebut: null,
        paramTalentFin: null,
        paramAgentDebut: null,
        paramAgentFin: null,
        paramEtatEcheance: 'Relançable',
        paramTri: "ECHE_CONT_AFFA_AGEN_TALE",
        comptableDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractantComptable",
                    dataType: "json"
                }
            }
        }),
        etatEcheanceDataSource: [
        { ItemCode: null, ItemLabel: 'Tout' },
        { ItemCode: 'Tout sauf Non Relançable', ItemLabel: 'Tout sauf Non Relançable' },
        { ItemCode: 'Relançable', ItemLabel: 'Relançable' },
        { ItemCode: 'Non Relançable', ItemLabel: 'Non Relançable' },
        { ItemCode: 'Douteux', ItemLabel: 'Douteux' },
        { ItemCode: 'Litige', ItemLabel: 'Litige' },
        ],
        typeEcheanceDataSource: [
        { ItemCode: 'MG et V%', ItemLabel: 'MG et V%' },
        { ItemCode: '%', ItemLabel: 'Pourcentage' }
        ],
        isButtonHistogrammeVisible() {
            return currentUserProfile.OperateurType == "HPR";
        },
        isDateEcheanceInterval() {
            this.resetDate();
            return this.get('typeDateEcheance').toUpperCase() == 'INTERVAL';
        },
        paramTriMajeurComptable: false,
        paramTotalisationsSeulement: false,
        paramTriMajeurTypeEcheance: false,
        paramTriMajeurAgent: false,

        getTriMajeur() {
            if (this.paramTriMajeurComptable) {
                return 1;
            }
            else if (this.paramTriMajeurTypeEcheance) {
                return 2;
            }
            else if (this.paramTriMajeurAgent) {
                return 3;
            }
            else {
                return 0;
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
        getStatutIntValue(Statut) {
            switch (Statut) {
                case 'COM_TAL':
                    return 0;
                case 'COM':
                    return 1;
                case 'TAL':
                    return 2;
            }
        },
        getReportName() {
            let statusIntValue = this.getStatutIntValue(this.paramStatut);
            if (this.paramTriMajeurComptable == false
                && this.paramTriMajeurTypeEcheance == false
                && this.paramTriMajeurAgent == false) {
                return kendo.format("EditEcheFactImpay{0}", statusIntValue + 1);
            }
            else if (this.paramTriMajeurComptable == true) {
                return kendo.format("EditEcheFactImpay{0}ParCompt", statusIntValue + 1);
            }
            else if (this.paramTriMajeurTypeEcheance == true) {
                return kendo.format("EditEcheFactImpay{0}ParTypeEche", statusIntValue + 1);
            }
            else if (this.paramTriMajeurAgent == true) {
                return kendo.format("EditEcheFactImpay{0}ParAgent", statusIntValue + 1);
            }
        },
        getReportKendoTitle() {
            switch (this.paramStatut) {
                case 'COM_TAL':
                    return 'Etat des Echéances facturées impayées - Commissions et rémunérations Talent';
                case 'COM':
                    return 'Etat des Echéances facturées impayées - Commissions';
                case 'TAL':
                    return 'Etat des Echéances facturées impayées - Rémunérations Talent';
            }
        },
        isInputValid() {
            // Validation de l'intervale du contractant
            if ((this.paramContractantDebut && !this.paramContractantFin)
                || (!this.paramContractantDebut && this.paramContractantFin)) {
                this.validationMessage = "Veuillez saisir un intervalle pour le contractant";
                return false;
            }
            else if (this.paramContractantFin < this.paramContractantDebut) {
                this.validationMessage = "La borne de fin de l'intervalle du contractant est forcément plus grande que la borne du début";
                this.set('paramContractantFin', null);
                this.set('paramContractantDebut', null);
                return false;
            }

            // Validation de l'intervale de l'affaire
            if ((this.paramAffaireDebut && !this.paramAffaireFin)
                || (!this.paramAffaireDebut && this.paramAffaireFin)) {
                this.validationMessage = "Veuillez saisir un intervalle pour l'affaire";
                return false;
            }
            else if (this.paramAffaireFin < this.paramAffaireDebut) {
                this.validationMessage = "La borne de fin de l'intervalle de l'affaire est forcément plus grande que la borne du début";
                this.set('paramAffaireFin', null);
                this.set('paramAffaireDebut', null);
                return false;
            }
            // Validation de l'intervale de l'oeuvre
            if ((this.paramOeuvreDebut && !this.paramOeuvreFin)
                || (!this.paramOeuvreDebut && this.paramOeuvreFin)) {
                this.validationMessage = "Veuillez saisir un intervalle pour l'oeuvre";
                return false;
            }
            else if (this.paramOeuvreFin < this.paramOeuvreDebut) {
                this.validationMessage = "La borne de fin de l'intervalle de l'œuvre est forcément plus grande que la borne du début";
                this.set('paramOeuvreFin', null);
                this.set('paramOeuvreDebut', null);
                return false;
            }
            // Validation de l'intervale de la date d'échéance
            if (this.isDateValueInputValid() == false) {
                return false;
            }

            // Validation de l'intervale du talent
            if ((this.paramTalentFin && !this.paramTalentDebut)
                || (!this.paramTalentFin && this.paramTalentDebut)) {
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
            if ((this.paramAgentFin && !this.paramAgentDebut)
                || (!this.paramAgentFin && this.paramAgentDebut)
            ) {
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
        },
        displayCrystalReport(e) {
            this.processReportCrystal(e);
        },
        exportExcel(e) {
            this.processReportCrystal(e, "Excel");
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListEcheancesFactureesImpayees");
}



