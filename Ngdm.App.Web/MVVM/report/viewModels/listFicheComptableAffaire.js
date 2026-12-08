bindReportListFicheComptableAffaireViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramNomEdition", stiParam: "NomEdition", paramValue: this.paramNomEdition },
                { paramName: "paramTypeFiltre", stiParam: "TypeFiltre", paramValue: this.paramTypeFiltre },
                //paramIdAffaireDebut affecté dans la methode loadReport
                //{ paramName: "paramIdAffaireDebut", paramValue: this.paramIdAffaireDebut() },
                //paramIdAffaireFin affecté dans la methode loadReport
                //{ paramName: "paramIdAffaireFin", paramValue: this.paramIdAffaireFin() },
                { paramName: "paramIdContractant", stiParam: "IdContractant", paramValue: this.paramIdContractant() },
                { paramName: "paramIdTalent", stiParam: "IdTalent", paramValue: this.paramIdTalent() },
                { paramName: "paramIdOeuvre", stiParam: "IdOeuvre", paramValue: this.paramIdOeuvre() },
                { paramName: "paramDateDebutEcheance", stiParam: "DateDebutEcheance", paramValue: getJsonDate(this.paramDateDebutEcheance) },
                { paramName: "paramDateFinEcheance", stiParam: "DateFinEcheance", paramValue: getJsonDate(this.paramDateFinEcheance) },
                { paramName: "paramTri", stiParam: "Tri", paramValue: this.paramTri },
                { paramName: "paramTriDirection", stiParam: "TriDirection", paramValue: this.paramTriDirection }

            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportGeneral",
                reportKendoTitle: "Fiche comptable affaire",
                reportName: '',
                reportAppCode: '',
                reportParams: paramArray
            };
            return objReportConfig;
        },
    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {

        // Edition params -  Start
        paramNomEdition: "COMMISSION",
        paramTypeFiltre: 'AUTRE',
        paramTri: "RANG",
        paramTriDirection: "ASC",
        paramIdAffaireDebut: function () {
            if (this.idAffaireDebut == "") {
                return "0"
            }
            else { return this.idAffaireDebut }
        },
        paramIdAffaireFin() {
            if (this.idAffaireFin == "") {
                return "0"
            }
            else { return this.idAffaireFin }
        },
        paramIdContractant() {
            if (this.CONT_ID == "") {
                return "0"
            }
            else { return this.CONT_ID }
        },
        paramIdOeuvre: function () {
            if (this.OEUV_ID == "") {
                return "0"
            }
            else { return this.OEUV_ID }

        },
        paramIdTalent: function () {
            if (this.TALE_ID == "") {
                return "0"
            }
            else { return this.TALE_ID }

        },
        // Edition params -  End
        selectAffaireDebut() {
            this.selectAffaire("idAffaireDebut", "AFFA_LIBE")
        },

        selectAffaireFin() {
            this.selectAffaire("idAffaireFin", "AFFA_LIBE")
        },
        isFiltreAffaire: function () {
            return this.get('paramTypeFiltre') == 'AFFAIRE';
        },
        isFiltreAffaireEnabled: function () {
            this.refreshIdsValues();
            return this.isFiltreAffaire();
        },
        isFiltreAutreEnabled: function () {
            this.refreshIdsValues();
            return this.get('paramTypeFiltre') == 'AUTRE';
        },
        isContractantRequired: function () {
            return this.get('paramTypeFiltre') == 'AUTRE' && this.get('TALE_ID')
        },
        isOeuvreRequired: function () {
            return this.get('paramTypeFiltre') == 'AUTRE' && (this.get('TALE_ID') || this.get('CONT_ID'))
        },
        //initialise les ids desactivés(selon le type de filtre) a 0
        refreshIdsValues: function () {
            switch (this.get('paramTypeFiltre')) {
                case 'AFFAIRE':
                    this.set('OEUV_ID', '');
                    this.set('TALE_ID', '');
                    this.set('CONT_ID', '');
                    this.set('OEUV_TITR', '');
                    this.set('TALE_NOM', '');
                    this.set('CONT_NOM', '');
                    break;
                case 'AUTRE':
                    this.set('idAffaireDebut', '');
                    this.set('idAffaireFin', '');
                    break;
            }
        },
        isCallFromCompta:true,
        isInputValid: function () {
            //vérifier la validité de la date d'échéance
            if (this.paramDateDebutEcheance && !kendo.parseDate(this.paramDateDebutEcheance)) {
                this.validationMessage = "Date de début d'échéance invalide";
                return false;
            }
            if (this.paramDateFinEcheance && !kendo.parseDate(this.paramDateFinEcheance)) {
                this.validationMessage = "Date de fin d'échéance invalide";
                return false;
            }
            if (this.paramDateDebutEcheance && !this.paramDateFinEcheance) {
                this.validationMessage = "Veuillez saisir une date de fin d'échéance ";
                return false;
            }

            if (this.paramDateFinEcheance && !this.paramDateDebutEcheance) {
                this.validationMessage = "Veuillez saisir une date de début d'échéance";
                return false;
            }
            if (this.paramDateDebutEcheance && this.paramDateFinEcheance) {
                if (kendo.parseDate(this.paramDateDebutEcheance) > kendo.parseDate(this.paramDateFinEcheance)) {
                    this.validationMessage = "La date de début d'échéance doit être antérieure à la date de fin d'échéance";
                    return false;
                }
            }
            if (viewModelContext.ecranAppelant() != "TabAffaireListe") {
                switch (this.paramTypeFiltre) {
                    case 'AFFAIRE':
                        if (this.paramIdAffaireDebut() == '0' && this.paramIdAffaireFin() == '0') {
                            this.validationMessage = "Vous devez saisir le filtre d'une oeuvre ou bien d'une affaire.";
                            return false;
                        }
                        if (this.paramIdAffaireDebut() == '0') {
                            this.validationMessage = "Vous devez saisir la borne inférieure de vos affaires.";
                            return false;
                        }
                        if (this.paramIdAffaireFin() == '0') {
                            this.validationMessage = "Vous devez saisir la borne supréieure de vos affaires.";
                            return false;
                        }
                        break;
                    case 'AUTRE':
                        if (this.paramIdTalent() == '0' && this.paramIdOeuvre() == '0' && this.paramIdContractant() == '0') {
                            this.validationMessage = "Vous devez saisir le filtre d'une oeuvre ou bien d'une affaire.";
                            return false;
                        }
                        if (this.paramIdTalent() != '0') {
                            if (this.paramIdContractant() == '0') {
                                this.validationMessage = "Vous devez saisir un contractant.";
                                return false;
                            }
                            else if (this.paramIdOeuvre() == '0') {
                                this.validationMessage = "Vous devez saisir une oeuvre.";
                                return false;
                            }
                        }
                        else if (this.paramIdContractant() != '0') {
                            if (this.paramIdOeuvre() == '0') {
                                this.validationMessage = "Vous devez saisir une oeuvre.";
                                return false;
                            }
                        }
                        break;
                }
            }
            return true;
        },

        loadReport: function (idAffaire, windowName, reportTemplateName, appCode) {
            // Récupérer la configuration du rapport
            let reportConfig = this.getReportConfig();

            console.log("  --> " + moment().format("dd/MM/yyyy HH:mm:ss"));

            //Ajout des memebres dynamiques , nom de l'édition et id debut et fin des oeuvres
            //changer le nom du rapport en dynamique
            reportConfig.reportName = reportTemplateName;
            //changer l'id de debut et fin des affaires en dynamique
            reportConfig.reportParams.push(
                {
                    paramName: "paramIdAffaireDebut",
                    stiParam: "IdAffaireDebut",
                    paramValue: idAffaire
                });
            reportConfig.reportParams.push(
                {
                    paramName: "paramIdAffaireFin",
                    stiParam: "IdAffaireFin",
                    paramValue: idAffaire
                });
            //reportConfig.reportAppCode = appCode;

            // Récupérer les params du viewModel
            let reportConfigItem = JSON.stringify(reportConfig)
            fnGetCrystalReport(reportConfig.reportFolder, reportConfig.reportName, appCode, reportConfig.reportKendoTitle, reportConfig.reportParams, null, windowName);
            /*
            // Ouverture de la fenêtre dans un nouvel onglet du navigateur 
            window.open("about:blank", windowName);
            //Alimenter le chamsp hidden
            $("#frmPostReportParam  input#reportParam").val(reportConfigItem);
            $("#frmPostReportParam")[0].target = windowName;
            $("#frmPostReportParam")[0].method = "POST";
            $("#frmPostReportParam")[0].action = urlReportBaseViewGeneral;
            $("#frmPostReportParam")[0].submit();
            */
        },
        getReportTemplateNameByTypeTri: function () {
            //retourne un tableau contenant les noms des éditions à ouvrir selon la selection de nomde l'édition et le type de tri
            switch (this.get('paramTri')) {
                case 'TYPE_EHEANCE':
                    switch (this.get('paramNomEdition')) {
                        case 'COMMISSION':
                            return [
                                { reportName: 'FicheAffaireEcheanceCommissionsGrpTypeEche', appCode: 'ED_FCECCO' },
                                { reportName: 'FicheAffaireEncaissementsCommissionsTriEche', appCode: 'ED_FCENCO' }
                            ];
                        case 'TALENT':
                            return [
                                { reportName: 'FicheAffaireEcheanceTalentTriTypeEche', appCode: 'ED_FCECTA' },
                                { reportName: 'FicheAffaireEncaissementsTalentTriEche', appCode: 'ED_FCENTA' }
                            ];
                        case 'TOUTES':
                            return [
                                { reportName: 'FicheAffaireEcheanceCommissionsGrpTypeEche', appCode: 'ED_FCECCO' },
                                { reportName: 'FicheAffaireEncaissementsCommissionsTriEche', appCode: 'ED_FCENCO' },
                                { reportName: 'FicheAffaireEcheanceTalentTriTypeEche', appCode: 'ED_FCECTA' },
                                { reportName: 'FicheAffaireEncaissementsTalentTriEche', appCode: 'ED_FCENTA' }
                            ];
                    }
                default:
                    switch (this.get('paramNomEdition')) {
                        case 'COMMISSION':
                            return [
                                { reportName: 'FicheAffaireEcheanceCommissionsGrpRemu', appCode: 'ED_FCECCO' },
                                { reportName: 'FicheAffaireEncaissementsCommissionsTriRemu', appCode: 'ED_FCENCO' }
                            ];
                        case 'TALENT':
                            return [
                                { reportName: 'FicheAffaireEcheanceTalentTriRemu', appCode: 'ED_FCECTA' },
                                { reportName: 'FicheAffaireEncaissementsTalentTriRemu', appCode: 'ED_FCENTA' }
                            ];
                        case 'TOUTES':
                            return [
                                { reportName: 'FicheAffaireEcheanceCommissionsGrpRemu', appCode: 'ED_FCECCO' },
                                { reportName: 'FicheAffaireEncaissementsCommissionsTriRemu', appCode: 'ED_FCENCO' },
                            { reportName: 'FicheAffaireEcheanceTalentTriRemu', appCode: 'ED_FCECTA' },
                            { reportName: 'FicheAffaireEncaissementsTalentTriRemu', appCode: 'ED_FCENTA' }
                            ];
                    }
            }
        },
        getAffaireList: function () {
            let idAffaireDebut;
            let idAffaireFin;
            let idContractant;
            let idTalent;
            let idOeuvre;
            let self = this;
            let currentItem = currentDataItem("GridAffaire");
            if (viewModelContext.ecranAppelant() == "TabAffaireListe") {
                idAffaireDebut = currentItem.AFFA_ID;
                idAffaireFin = currentItem.AFFA_ID;
                idContractant = currentItem.CONT_ID;
                idTalent = currentItem.TALE_ID;
                idOeuvre = currentItem.OEUV_ID;
            } else {
                idAffaireDebut = self.paramIdAffaireDebut();
                idAffaireFin = self.paramIdAffaireFin();
                idContractant = self.paramIdContractant();
                idTalent = self.paramIdTalent();
                idOeuvre = self.paramIdOeuvre();
            }
            $.get(
                url = urlWebApiAffaireBaseUrl + "/ListAffaireByIdAffaireIdContractantIdTalant",
                data = {
                    idAffaireDebut:idAffaireDebut,
                    idAffaireFin: idAffaireFin,
                    idContractant: idContractant,
                    idTalent: idTalent,
                    idOeuvre: idOeuvre
                },
                success = function (data) {
                    self.getAffaireListSuccess(data);
                });
        },
        getAffaireListSuccess: function (data) {
            let self = this
            //data est un tableau d'affaires
            switch (data.length) {
                case 0://le nombre d'affaire = 0 --> afficher un message
                    {
                        let alertMessage = "- Aucune affaire ne correspond à votre sélection.";
                        alertMessage += "<br>";
                        alertMessage += "- Les affaires de votre sélection n'ont pas d'échéance.";
                        generateWithModal(alertMessage, 'error');
                    }
                    break;
                case 1://le nombre d'affaire = 1
                    {
                        //extraire l'id de l'affaire pour l'envoyer comme étant un paramètre à l'édition
                        let idAffaire = data[0].ItemCode;
                        this.openReports(idAffaire);
                    }
                    break;
                default://le nombre d'affaire > 1 
                    {
                        //Arbitré avec SST, en attendant l'implémentation du socle de génération du PDF de la part de SST
                        //Boucler sur touts les affaires et achaque fois extraire l'id de l'affaire pour l'envoyer comme étant un paramètre à l'édition
                        //let alertMessage = "Le nombre d'affaires > 1 ça nécessite l'overture dans un fichier PDF";
                        //alertMessage += '<br>'
                        //alertMessage += "En attente de l'implémentation du socle de génération dce type de fichier (PDF)";
                        //generateWithModal(alertMessage, 'information');
                        data.forEach(function (item) {
                            self.openReports(item.AFFA_ID);
                        });

                    }
                    break;
            }
        },
        openReports: function (idAffaire) {
            if (viewModelContext.ecranAppelant() == "TabAffaireListe") {
                this.set('paramNomEdition', 'TOUTES');
            }
            //recurération des noms des éditions à ouvrir selon la selection de nomde l'édition et le type de tri
            let reportNamesAndAppCode = this.getReportTemplateNameByTypeTri();
            //ouverture des éditions
            let timeOffset = 0;
            reportNamesAndAppCode.forEach(function (value, index) {
                let windowName = kendo.format("editionWindow{0}", index);
                openAsyncReport(idAffaire,windowName, value.reportName, value.appCode, timeOffset);
                timeOffset += 3000;
            });
        },


        processReport: function () {
            if (this.isInputValid() == false) {
                generateWithModal(this.validationMessage, 'error');
                return;
            }
            this.getAffaireList();
        }

    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListFicheComptableAffaire");
}

