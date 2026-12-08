var viewModelDocumentArchiveMandat = null;
var viewModelDocumentArchiveMandatClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isContratExisteInGDM: false,
    isDateMandatAResiEnabled: false,
    isDateResiEnabled: false,
    formTitleDoc: function () {
        return kendo.format("Document N° {0}", this.DOAR_ID);
    },
    isDateClassEnabled() {
        if (this.get('IsNewDocMandat'))
            return false
        else
            return this.get('isEditable')
    },
    selectTypeDocChange(e) {
        //nouvelle val
        let typeDoc = e.dataItem.TYDM_CODE;
        this.set("TYDM_CODE", typeDoc)
        let typeMand = "";
        let item = this.getJSON();
        let self = this;
        if (this.TALE_ARCH_ID != null) {
            if (typeDoc == "AVT")
                typeMand = "'SIG','AVT'";
            else
                typeMand = item.TYDM_CODE;
            //getDocumentArchMandatByTaleSocTypDoc
            ShowSpinner();
            $.post({
                url: urlGetDocumentArchMandatByTaleSocTypDoc,
                data: { item: item, typeMand: typeMand },
                success: function (response) {
                    HideSpinner();
                    if (response.success == false) {
                        console.log("document Archive displaySaveErrors", response.errors);
                        displaySaveErrors(response.errors);
                    }
                    else {
                        isExistGDA = (response.data == null) ? false : true;
                        if (self.IsNewDocMandat && self.TYDM_CODE != null && response.data.isExistGDA) {
                            generateWithModal("Impossible de sélectionner ce type de document car il existe déjà en Gda et/ou en Gdm!", "error");
                            e.preventDefault();
                        }
                        switch (typeDoc) {
                            case "LR1":
                                self.set("isDateResiEnabled", true);
                                $("#dateManAResiler").text("Date mandat à résilier");
                                self.set("isDateMandatAResiEnabled", true);
                                self.set("DOAA_DESC", response.data.TYDM_LIBE)
                                break;
                            case "AVT":
                                self.set("isDateMandatAResiEnabled", true);
                                $("#dateManAResiler").text("Date mandat attaché");
                                self.set("DOAA_DESC", response.data.TYDM_LIBE)
                                break;
                            case "NOR":
                                self.set("DOAA_DESC", "Mandat")
                                break;
                            default:
                                self.set("DOAA_DESC", response.data.TYDM_LIBE)
                                break;
                        }
                    }
                }
            });
        }
        this.set("isDateResiEnabled", false);
        this.set("isDateMandatAResiEnabled", false);
        /*
        If cboRef.BoundText = "LR1" Then
        LabDateResil.Visible = True
        txtDateResiliation.Visible = True
        cmdDateResiliation.Visible = True
        Label9.Visible = True
        txtDateResiMandatConcerne.Visible = True
    End If
     If cboRef.BoundText = "AVT" Then
        Label9.Visible = True
        txtDateResiMandatConcerne.Visible = True
        Label9.Caption = "Date mandat attaché"
    End If
 
    If cboRef.BoundText <> "" Then
        If cboRef.BoundText = "NOR" Then
            txtDescriptif = "Mandat"
        Else
             txtDescriptif = cboRef.Text
       End If
    End If
   */
    },
    typeDocumenttListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeDocumentMandat",
                dataType: "json"
            }
        }
    }),
    isbtnNumeriseEnabled() {
        if (this.get('IsNewDocMandat'))
            return false;
        else return (this.get('isEditable'));
    },
    metierListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListMetier",
                dataType: "json"
            }
        }
    }),
    afterSelectMandatAClasser(dataItemSelected) {
        /*        szTypeMandat = "MAS"
                   Else
                        szTypeMandat = "MAN"
                     End If
'End If
frmListeDocumentsMandats.isLoaded = False
If szTypeDocumentMandat = "SIG" Then
    szTypeDocumentMandat = "AVT"
End If
*/
        if (dataItemSelected.TYMA_CODE == "SIG")
            dataItemSelected.TYMA_CODE = "AVTs";
        this.set("TYDM_CODE", dataItemSelected.TYMA_CODE)
        this.set("METI_CODE", dataItemSelected.METI_CODE)
        this.set("DOAA_DATE_FIN", dataItemSelected.MAND_DATE_FIN)
        this.set("MAND_ID", dataItemSelected.MAND_ID)
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#DocumentArchiveMandatView")) {
            if (this.controleSaisie()) {
                var result;
                let appContext;
                if (this.IsNewDocMandat) {
                    appContext = ToGedAppContextDocumentMandat("ADD_DOCUMENT", viewModelDossierArchiveMandat, this.getJSON());
                } else {
                    appContext = ToGedAppContextDocumentMandat("UPDATE_DOCUMENT", viewModelDossierArchiveMandat, this.getJSON());
                }
                result = CallGedAction(appContext)
                if (result) {
                    this.save();
                }
            }
        } 
    },
    controleSaisie() {
        if (this.get('TYDM_CODE') == 'LR1' && this.get('CPTR_ID')) {
            showValidationError("La date du résiliation est obligatoire");
            return false;
        }

        //If cboRef.BoundText = "LR1" Then
        //If txtDateResiliation = "" And ControleSaisie Then
        //Call MsgBox("La date du résiliation est obligatoire", vbCritical)
        //ControleSaisie = False
        //txtDateResiliation.SetFocus
        //End If
        //End If
        return true;
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let self = this;
        let currentSelectionId = item.DOAR_ID;
        $.post({
            url: urlDocumentArchiveMandatSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("document Archive displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                }
                else {
                    
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    RefreshGridWithArgs("GridDocumentArchiveMandat", "SelectDataRowOnLoad", "DOAR_ID", currentSelectionId);
                   // RefreshGrid("GridDocumentArchiveMandat")
                    self.set("isEditable", false);
                    //self.set("IsNewDoss_Archive", false);
                    DataSaved();
                }
            }
        });
    },
    cancel: function () {
        if (this.IsNewDocMandat == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectDocumentArchiveMandat(); // codée dans Agent.js
        } else {

            RefreshGrid("GridDocumentArchiveMandat");
            $("div#DocumentArchiveMandatDetail").fadeOut();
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