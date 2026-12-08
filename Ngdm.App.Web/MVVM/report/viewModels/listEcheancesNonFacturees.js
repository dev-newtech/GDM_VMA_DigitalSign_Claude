bindReportListEcheancesNonFactureesViewModel = function () {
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
                { paramName: "paramDateDebut", stiParam: "DebutDate", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "FinDate", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTalentDebut", stiParam: "DebutTalent", paramValue: this.paramTalentDebut },
                { paramName: "paramTalentFin", stiParam: "FinTalent", paramValue: this.paramTalentFin },
                { paramName: "paramAgentDebut", stiParam: "DebutAgent", paramValue: this.paramAgentDebut },
                { paramName: "paramAgentFin", stiParam: "FinAgent", paramValue: this.paramAgentFin },
                { paramName: "paramTriMajeurComptable", stiParam: "TriMajeurComptable", paramValue: this.boolToIntValue(this.paramTriMajeurComptable) },
                { paramName: "paramTri", stiParam: "Tri", paramValue: this.getTriIntValue(this.paramTri) },
                { paramName: "paramTotalisationsSeulement", stiParam: "Total", paramValue: this.boolToIntValue(this.paramTotalisationsSeulement) },
                { paramName: "paramEtatEcheance", stiParam: "Etat", paramValue: this.paramEtatEcheance },
                { paramName: "paramCategorieOeuvre", stiParam: "CategorieOeuvre", paramValue: this.paramCategorieOeuvre },
                { paramName: "paramTypeRemuneration", stiParam: "TypeRemuneration", paramValue: this.paramTypeRemuneration },
                { paramName: "paramExclusionSACD", stiParam: "ExclusionSACD", paramValue: this.boolToIntValue(this.paramExclusionSACD) },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "EDIT_ECHE",
                reportKendoTitle: "Etat des Echéances non facturées",
                reportParams: paramArray
            };
            objReportConfig.reportName = this.getReportName();
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTriMajeurComptable: false,
        paramTotalisationsSeulement: false,
        paramExclusionSACD: false,
        paramStatut: "CERTAINES",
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
        paramCategorieOeuvre: null,
        paramTypeRemuneration: null,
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
        categorieOeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCategorieOeuvre",
                    dataType: "json"
                }
            }
        }),
        typeRemunerationDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeRemuneration",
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
        { ItemCode: null, ItemLabel: 'Tout' },
        { ItemCode: 'MG et V%', ItemLabel: 'MG et V%' },
        { ItemCode: '%', ItemLabel: '%' }
        ],
        isExportEnabled() {
            if (this.get('paramStatut') == 'COM') {
                return true;
            }
            else {
                this.set('paramExport', false);
                return false;
            }
        },
        isButtonHistogrammeVisible() {
            return currentUserProfile.OperateurType == "HPR";
        },
        isDateEcheanceInterval() {
            this.resetDate();
            return this.get('typeDateEcheance').toUpperCase() == 'INTERVAL';
        },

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
                case 'CERTAINES':
                    return 0;
                case 'INCERTAINES':
                    return 1;
                case 'TOUTES':
                    return 2;
            }
        },
        getReportName() {
            let triIntValue = this.getTriIntValue(this.paramTri);
            return kendo.format("EditEcheNonFactTri{0}", triIntValue + 1);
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
                this.validationMessage = "Veuillez saisir un intervalle pour le contractant";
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
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListEcheancesNonFacturees");
}



