var viewModelTalentDocument = null;
var viewModelTalentDocumentClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    typeDocumentListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeTalentDocument",
                dataType: "json"
            }
        }
    }),
    talentAffaireListDataSource() {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiAffaireBaseUrl + "/ListAffaireByIdTalent",
                    type: "GET",
                    data: {
                        idTalent: this.TALE_ID,
                        sociCode: this.SOCI_CODE,
                    },
                    dataType: "json",
                }
                , sort: {
                    field: "ItemCode",
                    dir: "asc"
                }
            },
            requestEnd: function (e) {
                console.log("nbr talent affaire", e);
            }
        })
    },
    affaGetLibelle(e) {
        let affaLibelle = "";
        console.log("affaGetLibelle", e)
        let combo = $("#affaireIdCombo").data("kendoDropDownList");
        let selectedValue = combo.value();
        if (!selectedValue) {
            this.set("AFFA_ID", null);
            this.set("AFFA_LIBE", null);
            return;
        }
        let selectedAffaire = filterDataSource(combo.dataSource, "ItemCode", selectedValue);
        if (selectedAffaire)
            affaLibelle = selectedAffaire.ItemLabel;
        this.set("AFFA_ID", selectedValue);
        this.set("AFFA_LIBE", affaLibelle);
    },
    formTitle() {
        return "Détail du document : " + this.TaleDoc_Nom;
    },
    //isModeModif() {
    //    return (this.get("IsNewTalentDocument") == false && this.get("isEditable"))
    //},
    dataBind() {
        kendo.ui.Upload.fn._supportsDrop = function () { return false; }
        $("#filesDocumentTalent").kendoUpload({
            localization: { select: "..." },
            async: {
                saveUrl: urlUploadLocalFileTalentDocument,
                autoUpload: false
            },
            showFileList: false,
            multiple: false,
            upload: onUploadTalentDocumentLocalFich,
            select: onSelectLocalFichTalentDocument,
            success: onFileTalentDocumentLocalSuccess,
        });

    },
    beforeSave: function () {
        //// Validation par défaut (basée sur les attributs HTML required et validationMessage)
        if (NeoValidate("div#talentDocumentView")) {
            //Test existance du type document dans combobox sinon ajout
            if ($("#TypeDocumentCombo").data("kendoComboBox").selectedIndex == -1) {
                showDialogYesNo("Ce type de document n'existe pas, voulez-vous l'ajouter ?", this.addTypeDocument);
            } else
                this.save();  // post json to save to server database
        } else {
            // Afficher les erreurs de validation standard
            showPopupValidationErrors(validator._errors);
        }
    },
    addTypeDocument: function (response) {
        if (response) {
            let typeDocLibe = $("#TypeDocumentCombo").data("kendoComboBox").value();
            setElemProgress("talentDocumentView", true);
            let self = this;
            $.post({
                url: urlWebApiTalentBaseUrl + "/AddTypeDocument",
                data: "=" + typeDocLibe,
                success: function (response) {
                    setElemProgress("talentDocumentView", false);
                    if (response == null) {
                        generateWithModal("Erreur lors de l'ajout de type document", "error")
                    } else {
                        $("#TypeDocumentCombo").data("kendoComboBox").dataSource.read();
                        viewModelTalentDocument.set("TDTY_CODE", response.TDTY_CODE);
                        viewModelTalentDocument.save();
                    }
                }
            })
        }
        else {
            return;
        }
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let self = this;
        let item = this.getJSON();
        let currentSelectionId = item.TaleDoc_ID;
        $.post({
            url: urlTalentDocumentSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    console.log('response', response)
                    let currentSelectionId = response.itemId;
                    if (self.TaleDoc_Nom != null) {
                        if (self.IsNewTalentDocument) {
                            self.uploaderFile();
                        } else {
                            let previousFileName = currentDataField("GridTalentDocuments", "TaleDoc_Nom");
                            //Test s'il a modifier le document à uploader
                            if (self.TaleDoc_Nom != previousFileName) {
                                self.uploaderFile();
                            }
                        }
                    }
                    //self.set("isModeModif", false);
                    RefreshGridWithArgs("GridTalentDocuments", "SelectDataRowOnLoad", "TaleDoc_ID", currentSelectionId);
                    DataSaved();
                }
            }
        });
    },
    uploaderFile() {
        let upload = $("#filesDocumentTalent").data("kendoUpload");
        upload.upload();
    },
    cancel: function () {
        //Si on est en mode modification 
        if (this.IsNewTalentDocument == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            fnSelectTalentDocument(); // codée dns Clause.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridTalentDocuments");
            // Cacher la zoe détails
            $("div#talentDocumentDetail").fadeOut();
        }
        scrollUp();
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        return item; //return the copy to be serialized
    }
});