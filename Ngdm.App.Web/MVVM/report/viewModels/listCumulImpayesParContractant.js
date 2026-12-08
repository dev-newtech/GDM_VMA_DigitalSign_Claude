bindReportListCumulImpayesParContractantViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "debutDate", paramValue: getJsonDate(this.paramDateDebutInterval) },
                { paramName: "paramDateFin", stiParam: "finDate", paramValue: getJsonDate(this.paramDateFinInterval) },
                { paramName: "paramDateAvant", stiParam: "dateAvant", paramValue: getJsonDate(this.paramDateFinValeurUnique) },
                { paramName: "paramContractantDebut", stiParam: "debutContractant", paramValue: this.paramContractantDebut },
                { paramName: "paramContractantFin", stiParam: "finContractant", paramValue: this.paramContractantFin },
                { paramName: "paramTri", stiParam: "tri", paramValue: this.getTriIntValue(this.paramTri) }
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'EditCumulImpayesContractant',
                reportKendoTitle: "Etat du cumul des impayés par contractant",
                reportFolder: "ReportCompta",
                reportAppCode: "CUMIMP_CON",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {

        typeDateEcheance: "VALEUR_UNIQUE",
        paramDateFinValeurUnique: new Date(),
        paramDateDebutInterval: null,
        paramDateFinInterval: null,
        paramContractantDebut: null,
        paramContractantFin: null,
        paramTri: "CONTRACTANT_ALPHA",
        isDateEcheanceInterval() {
            this.resetDate();
            return this.get('typeDateEcheance').toUpperCase() == 'INTERVAL';
        },
        resetDate() {
            switch (this.typeDateEcheance.toUpperCase()) {
                case 'VALEUR_UNIQUE':
                    this.set('paramDateDebutInterval', null);
                    this.set('paramDateFinInterval', null);
                    break;
                case 'INTERVAL':
                    this.set('paramDateFinValeurUnique', null);
                    break;
            }
        },
        getTriIntValue(paramTri) {
            switch (paramTri.toUpperCase()) {
                case 'CONTRACTANT_ALPHA':
                    return 0;
                case 'CROISSANT_SUR_REMUNERATION_TALENT':
                    return 1;
                case 'DECROISSANT_SUR_REMUNERATION_TALENT':
                    return 2;
                case 'CROISSANT_SUR_COMMISSION':
                    return 3;
                case 'DECROISSANT_SUR_COMMISSION':
                    return 4;
                case 'NUMERO_DE_COMPTE_CONTRACTANT':
                    return 5;
            }
        },
        isInputValid() {
            // Validation de la période
            switch (this.typeDateEcheance.toUpperCase()) {
                case 'VALEUR_UNIQUE':
                    if (!this.paramDateFinValeurUnique) {
                        this.validationMessage = "Date de fin est obligatoire";
                        return false;
                    }
                    if (this.paramDateFinValeurUnique && !kendo.parseDate(this.paramDateFinValeurUnique)) {
                        this.validationMessage = "Date de début invalide";
                        return false;
                    }

                    break;
                case 'INTERVAL':
                    if (this.paramDateDebutInterval && !kendo.parseDate(this.paramDateDebutInterval)) {
                        this.validationMessage = "Date de début invalide";
                        return false;
                    }

                    if (this.paramDateDebutInterval && !this.paramDateFinInterval) {
                        this.validationMessage = "Veuillez saisir une date de fin";
                        return false;
                    }

                    if (this.paramDateFinInterval && !this.paramDateDebutInterval) {
                        this.validationMessage = "Veuillez saisir une date de début";
                        return false;
                    }

                    if (this.paramDateFinInterval && !kendo.parseDate(this.paramDateFinInterval)) {
                        this.validationMessage = "Date de fin invalide";
                        return false;
                    }
                    if (this.paramDateDebutInterval && this.paramDateFinInterval) {
                        if (kendo.parseDate(this.paramDateDebutInterval) > kendo.parseDate(this.paramDateFinInterval)) {
                            this.validationMessage = "La date de début doit être antérieure à la date de fin";
                            return false;
                        }
                    }
                    break;
            }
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

            return true;
        }
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListCumulImpayesParContractant");
}



