bindReportListRemuSuppParTalentViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramIdTalent", stiParam: "IdTalent", paramValue: this.paramIdTalent() },
                { paramName: "paramTypeClause", stiParam: "TypeClause", paramValue: this.paramTypeClause() },
                { paramName: "paramSousTypeCompteur", stiParam: "SousTypeCompteur", paramValue: this.paramSousTypeClause() },
                { paramName: "paramEtatCompteur", stiParam: "EtatCompteur", paramValue: this.paramEtatCompteur() },
                { paramName: "paramTri", stiParam: "Tri", paramValue: this.paramTri() },
                { paramName: "paramTypeClauseLib", stiParam: "TypeClauseLib", paramValue: this.paramTypeClauseLib() },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: 'EditionListeRemunerationsSupplementairesParTalent',
                reportKendoTitle: "Liste des rémunérations supplémentaires par talent",
                reportFolder: "ReportGeneral",
                reportAppCode: "ED_LRS",
                reportParams: paramArray
            };
            return objReportConfig;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        // Edition params -  Start
        paramTypeClause: function () {
            if (this.get("selectedTypeClause")) {
                return this.get("selectedTypeClause").TYCT_CODE;
            } else {
                return "";
            }
        },
        paramSousTypeClause: function () {
            if (this.get("selectedSousTypeClause")) {
                let allSelectedSousTypeClauses = this.get("selectedSousTypeClause");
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
        paramIdTalent: function () {
            if (this.get("selectedTalent")) {
                return this.get("selectedTalent").ItemCode;
            } else {
                return "0";
            }
        },
        paramEtatCompteur: function () {
            if (this.get("selectedEtatCompteur")) {
                return this.get("selectedEtatCompteur").id;
            } else {
                return "";
            }
        },
        paramTri: function () {
            if (this.get("selectedTri")) {
                return this.get("selectedTri").id;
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
        paramTalentLib: function () {
            if (this.get("selectedTalent")) {
                return this.get("selectedTalent").ItemLabel;
            } else {
                return "";
            }
        },
        // Edition params -  End

        selectedTypeClause: null,
        selectedSousTypeClause: null,
        selectedTalent: null,
        selectedEtatCompteur: null,
        selectedTri: {
            id: 'TITREOEUVRE',
            text: 'Titre Oeuvre'
        },

        etatCompteurListSource: [
            { id: 'ACTIFS', text: 'Actifs' }, { id: 'NON_ACTIFS', text: 'Non actifs' }
        ],
        triListSource: [
            { id: 'TITREOEUVRE', text: 'Titre Oeuvre' }, { id: 'DATESORTIE', text: 'Date Sortie' }
        ],

        talentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiTalentBaseUrl + "/ListTalentPseuNomPren",
                    data: { avecSociCode: true },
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
                            data: { typeCompteur: typeClause },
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
        exportExcel: function (e) {
            // Récupérer la configuration du rapport
            let reportConfig = this.getReportConfig();
            //Ajouter le AvecMailing en dynamique
            reportConfig.reportParams.push({ paramName: "AvecMailing", stiParam: "AvecMailing", paramValue: true });
            fnGetCrystalReport(reportConfig.reportFolder, reportConfig.reportName, reportConfig.reportAppCode, reportConfig.reportKendoTitle, reportConfig.reportParams, null, null, 'Excel');
        },
        isInputValid: function () {
            // Validation du talent (un talent doit etre selectionné)
            if (this.paramIdTalent() == '0') {
                this.validationMessage = "Veuillez sélectionner un talent";
                return false;
            }

            return true;
        }
    };
    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListRemuSuppParTalent");
}


