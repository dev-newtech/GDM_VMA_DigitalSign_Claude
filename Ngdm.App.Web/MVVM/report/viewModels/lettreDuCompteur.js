// SST & MCA popupArgs si on lance la popup lettre du compteur avec un viewModel déjà préparé
bindReportLettreDuCompteurViewModel = function (popupArgs) {
    // Responsable passage config report
    viewModelReportDefinitionClass = {

        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                //paramètres de la requete
                { paramName: "paramDateDebut", paramValue: getJsonDate(this.paramDateDebut) },
                { paramName: "paramDateFin", paramValue: getJsonDate(this.paramDateFin) },
                { paramName: "paramListeDesPassages", paramValue: this.paramListeDesPassages },
                { paramName: "paramCompteurId", paramValue: this.paramCompteurId() },
                { paramName: "paramTypeClause", paramValue: this.paramTypeClause() },
                { paramName: "paramNumTexte", paramValue: this.paramNumTexte },
                //paramètres d'affichage pour l'édition
                { paramName: "paramOeuvreTitre", paramValue: this.paramOeuvreTitre() },
                { paramName: "paramLieu", paramValue: this.paramLieu },
                { paramName: "paramDate", paramValue: this.paramGetDate() },
                { paramName: "paramNomRaisonSociale", paramValue: this.paramNomRaisonSociale },
                { paramName: "paramAdresseLigne1", paramValue: this.paramAdresseLigne1 },
                { paramName: "paramAdresseLigne2", paramValue: this.paramAdresseLigne2 },
                { paramName: "paramAdresseLigne3", paramValue: this.paramAdresseLigne3 },
                { paramName: "paramCodePostal", paramValue: this.paramCodePostal },
                { paramName: "paramBureauDistributeur", paramValue: this.paramBureauDistributeur },
                { paramName: "paramPays", paramValue: this.paramPays },
                { paramName: "paramDestinataire", paramValue: this.paramDestinataire },
                { paramName: "paramNomTalent", paramValue: this.paramNomTalent() },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportName: "LettreDuCompteur",
                reportKendoTitle: "Lettre du compteur",
                reportParams: paramArray
            };
            return objReportConfig;
        }

    }
    // Responsable au contrôle IHM (View)

    viewModelReport = {
        selectedOeuvre: null,
        selectedTypeClause: null,
        selectedTalent: null,
        paramNumTexte: '',
        selectedCompteur: null,
        // Edition params -  Start
        paramNomRaisonSociale: '',
        paramAdresseLigne1: '',
        paramAdresseLigne2: '',
        paramAdresseLigne3: '',
        paramCodePostal: '',
        paramBureauDistributeur: '',
        paramPays: '',
        paramDestinataire: '',
        paramLieu: 'Paris',
        paramDate: kendo.parseDate(new Date()),
        paramListeDesTalents: false,
        paramListeDesPassages: false,
        OEUV_ID:"",
        OEUV_TITR:"",
        paramGetDate: function () {
            return kendo.toString(this.paramDate, "dd/MM/yyyy")
        },
        paramCompteurId: function () {
            if (this.selectedCompteur && this.selectedCompteur.ItemCode) {
                return this.selectedCompteur.ItemCode;
            } else {
                return "0";
            }
        },
        paramOeuvreId: function () {
            if (this.OEUV_ID == "") {
                return "0"
            }
            else { return this.OEUV_ID }
            
        },
        paramOeuvreTitre: function () {
            return this.OEUV_TITR
        },
        paramTypeClause: function () {
            if (this.selectedTypeClause) {
                return this.selectedTypeClause.TYCT_CODE;
            } else {
                return "";
            }
        },
        paramNomTalent: function () {
            if (this.selectedTalent) {
                return this.selectedTalent.ItemLabel;
            } else {
                return "";
            }
        },
        
        dataBind() {
            // SST & MCA 12/09/17 : actualier au chargement la liste des talents
            this.typeClauseChanged();
        },

        // Edition params -  End
         selectOeuvre: function () {
            /*
      viewModel, urlList, listMode, popupTitle,
    popupWidth, popupHeight, selectionDisabled,
    showSelectionText, dataItemSelector_Bindings           
            */
            MvvmListSelector_Picker(
                  this
                , urlOeuvreListe
                , "MvvmSelector_Oeuvre"
                , "Oeuvres : Sélection",
                "1150px",
                "600px",
                false,
                true,
                {
                    DataMember: "OEUV_ID",
                    DataText: "OEUV_TITR",
                    DataSelectionMember: "OEUV_ID",
                    DataSelectionText: "OEUV_TITR"
                });
        },
        typeClauseDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListTypeCompteur",
                    dataType: "json"
                }
            }
        }),
        compteurDataSource: new kendo.data.DataSource({}),
        listTalentDataSource: new kendo.data.DataSource({}),
        textDataSource: new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiCompteurBaseUrl + "/LettreCompteur_Read",
                    dataType: "json"
                }
            }
        }),
       
        onChange: function () {
       
            if (this.paramOeuvreId()!="0") {
                let self = this;
                $.get(
                         url = urlWebApiOeuvreBaseUrl + "/GetOeuvreInfo",
                         data = {
                             idOeuvre: self.paramOeuvreId()
                         },
                         success = function (data) {
                             //console.log('data',data)
                             self.set("paramNomRaisonSociale", data.CONT_NOM);
                             self.set("paramAdresseLigne1", data.CONT_ADR1);
                             self.set("paramAdresseLigne2", data.CONT_ADR2);
                             self.set("paramAdresseLigne3", data.CONT_ADR3);
                             self.set("paramCodePostal", data.CONT_CODE_POSTAL);
                             self.set("paramBureauDistributeur", data.CONT_VILLE);
                             self.set("paramPays", data.CONT_NOM_PAYS);
                             self.set("paramDestinataire", data.DESTINATAIRE);
                         });
            }
        },
        typeClauseChanged: function () {
            this.set('listTalentDataSource', new kendo.data.DataSource({
                transport: {
                    read: {
                        url: urlWebApiTalentBaseUrl + "/ListTalentByTypeClause",
                        data: {
                            typeClause: this.paramTypeClause(),
                            idOeuvre: this.paramOeuvreId()
                        },
                        dataType: "json"
                    }
                }
            }));

            this.set('compteurDataSource', new kendo.data.DataSource({
                transport: {
                    read: {
                        url: urlWebApiCompteurBaseUrl + "/ListCompteurByTypeClause",
                        data: {
                            typeClause: this.paramTypeClause(),
                            idOeuvre: this.paramOeuvreId()
                        },
                        dataType: "json"
                    }
                }
            }));

            //on coche la liste des passages si type de la clause = "Passages"
            let typeClauseIsPassage = this.paramTypeClause().toUpperCase() == 'PAS';
            this.set("paramListeDesPassages", typeClauseIsPassage);
        },

        isInputValid: function () {
            //titre de l'oeuvre obligatoire
            if (this.paramOeuvreId() == "0") {
                this.validationMessage = "Titre de l'oeuvre ( Zone obligatoire )";
                return false;
            }
            //nom du contractant obligatoire
            if (this.paramNomRaisonSociale == "") {
                this.validationMessage = "Nom du contractant ( Zone obligatoire )";
                return false;
            }
            //1ère ligne d'adresse obligatoire
            if (this.paramAdresseLigne1 == "") {
                this.validationMessage = "1ère ligne d'adresse ( Zone obligatoire )";
                return false;
            }
            //code postal obligatoire
            if (this.paramCodePostal == "") {
                this.validationMessage = "Code postal ( Zone obligatoire )";
                return false;
            }
            //bureau distributeur obligatoire
            if (this.paramBureauDistributeur == "") {
                this.validationMessage = "Bureau distributeur ( Zone obligatoire )";
                return false;
            }
            //date de la lettre obligatoire
            if (!this.paramDate) {
                this.validationMessage = "Date de la lettre ( Zone obligatoire )";
                return false;
            }
            //type de la clause obligatoire
            if (this.paramTypeClause() == "") {
                this.validationMessage = "Type de la clause ( Zone obligatoire )";
                return false;
            }

            //numéro du texte obligatoire
            if (this.paramNumTexte == 0) {
                this.validationMessage = "l'intitulé du texte ( Zone obligatoire )";
                return false;
            }

            // Validation de la période
            if (this.paramListeDesPassages && !this.paramDateDebut) {
                this.validationMessage = "Date de début de la période de passage ( Zone obligatoire )";
                return false;
            }

            if (this.paramListeDesPassages && !this.paramDateFin) {
                this.validationMessage = "Date de fin de la période de passage ( Zone obligatoire )";
                return false;
            }

            return true;
        },
        openPopupLettre() {
            fnShowDialogReport("popuplettrecompteur", 2, { useSelection : true} );
        }

    };

    // Si on passe popupArgs, fisonner les props (Cible = viewModelReport)
    // SST & MCA 12/09/17 : https://developer.mozilla.org/fr/docs/Web/JavaScript/Reference/Objets_globaux/Object/assign
    if (popupArgs) {
        Object.assign(viewModelReport, popupArgs);
    }
   
    // bind panel detail to viewModel
    bindReportToViewModel(viewModelReportDefinitionClass, viewModelReport, "panelReportLettreDuCompteur");

    // Iniialisations éventuelles
    bindingReportViewModelObject.dataBind();
}