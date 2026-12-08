var viewModelAffaireContrats = {};
var viewModelAffaireContratsClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isModeleContratEnabled: false,
    isCOTRClasser() {
        return this.COTR_DATE_CLAS != null
    },
    isCOTRNumeriser() {
        return this.COTR_DATE_NUME != null
    },
    isTypeContratResume() {
        return this.get("COTY_CODE") != "RES"
    },
    typeContratListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeContrat",
                dataType: "json"
            }
        }
    }),
    statutDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListStatutContrat",
                dataType: "json"
            }
        },
    }),
    cancel() {
        // Si on est en mode modification 
        if (this.IsNewContrat == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectContratAffaire();
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridAffaireContrats");
            $("div#ContratDetail").fadeOut();
        }
        //Scroller vers le haut de la page
        scrollUp();
    },
    typeDocContratChanged() {
        let listTypeContrat = new kendo.data.DataSource({
            data: this.typeContratListDataSource.data()
        });
        listTypeContrat.filter({ field: "COTY_CODE", operator: "eq", value: this.COTY_CODE });
        let selectedTypeContrat = listTypeContrat.view();
        if (selectedTypeContrat.length != 0) {
            let contratLibe = selectedTypeContrat[0].COTY_LIBE;
            this.set("COTR_DESC", contratLibe);
        }
        else this.set("COTR_DESC", null);
    },
    typeContratSelected(e) {
        // Ancienne valeur
        let typeContratOldValue = this.COTY_CODE;
        // Nouvelle valeur
        let typeContratNewValue = e.dataItem.COTY_CODE;
        var itemsDataAffaire = getKendoGrid("GridAffaireContrats").dataSource.data()
        itemsDataAffaire.forEach(function (item) {
            if (item.COTY_CODE == typeContratNewValue) {
                generateWithModal("Ce type de contrat existe déjà", "error");
                e.preventDefault();
                return;
            }
        });
    },
    selectModele() {
        if (this.COTY_CODE == null) {
            showDialogOk(" Le type de contrat est obligatoire ");
            return;
        }
        // fonction d'appel de fenêtre de sélectioon de modèle de contrat
        // codée dans ModeleContrat.js
        showModeleContratList("ListModeleContratAffaire")
    },
    controleSaisie() {
        if (!(this.COTY_CODE == "RES" || this.COTY_CODE == "CTN" || this.COTR_REDA == "Externe")) {
            if (this.MOCO_NOM == null) {
                showValidationError('Le nom du modèle est obligatoire');
                return false;
            }
            if (this.STTU_CODE == null) {
                showValidationError('Le statut est obligatoire');
                return false;
            }
        }
        return true;
    },
    notIsNewContrat() {
        if (this.get("isEditable"))
            return !this.get("IsNewContrat");
        else
            return false;
    },
    redactionChanged() {
        /*   If Action <> tacCreation Or optContrat(1).Value = True Then
                        cmdAttachement.Enabled = True
                    End If*/
        if (this.COTR_REDA == "Externe") {
            $("#filesContrat").data("kendoUpload").enable();
            this.set("isModeleContratEnabled", false);
            this.set("MOCO_NOM", null);
        }
        else {
            $("#filesContrat").data("kendoUpload").enable(false);
            this.set("isModeleContratEnabled", this.isEditable);
            this.set("cheminFichierLocal", null);
        }
    },
    databind() {

        kendo.ui.Upload.fn._supportsDrop = function () { return false; }
        $("#filesContrat").kendoUpload({
            localization: { select: "..." },
            async: {
                saveUrl: urlUploadLocalFileContratAffaire,
                autoUpload: false
            },
            showFileList: false,
            multiple: false,
            upload: onUploadLocalFichContrat,
            select: onSelectLocalFichContrat,
            success: onFileLocalSuccessContrat,
            enabled: false,
            // remove: onRemoveLocalFich,
        });
        this.redactionChanged();
    },
    beforeSave() {
        if (NeoValidate("div#ContratDetailView")) {
            if (this.controleSaisie()) {
                //Test existance du type document dans combobox sinon ajout
                if ($("#TypeDocumentCombo").data("kendoComboBox").selectedIndex == -1) {
                    showDialogYesNo("Ce type de document n'existe pas, voulez-vous l'ajouter ?", this.addTypeDocument);
                } else
                    this.save();  // post json to save to server database
                
            }
        } else {
            // Afficher les erreurs de validation standard
            showPopupValidationErrors(validator._errors);
        }
    },
    addTypeDocument: function (response) {
        if (response) {
            let typeCtrLibe = $("#TypeDocumentCombo").data("kendoComboBox").value();
            setElemProgress("ContratDetailView", true);
            let self = this;
            $.post({
                url: urlWebApiServiceBaseUrl + "/AddTypeDocument",
                data: "=" + typeCtrLibe,
                success: function (response) {
                    setElemProgress("ContratDetailView", false);
                    if (response == null) {
                        generateWithModal("Erreur lors de l'ajout de type document", "error")
                    } else {
                        $("#TypeDocumentCombo").data("kendoComboBox").dataSource.read();
                        viewModelAffaireContrats.set("COTY_CODE", response.COTY_CODE);
                        viewModelAffaireContrats.save();
                    }
                }
            })
        }
        else {
            return;
        }
    },
    //MCA
    //Recuperer le MOCO_ID et annexe1 depuis le tableau selectionné le 2 est le MOCO_ID et le 3 et l'annexe 1 
    ValeurModeleAffaire(MOCO_ID, COTR_ANN1, COTR_ANN2, COTR_ANN3) {
        this.set("MOCO_ID", MOCO_ID);
        this.set("COTR_ANN1", COTR_ANN1);
        this.set("COTR_ANN2", COTR_ANN2);
        this.set("COTR_ANN3", COTR_ANN3);
        setElemProgress("MOCO_NOM", true);
        setElemProgress("COTR_NOM_FICH", true);
        let self = this;
        $.post({
            url: urlValeurModeleAffaire,
            data: this.getJSON(),
            success: function (response) {
                setElemProgress("MOCO_NOM", false);
                setElemProgress("COTR_NOM_FICH", false);
                self.set("COTY_LIBE", response.contratAffaire.COTY_LIBE);
                self.set("MOCO_NOM", response.contratAffaire.MOCO_NOM);
                self.set("COTR_NOM_FICH", response.contratAffaire.COTR_NOM_FICH);
            }
        });
    },
    save: function () {
        // post json to save to server database
        ShowSpinner();
        let item = this.getJSON();
        let self = this;
        let currentSelectionId = item.COTR_ID;
        $.post({
            url: urlContratSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("Contrat displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    self.set("COTR_NOM_FICH", response.data.COTR_NOM_FICH);
                    self.set("COTR_ID", response.data.COTR_ID);

                    if (response.data.contratAction == "ModificationContrat") {
                        fnTraiterContrat(response.data);
                    }
                    else {
                        if (self.COTR_REDA == "Externe" || self.COTY_CODE == "RES" || self.COTY_CODE == "CTN") {
                            //  If optContrat(1).Value = True And txtCheminFichierLocal <> "" Then
                            {
                                if (self.cheminFichierLocal != null && self.COTR_REDA == "Externe")
                                    // upload 
                                    self.remplacerFichier();
                            }
                        }
                        // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                        // faire une sélection de dataRow une fois la grille chargée
                        RefreshGridWithArgs("GridAffaireContrats", "SelectDataRowOnLoad", "COTR_ID", currentSelectionId);
                        self.set('isEditable', false);
                        DataSaved();


                    }
                }
            }
        });
    },
    remplacerFichier: function () {
        let upload = $("#filesContrat").data("kendoUpload");
        upload.upload();
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js

        // Certaines dates, obligé de formater manuellement car ne contiennent pas
        // de préfixe DATE_ ni _DATE
        //        item.AFFA_DEBU_PREV = getJsonDate(item.AFFA_DEBU_PREV);

        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        return item; //return the copy to be serialized
    },

});
