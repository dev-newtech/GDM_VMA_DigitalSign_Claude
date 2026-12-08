bindReportAgentStatistiqueViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
               { paramName: "paramAnnee", stiParam: "paramAnnee", paramValue: this.Annee_Recup },
                //utilisé par la facture de Remuneration
                { paramName: "paramOption", stiParam: "paramOption", paramValue: this.FactuEncaiss },
                { paramName: "paramEtatSynthese", stiParam: "paramEtatSynthese", paramValue: this.Etat },
                { paramName: "paramAgentCode", stiParam: "paramAgentCode", paramValue: currentDataField("GridAgent", "AGEN_CODE") },
                /***/

                { paramName: "DebutAgent", stiParam: "DebutAgent", paramValue: currentDataField("GridAgent", "AGEN_CODE") },
                { paramName: "FinAgent", stiParam: "FinAgent", paramValue: currentDataField("GridAgent", "AGEN_CODE") },
                { paramName: "paramStatut", stiParam: "Statut", paramValue: 1 },
                { paramName: "paramTriMajeur", stiParam: "TriMajeur", paramValue: 0 },
                { paramName: "paramTotalisationsSeulement", stiParam: "Total", paramValue: 0 },
                { paramName: "paramEtatEcheance", stiParam: "Etat", paramValue: "Relançable" },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "",
                reportAppCode: "",
                reportName: "",
                reportKendoTitle: "",
                reportParams: paramArray
            };
            return objReportConfig;
        }
    }
    viewModelReport = {
        Annee_Recup: null,
        FactuEncaiss: "FACTURATIONS",
        Etat: "ETAT_MOIS",
        getReportConfigParam() {
            let paramArrayConfig = [];
            if (this.Etat == "ETAT_MOIS") {
                paramArrayConfig.push({
                    reportFolder: 'ReportGeneral',
                    appCode: 'ED_STA_REC',
                    reportName: 'EditionStatistiqueRecapitulation',
                    reportKendoTitle: 'Récapitulation de l\'année'

                });
            }
            else if (this.Etat == "ETAT_PALMERE") {
                paramArrayConfig.push({
                    reportFolder: 'ReportGeneral',
                    appCode: 'ED_STA_TAL',
                    reportName: 'EditionStatistiqueRecapitulationTalent',
                    reportKendoTitle: 'Récapitulation de l\'année'

                });
            }
            else (this.Etat == "ETAT_IMPAYES")
            {
                paramArrayConfig.push({
                    reportFolder: 'ReportCompta',
                    appCode: 'ECFACTIMP',
                    reportName: 'EditEcheFactImpay2',
                    reportKendoTitle: 'Etat des Echéances facturées impayées - Commissions'

                });
            }
            return paramArrayConfig;
        },
        isInputValid: function () {
            if (NeoValidate("#agentStatistiqueId") == false) {
                return false;
            }

            let self = this;
            let item = currentDataItem("GridAgent");
            setElemProgress("agentStatistiqueId", true);
            $.post({
                url: URLAGENTValideClef,
                data: {
                    AncienClef: self.ANCIEN_Clef,
                    CurrentClef: item.AGEN_CLEF,
                },
                async:false,
                success: function (response) {
                    setElemProgress("agentStatistiqueId", false);
                    if (response.success == false && curentUserProfileType.OperateurType != "HPR") {
                        generateWithModal("Clef d'accés erronée.", 'error');
                        return false;
                    }
                    if (self.paramAnnee > moment(new Date(), "DD/MM/YYYY").year()
                         || self.paramAnnee < 1999) {
                        generateWithModal("Année non valide!", 'error');
                        return false;
                    }
                    if (self.Etat != "ETAT_MOIS" && self.Etat != "ETAT_PALMERE" && self.Etat != "ETAT_IMPAYES") {
                        generateWithModal("Veuillez sélectioner un état.", 'error');
                        return false;
                    }
               
                }
            });
            return true;
        },
        isSameAgent() {

            return (currentUserProfile.UserFirstName ?? "").trimStart().trimEnd().toUpperCase() ==
                (viewModelAgent.AGEN_PREN ?? "").trimStart().trimEnd().toUpperCase()
                &&
                (currentUserProfile.UserLastName ?? "").trimStart().trimEnd().toUpperCase() ==
                (viewModelAgent.AGEN_NOM ?? "").trimStart().trimEnd().toUpperCase();
        },
        displayAgentStatistique() {
      
            if (this.isInputValid()==true) {
                let reportConfig = this.getReportConfig();
                let reportconfihParam = this.getReportConfigParam()
                console.log("reportFolder  = ", reportconfihParam[0].reportFolder);
                fnGetCrystalReport(reportconfihParam[0].reportFolder,
                                   reportconfihParam[0].reportName, reportconfihParam[0].appCode,
                                   reportconfihParam[0].reportKendoTitle, reportConfig.reportParams);
            }
          },
        annuler() {
            navigationContext.closeKendoWindow();
        },
    },

    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "agentStatistiqueId");
}