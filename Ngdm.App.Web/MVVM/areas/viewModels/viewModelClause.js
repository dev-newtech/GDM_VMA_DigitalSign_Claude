var viewModelClause = null;
var viewModelClauseClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    formTitle: function () {
        if (this.get("IsNewClause"))
            return "Nouvelle clause";
        else
            return kendo.format("Détail de la clause N° {0}", this.get("CLAU_ID"));
    },
    designation() {
        if (this.isTypeResultat()) {

            this.set('textDesignation', kendo.format("{0} - {1}", this.get('AFFA_TALE_NOM'), this.get('AFFA_ID')));
        }
        else {
            return this.get('textDesignation');
        }
    },
    isEditable: false,
    typeClauseDataSource: new
    kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeCompteur",
                dataType: "json"
            }
        }
    }),
    sousTypeClauseDataSource() {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListSousTypeCompteurByType",
                    dataType: "json",
                    data: {
                        typeCompteur:
                        this.get("TYCT_CODE")
                    }
                }
            }
        });
    },
    typeRemunerationDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeRemunerationClause",
                dataType: "json"
            }
        },
    }),
    statutClauseDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListStatut",
                dataType: "json"
            }
        },
    }),

    isStatutEncours() {
        if (this.get('isEditable') == false) {
            return true
        }
        else {
            return (this.get('STCL_CODE') == 'COU')
        }
    },

    isTypeResultat() {
        return (this.get('TYCT_CODE') == 'RES' || this.get('isEditable') == false);
    },
    isTypeEntree() {
        return (this.get('TYCT_CODE') == 'ENT' && this.get('isEditable') == true)
    },
    isRegleBoolChecked() {
        return (this.get('CLAU_REGL_AUTO_BOOL') == true && this.get('isEditable') == true)
    },
    onChangeTypeCptr() {
        if (this.get('TYCT_CODE') != 'ENT') {
            this.set('CLAU_REGL_AUTO_BOOL', false);
        }
        if (this.isTypeResultat()) {

            this.set('CLAU_DESI', kendo.format("{0} - {1}", this.get('AFFA_TALE_NOM'), this.get('AFFA_ID')));
        }
        else {
            this.set('CLAU_DESI', '')
        }


    },
    onChangeRegAuto() {
        if (this.get('CLAU_REGL_AUTO_BOOL') == false) {
            for (let i = 1; i < 9; i++) {
                this.set('CLAU_SEU' + i, '');
                this.set('CLAU_MON' + i, '');
                this.set('CLAU_VUN' + i, '');
            }
        }

    },

    selectCompteur() {
        if (!this.get('TYCT_CODE') || !this.get('STCO_CODE')) {
            let message = "Vous devez séléctionner un type et un sous-type !"
            showDialogOk(message);
            return;
        }
        /*
function MvvmListSelector_Picke
r(viewModel, urlList, listMode, popupTitle,
    popupWidth, popupHeight, selectionDisabled,
    showSelectionText, dataItemSelector_Bindings, sourceCritere) {          
        */
        //MvvmListSelector_Picker(
        //      this
        //    , urlCompteurListe
        //    , "MvvmSelector_ListCompteurClause"
        //    , "Clause : Sélection de compteur",
        //    "1150px",
        //    "600px",
        //    false,
        //    false,
        //    {
        //        DataMember: "CPTR_ID",
        //        DataText: "CPTR_ID",
        //        DataSelectionMember: "CPTR_ID",
        //        DataSelectionText: "CPTR_ID"
        //    });
        //this.set('recupTvaDefault', true);
        //MCA 11/12/2017
        //    let popupTitle = kendo.format("Décomptes de la clause N° {0}"
        //, currentClause.CLAU_ID);
        let popupTitle = "Liste : Compteur ";
        navigationContext.loadUrlPopup(urlCompteurDeatilListe, { itemId: this.OEUV_ID, listMode: "ListClauseCompteurWithSelection" }, popupTitle, 1200, 1000);
    },
    controleSaisie() {
        if (this.get('TYCT_CODE') != 'RES' && !this.get('CPTR_ID')) {
            showValidationError('Veuillez renseigner un N° de Compteur!');
            return false;
        }


        for (let i = 1; i < 9; i++) {
            if (this.get('CLAU_SEU' + i) == -1 && this.get('CLAU_SEU' + (i + 1)) > 0) {
                showValidationError('Auncun seuil ne peut être saisi aprés un -1 (+)');
                return false
                break;
            }

            if (this.get('CLAU_SEU' + i) == null && (this.get('CLAU_MON' + i) || this.get('CLAU_VUN' + i))) {
                showValidationError('Un seuil doit être saisi');
                return false;
                break;
            }
            if (this.get('CLAU_SEU' + i) && this.get('CLAU_MON' + i) == null && this.get('CLAU_VUN' + i) == null) {
                showValidationError('Un montant ou une valeur unitaire est obligatoire lorsqu\'un seuil est défini');
                return false;
                break;
            }
            if (this.get('CLAU_SEU' + i) && this.get('CLAU_MON' + i) && this.get('CLAU_VUN' + i)) {
                showValidationError('Un montant et une valeur unitaire ne peuvent pas être saisis simultanément');
                return false;
                break;
            }
            if (toDecimalValue(this.get('CLAU_SEU' + (i + 1)) != -1)) {
                if (toDecimalValue(this.get('CLAU_SEU' + i)) > toDecimalValue(this.get('CLAU_SEU' + (i + 1)))
                    && this.get('CLAU_SEU' + i)
                    && this.get('CLAU_SEU' + (i + 1))) {
                    showValidationError('Les seuils doivent être croissants !');
                    return false;
                    break;
                }
            }

            if (toDecimalValue(this.get('CLAU_SEU' + (i + 1)) != -1)) {
                if (this.get('CLAU_SEU' + i) > this.get('CLAU_SEU' + (i + 1))
                    && this.get('CLAU_SEU' + i)
                    && this.get('CLAU_SEU' + (i + 1))) {
                    showValidationError('Les seuils doivent être croissants !');
                    return false;
                    break;
                }
            }
        }
        return true;
    },

    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML required et validationMessage)
        if (NeoValidate("div#clauseView")) {
            if (this.controleSaisie()) {
                // post json to save to server database
                this.save();
            }
        } else {
            // Afficher les erreurs de validation standard
            showPopupValidationErrors(validator._errors);
        }
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        //let currentSelectionId = item.CLAU_ID;
        $.post({
            url: urlClauseAffaireSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    console.log('response', response)
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    //if (currentSelectionId == 0) {
                    let currentSelectionId = response.itemId;
                    //}
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridClauseAffaire", "SelectDataRowOnLoad", "CLAU_ID", currentSelectionId);
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewClause == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectClauseAffaire(); // codée dns Clause.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridClauseAffaire");
            // Cacher la zoe détails
            $("div#clauseAffaireDetail").fadeOut();
        }
        scrollUp();
    },
    getJSON: function () {
        // SST  : Ne pas oublier tous les champs calculés de mettre à jour le vrai champs
        // ....

        let item = this.toJSON(); //easy way to get a clean copy
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        //item.CLAU_DESI = this.designation();
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        item.CLAU_VUN1 = toJsonDecimal(item.CLAU_VUN1, 5);
        item.CLAU_VUN2 = toJsonDecimal(item.CLAU_VUN2, 5);
        item.CLAU_VUN3 = toJsonDecimal(item.CLAU_VUN3, 5);
        item.CLAU_VUN4 = toJsonDecimal(item.CLAU_VUN4, 5);
        item.CLAU_VUN5 = toJsonDecimal(item.CLAU_VUN5, 5);
        item.CLAU_VUN6 = toJsonDecimal(item.CLAU_VUN6, 5);
        item.CLAU_VUN7 = toJsonDecimal(item.CLAU_VUN7, 5);
        item.CLAU_VUN8 = toJsonDecimal(item.CLAU_VUN8, 5);

        item.CLAU_MON1 = toJsonDecimal(item.CLAU_MON1);
        item.CLAU_MON2 = toJsonDecimal(item.CLAU_MON2);
        item.CLAU_MON3 = toJsonDecimal(item.CLAU_MON3);
        item.CLAU_MON4 = toJsonDecimal(item.CLAU_MON4);
        item.CLAU_MON5 = toJsonDecimal(item.CLAU_MON5);
        item.CLAU_MON6 = toJsonDecimal(item.CLAU_MON6);
        item.CLAU_MON7 = toJsonDecimal(item.CLAU_MON7);
        item.CLAU_MON8 = toJsonDecimal(item.CLAU_MON8);

        //YTR: Ticket 595
        item.CUMUL = toJsonDecimal(item.CUMUL);
        item.CPTR_CUMU_BENE = toJsonDecimal(item.CPTR_CUMU_BENE);
        item.CLAU_DECO_BENE = toJsonDecimal(item.CPTR_DECO_BENE);

        //YTR: Ticket 605
        item.CPTR_CUMU_COUT = toJsonDecimal(item.CPTR_CUMU_COUT);
        //AMA: Ticket 790
        item.CptPassages = toJsonDecimal(item.CptPassages);
        //item.CPTR_CUMU_ENTR = toJsonDecimal(item.CPTR_CUMU_ENTR);
        //item.CptPassages = toJsonDecimal(item.CptPassages);
        //item.CPTR_CUMU_MONT_HERT = toJsonDecimal(item.CPTR_CUMU_MONT_HERT);
        //item.CPTR_CUMU_HERT = toJsonDecimal(item.CPTR_CUMU_HERT); 



        // SST & NBA 07/07/2017
        // Cauchemar javascript decimal values lots du post ajax
        // sont à null côté Controller
        //item.FARE_MONT_BRUT_HT = toJsonDecimal(item.FARE_MONT_BRUT_HT);
        //item.FARE_TVA_TAUX = toJsonDecimal(item.FARE_TVA_TAUX);
        //item.FARE_MONT_TVA = toJsonDecimal(item.FARE_MONT_TVA);
        //item.FARE_MONT_TTC = toJsonDecimal(item.FARE_MONT_TTC);

        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});