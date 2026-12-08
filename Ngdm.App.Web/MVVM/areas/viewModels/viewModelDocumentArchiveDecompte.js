var viewModelDocumentArchiveDecompte = null;
var viewModelDocumentArchiveDecompteClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    formTitleDoc: function () {
        return kendo.format("Document N° {0}", this.DOAR_ID);
    },

    databind() {
        this.RoleDocumentcbo();
        this.onDoc_ElectroniqueChange();
        if (this.OptTypeDoc == "" || this.OptTypeDoc == null)
            this.set("OptTypeDoc", "Tous");
    },
    isFiltreTypeDocEnabled() {
        return (!this.get("isEditable"));
    },
    typeClasseurListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListClasseur",
                dataType: "json"
            }
        }
    }),

    //List des type document Decompte pour la combo Type de document
    typeDocumentDecompteListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeDocumentDecompte",
                dataType: "json"
            }
        }
    }),

    //on change typeDoc, refraichir la list des documents selon critere de selection choisi("Tous","Decompte","autre")
    //affecté dans listReadParams.js JsParamsListRead_GestionArchives_ListDocumentDecompte()
    OptTypeDocChanged: function () {
        RefreshGrid("GridDocumentArchiveDec");
    },

    //Remplir le dropdownList du Role 
    RoleDocumentDecompteDataSource: [{ text: "Aucun", value: "Aucun" },
                                    { text: "Complement", value: "Complement" }],


    isRoleEnabled() {
        if (this.get("TYDD_CODE") != null)
            return this.get("isEditable");
        return false;
    },
    onRoleChanged() {
        if (this.get("RoleDocument") == "Complement") {
            this.set("DOAA_A_COMPLEMENT", "O");
        }
        else {
            this.set("DOAA_DATE_CLASS_ANCIEN_DOC", null);
            this.set("DocConcerner", null);
            this.set("DOAA_A_COMPLEMENT", "N");
        };
    },

    isDocConcernerEnabled() {
        return ((this.get("RoleDocument") == "Complement") && this.get("isEditable"))
    },


    onTypeDocSelect() {
        this.set("RoleDocument", "Aucun");
    },
    //si le document selectionné n'a pas de complement 
    //on affecte "Aucun" à la combo Role
    RoleDocumentcbo: function () {
        if (this.DOAA_A_COMPLEMENT == "O") {
            this.set("RoleDocument", "Complement");
        } else {
            this.set("RoleDocument", "Aucun");
        }
    },

    //DataSource du combo DocConcerner enabled seulement si la valeur du combo Role est "Complement"
    DocConcernerDataSource() {
        if (this.get("RoleDocument") == "Complement") {
            return new kendo.data.DataSource({
                transport: {
                    read: {
                        url: urlWebApiRefDataBaseUrl + "/ListDocByTypeTaleSocClauseAndRang",
                        dataType: "json",
                        data: {
                            TypeDocumentDecompte: this.get("TYDD_CODE"),
                            idTalent: viewModelDecompte.TALE_ARCH_ID,
                            clauseID: viewModelDecompte.CLAU_ID,
                            decoRang: viewModelDecompte.DECO_RANG
                        }
                    }
                }
            })
        }
    },

    onDoc_ElectroniqueChange(e) {
        if (this.Is_Doc_Electronique) {
            //this.set("DOAA_NUME_STAT", "E");
            this.set("isNomFichElecVisible", true);
        } else
            this.set("isNomFichElecVisible", false)
    },



    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#DocumentArchiveDecView")) {
            if (this.controleSaisie()) {
                //Test existance du classeur dans combobox sinon ajout
                if ($("#ClasseurCombo").data("kendoComboBox").selectedIndex == -1) {
                    showDialogYesNo("Ce classeur n'existe pas, voulez-vous l'ajouter ?", this.AddClasseur);
                } else
                    this.save();
            }
        }
    },
    AddClasseur: function (response) {
        if (response) {
            let classCode = $("#ClasseurCombo").data("kendoComboBox").value();
            setElemProgress("DocumentArchiveDecList", true);
            let self = this;
            $.post({
                url: urlDocumentArchiveDecAddClasseur,
                data: { classeurCode: classCode },
                success: function (response) {
                    setElemProgress("DocumentArchiveDecList", false);
                    if (response.success == false) {
                        console.log("document Archive Add ClasseurErrors", response.errors);
                        displaySaveErrors(response.errors);
                    } else {
                        $("#ClasseurCombo").data("kendoComboBox").dataSource.read();
                        viewModelDocumentArchiveDecompte.set("CLASS_ID", response.dataItemID);
                        viewModelDocumentArchiveDecompte.save();
                    }
                }
            })
        }
        else {
            return;
        }
    },
    controleSaisie() {
        if ((this.get("RoleDocument") == "Complement") && (this.DOAA_DATE_CLASS_ANCIEN_DOC == null)) {
            showValidationError("Veuillez choisir le document à compléter !");
            return false;
        } else
            return true;

    },
    save: function () {
        // post json to save to server database
        let item = this.getJSON();
        let self = this;
        setElemProgress("DocumentArchiveDecList", true);
        $.post({
            url: urlDocumentArchiveDecSave,
            data: item,
            success: function (response) {
                setElemProgress("DocumentArchiveDecList", false);
                if (response.success == false) {
                    console.log("document Archive displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    let item = response.dataItem;
                    self.DOAR_ID = item.DOAR_ID;
                    if (!self.IsNewDoc_Archive_DEC) {
                        let appContext = ToGedAppContextDocumentDecompte("UPDATE_DOCUMENT", viewModelDossierArchiveDecompte.getJSON(), self.getJSON());
                        let result = CallGedAction(appContext)

                    } else {
                        let appContext = ToGedAppContextDocumentDecompte("ADD_DOCUMENT", viewModelDossierArchiveDecompte.getJSON(), self.getJSON());
                        let result = CallGedAction(appContext)

                    }

                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    if (self.DOAR_ID == 0) {
                        self.DOAR_ID = item.DOAR_ID;
                    }
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridDocumentArchiveDec", "SelectDataRowOnLoad", "DOAR_ID", self.DOAR_ID);

                    DataSaved();
                }
            }
        });
    },


    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewDoc_Archive_DEC == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectDocumentArchiveDecompte(); // codée dans DocumentArchiveDecompte.js
        } else {

            RefreshGrid("GridDocumentArchiveDec");
            $("div#DocumentArchiveDecompteDetail").fadeOut();
        }
        scrollUp();
    },
    getJSON: function () {

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        return item; //return the copy to be serialized
    }
});