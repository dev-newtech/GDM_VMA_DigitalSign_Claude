bindReportLisContractantsViewModel = function() {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramTypeCont", paramValue: this.paramTypeCont() },
                { paramName: "paramCodePayeur", paramValue: this.paramCodePayeur() },
                { paramName: "paramCodeSupp", paramValue: this.paramCodeSupp() },
                { paramName: "paramRepLeg", paramValue: this.paramRepLeg() },
                { paramName: "paramTri", paramValue: this.paramTri() },
                { paramName: "paramComm", paramValue: this.paramComm},

            ];
            let objReportConfig = { 
                // Définition des membres de base
                reportName: "listContractants",
                reportKendoTitle: "Liste des Contractants",
                reportParams: paramArray
            };
            return objReportConfig;
        },
        isInputValid: function () {
            return true;
        },
    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
       
        triCritere: 'NOM',
        paramTri: 'NOM_ASC',
        sensTri: 'ASC',
        paramTypeCont: '',
        paramCodePayeur: '',
        paramCodeSupp: '',
        paramRepLeg: '',
        
        paramComm:false,
        paramTri() {
            return this.triCritere + '_' + this.sensTri
        },
        
        contractantList: [{ TYC_CODE: 'P', TYC_LIBE: 'Personne' }, { TYC_CODE: 'S', TYC_LIBE: 'Société' }],
        codeSuppList: [{ SUPP_CODE: 'O', SUPP_LIBE: 'Oui' }, { SUPP_CODE: 'S', SUPP_LIBE: 'Non' }],
        codePayeurListDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListCodePayeur",
                    dataType: "json"
                }
            }
        }),
        repLegListDataSource:new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListRepLegalContractant",
                    dataType: "json"
                }
            }
        }),
        paramTypeCont: function () {
            if (this.selectedTypeCont) {
                return this.selectedTypeCont.TYC_CODE;
            } else {
                return "";
            }
        },
        paramCodePayeurLible:function () {
            if (this.selectedCodePayeur) {
                return this.selectedCodePayeur.QUAL_PAYE_LIBE;
            } else {
                return "";
            }
        },
        paramCodePayeur: function () {
            if (this.selectedCodePayeur) {
                return this.selectedCodePayeur.QUAL_PAYE_CODE;
            } else {
                return "";
            }
        },
        paramCodeSupp: function () {
            if (this.selectedCodeSupp) {
                return this.selectedCodeSupp.SUPP_CODE;
            } else {
                return "";
            }
        },
        paramRepLeg: function () {
            if (this.selectedRepLeg) {
                return this.selectedRepLeg.ItemLabel;
            } else {
                return "";
            }
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportListContractants");
}
