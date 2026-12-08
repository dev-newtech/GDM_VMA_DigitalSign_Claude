var viewModelModeleContrat = {};
var viewModelModeleContratClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isEditable: false,
    Doc_Virtual_Path: "",
    MODELE_FICH_LOCAL: null,
    select() {
        // MCA : 19/02/2018
        //frmModeleDocumentListe.ModeAffichage = maNormal
        /*  macNormal = 0
        macContractant = 1
        macTalent = 2
        macOeuvre = 3
        macAffaire = 4
        macMandat = 5*/
        if (this.ModeAffichage == 0) {
            if (nbrModeleSelected > 4 || nbrModeleSelected == 0) {
                showValidationError(' Vous devez sélectionner entre 1 et 4 modèles');
                return false;
            }
        }
        else {
            if (this.ModeAffichage == 5 && (nbrModeleSelected > 2 || nbrModeleSelected == 0)) {
                showValidationError(' Vous devez sélectionner 1 modèles');
                return false;
            }
        }
        console.log("mocoNom  ", this.selected.MOCO_NOM)

        if (viewModelContext.ecranAppelant() == "TabAffaireContrats") {
            viewModelAffaireContrats.set("MOCO_NOM", this.get("selected.MOCO_NOM"))
          //  ValeurModele(checkedIdModeleContrat);
            viewModelAffaireContrats.ValeurModeleAffaire(checkedIdModeleContrat);
        } else
            if (viewModelContext.ecranAppelant() == "TabTalentMandats") {
                viewModelMandat.set("MOCO_NOM", this.selected.MOCO_NOM);
                viewModelMandat.ValeurModeleMandat(checkedIdModeleContrat);
            }
        //mettre à 0 le nbre des modele contrat selectionné lorsque on ferme le popup
        nbrModeleSelected = 0;

        console.log("tableau des ids ", checkedIdModeleContrat)
        navigationContext.closeKendoWindow();
        //vider la table des ids 
        checkedIdModeleContrat = [];
    },
    metierListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListMetier",
                dataType: "json"
            }
        }
    }),
    formTitle: function () {
        return kendo.format("Modèle de contrat");
    },
    secteurActiviteListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListSecteurActivite",
                dataType: "json"
            }
        }
    }),
    cancel() {
        RefreshGridWithArgs("GridModeleContrat", "SelectDataRowOnLoad", "MOCO_ID", this.MOCO_ID);
        //Scroller vers le haut de la page
        scrollUp();
    },
    visibleOnlyOnMenuAssistant() {
        return (viewModelContext.ecranAppelant() == "");
    },

    databind() {
        //let self = this;
        kendo.ui.Upload.fn._supportsDrop = function () { return false; }
        $("#fileUploadModeleContrat").kendoUpload({
            localization: { select: "..." },
            async: {
                saveUrl: urlUploadLocalFileModeleContrat,
                autoUpload: false
            },
            showFileList: false,
            multiple: false,
            upload: onUploadModeleContratLocalFich,
            select: onSelectLocalFichModeleContrat,
            success: onFileModeleContratLocalSuccess,
            //enabled: this.isEditable,
        });

    },
    beforeSave() {

        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#modeleContratView") == false) {
            return false;
        }
        if (this.MOCO_ORIG == null && this.IsNewModeleContrat) {
            showValidationError('Le chemin d\'origine est obligatoire');
            return false;
        }
        if (this.MODELE_FICH_LOCAL != null && this.MODELE_FICH_LOCAL.split('.').pop().toLowerCase() != "docx") {
            generateWithModal("Uniquement les fichiers .docx sont autorisés", "error");
            return false;
        }
        //voir avec sst
        /* If ControleSaisie And Action = tacCreation Then
                If Not FSo.FileExists(txtOrigine.Text) Then
                    MessageStatus "Le chemin d'origine est erroné", vbRed
                    ControleSaisie = False
                    txtOrigine.SetFocus
                End If
            End If*/
        return true;
    },
    save: function () {
        if (this.beforeSave() == false) {
            return;
        }
        let currentSelectionId = this.MOCO_ID;
        let self = this;
        $.post({
            url: urlModeleContratSave,
            dataType: "json",
            data: this.getJSON(),
            success: function (response, textStatus) {
                // refresh existence du fichier 
                self.set("FICHIER_MODELE_CONTRAT_EXIST", response.dataItem.FICHIER_MODELE_CONTRAT_EXIST);
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    if (self.IsNewModeleContrat == false) { // modification
                        //' si contrat avec doc word
                        //'Si on a sélectionné un chemin local on propose de mettre à jour le fichier réseau
                        if (self.MODELE_FICH_LOCAL != null) {
                            showDialogYesNo("Voulez-vous remplacer l'ancien modèle avec votre fichier local?", ModeleContrat_RemplacerFichierConfirm, response.itemId)
                        }
                        else if(self.FICHIER_MODELE_CONTRAT_EXIST == false) {
                            showDialogOk(kendo.format("Le fichier {0} est introuvable.", self.MOCO_NOM));

                        }
                    }
                    else {
                        // En cas de création : 
                        // Récupérer le nouvel ID crée par la couche base de données
                        currentSelectionId = response.dataItem.MOCO_ID;
                        self.set("MOCO_ID", currentSelectionId);
                        // On récupère le nom
                        self.set("MOCO_NOM", response.dataItem.MOCO_NOM);
                        
                        // Si demande d'upload alors uploader
                        if (self.MODELE_FICH_LOCAL != null) {
                            self.remplacerFichier()
                        } else {
                            // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                            // faire une sélection de dataRow une fois la grille chargée
                            RefreshGridWithArgs("GridModeleContrat", "SelectDataRowOnLoad", "MOCO_ID", currentSelectionId);
                            DataSaved();
                            // Le modèle devient non modifiable
                            self.set("isEditable", false);
                        }
                    }
                }
            }

        });

    },
    remplacerFichierConfirm(rep, callBackParams) {
        if (rep == true) {
            this.remplacerFichier();
        } else {
            this.set("MODELE_FICH_LOCAL", null);
            showDialogYesNo(kendo.format("Souhaitez-vous visualiser le fichier {0} et éventuellement le modifier ?"
                , self.MOCO_NOM), ModeleContrat_VisuFichierConfirm)
        }
    },
    visuFichierConfirm: function (rep, callBackParams) {
        if (rep) {
            fnVisualiserModeleContrat();
        }
    },
    remplacerFichier: function () {
        let upload = $("#fileUploadModeleContrat").data("kendoUpload");
        upload.upload();
    },
    getJSON: function () {
        let item = this.toJSON();
        item = toJsonDates(item);
        return item;
    },
});