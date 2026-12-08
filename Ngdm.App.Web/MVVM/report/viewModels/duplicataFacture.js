bindReportDuplicataFactureViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "Duplicata", stiParam: "Duplicata", paramValue: true },
                { paramName: "paramNumFacture", stiParam: "NumeFact", paramValue: this.paramNumFacture },
                //utilisé par la facture de Remuneration
                { paramName: "FARE_ID", stiParam: "FARE_ID", paramValue: this.Facture_ID },
                //utilisé par la facture de Commission
                { paramName: "FACO_ID", stiParam: "FACO_ID", paramValue: this.Facture_ID },
                { paramName: "paramtypeFacture", stiParam: "TypeFacture", paramValue: this.paramtypeFacture },
                { paramName: "ModReglement", stiParam: "ModReglement", paramValue: this.ModReglement },
                { paramName: "StatutFacture", stiParam: "StatutFacture", paramValue: this.StatutFacture },
               ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: this.getReportAppCode(),
                reportName: this.getReportName(),
                reportKendoTitle: "Edition facture",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramtypeFacture: "TAL",
        paramNumFacture: null,
        paramTaleFullName: null,
        paramContractantFullName: null,
        paramAvecLogo: false,
        paramCommentaire: null,
        Facture_ID: null,
        localisationFiscale: null,
        StatutFacture: null,
        SOCI_CODE: null,
        ModReglement: null,
        ADRE_FISC:false,
        getReportAppCode() {
            switch (this.paramtypeFacture.toUpperCase()) {
                case 'TAL':
                    return 'EDIT_FACTA';
                case 'COM':
                    if (this.StatutFacture == 'FAC') {
                        if (this.localisationFiscale == 'FRA' || this.localisationFiscale == 'FR') {
                            return 'FCOMM_FRA';
                        }
                        else {
                            return 'FCOMM_ETR';
                        }
                    }
                    else {
                        if (this.localisationFiscale == 'FRA' || this.localisationFiscale == 'FR') {
                            return 'ACOMM_FRA';
                        }
                        else {
                            return 'ACOMM_ETR';
                        }
                    }
            }
        },
        getReportName() {

            switch (this.paramtypeFacture.toUpperCase()) {
                case 'TAL':
                    return "FactureTalent";
                case 'COM':
                    if (this.StatutFacture != 'AE' && this.paramAvecLogo) {
                        return kendo.format("Facture{0}", this.SOCI_CODE);
                    }
                    else {
                        return "Facture";
                    }
            }
        },
        numeroOrTypeFactureChanged() {
            if (!this.paramNumFacture)
                return;
            let typeFacture = this.get('paramtypeFacture');
            let factureUrl = urlWebApiServiceBaseUrl + '/GetFacture_Informations_In_Echeance';
            let self = this;
            setElemProgress("TALENT_FULL_NAME", true);
            setElemProgress("CONTRACTANT_NOM", true);
            this.getFactureId(this.paramNumFacture);
            $.get(
                url = factureUrl,
                data = {
                    numFacture: this.paramNumFacture,
                    typeFacture: typeFacture,
                },
                success = function (vmEcheance) {
                    setElemProgress("TALENT_FULL_NAME", false);
                    setElemProgress("CONTRACTANT_NOM", false);
                    //Recuperation des infos de la facture
                    if (!vmEcheance) {
                        showDialogOk("Numéro de facture inconnu !");
                    }
                    else {
                        self.set('paramTaleFullName', vmEcheance.TALENT_FULL_NAME);
                        self.set('paramContractantFullName', vmEcheance.CONTRACTANT_NOM);
                        self.set('localisationFiscale', vmEcheance.LOCA_FISC_CODE);
                        self.set('SOCI_CODE', vmEcheance.SOCI_CODE);
                        switch (self.paramtypeFacture.toUpperCase()) {
                            case 'TAL':
                                self.set('StatutFacture', vmEcheance.ECHE_FARE_STAT);
                                self.set('ModReglement', vmEcheance.ECHE_FARE_MODE_REGL);
                                break;
                            case 'COM':
                                self.set('StatutFacture', vmEcheance.ECHE_FACO_STAT);
                                self.set('ModReglement', vmEcheance.ECHE_FACO_MODE_REGL);
                                break;
                        }
                    }
                });
        },
        getFactureId() {
            let typeFacture = this.get('paramtypeFacture');
            let factureUrl = urlWebApiServiceBaseUrl;
            switch (this.paramtypeFacture.toUpperCase()) {
                case 'TAL':
                    factureUrl += '/GetFacture_Remuneration';
                    break;
                case 'COM':
                    factureUrl += '/GetFacture_Commission';
                    break;
            }
            let self = this;
            $.get(
                url = factureUrl,
                data = {
                    numFacture: this.paramNumFacture,
                    typeFacture: typeFacture,
                },
                success = function (vmFacture) {
                    if (vmFacture) {
                        switch (self.paramtypeFacture.toUpperCase()) {
                            case 'TAL':
                                self.set('Facture_ID', vmFacture.FARE_ID);
                                break;
                            case 'COM':
                                self.set('Facture_ID', vmFacture.FACO_ID);
                                break;
                        }
                    }
                });
        },
        isInputValid: function () {
            //validation du Numéro de facture
            if (this.paramNumFacture.toString().length != 9
                || !this.Facture_ID) {
                this.validationMessage = "Numéro de facture non valide";
                return false;
            }
            return true;
        },
        isAvecLogoVisible() {
            return this.get('paramtypeFacture') == "COM";
        },

    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportDuplicataFacture");
}

