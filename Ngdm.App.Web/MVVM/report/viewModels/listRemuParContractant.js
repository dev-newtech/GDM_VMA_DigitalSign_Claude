bindReportRemuParContractantViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramContractantId", paramValue: this.paramContractantId()},
                { paramName: "paramTypeClause", paramValue: this.paramTypeClause() },
                { paramName: "paramListSousType", paramValue: this.paramListSousType() },
                { paramName: "paramCodeCompteur", paramValue: this.paramCodeCompteur() },
                { paramName: "paramTri", paramValue: this.paramTri() },
                { paramName: "paramContractantNom", paramValue: this.paramContractantNom() }
                
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "listRemuParContractant",
                reportKendoTitle: "Liste des rémunérations supplémentaires par Contractant",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }
    // Responsable au contrôle IHM (View)

    viewModelReport = {
        paramTri: 'TALENT',
        
        ContractantDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractant",
                    dataType: "json"
                }
            }
        }),
        paramContractantId: function () {
            if (this.selectedContractant) {
                return this.selectedContractant.ItemCode;
            } else {
                return "";
            }
        },
        paramContractantNom: function () {
            if (this.selectedContractant) {
                return this.selectedContractant.ItemLabel;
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
        paramListSousType: function () {
            var selectedListSousTypes = this.get("selectedListSousTypes");
            let listeSousType = "";
            $.each(selectedListSousTypes, function (index, value) {
              
                listeSousType = listeSousType.concat(value.STCO_CODE, ',')
               
            });
           
            listeSousType = listeSousType.substring(0, listeSousType.lastIndexOf(','))
            return listeSousType
        },
        //typeClauseChanged: function () {
            
        //    this.set('sousTypeClauseDataSource', new kendo.data.DataSource({
        //        transport: {
        //            read: {
        //                url: urlWebApiRefDataBaseUrl + "/ListSousTypeCompteurByType",
        //                data: { typeCompteur: this.paramTypeClause() },
        //                dataType: "json"
        //            }
        //        }
        //    }))
            
        //},

       etatCompteurDataSource: [{ ItemCode: 'O', ItemLabel: 'Actifs' }, { ItemCode: 'N', ItemLabel: 'Non actifs' }],
        paramCodeCompteur() {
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
            if (this.paramContractantId() == "") {
                this.validationMessage = "Veuillez saisir un nom contractant";
                return false;
            }

            return true;
        }

    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportRemuParContractant");

}