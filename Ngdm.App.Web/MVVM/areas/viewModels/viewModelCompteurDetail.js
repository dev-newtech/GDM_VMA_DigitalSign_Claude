var viewModelCompteurDetail = null;
var viewModelCompteurDetailClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isEditable: false,
    validatorCustomOptions: function () {
        // Validation spécifique (dynamique)
        // cad certains champs  peuvent tantôt être obligatoires tanttôt non
        let self = this;
        let options = {
            rules: {
                // Date premier appel obligatoire si appel des comptes coché
                customRule_CPTR_APPE_DATE_Required: function (input) {
                    if (self.get("CPTR_APPE_COMP_BOOL") == true && input.is("[name=CPTR_APPE_DATE]")) {
                        // all of the input must have a value
                        return self.get("CPTR_APPE_DATE") !== "";
                    } else {
                        return true;
                    }
                },
                // Périodicité obligatoire si appel des comptes coché
                customRule_PERI_CODE_Required: function (input) {
                    if (self.get("CPTR_APPE_COMP_BOOL") == true && input.is("[name=PERI_CODE]")) {
                        // all of the input must have a value
                        return self.get("PERI_CODE") !== "";
                    } else {
                        return true;
                    }
                }
            },
            messages: {
                customRule_CPTR_APPE_DATE_Required: "La date du premier appel est obligatoire",
                customRule_PERI_CODE_Required: "La périodicité est obligatoire"
            },
            validateOnBlur: false
        };
        return options;
    },
    selectOeuvre: function () {
        /*
  viewModel, urlList, listMode, popupTitle,
popupWidth, popupHeight, selectionDisabled,
showSelectionText, dataItemSelector_Bindings           
        */
        if (!this.get("CATE_OEUV_CODE")) {
            generateWithModal("Vous devez choisir une catégorie d'oeuvre !", 'error');
            return;
        }

        MvvmListSelector_Picker(
              this
            , urlOeuvreListe
            , "MvvmSelector_Oeuvre"
            , "Oeuvres : Sélection",
            "1150px",
            "600px",
            false,
            true,
            {
                DataMember: "OEUV_ID",
                DataText: "CPTR_TITR",
                DataSelectionMember: "OEUV_ID",
                DataSelectionText: "OEUV_TITR"
            },
                // Filtre de la popup  : On doit afficher les oeuvres de la catagorie sélectionnée
                this.get("CATE_OEUV_CODE")
                );
    },
    typeCompteurDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListTypeCompteur",
                dataType: "json"
            }
        }
    }),
    listSousTypeCompteurDataSource: function () {
        if (this.TYCT_CODE) {
            let ds = new kendo.data.DataSource({
                transport: {
                    read: {
                        url: urlWebApiRefDataBaseUrl + "/ListSousTypeCompteurByType",
                        data: {
                            typeCompteur: this.get("TYCT_CODE")
                        },
                        dataType: "json"
                    }
                }
            });
            return ds;
        } else {
            let ds = new kendo.data.DataSource({});
            return ds;
        }
    },
    categorieOeuvreDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListCategorieOeuvre",
                dataType: "json"
            }
        }
    }),
    periodiciteDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListPeriodicite",
                dataType: "json"
            }
        }
    }),

    typeCompteurSelected: function (e) {
        // http://www.telerik.com/forums/cancel-dropdown-list-change-event
        // Vous ne pouvez pas " & IIf(Action = tacCreation, "ajouter un compteur de type Résultats.", _
        // "passer le type de ce compteur en Résultats.")

        // Ancienne valeur
        let compteurTypeOldValue = this.TYCT_CODE;
        // Nouvelel valeur
        let compteurTypeNewValue = e.dataItem.TYCT_CODE;

        if (this.IsNewCompteur && compteurTypeNewValue == "RES") {
            generateWithModal("Vous ne pouvez pas ajouter un compteur de type Résultats.", 'error');
            e.preventDefault();
            return;
        } else if (!this.IsNewCompteur && compteurTypeNewValue == "RES") {
            generateWithModal("Vous ne pouvez pas passer le type de ce compteur en Résultats.", 'error');
            e.preventDefault();
            return;
        }
    },
    /*
     Region code Vb6
    'dans la fenêtre "Dernière situation cumulée", on rend visible ou non des labels suivant le type de compteur
        Select Case cComboTypeSaisie.LireComboBox
        'type "Entrées"
            Case STI_TYPE_COMPTEUR_ENTREES
                lblTexte1.Caption = ""
                txtTexte1.Visible = False
                lblTexte2.Caption = ""
                txtTexte2.Visible = False
        'type "Passages"
            Case STI_TYPE_COMPTEUR_PASSAGES
                lblTexte1.Caption = "Droit de cession : "
                txtTexte1.Visible = True
                lblTexte2.Caption = "Droit de cession : "
                txtTexte2.Visible = True
        'type "Résultats"
            Case STI_TYPE_COMPTEUR_RESULTATS
                lblTexte1.Caption = "Résultat : "
                txtTexte1.Visible = True
                lblTexte2.Caption = ""
                txtTexte2.Visible = False
        End Select
    */
    isVisibleDroitCessionPH: function () {
        let returnValue = false;
        switch (this.get("TYCT_CODE")) {
            case "ENT": // Entrées
                returnValue = false;
                break;
            case "PAS": // Passages
                returnValue = true;
                break;
            case "RES": // Résultats
                returnValue = true;
                break;
        }
        return returnValue;
    },
    isVisibleDroitCessionPNH: function () {
        let returnValue = false;
        switch (this.get("TYCT_CODE")) {
            case "ENT": // Entrées
                returnValue = false;
                break;
            case "PAS": // Passages
                returnValue = true;
                break;
            case "RES": // Résultats
                returnValue = false;
                break;
        }
        return returnValue;
    },
    labelDroitCessionPH: function () {
        let returnValue = "";
        switch (this.get("TYCT_CODE")) {
            case "ENT": // Entrées
                returnValue = "";
                break;
            case "PAS": // Passages
                returnValue = "Droit de cession :";
                break;
            case "RES": // Résultats
                returnValue = "Résultat : ";
                break;
        }
        return returnValue;
    },
    labelDroitCessionPNH: function () {
        let returnValue = "";
        switch (this.get("TYCT_CODE")) {
            case "ENT": // Entrées
                returnValue = "";
                break;
            case "PAS": // Passages
                returnValue = "Droit de cession :";
                break;
            case "RES": // Résultats
                returnValue = "";
                break;
        }
        return returnValue;
    },
    valueDroitCessionPH: function () {
        let returnValue = "";
        switch (this.get("TYCT_CODE")) {
            case "ENT": // Entrées
                returnValue = "";
                break;
            case "PAS": // Passages
                returnValue = this.CPTR_CUMU_MONT_HERT;
                break;
            case "RES": // Résultats
                returnValue = this.CPTR_CUMU_RESU;
                break;
        }
        return returnValue;
    },
    valueDroitCessionPNH: function () {
        let returnValue = "";
        switch (this.get("TYCT_CODE")) {
            case "ENT": // Entrées
                returnValue = "";
                break;
            case "PAS": // Passages
                returnValue = this.CPTR_CUMU_MONT_NHER;
                break;
            case "RES": // Résultats
                returnValue = "";
                break;
        }
        return returnValue;
    },
    enabledSiCompteResultat: function () {
        /*
  Region code Vb6
'on rend inaccessible certains champs si le type n'est pas "Résultats"
    If cComboTypeSaisie.LireComboBox = STI_TYPE_COMPTEUR_RESULTATS Then
        chkAppelCoutFilm.Enabled = True
        chkAppelComptes.Enabled = True
        txtDate.Enabled = True
        cmdDate.Enabled = True
        cboPeriodicite.Enabled = True
        // SST exprés enlever le bloc suivant car il est géré dans Compteur_Not_RES
    Else
        chkAppelCoutFilm.Enabled = False
        chkAppelComptes.Enabled = False
        txtDate.Enabled = False
        cmdDate.Enabled = False
        cboPeriodicite.Enabled = False
    End If
  */
        let returnValue = false;
        switch (this.get("TYCT_CODE")) {
            case "ENT": // Entrées
            case "PAS": // Passages
                returnValue = false;
                break;
            case "RES": // Résultats
                returnValue = this.get("isEditable");
                break;
        }
        return returnValue;
    },
    // Savoir si le compteur pôsède des clauses attachées
    hasClauses: function () {
        return this.get("CPTR_NBR_CLAUSES") > 0;
    },
    dispayClausesWarning: function () {
        return this.get("IsNewCompteur") == false && this.get("TYCT_CODE") != "RES" && this.hasClauses();
    },
    hasClausesWarning: function () {
        return kendo.format("Attention : Ce compteur est rattaché à {0} clauses. Certaines informations comme le type, sous-type, oeuvre, ... ne sont pas modifiables même sur un compteur non RESULTAT", this.get("CPTR_NBR_CLAUSES"));
    },
    CalculDateProchainAppel: function (e) {
        /*
        code Vb6
        
            Ecran Détail : Changement de la périodicité

            Private Sub cboPeriodicite_Click()
            'on calcule la date de prochain appel si on a une périodicité et une date d'appel
                If cboPeriodicite.Text <> "" And IsDate(DateValide(txtDate.Text)) Then
                    'txtProchainAppel.Text = CalculDateProchainAppel(txtDate.Text, cboPeriodicite.BoundText)
                    txtProchainAppel.Text = Replace(CalculDateProchainAppel(DateValide(txtDate.Text), cComboPeriodicite.LireComboBox), "/", "")
                End If
            End Sub

            Ecran Détail : Changement Date d’appel

            Private Sub txtDate_Change()

            'on recalcule la date du prochain appel si on a une périodicité et une date d'appel
                If cboPeriodicite.Text <> "" And IsDate(DateValide(txtDate.Text)) Then
                    'txtProchainAppel.Text = CalculDateProchainAppel(txtDate.Text, cboPeriodicite.BoundText)
                    txtProchainAppel.Text = Replace(CalculDateProchainAppel(DateValide(txtDate.Text), cComboPeriodicite.LireComboBox), "/", "")
                End If

            End Sub

        */
        let dateAppel = this.CPTR_APPE_DATE; // SST : pas de get exprés car pas besoin de tracker ici
        let periodicite = this.PERI_CODE; // SST : pas de get exprés car pas besoin de tracker ici
        let periodiciteNbMois = $("select[name='PERI_CODE']").data("kendoDropDownList").dataItem().PERI_MOIS;
        if (dateAppel && periodicite) {
            let newMonth = dateAppel.getMonth() + periodiciteNbMois;
            let prochaineDate = new Date(dateAppel.getFullYear(), dateAppel.getMonth(), dateAppel.getDate());
            prochaineDate.setMonth(newMonth);
            this.set("DATE_APPEL_PROCHAINE", prochaineDate);
        } else {
            this.set("DATE_APPEL_PROCHAINE", null);
        }
    },
    Compteur_Not_RES: function () {
        /*
        Region codeVb6
    
'on rend inaccessible certains champs si le type n'est pas "Résultats"
    If cComboTypeSaisie.LireComboBox = STI_TYPE_COMPTEUR_RESULTATS Then
        cboType.Enabled = False
        cboSousType.Enabled = False
        cboCategorieOeuvre.Enabled = False
        txtOeuvre.Enabled = False
        cmdOeuvre.Enabled = False
        txtLibelleOeuvre.Enabled = False
        txtDesignation.Enabled = False
        txtDateSortie.Enabled = False
        cmdDateRetour.Enabled = False
    End If

        */
        let returnValue = false;
        switch (this.get("TYCT_CODE")) {
            case "ENT": // Entrées
            case "PAS": // Passages
                returnValue = this.get("isEditable");
                break;
            case "RES": // Résultats
                returnValue = false;
                break;
        }
        return returnValue;
    },
    Compteur_Not_RES_NO_Clause: function () {
        /*
    Region codeVb6
        'Modifié par VRD le 10/06/2003 pour pemettre la modification de l'oeuvre si le compteur n'est rattaché
        ' à aucune clause, par contre il peut y avoir des comptes de fait
        If cCompteur.ExisteClause(IdCompteur, tSociete.Code) > 0 Then
                '************************************************************
                cboType.Enabled = False
                cboSousType.Enabled = False
                cboCategorieOeuvre.Enabled = False
                txtOeuvre.Enabled = False
                cmdOeuvre.Enabled = False
                txtLibelleOeuvre.Enabled = False

                txtDesignation.Enabled = True
                txtDateSortie.Enabled = True
                cmdDateRetour.Enabled = True
        Else
                cboType.Enabled = True
                cboSousType.Enabled = True
                cboCategorieOeuvre.Enabled = True
                txtOeuvre.Enabled = True
                If txtOeuvre.Text = "" Then
                    txtLibelleOeuvre.Enabled = True
                Else
                    txtLibelleOeuvre.Enabled = False
                End If

                cmdOeuvre.Enabled = True

                txtDesignation.Enabled = True
                txtDateSortie.Enabled = True
                cmdDateRetour.Enabled = True
        End If
*/if (/*this.IsNewCompteur||*/ (viewModelContext.ecranAppelant() == "TabClauseListe" || viewModelContext.ecranAppelant() == "TabAffaireClauses")
    || (viewModelContextSearch.ListCompteur.NavigationIsNewTab)) {
    return false
}
        return this.Compteur_Not_RES_NO_ClauseFromCompteurCall();
    },
    Compteur_Not_RES_NO_ClauseFromCompteurCall() {
        let compteurPossedeDesClauses = this.hasClauses();
        if (compteurPossedeDesClauses) {
            return false;
        } else {
            return this.Compteur_Not_RES()
        }
    },
    isOeuvreTitreEnabled: function () {
        // cet accesseur traduit le bloc vb6 suivant du reverse Compteur_Not_RES_NO_Clause
        /*
            If txtOeuvre.Text = "" Then
                    txtLibelleOeuvre.Enabled = True
                Else
                    txtLibelleOeuvre.Enabled = False
                End If
        */
        let compteurNonResultEtAucuneClause = this.Compteur_Not_RES_NO_Clause();
        if (compteurNonResultEtAucuneClause) {
            return (this.get("OEUV_ID") == "" || !this.get("OEUV_ID")); // cad dans ce cas, avant d'autoriser 
            // la modification du titre de l'oeuvre, on valide qu'on n'a pas encore renseigné 
            // le OEUV_ID via le mvvmSelector
        } else {
            return false; // Bien sûr, si compteur Resultat ou possède des clauses, pas possible de modifier
            //  le titre de l'oeuvre.
        }
    },
    CATE_OEUV_SUPP: function () {
        return $("select[name='CATE_OEUV_CODE']").data("kendoDropDownList").dataItem().CATE_OEUV_SUPP;
    },
    CATE_OEUV_SUPP_EFFE: function () {
        return $("select[name='CATE_OEUV_CODE']").data("kendoDropDownList").dataItem().CATE_OEUV_SUPP_EFFE;
    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#compteurDetailView")) {
            // Si la prmière phase de validation s'est bien déroulée, 
            // passer à l'étape Validation spécifique (dynamique)
            // cad certains champs  peuvent tantôt être obligatoires tanttôt non
            let validatorCustom = $("#compteurDetailSubViewAppel").kendoValidator(this.validatorCustomOptions()).data("kendoValidator");
            if (validatorCustom.validate()) {
                /* Region vb6Code
                    If tCategorieOeuvre.Suppression = "O" And ControleSaisie Then
        Reponse = MsgBox("Cette catégorie d'oeuvre est supprimée depuis le " & tCategorieOeuvre.DateSuppression & vbLf & _
            "Voulez-vous forcer la sélection ?", vbYesNo, App.ProductName)
        If Reponse = vbYes Then
            ControleSaisie = True
        Else
            ControleSaisie = False
                */
                if (this.CATE_OEUV_SUPP() == "O") {
                    let msg = kendo.format("Cette catégorie d'oeuvre est supprimée depuis le {0:dd/MM/yyyy}\nVoulez-vous forcer la sélection ?", kendo.parseDate(this.CATE_OEUV_SUPP_EFFE()));
                    showDialogYesNo(msg, this.onOeuvreSuppYesNoCallack);
                } else {
                    // post json to save to server database
                    this.save();
                }
            }
            else {
                // Afficher les erreurs de validation spécifiques
                showPopupValidationErrors(validatorCustom._errors);
            }
        }
    },
    save: function () {
        // post json to save to server database
        ShowSpinner()
        let item = this.getJSON();
        let currentSelectionId = item.CPTR_ID;
        $.post({
            url: urlCompteurDetailSave,
            data: item,
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("compteur displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    //if (viewModelContextSearch.ListCompteur.NavigationIsNewTab) {
                    //    // on vient de oeuvre -> rest du compteur de l'oeuvre en entrée sinon
                    //    // aprés ajout, on aura toujours 1 seul cptr dan sla  liste
                    //    viewModelContextSearch.ListCompteur.CritereItemId = null;
                    //}

                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    RefreshGridWithArgs("GridCompteurDetail", "SelectDataRowOnLoad", "CPTR_ID", currentSelectionId);
                    DataSaved();
                }
            }
        });
    },
    onOeuvreSuppYesNoCallack: function (userResponse) {
        if (userResponse) { // L'utilisateur a répondu par "Oui"
            // post json to save to server database
            this.save();
        } else { // L'utilisateur a répondu par "Non"
            // ouvrir la combo pour sélectionner une autre valeur
            $("select[name='CATE_OEUV_CODE']").data("kendoDropDownList").open();
        }
    },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewCompteur == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectCompteurDetails(); // codée dns CompteurDetail.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridCompteurDetail");
            // Cacher la zoe détails
            $("div#compteurDetail").fadeOut();
        }
        scrollUp();
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy

        //item.CPTR_APPE_COMP = item.PTR_APPE_COMP_BOOL ? "O" : "N";
        //item.CPTR_APPE_COUT = item.PTR_APPE_COUT_BOOL ? "O" : "N";
        /*
        region codeVb6
        If txtDate.Text = "" Or chkAppelComptes.Value = vbUnchecked Then
            .DateAppel = Null
            .Periodicite = ""
        Else
            .DateAppel = DateValide(txtDate.Text)
            .Periodicite = cComboPeriodicite.LireComboBox
        End If

        */
        if (!item.CPTR_APPE_DATE || !item.CPTR_APPE_COMP_BOOL) {
            item.CPTR_APPE_DATE = null;
            item.PERI_CODE = null;
        }

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        //  http://nbconseil-helpdesk.com/cockpit/tickets/edit/176 
        item.CPTR_CUMU_RESU = formatDecimal(item.CPTR_CUMU_RESU);
        item.CPTR_CUMU_BENE = formatDecimal(item.CPTR_CUMU_BENE);
        item.CPTR_CUMU_ENTR = formatDecimal(item.CPTR_CUMU_ENTR);
        item.CPTR_CUMU_HERT = formatDecimal(item.CPTR_CUMU_HERT);
        item.CPTR_CUMU_NHER = formatDecimal(item.CPTR_CUMU_NHER);
        item.CPTR_CUMU_MONT = formatDecimal(item.CPTR_CUMU_MONT);
        item.CPTR_CUMU_COUT = formatDecimal(item.CPTR_CUMU_COUT);

        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});