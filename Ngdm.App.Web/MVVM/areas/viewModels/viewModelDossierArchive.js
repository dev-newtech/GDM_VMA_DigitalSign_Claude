var viewModelDossierArchive = null;
var viewModelDossierArchiveClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },

    formTitle: function () {
        return kendo.format("Dossier de {0} {1}", this.TALE_ARCH_PREN, this.TALE_ARCH_NOM);
    },
    isDossRangEnabled() {
        return (viewModelTalentArchive.TALE_ARCH_AUTO == "N" && this.IsNewDoss_Archive == true)
    },
    selectAffaire() {
        MvvmListSelector_Picker(
              this
            , urlAffaireList
            , "MvvmSelector_Affaire"
            , "Affaire : Sélection",
            "1150px",
            "600px",
            false,
            true,
            {
                DataMember: "DOSS_AFFA_ID",
                DataText: "DOSS_AFFA_ID",
                DataSelectionMember: "AFFA_ID",
                DataSelectionText: "AFFA_ID"
            });
    },
    doAfterSelectionAffaire(dataItemSelected) {
        console.log(" data ", dataItemSelected);
        this.set("DOSS_TITR_OEUV", dataItemSelected.OEUV_TITR)
        this.set("CATE_OEUV_CODE", dataItemSelected.CATE_OEUV_CODE)
        this.set("ACTI_CODE", dataItemSelected.ACTI_CODE)
        this.set("DOSS_CONT_LIBE", dataItemSelected.AFFA_CONT_NOM)
        this.set("DOSS_TITR_OEUV_REGR", dataItemSelected.OEUV_REGR)
        this.set("DOSS_TYPE_CLOT", dataItemSelected.AFFA_TYPE_CLOT)
        this.set("DOSS_POUR", dataItemSelected.AFFA_CLAU_PCTG)
    },
    isRangement() {
        return this.get('isEditable') && this.get('DOSS_RANG_STAT') == "O"
    },
    isArchive() {
        return this.get('isEditable') && this.get('DOSS_RANG_STAT') == "N"
    },
    isTaleGDM() {
        return this.get('isEditable') && this.get('DOSS_AFFA_GDM') == "N"
    },
    isSelectorAffEnabled() {
        return this.get('isEditable') && this.get('DOSS_AFFA_GDM') == "O"
    },
    gdmAffChange() {
        this.set("DOSS_TITR_OEUV", null)
        this.set("CATE_OEUV_CODE", null)
        this.set("ACTI_CODE", null)
        this.set("DOSS_CONT_LIBE", null)
        this.set("DOSS_TITR_OEUV_REGR", null)
        this.set("DOSS_TYPE_CLOT", null)
        this.set("DOSS_POUR", null)
        this.set("DOSS_AFFA_ID", null)
    },
    categorieListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListCategorieOeuvre",
                dataType: "json"
            }
        }
    }),
    activiteListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListActivite",
                dataType: "json"
            }
        }
    }),
    TerminaisonListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeTerminaison",
                dataType: "json"
            }
        }
    }),
    armoireListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListArmoire",
                dataType: "json"
            }
        }
    }),

    boiteListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListBoite",
                dataType: "json"
            }
        }
    }),
    visualiserDossMandat() {
        //currentUserProfile.UserLogin
        ViewGedAction(currentUserProfile.UserLogin, currentUserProfile.User_MDP_WEB, 'PREVIEW_FOLDER', this.TALE_ARCH_ID, this.DOSS_RANG,
    this.TALE_ARCH_NOM, this.TALE_ARCH_PREN, this.DOSS_TITR_OEUV,
    null, this.DOSS_TYPE);
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#DossierArchiveAffView")) {
            if (this.controleSaisie()) {
                if (this.DossierArchiveAction == "ModificationDossierArchive") {
                    //call cindoc
                    //call back refresh grid ?
                    let appCtx = ToGedAppContext('UPDATE_FOLDER', this.getJSON())
                    let result = CallGedAction(appCtx);
                    if (result) {
                        this.save();
                    }
                    else
                        return;
                } else this.save();
            }

        } 
    },
    controleSaisie() {
        let resultControleSaisi = false;
        if (viewModelTalentArchive.TALE_ARCH_AUTO == "N" && this.IsNewDoss_Archive == true
            && this.DOSS_RANG==null) {
            showValidationError('L\'index est obligatoire');
            return false;
        }
        if (this.DOSS_AFFA_GDM == "N") {
            //If txtTitreOeuvre.Text = "" And ControleSaisie And RecupChampCbo(cboCategorie, "CATE_OEUV_GEST") = STI_OUI Then
            //Call MsgBox("Le titre de l'oeuvre est obligatoire", vbCritical)
            //ControleSaisie = False
            //If fraAffaire.Enabled = True Then txtTitreOeuvre.SetFocus
            //End If
            //if (viewModelTalentArchive.TALE_ARCH_AUTO == "N") {
            //    showValidationError('L\'index est obligatoire');
            //    return false;
            //}
            if (this.CATE_OEUV_CODE == null) {
                showValidationError('La catégorie d\'oeuvre est obligatoire');
                return false;
            }
            if (this.ACTI_CODE == null) {
                showValidationError('L\'activité est obligatoire');
                return false;
            }
            if (this.DOSS_CONT_LIBE == null) {
                showValidationError('Le contractant est obligatoire');
                return false;
            }

        } else {
            if (this.DOSS_AFFA_ID == null) {
                showValidationError('Veuillez sélectionner une affaire GDM');
                return false;
            }
        }
        //if (viewModelTalentArchive.TALE_ARCH_AUTO == "N") {
        //    showValidationError('L\'index est obligatoire');
        //    return false;
        //}

        if (this.DOSS_RANG_STAT == "O") {
            if (this.DOSS_RANG_ARMO == null) {
                showValidationError('L\'armoire est obligatoire');
                return false;
            }
            if (this.DOSS_RANG_DATE == null) {
                showValidationError('La date de rangement est obligatoire');
                return false;
            }
        } else {
            if (this.BOIT_CODE == null) {
                showValidationError('La boite est obligatoire');
                return false;
            }
            if (this.DOSS_ARCH_DATE == null) {
                showValidationError('La date d\'archivage est obligatoire');
                return false;
            }
        }
        /* Dim tDossierTemp As Dossier
         If txtAffaId <> "" Then
         If Action = tacCreation Then
         tDossierTemp = cDossierTalent.RelantionAffaireDossierExiste(tSociete.Code, "", txtAffaId)
         Else
         tDossierTemp = cDossierTalent.RelantionAffaireDossierExiste(tSociete.Code, tDossier.Id, txtAffaId)
         End If
         End If
     
         If tDossierTemp.Id <> "" Then
         Call MsgBox("Cette affaire est déjà liée au dossier N°" & tDossierTemp.Rang & " du talent N°" & tDossierTemp.IdTalent, vbCritical)
         ControleSaisie = False
         End If
     */
        if (this.DOSS_AFFA_ID != null) {
            ShowSpinner()
            let item = this.getJSON();
            let self = this;
            $.post({
                url: urlRelantionAffaireDossierExiste,
                data: item,
                async: false,
                success: function (response) {
                    HideSpinner();
                    if (response.data == null) {
                        resultControleSaisi = true;

                    } else {
                        console.log(response)
                        generateWithModal(kendo.format("Cette affaire est déjà liée au dossier N° {0} du talent N° {1}", response.data.DOSS_RANG, response.data.TALE_ARCH_ID), 'error');
                        resultControleSaisi = false;
                    }
                }
            });
            return resultControleSaisi;
        }
        return true
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        let currentSelectionId = item.DOSS_ID;
        $.post({
            url: urlDossierArchiveSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("Talent Archive displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.item.DOSS_ID;
                    }
                    RefreshGridWithArgs("GridDossierArchive", "SelectDataRowOnLoad", "DOSS_ID", currentSelectionId);
                    //RefreshGrid("GridDossierArchive")
                    //self.set("isEditable", false);
                    //self.set("IsNewDoss_Archive", false);
                    DataSaved();
                }
            }
        });
    },
    modifierDossMandat() {
        this.set("isEditable", true)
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
        if (this.IsNewDoss_Archive == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectDossierArchive(); // codée dans Agent.js
        } else {
            if (this.callingPage == "TabGDATalentMandat") {
                this.set("isEditable", false)
            }
            else {// Si on est en mode création
                // Rafraichir simplement la grille
                RefreshGrid("GridDossierArchive");
                $("div#DossierArchiveAffDetail").fadeOut();
            }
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