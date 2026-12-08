bindReportRemuParOeuvreViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramOeuvreId", paramValue: this.paramOeuvreId() },
                { paramName: "paramOeuvreLib", paramValue: this.paramOeuvreLib() },
                { paramName: "paramTypeClause", paramValue: this.paramTypeClause() },
                { paramName: "paramTypeClauseLib", paramValue: this.paramTypeClauseLib() },
                { paramName: "paramListSousType", paramValue: this.paramListSousType() },
                { paramName: "paramEtatCompteur", paramValue: this.paramEtatCompteur() },
                { paramName: "paramTri", paramValue: this.paramTri() }
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "ListRemuSuppParOeuvre",
                reportKendoTitle: "Liste des rémunérations supplémentaires par Oeuvre",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }
    // Responsable au contrôle IHM (View)

    viewModelReport = {
        paramTri: 'TALENT',

        oeuvreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiOeuvreBaseUrl + "/ListOeuvre",
                    dataType: "json"
                }
            }
        }),
        paramOeuvreId: function () {
            if (this.selectedOeuvre) {
                return this.selectedOeuvre.ItemCode;
            } else {
                return "";
            }
        },
        paramOeuvreLib: function () {
            if (this.selectedOeuvre && this.selectedOeuvre.ItemLabel) {
                return this.selectedOeuvre.ItemLabel;
            } else {
                return "";
            }
        },
        TypeClauseDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeCompteur",
                    dataType: "json"
                }
            }
        }),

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
                return "";
            }
        },
        paramListSousType: function () {
            if (this.get("selectedListSousTypes")) {
                let allSelectedSousTypeClauses = this.get("selectedListSousTypes");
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
        selectedTriOption: {
            ItemCode: 'TALENT',
            ItemLabel: 'Par Talent'
        },
        sousTypeClauseDataSource: function () {
            let typeClause = this.paramTypeClause();
            //vider le selectedListSousTypes
            this.set("selectedListSousTypes", null);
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

        etatCompteurDataSource: [{ ItemCode: 'O', ItemLabel: 'Actifs' }, { ItemCode: 'N', ItemLabel: 'Non actifs' }],
        paramEtatCompteur() {
            if (this.selectedEtatCompteur) {
                return this.selectedEtatCompteur.ItemCode;
            } else {
                return "";
            }

        },

        triOptions: [{ ItemCode: 'TALENT', ItemLabel: 'Par Talent' }, { ItemCode: 'DATE_SORTIE', ItemLabel: 'Date Sortie' }],
        paramTri() {
            if (this.selectedTriOption) {
                return this.selectedTriOption.ItemCode;
            } else {
                return "TALENT";
            }
        },

        isInputValid: function () {
            //titre de l'oeuvre obligatoire
            if (this.paramOeuvreId() == "") {
                this.validationMessage = "Veuillez saisir un oeuvre titre";
                return false;
            }

            return true;
        }

    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportRemuParOeuvre");

}