var viewModelComptage = null;
var viewModelComptageClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isEditable: false,
    selectedChaineTV: null,
    chaineTVDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListChaineTV",
                dataType: "json"
            }
        }
    }),
    formTitle: function () {
        return kendo.format("Saisie de compte ");
    },
    /*
        //***MCA : 22/0/2018
    //1.	Modifier compte Passage : Combo chaine (Passage sur) vide (doit être  = TF1)
    */
    getSelectedChaineTV() {
        let chaineCode = this.get("CHAI_CODE");
        let self = this;

        setElemProgress("comptageView", true);
        $.post({
            url: urlGetChaine,
            data: { chain_Code: chaineCode },
            success: function (response) {
                setElemProgress("comptageView", false);
                if (response.data != null) {
                    self.set("selectedChaineTV", response.data);
                    //self.chaineHertzLibelle();
                }
            }
        });
    },
    chaineTVChanged: function () {
        //   this.set("CHAI_CODE", this.selectedChaineTV.CHAI_CODE);
        this.getSelectedChaineTV();
    },
    beneficePositif: function () {
        return this.get("CMPT_BENE") > 0;
    },
    beneficeNegatif: function () {
        return this.get("CMPT_BENE") <= 0;
    },
    CalculEtMAJBenefice: function () {
        this.set("CMPT_BENE", this.CMPT_REVE_PROD - this.CMPT_COUT_FILM);
        if (this.CMPT_BENE > 0) {
            this.set("CMPT_SIGN", "P");
        }
        else {
            this.set("CMPT_SIGN", "N");
        }
    },
    calculMontantAutre: function () {
        let montantAutre = this.get("CMPT_REVE_PROD")
                       - this.get("CMPT_SALL")
                       - this.get("CMPT_TV")
                       - this.get("CMPT_VIDE")
                       - this.get("CMPT_EXPT")
                       - this.get("CMPT_SFIN");
        return montantAutre;
        // La propriété CMPT_AUTR sera mise à jour dans le GetJSON
    },
    //RNPPChanged: function () {
    //    this.CalculEtMAJBenefice();
    /*

Private Sub CMPT_REVE_PROD_Change()
    Call CalculEtMAJBenefice
'on recalcule le champ "Autres"
    Call CalculEtMAJAutres
End Sub

Private Sub CalculEtMAJBenefice()
    
    CMPT_BENE.Text = CMPT_REVE_PROD - CMPT_COUT_FILM
    
    If CMPT_BENE.Text > 0 Then
        CMPT_BENE.ForeColor = vbBlue
        CMPT_SIGN(0).Value = True
    Else
        CMPT_BENE.ForeColor = vbRed
        CMPT_SIGN(1).Value = True
    End If

End Sub

Private Sub CalculEtMAJAutres()

    txtAutres.Text = ConvertitTexteEnCurrency(CMPT_REVE_PROD) _
                    - ConvertitTexteEnCurrency(CMPT_SALL) _
                    - ConvertitTexteEnCurrency(CMPT_TV) _
                    - ConvertitTexteEnCurrency(CMPT_VIDE) _
                    - ConvertitTexteEnCurrency(CMPT_EXPT) _
                    - ConvertitTexteEnCurrency(CMPT_SFIN)

End Sub


    */
    isEnabledCompteEntree: function () {
        let returnValue = false;
        switch (this.CPTR_TYCT_CODE) {
            case "ENT": // Entrées
                returnValue = this.get("isEditable");
                break;
            case "PAS": // Passages
            case "RES": // Résultats
                returnValue = false;
                break;
        }
        return returnValue;
    },
    isEnabledComptePassage: function () {
        let returnValue = false;
        switch (this.CPTR_TYCT_CODE) {
            case "ENT": // Entrées
                returnValue = false;
                break;
            case "PAS": // Passages
                returnValue = this.get("isEditable");
                break;
            case "RES": // Résultats
                returnValue = false;
                break;
        }
        return returnValue;
    },
    isEnabledComptResultat: function () {
        let returnValue = false;
        switch (this.CPTR_TYCT_CODE) {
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

    //},
    /*
     Region code Vb6
    Public Sub GestionZones()
    
    Select Case szTypeCompteur
        Case STI_TYPE_COMPTEUR_ENTREES
            ' entrees
            txtEntrees.Locked = False
            txtEntrees.BackColor = STI_COULEUR_DEFAULT
            cmdEntrees.Enabled = True
            ' passages
            CHAI_CODE.Enabled = False
            CHAI_CODE.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_PASS_MONT_CESS.Locked = True
            CMPT_PASS_MONT_CESS.BackColor = STI_COULEUR_SOMMET_BOUTON
            ' resultats
    'todo            txtCout.Locked = True
            txtCout.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_REVE_PROD.Locked = True
            CMPT_REVE_PROD.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_BENE.Locked = True
            CMPT_BENE.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_SALL.Locked = True
            CMPT_SALL.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_TV.Locked = True
            CMPT_TV.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_VIDE.Locked = True
            CMPT_VIDE.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_EXPT.Locked = True
            CMPT_EXPT.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_SFIN.Locked = True
            CMPT_SFIN.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_VERI.Enabled = False
            CMPT_SIGN(0).Enabled = False
            CMPT_SIGN(1).Enabled = False
            
        Case STI_TYPE_COMPTEUR_PASSAGES
            ' entrees
            txtEntrees.Locked = True
            txtEntrees.BackColor = STI_COULEUR_SOMMET_BOUTON
            cmdEntrees.Enabled = False
            ' passages
            CHAI_CODE.Enabled = True
            CHAI_CODE.BackColor = STI_COULEUR_DEFAULT
            CMPT_PASS_MONT_CESS.Locked = False
            CMPT_PASS_MONT_CESS.BackColor = STI_COULEUR_DEFAULT
            ' resultats
    'todo            txtCout.Locked = True
            txtCout.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_REVE_PROD.Locked = True
            CMPT_REVE_PROD.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_BENE.Locked = True
            CMPT_BENE.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_SALL.Locked = True
            CMPT_SALL.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_TV.Locked = True
            CMPT_TV.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_VIDE.Locked = True
            CMPT_VIDE.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_EXPT.Locked = True
            CMPT_EXPT.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_SFIN.Locked = True
            CMPT_SFIN.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_VERI.Enabled = False
            CMPT_SIGN(0).Enabled = False
            CMPT_SIGN(1).Enabled = False
            
        Case STI_TYPE_COMPTEUR_RESULTATS
            ' entrees
            txtEntrees.Locked = True
            txtEntrees.BackColor = STI_COULEUR_SOMMET_BOUTON
            cmdEntrees.Enabled = False
            ' passages
            CHAI_CODE.Enabled = False
            CHAI_CODE.BackColor = STI_COULEUR_SOMMET_BOUTON
            CMPT_PASS_MONT_CESS.Locked = True
            CMPT_PASS_MONT_CESS.BackColor = STI_COULEUR_SOMMET_BOUTON
            ' resultats
    'todo            txtCout.Locked = False
            txtCout.BackColor = STI_COULEUR_DEFAULT
            CMPT_REVE_PROD.Locked = False
            CMPT_REVE_PROD.BackColor = STI_COULEUR_DEFAULT
            CMPT_BENE.Locked = True
            CMPT_BENE.BackColor = STI_COULEUR_DEFAULT
            CMPT_SALL.Locked = False
            CMPT_SALL.BackColor = STI_COULEUR_DEFAULT
            CMPT_TV.Locked = False
            CMPT_TV.BackColor = STI_COULEUR_DEFAULT
            CMPT_VIDE.Locked = False
            CMPT_VIDE.BackColor = STI_COULEUR_DEFAULT
            CMPT_EXPT.Locked = False
            CMPT_EXPT.BackColor = STI_COULEUR_DEFAULT
            CMPT_SFIN.Locked = False
            CMPT_SFIN.BackColor = STI_COULEUR_DEFAULT
            CMPT_VERI.Enabled = True
            CMPT_SIGN(0).Enabled = True
            CMPT_SIGN(1).Enabled = True
            
    End Select
    
    Refresh
    
    End Sub
    
    */
    chaineHertzLibelle: function () {
        let chaineTv = this.get("selectedChaineTV");
        if (!chaineTv)
            return "";
        let chaineHertLibelle = chaineTv.CHAI_HERT == "O" ? "Hertzien" : "Non hertzien";
        return chaineHertLibelle;
    },
    controleSaisie: function () {
        if (this.CMPT_DATE == null) {
            displayFieldError("Date du comptage", "La date de compte est obligatoire");
            return false
        }

        switch (this.CPTR_TYCT_CODE) {
            case "ENT":
                // SST 19/07/2017 Ce test est fait côté serveur (car ne jamais utiliser la date sur le poste client pour comparaison de dates)
                //if (this.CMPT_DATE > DateTime.Today) {
                //    displayFieldError("Date du comptage", "ne doit pas être supérieure à la date du jour");
                //    return false
                //}
                if (this.CMPT_ENTR == null) {
                    displayFieldError("Cumul des entrées", "Champs obligatoire");
                    return false
                }
                if (!this.CMPT_COMM) {
                    displayFieldError("Commentaire", "Champs obligatoire");
                    return false
                }
                break;
            case "PAS":
                if (!this.CHAI_CODE) {
                    displayFieldError("Chaine de passage", "Champs obligatoire");
                    return false
                }
                break;
            case "RES":
                // SST 19/07/2017 Ce test est fait côté serveur (car ne jamais utiliser la date sur le poste client pour comparaison de dates)
                //if (this.CMPT_DATE > DateTime.Today) {
                //    modelStateError.FieldName = "Date du comptage";
                //    modelStateError.FieldError = "ne doit pas être supérieure à la date du jour";
                //    return false
                //}

                if (this.CMPT_COUT_FILM == null) {
                    displayFieldError("Cout du film", "Champs obligatoire");
                    return false
                }
                if (this.CMPT_REVE_PROD == null) {
                    displayFieldError("RNPP", "Champs obligatoire");
                    return false
                }
                if (!this.CMPT_COMM) {
                    displayFieldError("Commentaire", "Champs obligatoire");
                    return false
                }


                //ElseIf CMPT_VERI.Value <> vbChecked Then
                //    If MsgBox("Voulez-vous cocher 'Comptes vérifiés' ?", vbYesNo) = vbYes Then
                //        CMPT_VERI.Value = vbChecked
                //    Else
                //        CMPT_VERI.Value = vbUnchecked
                //    End If
                //End If

                break;
        }
        /*  Region CodeVB6
    Private Function ControleSaisie() As Boolean
    
    On Error GoTo Gestion_err
    
    ControleSaisie = True
    
    If txtCompte.Text = "" Then
        MessageStatus "801 Date du compte (" & cService.RecupErreur(801) & ")"
        txtCompte.SetFocus
        ControleSaisie = False
    ElseIf IsNull(DateValide(txtCompte.Text)) Then
        MessageStatus "Date du compte non valide !!!"
        txtCompte.SetFocus
        ControleSaisie = False
    
    Else
        Select Case TypeCompteur
            Case STI_TYPE_COMPTEUR_ENTREES
                If CDate(DateValide(txtCompte.Text)) > Date Then
                    MessageStatus "La date du compte ne doit pas être supérieure à la date du jour"
                    txtCompte.SetFocus
                    ControleSaisie = False
                ElseIf txtEntrees.Text = "" Then
                    MessageStatus "801 Cumul des entrées (" & cService.RecupErreur(801) & ")"
                    txtEntrees.SetFocus
                    ControleSaisie = False
                ElseIf Trim(txtCommentaire.Text) = "" Then
                    MessageStatus "801 Commentaire (" & cService.RecupErreur(801) & ")"
                    txtCommentaire.SetFocus
                    ControleSaisie = False
                End If
            Case STI_TYPE_COMPTEUR_PASSAGES
                If CHAI_CODE.Text = "" Then
                    MessageStatus "801 Chaine de passage (" & cService.RecupErreur(801) & ")"
                    CHAI_CODE.SetFocus
                    ControleSaisie = False
                End If
            Case STI_TYPE_COMPTEUR_RESULTATS
                If CDate(DateValide(txtCompte.Text)) > Date Then
                    MessageStatus "La date du compte ne doit pas être supérieure à la date du jour"
                    txtCompte.SetFocus
                    ControleSaisie = False
                ElseIf txtCout.Text = "" Then
                    MessageStatus "801 Cout du film (" & cService.RecupErreur(801) & ")"
                    txtCout.SetFocus
                    ControleSaisie = False
                ElseIf CMPT_REVE_PROD.Text = "" Then
                    MessageStatus "801 RNPP (" & cService.RecupErreur(801) & ")"
                    CMPT_REVE_PROD.SetFocus
                    ControleSaisie = False
                ElseIf Trim(txtCommentaire.Text) = "" Then
                    MessageStatus "801 Commentaire (" & cService.RecupErreur(801) & ")"
                    txtCommentaire.SetFocus
                    ControleSaisie = False
                ElseIf CMPT_VERI.Value <> vbChecked Then
                    If MsgBox("Voulez-vous cocher 'Comptes vérifiés' ?", vbYesNo) = vbYes Then
                        CMPT_VERI.Value = vbChecked
                    Else
                        CMPT_VERI.Value = vbUnchecked
                    End If
                End If
        End Select
    End If
    
        
        */

        return true
    },
    SaisieEntree() {
        let urlPopup = urlMvvmViewsPopupBaseUrl + "/CalculEntree.html";
        navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupCalculEntree', this, 'Calcul des entrées', 450, 215, 3);

    },
    beforeSave: function () {
        // Validation par défaut (basée sur les attributs HTML 
        // required et validationMessage
        if (NeoValidate("div#comptageView")) {
            if (this.controleSaisie() == false) {
                return;
            }

            // post json to save to server database
            this.save();
        }
    },
    save: function () {
        // post json to save to server database
        setElemProgress("comptageView", true);
        let item = this.getJSON();
        let currentSelectionId = item.CMPT_RANG;
        $.post({
            url: urlComptageSave,
            data: item,
            success: function (response) {
                setElemProgress("comptageView", false);
                if (response.success == false) {
                    console.log("compage displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En cas de création : 
                    // Récupérer le nouvel ID crée par la couche base de données
                    // et renvoyée dans lea couche Business
                    if (currentSelectionId == 0) {
                        currentSelectionId = response.itemId;
                    }
                    // Effectuer un refresh (read) en spécifiant plus tard au dataBind de 
                    // faire une sélection de dataRow une fois la grille chargée
                    //  RefreshGrid("GridComptage");
                    RefreshGridWithArgs("GridComptage", "SelectDataRowOnLoad", "CMPT_RANG", currentSelectionId);
                    DataSaved();
                }
            }
        });
    },
    databind() { this.getSelectedChaineTV() },
    cancel: function () {
        // Si on est en mode modification 
        if (this.IsNewComptage == false) {
            // Recharger le item sélectionné initialemnt depuis la grille 
            SelectComptage(); // codée dns Comptage.js
        } else { // Si on est en mode création
            // Rafraichir simplement la grille
            RefreshGrid("GridComptage");
            // Cacher la zoe détails
            $("div#comptageDetail").fadeOut();
        }
        //Scroller vers le haut de la page
        scrollUp();
    },
    getJSON: function () {

        // Renseigner le champs CMPT_AUTR à partir de la 
        this.set("CMPT_AUTR", this.calculMontantAutre());

        let item = this.toJSON(); //easy way to get a clean copy

        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js
        item.CMPT_BENE = formatDecimal(item.CMPT_BENE);
        item.CMPT_AUTR = formatDecimal(item.CMPT_AUTR);
        item.CMPT_REVE_PROD = formatDecimal(item.CMPT_REVE_PROD);
        item.CMPT_COUT_FILM = formatDecimal(item.CMPT_COUT_FILM);
        item.CMPT_SALL = formatDecimal(item.CMPT_SALL);
        item.CMPT_TV = formatDecimal(item.CMPT_TV);
        item.CMPT_VIDE = formatDecimal(item.CMPT_VIDE);
        item.CMPT_EXPT = formatDecimal(item.CMPT_EXPT);
        item.CMPT_SFIN = formatDecimal(item.CMPT_SFIN);
        item.CMPT_PASS_MONT_CESS = formatDecimal(item.CMPT_PASS_MONT_CESS);

        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        //delete item.LabelProducteur; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.LabelProducteurNouveau; //remove an extra property - çà peut être utilise pour alléger le post
        //delete item.IsOeuvreDansAffaire; //remove an extra property - çà peut être utilise pour alléger le post
        return item; //return the copy to be serialized
    }
});