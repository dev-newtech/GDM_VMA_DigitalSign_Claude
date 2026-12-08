var viewModelDecompte = null;
var viewModelDecompteClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isEditable: false,
    formTitle: function () {
        if (this.IsNewDecompte)
            return kendo.format("Nouveau décompte");
        else
            return kendo.format("Décompte numéro {0}", this.DECO_RANG);
    },
    controleSaisie: function () {
        return true
    },

    modeCommissionnementDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListModeCommissionnement",
                dataType: "json"
            }
        }
    }),

    typeRemunerationDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeRemunerationClause",
                dataType: "json"
            }
        }
    }),
    calculAutomatiqueMontantHTCommission() {
        //   If (txtRemunerationTalent.Text = 0 Or txtRemunerationTalent.Text = "") Or _
        //        (txtTauxComm.Text = 0 Or txtTauxComm.Text = "") Or _
        //        cboMode.Text = STI_MODE_COMM_SANS_LIB Or cboMode.Text = "" Then
        //    txtMontComm.Text = "0"
        //ElseIf cboMode.Text = STI_MODE_COMM_INCLUSE_LIB Then
        //    txtMontComm.Text = Format((ConvertEnMontant(txtRemunerationTalent.Text) * ConvertEnMontant(txtTauxComm.Text)) / (100 - ConvertEnMontant(txtTauxComm.Text)), "0.00")
        //   Else
        //   txtMontComm.Text = Format((ConvertEnMontant(txtRemunerationTalent.Text) * ConvertEnMontant(txtTauxComm.Text)) / 100, "0.00")
        //   End If

        if ((this.DECO_REMU_TALE == 0 || this.DECO_REMU_TALE == "")
            || (this.DECO_COMM_TAUX == 0 || this.DECO_COMM_TAUX == "")
            || (this.DECO_COMM_MODE == "S" || this.DECO_COMM_MODE == "")) {
            this.set("DECO_COMM_MONT", 0);
        } else if (this.DECO_COMM_MODE == "I") {
            let montant = toDecimalValue(toDecimalValue(this.DECO_REMU_TALE) * toDecimalValue(this.DECO_COMM_TAUX) / (100 - toDecimalValue(this.DECO_COMM_TAUX)))
            this.set("DECO_COMM_MONT", montant);
        }
        else {
            let montant = toDecimalValue(toDecimalValue(this.DECO_REMU_TALE) * toDecimalValue(this.DECO_COMM_TAUX) / 100)
            this.set("DECO_COMM_MONT", montant);
        }
    },
    selectCompte() {
        if (!this.get('DECO_DATE')) {
            let message = "La date du décompte est incorrecte !"
            showDialogOk(message);
            return;
        }
        MvvmListSelector_Picker(
             this
           , urlComptageListe
           , "MvvmSelector_ListComptage"
           , "Décompte : Sélection d'un compte",
           "1250px",
           "900px",
           false,
           false,
           {
               DataMember: "CMPT_RANG",
               DataText: "CMPT_RANG",
               DataSelectionMember: "CMPT_RANG",
               DataSelectionText: "CMPT_RANG"
           });

        //let popupTitle = "Liste : Compte ";
        //navigationContext.loadUrlPopup(urlComptageListe, { listMode: "ListComptageWithSelection" }, popupTitle, 1200, 1000,2);

    },
    isActifBtnCalcul() {
        //ne marcha pas s'il n' y a pas de réactivité => this.get('iseditable')
        return ((this.get('TYCT_CODE') == 'ENT') && (this.get('isEditable') == true))
    },
    isTypeCompteurMontantBase() {

        let typeCompteur = this.get('TYCT_CODE');
        if (this.get('isEditable')) {
            switch (typeCompteur) {
                case "ENT":
                    return true
                    break;
                case "PAS":
                    return false
                    break;
                case "RES":
                    return false
                    break;
            }
        }
        else { return true; }
    },
    isTypeCompteurIdCompte() {
        let typeCompteur = this.get('TYCT_CODE');
        if (this.get('isEditable')) {
            switch (typeCompteur) {
                case "ENT":
                    return false
                    break;
                case "PAS":
                    return true
                    break;
                case "RES":
                    return false
                    break;
            }
        }
        else { return true; }
    },
    compteChanged(dataItemSelected) {
        let self = this;
        //dataItemSelected= compte
        //Le traitement $.post est à faire que pour STI_TYPE_COMPTEUR_ENTREES 
        this.set('DECO_NOMB', dataItemSelected.CMPT_ENTR);
        switch (dataItemSelected.CPTR_TYCT_CODE) {
            case "ENT":

                setElemProgress("DECO_REMU_TALE", true);
                setElemProgress("DECO_COMM_MONT", true);

                $.post({
                    url: urlDecompteCalculRamuTale,
                    data: this.getJSON(),
                    success: function (response) {
                        //HideSpinner();
                        // Récupération de la rému brute talent
                        setElemProgress("DECO_REMU_TALE", false);
                        setElemProgress("DECO_COMM_MONT", false);
                        if (response.success == false) {
                            displaySaveErrors(response.errors);
                        } else {
                            /* MCA 17/08/ 2017 => fait

                                txtNombre.Text = tCompte.CumulEntrees--> [CMPT_ENTR] Voir avec SST (* : on verra la solution)
                                //calcul de la rému brute talent
                                tDetail = cDecompte.CalculRemunerationBruteTalent(szIdClause, tCompte.CumulEntrees)
                                txtRemunerationTalent.Text = TesterNull(tDetail.RemunerationAappeler, "0")
                                txtMontComm.Text = ""

                            */
                            let dataItem = response.dataItem;
                            self.set('DECO_NOMB', dataItemSelected.CMPT_ENTR);

                            self.set('DECO_REMU_TALE', dataItem.RemunerationAappeler);
                            self.set('DECO_COMM_MONT', "");
                        }
                    }
                });
                break;

            case "PAS":
                /*
            ' cas des passages : saisi par l'utilisateur
                txtRemunerationTalent.Text = ""
                txtMontComm.Text = ""

                */

                self.set('DECO_REMU_TALE', "");
                self.set('DECO_COMM_MONT', "");
                break;

            case "RES":
                /* MCA => fait le 17/08/2017
                txtMontantReference.Text = tCompte.Benefices [CMPT_BENE] --> Voir avec SST (* : on verra la solution)
                txtRemunerationTalent.Text = ""
                txtMontComm.Text = ""
                */
                self.set('DECO_REFE', dataItemSelected.CMPT_BENE);
                self.set('DECO_REMU_TALE', "");
                self.set('DECO_COMM_MONT', "");
                break;
        }
    },
    voirRegle() {
        //MCA : 15/02/2018 ticket :http://nbconseil-helpdesk.com/cockpit/tickets/edit/178
        showDialogOk(this.DECO_CLAU_TEXT)

    },
    cumulPrecedent: function () {
        let itemId;
        if (currentDataField("GridClause", "CLAU_ID") == null) {
            itemId = currentDataField("GridClauseAffaire", "CLAU_ID");
        }
        else {
            itemId = currentDataField("GridClause", "CLAU_ID");
        }
        showListCumulsClause(itemId);
    },
    detailCalculAuto() {
        let urlPopup = urlMvvmViewsPopupBaseUrl + "/CalculRemuTalent.html";
        $.post({
            url: urlDecompteCalculRamuTale,
            data: this.getJSON(),
            success: function (response) {
                let dataItem = response.dataItem;
                navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupCalculRemuTalent', dataItem, 'Détail du calcul', 1150, 580, 2);
            }
        });
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#decompteView")) {
            // post json to save to server database
            this.controleSaisieAvecForcage();
        }
    },

    controleSaisieAvecForcage() {
        let item = this.getJSON();
        $.post({
            url: urlDecompteSaisieForcage,
            data: item,
            success: function (rules) {
                if (rules && rules.length > 0) {
                    // S'il y a certaines règles de saisie avec forçage, 
                    // il faut les faire accepter toutes par l'utilisateur
                    // avant de procéder à la sauvegarde
                    let rulesSummary = "";
                    rules.forEach(function (elem) { rulesSummary += elem.Message + "<br>"; });
                    rulesSummary += "Voulez-vous continuer avec ce compte ?";
                    showDialogOkCancel(rulesSummary, saveDecompteData, rules);
                } else {
                    // Si aucune règle de saisie avec forçage n'a été renvoyée
                    // Appeler le traitement d'écriture dans la base de données
                    saveDecompteData();
                }
            }
        });
    },
    save: function () {
        // post json to save to server database
        setElemProgress("decompteView", true);
        let item = this.getJSON();
        let currentSelectionId = item.DECO_ID;
        $.post({
            url: urlDecompteSave,
            data: item,
            success: function (response) {
                setElemProgress("decompteView", false);
                if (response.success == false) {
                    console.log("decompte displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridDecompte", "SelectDataRowOnLoad", "DECO_ID", currentSelectionId);
                    viewModelDecompte.set('isEditable', false);
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewDecompte == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectDecompte(); // codée dns Comptage.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridDecompte");
            // Cacher la zoe détails
            $("div#decompteDetail").fadeOut();

        }
        scrollUp();
    },
    getJSON: function () {


        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        item.DECO_REMU_TALE = toJsonDecimal(item.DECO_REMU_TALE);
        item.DECO_CLAU_VUN1 = toJsonDecimal(item.DECO_CLAU_VUN1, 3);
        item.DECO_CLAU_VUN2 = toJsonDecimal(item.DECO_CLAU_VUN2, 3);
        item.DECO_CLAU_VUN3 = toJsonDecimal(item.DECO_CLAU_VUN3, 3);
        item.DECO_CLAU_VUN4 = toJsonDecimal(item.DECO_CLAU_VUN4, 3);
        item.DECO_CLAU_VUN5 = toJsonDecimal(item.DECO_CLAU_VUN5, 3);
        item.DECO_CLAU_VUN6 = toJsonDecimal(item.DECO_CLAU_VUN6, 3);
        item.DECO_CLAU_VUN7 = toJsonDecimal(item.DECO_CLAU_VUN7, 3);
        item.DECO_CLAU_VUN8 = toJsonDecimal(item.DECO_CLAU_VUN8, 3);
        item.DECO_CLAU_MON1 = toJsonDecimal(item.DECO_CLAU_MON1);
        item.DECO_CLAU_MON2 = toJsonDecimal(item.DECO_CLAU_MON2);
        item.DECO_CLAU_MON3 = toJsonDecimal(item.DECO_CLAU_MON3);
        item.DECO_CLAU_MON4 = toJsonDecimal(item.DECO_CLAU_MON4);
        item.DECO_CLAU_MON5 = toJsonDecimal(item.DECO_CLAU_MON5);
        item.DECO_CLAU_MON6 = toJsonDecimal(item.DECO_CLAU_MON6);
        item.DECO_CLAU_MON7 = toJsonDecimal(item.DECO_CLAU_MON7);
        item.DECO_CLAU_MON8 = toJsonDecimal(item.DECO_CLAU_MON8);
        item.DECO_REFE = toJsonDecimal(item.DECO_REFE);
        item.DECO_BASE = toJsonDecimal(item.DECO_BASE);
        item.DECO_BENE = toJsonDecimal(item.DECO_BENE);
        item.DECO_COMM_TAUX = toJsonDecimal(item.DECO_COMM_TAUX);
        //item.DECO_CLAU_SEU6 = toJsonDecimal(item.DECO_CLAU_SEU6,2);
        //item.DECO_CLAU_SEU7 = toJsonDecimal(item.DECO_CLAU_SEU7,2);
        //item.DECO_CLAU_SEU8 = toJsonDecimal(item.DECO_CLAU_SEU8,2);
        item.DECO_COMM_MONT = toJsonDecimal(item.DECO_COMM_MONT);
        item.DECO_REMU_APPE = toJsonDecimal(item.DECO_REMU_APPE);
        item.DECO_COMM_APPE = toJsonDecimal(item.DECO_COMM_APPE);
        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});