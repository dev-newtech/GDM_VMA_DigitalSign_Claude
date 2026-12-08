var viewModelDocumentArchive = null;
var viewModelDocumentArchiveClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    formTitleDoc: function () {
        return kendo.format("Document N° {0}", this.DOAR_ID);
    },
    isbtnNumeriseEnabled() {
        if (this.get('DocumentArchiveAction') == "CreationDocumentArchive")
            return false;
        else return (this.get('isEditable'));
    },
    isDateClassAffaireEnabled() {
        if (this.get('IsNewDoc_Archive'))
            return false
        else
            return this.get('isEditable')
    },
    isTypeDocAFFEnabled: false,
    typeDocChanged() {
        let self = this;
        if ($("#TypeContratCombo").data("kendoComboBox").selectedIndex != -1) {
            if (this.COTY_CODE != null && viewModelDossierArchive.DOSS_AFFA_ID != null)
                this.set("DOSS_AFFA_ID", viewModelDossierArchive.DOSS_AFFA_ID);
            setElemProgress("DOAR_DESC", true);
            $.post({
                url: urlAfterCboTypeDocChanged,
                data: this.getJSON(),
                success: function (response) {
                    setElemProgress("DOAR_DESC", false);
                    if (self.DOSS_AFFA_ID != null) {
                        if (response.dataRule.Message != null) {
                            // && response.dataRule.Message.length > 0
                            showDialogOk(response.dataRule.Message);
                            return;
                        }
                        else {
                            if (response.dataItem.isDocumentExisteGdm) {
                                self.set("DOAR_DATE_DOCU", response.dataItem.DOAR_DATE_DOCU);
                                self.set("DOAR_DESC", response.dataItem.COTY_LIBE);
                                self.set("DOAR_COMM", response.dataItem.DOAR_COMM);
                            }
                            else {
                                if (!self.DOAR_DESC) {
                                    self.set("DOAR_DESC", response.dataItem.COTY_LIBE)
                                }
                            }
                        }
                    }
                    else {
                        if (!self.DOAR_DESC) {
                            self.set("DOAR_DESC", response.dataItem.COTY_LIBE)
                        }
                    }
                }
            });
        } else {
            //vider les champs 
            self.set("DOAR_DATE_DOCU", null);
            self.set("DOAR_DESC", null);
            self.set("DOAR_COMM", null);

        }
    },

    typeContratListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeContrat",
                dataType: "json"
            }
        }
    }),
    visualiserDossMandat() {
        //currentUserProfile.UserLogin
        let appContext = {
            UseKendoWindow: false,
            ClientApp: 'GDM',
            OPER_CODE_GDM: currentUserProfile.UserLogin,
            OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
            TenantID: currentUserProfile.UserSocieteLoginId,
            UseCase: "PREVIEW_FOLDER",
            dIdTal: this.TALE_ARCH_ID,
            dType: this.DOSS_TYPE,
            dRang: this.DOSS_RANG,
            dNomTal: this.TALE_ARCH_NOM,
            dPrenTal: this.TALE_ARCH_PREN,
            dTitOeuv: this.DOSS_TITR_OEUV,


        };
        //    ViewGedAction(currentUserProfile.UserLogin, currentUserProfile.User_MDP_WEB, 'PREVIEW_FOLDER', this.TALE_ARCH_ID, this.DOSS_RANG,
        //this.TALE_ARCH_NOM, this.TALE_ARCH_PREN, this.DOSS_TITR_OEUV,
        //null, this.DOSS_TYPE);
        ViewGedAction(appContext);
    },
    afterSelectContratPourArchive(dataItemSelected) {
        /*'Si un document Word est rattaché au 'contrat' Gdm impossible de modifier le type
        If cContrat.DocGdm(IdAffaire, frmListeDocuments.TypeDocument) Then
        frmListeDocuments.cboRef.Enabled = False
        End If
    */
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        $.post({
            url: urlFindDocAttachedToContrat,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.data != null) {
                    if (response.data.isDocAttachedTpContrat)
                        self.set("isTypeDocAFFEnabled", false);
                    else
                        self.set("isTypeDocAFFEnabled", true);
                }
                else
                    self.set("isTypeDocAFFEnabled", true);
            }
        });

    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#DocumentArchiveAffView")) {
            if (this.DocumentArchiveAction == "ModificationDocumentArchive") {
                let appContext = ToGedAppContext("UPDATE_DOCUMENT", viewModelDossierArchive.getJSON(), this.getJSON());
                var result = CallGedAction(appContext)
                if (result) {
                    this.save();
                }
            } else if (this.DocumentArchiveAction == "CreationDocumentArchive") {
                setElemProgress("DocumentArchiveAffView", true);
                let appContext = ToGedAppContext("ADD_DOCUMENT", viewModelDossierArchive.getJSON(), this.getJSON());
                var result = CallGedAction(appContext)
                setElemProgress("DocumentArchiveAffView", false);
                if (result) {
                    console.log("kendoComboBox " + $("#TypeContratCombo").data("kendoComboBox"));
                    //Test existance du type document dans combobox sinon ajout
                    if ($("#TypeContratCombo").data("kendoComboBox").selectedIndex == -1) {
                        showDialogYesNo("Ce type de document n'existe pas, voulez-vous l'ajouter ?", this.addTypeDocument);
                    } else
                        this.save();
                }
            }
            //else this.save();
        }
    },
    addTypeDocument: function (response) {
        if (response) {
            let typeCtrLibe = $("#TypeContratCombo").data("kendoComboBox").value();
            setElemProgress("DocumentArchiveAffView", true);
            let self = this;
            $.post({
                url: urlWebApiServiceBaseUrl + "/AddTypeDocument",
                data: "=" + typeCtrLibe,
                success: function (response) {
                    setElemProgress("DocumentArchiveAffView", false);
                    if (response == null) {
                        generateWithModal("Erreur lors de l'ajout de type document", "error")
                    } else {
                        $("#TypeContratCombo").data("kendoComboBox").dataSource.read();
                        viewModelDocumentArchive.set("COTY_CODE", response.COTY_CODE);
                        viewModelDocumentArchive.save();
                    }
                }
            })
        }
        else {
            return;
        }
    },
    controleSaisie() {
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        let currentSelectionId = item.DOAR_ID;
        $.post({
            url: urlDocumentArchiveSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("document Archive displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId.DOAR_ID;
                    }
                    RefreshGridWithArgs("GridDocumentArchive", "SelectDataRowOnLoad", "DOAR_ID", currentSelectionId);
                    //   RefreshGrid("GridDocumentArchive")
                    //self.set("isEditable", false);
                    //self.set("IsNewDoss_Archive", false);
                    DataSaved();
                }
            }
        });
    },

    visualiserDocuments() {
        //JsParamsListRead_GDA_ListDocumentMandat
        $("div#DossierArchiveAffView").fadeOut();
        $("div#DocumentArchiveMandatListDetail").fadeIn();
    },
    etiquette() {
        
    },
    gestionBtn() {
        return !this.get("isEditable")
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewDoc_Archive == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectDocumentArchiveAffaire(); // codée dans Agent.js
        } else {

            RefreshGrid("GridDocumentArchive");
            $("div#DocumentArchiveAffaireDetail").fadeOut();
        }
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