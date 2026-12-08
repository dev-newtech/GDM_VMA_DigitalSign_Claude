bindRecapRevenusViewModel = function () {
    // Responsable passage config report
    viewModelReportDefinitionClass = {
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramDateDebut", stiParam: "paramDateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", stiParam: "paramDateFin", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramTousLesTalents", stiParam: "paramTousLesTalents", paramValue: this.paramTousLesTalents },
                { paramName: "TALE_ID", stiParam: "paramTALE_ID", paramValue: this.TALE_ID },
                { paramName: "TALE_NOM", stiParam: "paramTALE_NOM", paramValue: this.TALE_NOM },
                { paramName: "paramTousLesAyantsDroit", stiParam: "paramTousLesAyantsDroit", paramValue: this.paramTousLesAyantsDroit },
                { paramName: "AYAN_ID", stiParam: "paramAYAN_ID", paramValue: this.AYAN_ID },
                { paramName: "AYANT_FULL_NAME", stiParam: "paramAYANT_FULL_NAME", paramValue: this.AYANT_FULL_NAME },
                { paramName: "paramTriMajeurComptable", stiParam: "paramTriMajeurComptable", paramValue: this.paramTriMajeurComptable },
                { paramName: "paramTriMajeurAgent", stiParam: "paramTriMajeurAgent", paramValue: this.paramTriMajeurAgent },
                { paramName: "paramComptable", stiParam: "paramComptable", paramValue: this.paramComptable },
                { paramName: "paramAgent", stiParam: "paramAgent", paramValue: this.paramAgent },
                { paramName: "AFFA_ID", stiParam: "paramAFFA_ID", paramValue: this.AFFA_ID },
                { paramName: "paramRecapParAffaireEncaissement", stiParam: "paramRecapParAffaireEncaissement", paramValue: this.paramRecapParAffaireEncaissement },

                { paramName: "paramSalaire", stiParam: "paramSalaire", paramValue: this.paramSalaire },
                { paramName: "paramDroitAuteur", stiParam: "paramDroitAuteur", paramValue: this.paramDroitAuteur },
                { paramName: "paramIndemnite", stiParam: "paramIndemnite", paramValue: this.paramIndemnite },
                { paramName: "paramProduitFinancier", stiParam: "paramProduitFinancier", paramValue: this.paramProduitFinancier },
                { paramName: "paramredevanceDisque", stiParam: "paramredevanceDisque", paramValue: this.paramredevanceDisque },
                { paramName: "paramMannequin", stiParam: "paramMannequin", paramValue: this.paramMannequin },
                { paramName: "paramAutre", stiParam: "paramAutre", paramValue: this.paramAutre }
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "RecapitulationRevenu",
                reportKendoTitle: "Récapitulatif des revenus perçus ",
                reportFolder: "ReportCompta",
                reportAppCode: "ED_REC_REV",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }

    // Responsable au contrôle IHM (View)
    viewModelReport = {
        /*var thisYear = (new Date()).getFullYear();    
var start = new Date("1/1/" + thisYear);
var defaultStart = moment(start.valueOf());*/
        paramDateDebut: moment(new Date("1/1/" + (new Date()).getFullYear())).toDate(),
        paramDateFin: moment(new Date("12/31/" + (new Date()).getFullYear())).toDate(),
        paramTousLesTalents: false,
        TALE_ID: null,
        TALE_NOM: "",
        paramTousLesAyantsDroit: "",
        AYAN_ID: null,
        AYANT_FULL_NAME: "",
        paramTriMajeurComptable: false,
        paramTriMajeurAgent: false,
        paramComptable: null,
        paramAgent: null,
        AFFA_ID: null,
        paramRecapParAffaireEncaissement: "DetailEncaissements",
        paramDetailEncaissements: null,
        //paramSalaire: "10",
        //paramDroitAuteur: "9",
        //paramIndemnite: "12",
        //paramProduitFinancier: "13",
        //paramredevanceDisque: "19",
        //paramMannequin: "15",
        //paramAutre: "11",

        paramSalaire: null,
        paramDroitAuteur: null,
        paramIndemnite: null,
        paramProduitFinancier: null,
        paramredevanceDisque: null,
        paramMannequin: null,
        paramAutre: null,


        isTriComptableEnabled: true,
        isTriAgentEnabled: true,
        isComboAgentEnabled: true,
        isComboComptableEnabled: true,
        changeCheckTouslesTalent() {
            if (this.paramTousLesTalents) {
                this.set("TALE_ID", null);
                this.set("TALE_NOM", null);
                this.set("AYAN_ID", null);
                this.set("AYANT_FULL_NAME", null);
                this.set("AFFA_ID", null);
                this.masqueAffaire();
                this.deMasqueTriMajeur()
            } else {
                if (this.paramTousLesAyantsDroit == false) {
                    this.masqueTriMajeur();
                }

            }
        },
      
      masqueAffaire() {
            this.set("isAffaireEnabled", false);
        },
        deMasqueTriMajeur() {
            this.set("isTriComptableEnabled", true);
            this.set("isTriAgentEnabled", true);
            this.set("isComboAgentEnabled", true);
            this.set("isComboComptableEnabled", true);
        },
        masqueTriMajeur() {
            this.set("isTriComptableEnabled", false);
            this.set("isTriAgentEnabled", false);
            this.set("isComboAgentEnabled", false);
            this.set("isComboComptableEnabled", false);

            this.set("paramAgent", null);
            this.set("paramComptable", null);
            this.set("paramTriMajeurAgent", false);
            this.set("paramTriMajeurComptable", false);
        },
        changeCheckTouslesAyantDroit() {
            if (this.paramTousLesAyantsDroit) {
                this.set("TALE_ID", null);
                this.set("TALE_NOM", null);
                this.set("AYAN_ID", null);
                this.set("AYANT_FULL_NAME", null);
                this.set("AFFA_ID", null);
                this.masqueAffaire();
                this.deMasqueTriMajeur()
            } else {
                if (this.paramTousLesTalents == false) {
                    this.masqueTriMajeur();
                }

            }
        },
        changeCheckTriComptable() {
            if (this.paramTriMajeurComptable) {
                this.set("paramTriMajeurAgent", false);
                this.set("isComboAgentEnabled", false);
                this.set("paramAgent", null);
                this.set("isComboComptableEnabled", true);
            }
        },
        changeCheckTriAgent() {
            if (this.paramTriMajeurAgent) {
                this.set("paramTriMajeurComptable", false);
                this.set("isComboComptableEnabled", false);
                this.set("paramComptable", null);
                this.set("isComboAgentEnabled", true);
            }
        },
        selectAffaireWithoutLab() {
            //j'ai besoin que du AFFA_ID, pas besoin de AFFA_LIB dans la vue listRelanceFactureParContractant.html
            this.selectAffaire("AFFA_ID", "");
        },
        selectAyantDroit: function () {
            MvvmListSelector_Picker(
              this
            , urlAyDroitListe
            , "MvvmSelector_AyDroitEditionRelevDesOperCmptCour"
            , "Sélection d'un ayants droits"
            , "850px"
            , "350px"
            , false
            , true
            , {
                DataMember: "AYAN_ID",
                DataText: "AYANT_FULL_NAME",
                DataSelectionMember: "AYAN_ID",
                DataSelectionText: "AYANT_FULL_NAME"
            });
        },
        afterSelectAyantDroitFromRevenuPercus(dataItemSelected) {
            //MvvmSelector_AyDroitEditionRelevDesOperCmptCour
            if (this.get("AYAN_ID") != null) {
                this.set("paramTousLesAyantsDroit", false);
                this.set("paramTousLesTalents", false);
                this.set("TALE_ID", null);
                this.set("TALE_NOM", null);
                this.masqueAffaire();
                this.masqueTriMajeur();
            } else {
                this.masqueAffaire();
                this.masqueTriMajeur();
            }
        },
        afterSelectTalentFromRevenuPercus(dataItemSelected) {

            if (this.get("TALE_ID") != null) {
                this.set("paramTousLesTalents", false);
                this.set("paramTousLesAyantsDroit", false);
                this.set("AYAN_ID", null);
                this.set("AYANT_FULL_NAME", null);
                this.set("isAffaireEnabled", true)
                this.deMasqueTriMajeur();
            }
            else {
                this.masqueAffaire();
                this.masqueTriMajeur();
            }
        },
        agentInterneDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiAgentBaseUrl + "/ListeAgentByType",
                    data: { typeAgent: 'I' },
                    dataType: "json"
                }
            }
        }),
        comptableDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiContractantBaseUrl + "/ListContractantComptable",
                    dataType: "json"
                }
            }
        }),
        salaireDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServModeleParTypeRemu",
                    data: { typeRemu: 'SL' },
                    dataType: "json"
                }
            }
        }),
        droitAuteurDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServModeleParTypeRemu",
                    data: { typeRemu: 'DA' },
                    dataType: "json"
                }
            }
        }),
        indemniteDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServModeleParTypeRemu",
                    data: { typeRemu: 'IT' },
                    dataType: "json"
                }
            }
        }),
        produitFinanceDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServModeleParTypeRemu",
                    data: { typeRemu: 'PF' },
                    dataType: "json"
                }
            }
        }),
        redevanceDisqueDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServModeleParTypeRemu",
                    data: { typeRemu: 'RD' },
                    dataType: "json"
                }
            }
        }),
        mannequinDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServModeleParTypeRemu",
                    data: { typeRemu: 'RM' },
                    dataType: "json"
                }
            }
        }),
        autreDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServModeleParTypeRemu",
                    data: { typeRemu: 'RA' },
                    dataType: "json"
                }
            }
        }),
        isInputValid() {
            if (this.paramSalaire == null && this.paramDroitAuteur == null
                && this.paramIndemnite == null && this.paramProduitFinancier == null
                && this.paramredevanceDisque == null && this.paramMannequin == null
                && this.paramAutre == null) {
                this.validationMessage = "Veuillez sélectionner au moins un modéle.";
                return false;
            }
            /*If txtTalent <> "" And b Then
    If txtLibelleTalent = "" Then
        MessageStatus "La talent saisie n'existe pas."
        txtTalent.SetFocus
        b = False
    End If
End If*/
            if (this.paramTousLesAyantsDroit == false
                && this.paramTousLesTalents == false && this.TALE_ID == null
                && this.AYAN_ID == null) {
                this.validationMessage = "Vous devez sélectionner au mois un talent ou un ayant droit."
                return false;
            }
        },
        displayReportCrystal() {
            if (this.paramSalaire == null || this.paramDroitAuteur == null
               || this.paramIndemnite == null || this.paramProduitFinancier == null
               || this.paramredevanceDisque == null || this.paramMannequin == null
               || this.paramAutre == null) {
                showDialogYesNo("Les types de rémunération pour lesquels vous n'avez pas choisi de modéle n'apparaitrons pas dans le récapitulatif.Voulez-vous vraiment lancer cet état? ", callBackTypeRemu);
                //return false;
            }
            else {
                this.processReportCrystal();
            }
        },
        getLiblleTalent() {
            let itemId = this.TALE_ID;
            let self = this;
            setElemProgress("TALE_NOM", true);
            $.get({
                url: urlWebApiPickerItemBaseUrl + "/GetPickerItem",
                data: { itemType: "talent", itemId: itemId, itemMember: "TALE_NOM" },
                success: function (response) {
                    setElemProgress("TALE_NOM", false);
                    if (response.LibellePicker == null)
                        generateWithModal("code de regroub. non valide ", "error");
                    else
                        self.set("TALE_NOM", response.LibellePicker);
                }
            });
        }
           , changeParamInitModele() {
               this.set("paramSalaire", null)
               this.set("paramDroitAuteur", null)
               this.set("paramIndemnite", null)
               this.set("paramProduitFinancier", null)
               this.set("paramredevanceDisque", null)
               this.set("paramMannequin", null)
               this.set("paramAutre", null)
           }


    };

    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportlistRecapRevenus");
}
//MCA : toDO
function callBackTypeRemu(response) {
    if (response == false)
        return
    bindingReportViewModelObject.processReportCrystal();
}