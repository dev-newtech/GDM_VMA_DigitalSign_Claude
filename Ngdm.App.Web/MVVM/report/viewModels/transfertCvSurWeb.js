function bindReportTransfertCvSurWeb(popupArgs) {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            let paramArray = [
                { paramName: "paramTypeTransfert", stiParam: "paramTypeTransfert", paramValue: this.paramTypeTransfert },
                { paramName: "paramAgentCode", stiParam: "paramAgentCode", paramValue: this.paramAgentCode },
            ];

            let objReportConfig = {}
            objReportConfig = {
                // Définition des membres de base
                reportName: "EditionCVTrans",
                reportKendoTitle: "Liste des CV à transférer",
                reportAppCode: "ED_CV_TRAN",
                reportFolder: "ReportGeneral",
                reportParams: paramArray
            }
            return objReportConfig;
        },

    }
    // Responsable au contrôle IHM (View)
    viewModelReport = {
        paramTypeTransfert: 2,
        paramAgentCode: null,
        agentDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListAgentInterne",
                    dataType: "json"
                }
            }
        }),
        traitementCV() {
            setElemProgress("panelReportTransfertCvSurWeb", true);
            let self = this;
            $.get({
                url: urlWebApiServiceBaseUrl + '/TraitementCV',
                data: {
                    agentCode: self.paramAgentCode,
                    typeTransfert: self.paramTypeTransfert,
                },
                success: function (response) {
                    console.log(response);
                    setElemProgress("panelReportTransfertCvSurWeb", false);
                    if (response == 0) {
                        DataSaved("Aucun CV à transférer !");
                        return;
                    }
                    DataSaved("Transfert terminé.");
                }
            });
        },
        tansfertTousCV() {
            // Elle n'est pas utilisée dans VB6
        },
        isInputValid: function () {
            if (!this.paramAgentCode) {
                generateWithModal("Veuillez sélectionner un agent", 'error');
                return false;
            }
            return true;
        },
        cmdValider() {
            switch (this.paramTypeTransfert) {
                case 0:
                    this.traitementCV();
                    break;
                case 1:
                    this.tansfertTousCV();
                    break;
                case 2:
                    this.processReportCrystal();
                    break;
            }
        },
    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportTransfertCvSurWeb");
}