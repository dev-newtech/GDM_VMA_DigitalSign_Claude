var viewModelMandat = {};
var viewModelMandatClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));

    },
    lib: null,
    formTitle() {
        return `Visualisation du mandat de ${this.TALE_PSEU_NOM} ${this.TALE_PSEU_PREN}`;

    },
    metierListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListMetier",
                dataType: "json"
            }
        }
    }),
    typeMandatListDataSource() {
        if (this.MandatAction == "CreationAvenant" || (this.MandatAction == "ModificationMandat" && (this.get("TYMA_CODE") == "ATT" || this.get("TYMA_CODE") == "ATS"))) {
            return (new kendo.data.DataSource({
                transport: {
                    read: {
                        url: urlWebApiRefDataBaseUrl + "/ListTypeMandatAvenant",
                        dataType: "json"
                    }
                }
            }))
        }
        else {
            return (new kendo.data.DataSource({
                transport: {
                    read: {
                        url: urlWebApiRefDataBaseUrl + "/ListTypeMandat",
                        dataType: "json"
                    }
                }
            }))
        }
    },
    activiteListDataSource() {
        let meti_code = this.get("METI_CODE");
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ListActiviteByMetier",
                    dataType: "json",
                    data: { idMetier: meti_code }
                }
            }
        })
    },

    societeListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListSociete",
                dataType: "json"
            }
        }
    }),


    typeMandatSelected(e) {
        // Ancienne valeur
        let mandatTypeOldValue = this.TYMA_CODE;
        // Nouvelle valeur
        let mandatTypeNewValue = e.dataItem.TYMA_CODE;

        if ((hasDroit(CST_Droits.STI_DROIT_TALENT_MANDANT_ATTENTE)) && (hasDroit(CST_Droits.STI_DROIT_MAJ_REF) == false)
            && (mandatTypeNewValue != 'ATT') && (mandatTypeNewValue != 'AVT')) {
            generateWithModal("Vous n'avez pas le droit de créer ce type de mandat.", "warning");
            // http://www.telerik.com/forums/cancel-dropdown-list-change-event
            e.preventDefault();
        }
        else {
            //le type STI_MANDAT_SUCCESSORAL_NORMAL ou STI_MANDAT_SUCCESSORAL_IMPLICITE
            //n'est possible que pour les talents décédés
            if ((mandatTypeNewValue == 'SCN' || mandatTypeNewValue == 'SCI') && (this.TALE_DCD_BOOL == false)) {
                generateWithModal("Le mandat de type Successoral ne peut être sélectionné si le talent n'est pas décédé", "warning");
                e.preventDefault();
                return;
            }
            else {
                //if (mandatTypeNewValue == 'ATT') {
                //    this.set("isCompteEditable", true)
                //}
                //Si avenant et Attente Date de docu dispo
                //if (mandatTypeNewValue == 'ATT' || mandatTypeNewValue == 'AVT' || this.SOCI_CODE != currentUserProfile.UserSocieteCode) {
                //    this.set("isDateDocEnabled", true)
                //} else
                //    this.set("isDateDocEnabled", false);
                //'Si Avenant on oblige l'opérateur de choisir le métier
                if (mandatTypeNewValue == 'AVT' && this.get('METI_CODE') == null) {
                    generateWithModal("Veuillez sélectionner le métier.", "warning");
                    e.preventDefault();
                    return;
                } else {
                    /*
                             'Si Avenant et pas d'Attente Avanant de même métier on bloque sauf si droit spécifique
                                            If cboTypeMandat.BoundText = STI_MANDAT_AVENANT And Not blAffichageEnCours Then
                                                Dim i As Integer
                                                Dim b As Boolean
                                                b = False
                                                i = 1
                                                Do Until i = mshfMandats.Rows
                                                    If mshfMandats.TextMatrix(i, 3) = cboMetiers.BoundText And _
                                                       mshfMandats.Text
                                                       Matrix(i, 4) = STI_MANDAT_ATTENTE_AVENANT And _
                                                       (mshfMandats.TextMatrix(i, 0) <> mdtEncours.MandatID Or taModeIntervention = tacCreation) Then
                                                        tmandatEnAttenteAvenant = cMandats.UnMandat(mshfMandats.TextMatrix(i, 0))
                                                        b = True
                                                    End If
                                                    i = i + 1
                                                Loop
                                                If Not b And Not DicDroit.Exists(STI_DROIT_REPRISE_MANDAT) Then
                                                    MessageStatus "Impossible de créer un avenant car aucun mandat 'Attente Avenant' n'existe pour ce métier"
                                                    bBalise = True
                                                    cboTypeMandat.BoundText = ""
                                                Else
                                                    If Not blAffichageEnCours Then
                                                        Call GestionAccesReconduction
                                                        tmandatEnAttenteAvenant.TypeMandat = STI_MANDAT_AVENANT
                                                        tmandatEnAttenteAvenant.DateCreation = ""
                                                        tmandatEnAttenteAvenant.DateModif = ""
                                                        tmandatEnAttenteAvenant.CodeOperateur = ""
                                                        If b Then Call ClasseVersEcran(tmandatEnAttenteAvenant)
                                                    End If
                                                End If
                                            Else
                                                If Not blAffichageEnCours Then Call GestionAccesReconduction
                                            End If
                    
                    */
                }

            }
        }

        if ((mandatTypeNewValue != 'ATT') && (mandatTypeNewValue != 'ATS')) {
            this.set("MOCO_NOM", null);
            this.set("MAND_NOM_FICH", null);
        }
        if (mandatTypeNewValue != 'ATT')
            this.set("MAND_RELA_SIGN", null);

    },
    onDateDebutChange(e) {
        if (this.get('TYMA_CODE') == 'ATT') {
            let dteRelance = moment(this.get('MAND_DATE_DEBU')).add(1, "months").toDate();
            this.set('MAND_RELA_SIGN', dteRelance);
        }
    },
    isDateDebutEditable() {
        return (this.get('isEditable') && this.get('TYMA_CODE') != null);
    },
    isSocieteOrigineEditable() {
        if (this.MandatAction == "CreationAvenant" || this.MandatAction == "ModificationMandat")
            return false;
        //En cas de mandat normal ou succ. normal l'utlisateur peut modifier la société d'origine s'il a les droits
        if (((this.get('TYMA_CODE') == 'NOR' || this.get('TYMA_CODE') == 'SCN') && (hasDroit(CST_Droits.STI_DROIT_REPRISE_MANDAT)))
            || this.get('TYMA_CODE') == 'AVT' || this.get('TYMA_CODE') == 'AAV')
            return false;
        else
            //if (this.MandatAction == "CreationMandat")
            //    this.set("SOCI_CODE", currentUserProfile.UserSocieteCode);
            //else
            //    if (this.SOCI_CODE!=null)
            return this.get('isEditable');
    }

        , onChangeTaciteRecond() {
            if (this.get('MAND_TACI_RECO_BOOL') == true && this.get('MAND_DATE_FIN') != null) {
                generateWithModal("Vous ne pouvez pas avoir une tacite reconduction ainsi qu'une date de fin!", "error");
            }
        }

        , isTaciteRecondEnabled() {
            if (this.MandatAction == "CreationAvenant")
                return false;
            // ' pour le mandat normal, société de perception , en attente, AVENANT,ATTENTE_AVENANT ...
            if (this.get('isEditable') && (this.get('TYMA_CODE') == 'NOR' || this.get('TYMA_CODE') == 'SOC' || this.get('TYMA_CODE') == 'ATT'
                || this.get('TYMA_CODE') == 'AVT' || this.get('TYMA_CODE') == 'AAV') && this.TALE_DCD_BOOL == false) {
                //' ... on rend accessible la tacite reconduction mais pas les zones de saisie encore' si le talent n'est pas décédé
                return true;
            }
                //' pour les mandats implicite, occasionnel et successoral implicite et essai...
                //    ' ... on rend inaccessible la tacite reconduction
            else
                if (this.get('TYMA_CODE') == 'IMP' || this.get('TYMA_CODE') == 'OCC' || this.get('TYMA_CODE') == 'SCI'
               || this.get('TYMA_CODE') == 'ESS') {
                    return false;
                }
                else {
                    //' pour tous les autres mandats on rend accessible la tacite reconduction
                    return this.get('isEditable');
                }
            if (this.get('TYMA_CODE') == 'ATS' || this.get('TYMA_CODE') == 'SIG')
                return false;
        }

        , isTaciteReconductionChecked() {
            return (this.get('isEditable') && this.get('MAND_TACI_RECO_BOOL'));
        },

    onSelect() {
        console.log('onSelect')
    },
    isManDateTranEnabled() {
        return false;
    },
    isCompteEditable() {
        if (this.MandatAction == "CreationAvenant") {
            if (this.get('TYMA_CODE') == 'ATT')
                return true;
            else
                return false;
        }
        else
            return (this.get('isEditable') && (this.get('TYMA_CODE') == 'SOC' || this.get('TYMA_CODE') == 'ATT'));
    },


    isDateRelanceEditable() {
        /*' pour le type en attente, on rend accessible la date de relance
        If TypeMandat = STI_MANDAT_ATTENTE And DicDroit.Exists(STI_DROIT_MAJ_REF) Then
        */
        if (this.get('isEditable') && this.get("TYMA_CODE") == "ATT" && hasDroit(CST_Droits.STI_DROIT_MAJ_REF))
            return true;
        else return false;
        //  if (this.MandatAction == "CreationAvenant")
        //return false;
    },

    isDateDocEnabled() {
        if (this.get("isEditable") && ((this.get("TYMA_CODE") == "ATT") || (this.get("TYMA_CODE") == "AVT"))) {  //|| currentUserProfile.UserSocieteCode != this.get('SOCI_CODE')
            return true;
        }
        else return false;
    },
    isMetierEditable() {
        if (this.MandatAction == "CreationAvenant")
            return false;
        else return this.get("isEditable");
    },
    isDateFinEditable() {
        return (this.get("isEditable") && (!this.get("MAND_TACI_RECO_BOOL")));
    },
    isDateResilEnabled: false,
    //isBtnModeleEnabled() {

    //    return (this.get("isEditable") );
    //},
    selectMandatModele() {
        if (this.get("TYMA_CODE") != "ATT" && this.get("TYMA_CODE") != "ATS") {
            showValidationError("Impossible de rattacher un document word à un mandat autre que 'En Attente' ou 'Avenant'");
            return;
        }
        else if (this.MAND_DATE_DEBU == null) {
            showValidationError("la date de début du Mandat est obligatoire!");
            return;
        }
        // fonction d'appel de fenêtre de sélectioon de modèle de contrat
        // codée dans ModeleContrat.js
        showModeleContratList("ListModeleContratMandat")
    },

    close() {
        // Rendre cachée la zone détails
        $("div#mandatDetail").slideUp();
        // Rendre visible la zone liste
        $("div#mandatList").slideDown();
    },
    showDetail() {
        // Rendre cachée la zone liste
        $("div#mandatList").slideUp();
        // Rendre visible la zone détails
        $("div#mandatDetail").slideDown();
    },
    calculdesDates() {
        if (this.TYMA_CODE == 'ATS' || this.TYMA_CODE == 'SIG') {
            this.set("MAND_RELA_SIGN", null);
            this.set("Date_Butoir", null);
            this.set("Date_Prochaine_Fin", null);
        } else {
            //si mandat occasionnel on affiche la date de fin
            if (this.TYMA_CODE == 'OCC' || this.TYMA_CODE == 'ESS') {
                this.set("Date_Butoir", this.MAND_DATE_FIN);
                this.set("Date_Prochaine_Fin", this.MAND_DATE_FIN);
            }
            else
                if (this.TYMA_CODE != 'IMP' && this.TYMA_CODE != 'SCI') {
                    this.CalculFinMandat();
                }
                else {
                    this.set("Date_Butoir", null);
                    this.set("Date_Prochaine_Fin", null);
                }
        }
    },
    isMandatValide() {
        if (this.get("Date_Prochaine_Fin") == null)
            return true;
        else if (this.get("Date_Prochaine_Fin") > new Date())
            return true;
        else
            return false;
    }

    ,   CalculFinMandat() {
        let dtDebut = this.MAND_DATE_DEBU;
        let dtJour = new Date();
        let blRecond = this.MAND_TACI_RECO_BOOL;
        let lInit = this.MAND_DURE_INIT;
        let lPreavis1 = this.MAND_PREA_1;
        let lRecond = this.MAND_DURE_TACI;
        let lPreavis2 = this.MAND_PREA_2;
        let dtPFP;
        let dtButoir;
        let lNbRecond;

        //  ' teste existence d'une date de fin
        if ((this.DateFin == null) || this.DateFin == "") {
            if (blRecond && lRecond > 0) {
                //' calcul du nb de reconduction ayant déjà eu lieu
                //lNbRecond = CLng(STIDateDiff("m", DateAdd("m", lInit, dtDebut), dtJour) / lRecond)
                let prochainDate = moment(dtDebut).add(lInit, "months").toDate();
                let diff = moment(dtJour).diff(moment(prochainDate), "months");
                lNbRecond = Math.round(diff / lRecond);;
                if (lNbRecond == 0) {
                    if (dtJour < (moment(dtDebut).add((lInit - lPreavis1), 'months').toDate())) {
                        // 1er préavis non atteint, cas simple
                        dtPFP = moment(dtDebut).add(lInit, 'months').toDate();
                        dtButoir = moment(dtDebut).add(-lPreavis1, 'months').toDate();
                        this.set("Date_Prochaine_Fin", dtPFP);
                        this.set("Date_Butoir", dtButoir);
                    }
                    else {//' 1er préavis atteint, fin possible après la 1ère reconduction
                        dtPFP = moment(dtDebut).add(lInit + lRecond, 'months').toDate();
                        dtButoir = moment(dtPFP).add(-lPreavis2, 'months').toDate();
                        this.set("Date_Prochaine_Fin", dtPFP);
                        this.set("Date_Butoir", dtButoir);
                    }
                } else {
                    //If STIDateDiff("m", dtJour, DateAdd("m", lInit + (lNbRecond * lRecond), dtDebut)) >= lPreavis2 Then
                    //' n reconduction, préavis non atteint
                    //dtPFP = DateAdd("m", lInit + ((lNbRecond + 0) * lRecond), dtDebut)
                    //dtButoir = DateAdd("m", -lPreavis2, dtPFP)
                    if (((moment(dtDebut).add(lInit + (lNbRecond * lRecond))).diff(dtJour, 'months')) >= lPreavis2) {
                        //' n reconduction, préavis non atteint
                        dtPFP = moment(dtDebut).add(lInit + ((lNbRecond + 0) * lRecond), 'months').toDate();
                        dtButoir = moment(dtPFP).add(-lPreavis2, 'months').toDate();
                        this.set("Date_Prochaine_Fin", dtPFP);
                        this.set("Date_Butoir", dtButoir);
                    } else {
                        // ' n reconduction, préavis atteint
                        dtPFP = moment(dtDebut).add(lInit + ((lNbRecond + 1) * lRecond), 'months').toDate();
                        dtButoir = moment(dtPFP).add(-lPreavis2, 'months').toDate();
                        this.set("Date_Prochaine_Fin", dtPFP);
                        this.set("Date_Butoir", dtButoir);
                    }
                }
            }
            else {
                //      ' pas de reconduction, cas simple
                //' dans le cas des implicites, dtPFP = 0 et dtButoir = 0, donc on ne calcule rien
                this.set("Date_Prochaine_Fin", this.MAND_DATE_FIN);
                this.set("Date_Butoir", this.MAND_DATE_FIN);
            }
        }
        else {
            //' si date de fin alors dtPFP et dtButoir = tMandat.DateFin
            //' on conserve le TesterNull par sécurité
            this.set("Date_Prochaine_Fin", this.MAND_DATE_FIN);
            this.set("Date_Butoir", this.MAND_DATE_FIN);
        }
    },

    databind() {
        kendo.ui.Upload.fn._supportsDrop = function () { return false; }
        $("#fileLocalMandat").kendoUpload({
            localization: { select: "..." },
            async: {
                saveUrl: urlUploadLocalFileTalentMandat,
                autoUpload: false
            },
            showFileList: false,
            multiple: false,
            upload: onUploadLocalMandatFich,
            select: onSelectLocalMandatFich,
            success: onFileLocalMandatSuccess,
            enabled: this.get('isEditable'),
            // remove: onRemoveLocalFich,
        });

        this.calculdesDates()
    },
    isUploadLocalFichierEnabled() {
        return this.get('isEditable');
    },
    //button cancel detail Talent Mandat
    cancel() {
        RefreshGrid("GridTalentMandats");
        $("div#TalentMandatDetail").fadeOut();
        scrollUp();
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#mandatView")) {
            //Test de saisie
            if (this.controleSaisie()) {
                this.save();
            }
        }
    },

    controleSaisie() {
        //' si le mandat est implicite, occasionnel ou successoral implicite, Essai'
        //tous les champs de la tacite reconduction ne sont pas obligatoires
        if (this.TYMA_CODE != "IMP" && this.TYMA_CODE != "OCC" && this.TYMA_CODE != "SCI" && this.TYMA_CODE != "ESS") {
            if (this.MAND_TACI_RECO_BOOL) {
                //champs période 1 durée initiale obligatoire
                if (this.MAND_DURE_INIT == null) {
                    showValidationError("La durée initiale du mandat est obligatoire!");
                    return false;
                }
                //champs periode 1 préavis obligatoire
                if (this.MAND_PREA_1 == null) {
                    showValidationError("La durée du préavis du mandat est obligatoire!");
                    return false;
                }
                //champs période 2 Durée recond obligatoire
                if (this.MAND_DURE_TACI == null || this.MAND_DURE_TACI == "0") {
                    showValidationError("La durée de reconduction du mandat est obligatoire et ne peut être nulle!");
                    return false;
                }
                //champs préavis periode 2 obligatoire
                if (this.MAND_PREA_2 == null) {
                    showValidationError("La durée du préavis du mandat est obligatoire!");
                    return false;
                }
            }
        }

        //si le mandat est implicite ou successoral implicite,la date de fin n'est pas obligatoire
        if (this.TYMA_CODE != "IMP" && this.TYMA_CODE != "SCI") {
            // date de fin du mandat obligatoire pour un mandat occasionnel
            if (this.MAND_DATE_FIN == null && (this.TYMA_CODE == "OCC" || this.TYMA_CODE == "ESS")) {
                showValidationError(" La date de fin du mandat est obligatoire pour un mandat occasionnel!");
                return false;
            }
            //date de fin de mandat obligatoire si mandat normal, successoral normal ou société de perception 
            //ou Avenant ou Avenant Attente et pas de tacite reconduction
            if (this.MAND_DATE_FIN == null && this.get('MAND_TACI_RECO_BOOL') == false && ((this.TYMA_CODE == "NOR" || this.TYMA_CODE == "SCN" ||
                this.TYMA_CODE == "SOC" || this.TYMA_CODE == "ATT" || this.TYMA_CODE == "AVT" || this.TYMA_CODE == "AAV"))) {
                showValidationError(" La date de fin du mandat est obligatoire pour ce type de mandat s'il n'y a pas tacite reconduction!");
                return false;
            }
            //' date de fin > date de début
            if (this.MAND_DATE_FIN != null && (this.MAND_DATE_FIN < this.MAND_DATE_DEBU)) {
                showValidationError("La date de début ne peut pas être supérieure à la date de fin!");
                return false;
            }
            //date de fin < date de décès si mandat normal, en attente, occasionnel, essai  ou société de perception
            if (this.MAND_DATE_FIN != null && this.TALE_DCD_BOOL && (this.TYMA_CODE == "NOR" || this.TYMA_CODE == "SOC" || this.TYMA_CODE == "ATT" || this.TYMA_CODE == "OCC"
                || this.TYMA_CODE == "ESS" || this.TYMA_CODE == "AVT" || this.TYMA_CODE == "AAV")) {
                if (this.MAND_DATE_FIN > this.TALE_DATE_DECE) {
                    showValidationError("La date de fin ne peut pas être inférieure à la date de décès!");
                    return false;
                }
            }

            // date de fin et date de début > date de décès si mandat successoral normal
            if (this.TYMA_CODE == "SCN") {
                //this.MAND_DATE_FIN != null && TALE_DCD_BOOL &&
                if (this.MAND_DATE_DEBU < this.TALE_DATE_DECE) {
                    showValidationError("La date de début ne peut pas être inférieure à la date de décès!");
                    return false;
                }
                if (this.MAND_DATE_FIN != null && (this.MAND_DATE_FIN < this.TALE_DATE_DECE)) {
                    showValidationError("La date de fin ne peut pas être supérieure à la date de décès!");
                    return false;
                }
            }

        }
        else {
            // date de début > date de décès si successoral implicite
            if (this.TALE_DCD_BOOL && this.TYMA_CODE == "SCI") {
                if (this.MAND_DATE_DEBU < this.TALE_DATE_DECE) {
                    showValidationError("La date de début ne peut pas être inférieure à la date de décès!");
                    return false;
                }
            }
            // ' date de fin > date de début
            if (this.MAND_DATE_FIN != null && (this.MAND_DATE_FIN < this.MAND_DATE_DEBU)) {
                showValidationError("La date de début ne peut pas être supérieure à la date de fin!");
                return false;
            }
            //' date de fin < date de décès si mandat implicite
            if (this.MAND_DATE_FIN != null && this.TALE_DCD_BOOL && this.TYMA_CODE == "IMP") {
                if (this.MAND_DATE_FIN > this.TALE_DATE_DECE) {
                    showValidationError("La date de fin ne peut pas être supérieure à la date de décès!");
                    return false;
                }
            }
            //' date de fin > date de décès si successoral implicite
            if (this.MAND_DATE_FIN != null && this.TALE_DCD_BOOL && this.TYMA_CODE == "SCI") {
                if (this.MAND_DATE_FIN < this.TALE_DATE_DECE) {
                    showValidationError("La date de fin ne peut pas être inférieure à la date de décès!");
                    return false;
                }
            }
        }

        // validité de la date de relance et de sa présence si mandat en attente
        //If cboTypeMandat.BoundText = STI_MANDAT_ATTENTE And (txtRelance.Text = "" Or Len(txtDateDebut.Text) < txtRelance.MaxLength) Then
        if (this.TYMA_CODE == "ATT" && (this.MAND_RELA_SIGN == null)) {
            showValidationError("La date de relance du mandat en attente est obligatoire!");
            return false;
        }
        return true;
    },


    save: function () {
        // post json to save to server database
        let item = this.getJSON();
        let self = this;
        let currentSelectionId = item.MAND_ID;
        setElemProgress("mandatList", true);
        $.post({
            url: urlTalentMandatSave,
            data: item,
            success: function (response) {
                setElemProgress("mandatList", false);
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                }
                else {
                    if (self.MandatAction == "ModificationMandat") {
                        // En cas de Modification: 
                        //Si on a selectionné un fichier local à uploader
                        if (self.MOCO_NOM != null) {
                            //' si contrat avec doc word
                            //'Si on a sélectionné un chemin local on propose de mettre à jour le fichier réseau
                            if (self.MAND_FICH_LOCAL != null) {
                                showDialogYesNo("Souhaitez-vous remplacer le fichier réseau avec votre version locale ?", TalentMandat_RemplacerFichierConfirm, response.itemId)
                            }
                            else {
                                //Pas de fichier local à uploader
                                self.set("MAND_FICH_LOCAL", null);
                                //si le fichier word existe, on propose de le modifier
                                if (self.FICHIER_CONTRAT_EXIST) {
                                    showDialogYesNo("Souhaitez-vous modifier le mandat ?", TalentMandat_ModifierFichierConfirm, response.itemId);
                                }
                                else {
                                    //' sinon on propose de le recréer
                                    showDialogYesNo(" Souhaitez-vous recréer le mandat ?", TalentMandat_RecreerFichierConfirm, response.itemId);
                                }
                            }
                        }
                        else {
                            if (currentSelectionId == 0) {
                                let currentSelectionId = response.itemId;
                            }
                            // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                            // faire une sélection de dataRow une fois la grille chargée
                            RefreshGridWithArgs("GridTalentMandats", "SelectDataRowOnLoad", "MAND_ID", currentSelectionId);
                            RefreshGrid("GridTalentMandats");
                            DataSaved();
                        }
                    }
                    else {
                        // En cas de création : 
                        // Récupérer le nouvel ID crée par la couche base de données
                        // et renvoyée dans lea couche Business
                        if (currentSelectionId == 0) {
                            currentSelectionId = response.itemId;
                        }
                        // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                        // faire une sélection de dataRow une fois la grille chargée
                        RefreshGridWithArgs("GridTalentMandats", "SelectDataRowOnLoad", "MAND_ID", currentSelectionId);
                        DataSaved();
                    }
                }
            }
        });
    },

    GenererContrat() {
        // post json to save to server database
        let item = this.getJSON();
        setElemProgress("mandatList", true);
        $.post({
            url: urlTalentMandatGenererContrat,
            data: item,
            success: function (response) {
                setElemProgress("mandatList", false);
                if (response.success == true) {
                    DataSaved();
                    RefreshGridWithArgs("GridTalentMandats", "SelectDataRowOnLoad", "MAND_ID", item.MAND_ID);
                } else {
                    generateWithModal("Contrat Non géneré!", "warning");
                }
            }
        });
    },
    remplacerFichierConfirm(rep, callBackParams) {
        if (rep) {
            this.remplacerFichier();
        } else {
            this.set("MAND_FICH_LOCAL", null);
            //txtCheminFichierLocal.Text = ""
            //' si le fichier word existe, on propose de le modifier
            if (this.FICHIER_CONTRAT_EXIST) {
                showDialogYesNo("Souhaitez-vous modifier le mandat ?", TalentMandat_ModifierFichierConfirm, callBackParams)
            }
            else {
                //' sinon on propose de le recréer
                showDialogYesNo(" Souhaitez-vous recréer le mandat ?", TalentMandat_RecreerFichierConfirm, callBackParams);
            }
        }
    },
    remplacerFichier: function () {
        let upload = $("#fileLocalMandat").data("kendoUpload");
        upload.upload();
    },
    modifierFichierConfirm: function (rep, callBackParams) {
        if (rep) {
            fnVisualiserTalentMandats();
        }
        DataSaved();
        RefreshGridWithArgs("GridTalentMandats", "SelectDataRowOnLoad", "MAND_ID", callBackParams);
    },
    recreerFichierConfirm(rep, callBackParams) {
        if (rep) {
            this.GenererContrat();
        }
        else {
            DataSaved();
            RefreshGridWithArgs("GridTalentMandats", "SelectDataRowOnLoad", "MAND_ID", callBackParams);
        }
    },

    //Recuperer le MOCO_ID et annexe1 depuis le tableau selectionné 
    ValeurModeleMandat(MOCO_ID, MOCO_NOM, szIdAnnexe1) {
        this.set("MOCO_ID", MOCO_ID);
        this.set("MOCO_NOM", MOCO_NOM);
        this.set("szIdAnnexe1", szIdAnnexe1);

        //YTR & AFA 
        //pour recuperer le libelle du metier depuis le dropdownlist metier
        let listMeti = new kendo.data.DataSource({
            data: this.metierListDataSource.data()
        });
        listMeti.filter({ field: "METI_CODE", operator: "eq", value: this.METI_CODE });
        let selectedMeti = listMeti.view();
        let METI_Lib = selectedMeti[0].METI_LIBE;
        //
        let initialeTalent = kendo.format("{0}{1}", this.TALE_PSEU_PREN.substring(0, 1), this.TALE_PSEU_NOM.substring(0, 1));
        let strNomFic = kendo.format("{0}-{1}-{2}-{3}-{4}.docx", initialeTalent, this.TALE_ID, METI_Lib, this.TYMA_CODE, kendo.format("{0:ddMMyyyy}", viewModelMandat.MAND_DATE_DEBU));
        console.log("Nom fichier:" + strNomFic);
        this.set("MAND_NOM_FICH", strNomFic);
    },


    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        delete item.Date_Prochaine_Fin;
        delete item.DateTrMdt;
        delete item.Date_Butoir;
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        if (item.MAND_RELA_SIGN != null)
            item.MAND_RELA_SIGN = kendo.format("{0:dd/MM/yyyy}", kendo.parseDate(item.MAND_RELA_SIGN));
        return item; //return the copy to be serialized
    }
});
