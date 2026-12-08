bindReportListCompteurSansCompteRecentViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramTypeClause", paramValue: this.paramTypeClause() },
                { paramName: "paramSouTypeCompteur", paramValue: this.paramSousTypeClause() },
                { paramName: "paramCategorieOeuvre", paramValue: this.paramCategorieOeuvre() },
                { paramName: "paramCategorieOeuvreLib", paramValue: this.paramCategorieOeuvreLib() },
                { paramName: "paramDateSansDecompteDebut", paramValue: this.paramDateSansDecompteDebut },
                { paramName: "paramDateSansDecompteFin", paramValue: this.paramDateSansDecompteFin },
                { paramName: "paramIntervalEntreeMin", paramValue: this.paramIntervalEntreeMin() },
                { paramName: "paramIntervalEntreeMax", paramValue: this.paramIntervalEntreeMax() },
                { paramName: "paramIntervalCout", paramValue: this.paramIntervalleCout() },
                { paramName: "paramDateSortieDebut", paramValue: this.paramDateSortieDebut },
                { paramName: "paramDateSortieFin", paramValue: this.paramDateSortieFin },
                { paramName: "paramRechercheModule", paramValue: this.paramRechercheModule() },
                { paramName: "paramRechercheDetail", paramValue: this.paramRechercheDetail() },
                { paramName: "paramTypeClauseLib", paramValue: this.paramTypeClauseLib() }
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: this.getReportName(),
                reportKendoTitle: "Liste des compteurs sans compte récent",
                reportParams: paramArray
            };
            return objReportConfig;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        // Edition params -  Start
        paramDateSansDecompteDebut: null,
        paramDateSansDecompteFin: null,
        paramDateSortieDebut: null,
        paramDateSortieFin: null,
        paramFormat: 'NOUV_FORM',

        paramIntervalEntreeMin: function () {
            if (this.get("selectedNbrEntreeMin")) {
                return this.get("selectedNbrEntreeMin").id;
            } else {
                return "";
            }
        },
        paramIntervalEntreeMax: function () {
            if (this.get("selectedNbrEntreeMax")) {
                return this.get("selectedNbrEntreeMax").id;
            } else {
                return "";
            }
        },
        paramIntervalleCout: function () {
            if (this.get("selectedIntervalleCout")) {
                return this.get("selectedIntervalleCout").id;
            } else {
                return "";
            }
        },
        paramRechercheModule: function () {
            if (this.get("selectedrechercheModule")) {
                return this.get("selectedrechercheModule").id;
            } else {
                return "";
            }
        },
        paramRechercheDetail: function () {
            if (this.get("selectedRechercheDetail")) {
                return this.get("selectedRechercheDetail").ItemLabel;
            } else {
                return "";
            }
        },
        paramCategorieOeuvre: function () {
            if (this.get("selectedCategorieOeuvreItem")) {
                return this.get("selectedCategorieOeuvreItem").CATE_OEUV_CODE;
            } else {
                return "";
            }
        },
        paramOeuvreId: function () {
            if (this.selectedOeuvre) {
                return this.selectedOeuvre.ItemCode;
            } else {
                return "";
            }
        },
        paramCategorieOeuvreLib: function () {
            if (this.get("selectedCategorieOeuvreItem")) {
                return this.get("selectedCategorieOeuvreItem").CATE_OEUV_LIBE;
            } else {
                return "Toutes";
            }
        },
        paramTypeClause: function () {
            if (this.get("selectedTypeClause")) {
                return this.get("selectedTypeClause").TYCT_CODE;
            } else {
                return "";
            }
        },
        paramTypeClauseLib: function () {
            if (this.get("selectedTypeClause")) {
                return this.get("selectedTypeClause").TYCT_LIBE;
            } else {
                return "Tous";
            }
        },
        paramSousTypeClause: function () {
            if (this.get("selectedSousTypeClause")) {
                var allSelectedSousTypeClauses = this.get("selectedSousTypeClause");
                let listeSousTypeClause = "";

                //generation de la liste des sous type de clauses sous forme d'une chaine , les valeus sont séparées par des ,
                $.each(allSelectedSousTypeClauses, function (index, value) {
                    listeSousTypeClause = listeSousTypeClause.concat(value.STCO_CODE, ',')
                });

                //supprimer le , a la fin 
                listeSousTypeClause = listeSousTypeClause.substring(0, listeSousTypeClause.lastIndexOf(','))

                return listeSousTypeClause;
            } else {
                return "";
            }
        },
        // Edition params -  End

        selectedTypeClause: null,
        selectedSousTypeClause: null,
        selectedCategorieOeuvreItem: null,
        selectedNbrEntreeMin: null,
        selectedNbrEntreeMax: null,
        selectedIntervalleCout: null,
        selectedrechercheModule: null,
        selectedRechercheDetail: null,

        nbrEntreeMinListSource: [
            { id: '0', text: '0' }, { id: '200000', text: '200' },
            { id: '500000', text: '500' }, { id: '1000000', text: '1M' },
            { id: '2000000', text: '2M' }, { id: '5000000', text: '5M' }
        ],
        nbrEntreeMaxListSource: [
            { id: '0', text: '0' }, { id: '200000', text: '200' },
            { id: '500000', text: '500' }, { id: '1000000', text: '1M' },
            { id: '2000000', text: '2M' }, { id: '5000000', text: '5M' },
            { id: '30000000', text: '30M' }
        ],

        intervalleCoutListSource: [
            { id: 'TR1', text: 'égale à 0' }, { id: 'TR2', text: '0 à 2M€' },
            { id: 'TR3', text: '2 à 5M€' }, { id: 'TR4', text: '5 à 10M€' },
            { id: 'TR5', text: '10 à +' }
        ],

        rechercheModuleListSource: [
            { id: 'CONTRACTANT', text: 'Contractant' },
            { id: 'TALENT', text: 'Talent' },
            { id: 'OEUVRE', text: 'Oeuvre' }
        ],
        isIntervalleNbrEntreeEnabled: function () {
            return this.paramTypeClause() == 'ENT' && this.paramCategorieOeuvre() == 'LM';
        },
        isIntervalleCoutEnabled: function () {
            return this.paramSousTypeClause().indexOf('RNP') >= 0 && this.paramCategorieOeuvre() == 'LM';
        },
        rechercheDetailDataSource: function () {
            switch (this.paramRechercheModule()) {
                case 'CONTRACTANT':
                    return this.get('contractantDataSource');
                case 'TALENT':
                    return this.get('talentDataSource');
                case 'OEUVRE':
                    return this.get('oeuvreDataSource');
                default:
                    return new kendo.data.DataSource({});
            }
        },

        contractantDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractant",
                    data: { avecPrenom: true },
                    dataType: "json"
                }
            }
        }),
        talentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiTalentBaseUrl + "/ListTalentPseuNomPren",
                    dataType: "json"
                }
            }
        }),
        oeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiOeuvreBaseUrl + "/ListOeuvre",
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
        typeClauseDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeCompteur",
                    dataType: "json"
                }
            }
        }),
        sousTypeClauseDataSource: function () {
            let typeClause = this.paramTypeClause();
            //vider le selectedSousTypeClause
            this.set("selectedSousTypeClause", null);
            //si le type de clause entrée ou resultat alors on recupère le liste des sous type de compteur
            if (['ENT', 'RES'].includes(typeClause)) {
                return new kendo.data.DataSource({
                    transport: {
                        read: {
                            url: urlWebApiRefDataBaseUrl + "/ListSousTypeCompteurByType",
                            data: { typeCompteur: this.get("selectedTypeClause").TYCT_CODE },
                            dataType: "json"
                        }
                    },
                    //Fired when a remote service request is finished.
                    requestEnd: function (e) {
                        let response = e.response;
                        //insertion des de l'élément Tous au entete de la liste que pour le type de clause entrée et resultat
                        response.splice(0, 0,
                            {
                                STCO_CODE: '',
                                STCO_LIBE: 'Tous'
                            }
                        );
                        //si le type de clause est Resultat alors on ajoute a la fin le sous type prolongation
                        if (typeClause == 'RES') {
                            response.splice(response.length, 0,
                            {
                                STCO_CODE: 'PRO',
                                STCO_LIBE: 'Prolongation'
                            });
                        }
                    }
                });
            }
            else return new kendo.data.DataSource({});
        },
        getReportName: function () {
            switch (this.get('paramFormat')) {
                case 'NOUV_FORM':
                    switch (this.paramTypeClause()) {
                        case 'ENT':
                            return 'ListCompteurSansCompteRecentEntree';
                        case 'RES':
                            if (this.paramSousTypeClause().indexOf('PRO') >= 0)
                                return 'ListCompteurSansCompteRecentResultatProlongation';
                            else
                                return 'ListCompteurSansCompteRecentResultat';
                        default:
                            return 'ListCompteurSansCompteRecentTousOuPassage';
                    }
                case 'ANCI_FORM':
                    //showDialogOk("<label class='neoTextRed'><h4>GDM App Vb6 Issue</h4></label>  \n les les éditions de l'ancien format ne s'affichent plus ! ")
                    return '';
            }
        },
        isInputValid: function () {
            //validation du nom de prapport - les rapport de l'Ancien format sont buggées
            if (this.getReportName().length == 0) {
                showDialogOk("<label class='neoTextRed'><h4>GDM App Vb6 Issue</h4></label>  \n les éditions de l'ancien format ne s'affichent plus ! ");
                return false;
            }

            // Validation de la periode Sans décompte
            if (!this.paramDateSansDecompteDebut || !kendo.parseDate(this.paramDateSansDecompteDebut)) {
                this.validationMessage = "Veuillez renseigner la date debut du periode sans décompte";
                return false;
            }

            if (this.paramDateSansDecompteFin && !kendo.parseDate(this.paramDateSansDecompteFin)) {
                this.validationMessage = "Date de fin de la période sans décompte invalide";
                return false;
            }
            if (this.paramDateSansDecompteDebut &&
                this.paramDateSansDecompteFin &&
                kendo.parseDate(this.paramDateSansDecompteDebut) > kendo.parseDate(this.paramDateSansDecompteFin)) {
                this.validationMessage = "La date de début de la période sans décompte doit être antérieure à la date de fin";
                return false;
            }

            return true;
        }
    };
    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListCompteurSansCompteRecent");
}


