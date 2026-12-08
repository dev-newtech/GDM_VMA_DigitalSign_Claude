var viewModelAffaire = {};
var viewModelAffaireClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isCmdRepriseEnabled: false,
    isCmdValiderEnabled: false,
    isDeclarationEnabled: false,
    isCommentEngagementEnabled: false,
    isLibelleEnabled: false,
    isOuvreSelectorEnabled: false,
    isTalentSelectorEnabled: false,
    isContSACDEnabled: false,
    isTerminaisonEnabled: false,
    isDateTerminaisonEnabled: false,
    isEnableActiviteAndCatOeuv: true,
    isActionEnabled() {
        //return (this.isEditable && this.IsNewAffaire == false)
        //YTR:21/06/2018
        //Ticket:528
        return (this.IsNewAffaire == false)
    },
    setAffaireAccess() {
        let isAffaireDataNoEdit = this.AFFA_ECHE_RELANCABLE_EXIST
                || this.AFFA_CONTRAT_EXISTE
                || this.AFFA_VALI_BOOL == true;

        if (isAffaireDataNoEdit) {
            this.set('isTalentSelectorEnabled', false);
            // if (hasDroit(CST_Droits.STI_DROIT_MAJ_ACTIVITE_CATEGORIE) == false) {
            // this.set("isEnableActiviteAndCatOeuv", false);
            // }
            this.set('isOuvreSelectorEnabled', false);
            this.set('ModifierAgent', false);

        } else {
            // this.set("isEnableActiviteAndCatOeuv", this.isEditable);
            this.set('isTalentSelectorEnabled', this.isEditable);
            this.set('isOuvreSelectorEnabled', this.isEditable);
            this.set('ModifierAgent', this.isEditable);
        }
    },
    selectTab(e) {
        let text = $(e.item).children(".k-link").text();
        let libelleSaveNew = "{0} : Vous devez d'abord enregistrer la nouvelle affaire";
        // Au click sur l'onglet Etat on déclenche la fonction etat
        switch (text) {
            case "Etat":
                this.etatAffaire();
                break;
            case "Contractants et Agents":
                if (this.IsNewAffaire) {
                    generateWithModal(kendo.format(libelleSaveNew, text), "error");
                    e.preventDefault();
                } else {
                    RefreshGrid("SubGridAffaireHistorique_Contractant_Affaire");
                    RefreshGrid("SubGridAffaireHistorique_Agent_Affaire");
                }
                break;
            case "Engagement":
                if (viewModelAffaire.IsNewAffaire) {
                    generateWithModal(kendo.format(libelleSaveNew, text), "error");
                    e.preventDefault();
                } else {
                    RefreshGrid("SubGridEngagementDetail_Planning");
                }
                break;
            case "Archive":
                if (this.IsNewAffaire) {
                    generateWithModal(kendo.format(libelleSaveNew, text), "error");
                    e.preventDefault();
                }
                break;
        }
    },
    gestionDroits() {
        if (hasDroit(CST_Droits.STI_DROIT_MAJ_COMPT) && this.IsNewAffaire) {
            this.set("isCmdRepriseEnabled", this.isEditable);
        } else {
            this.set("isCmdRepriseEnabled", false);
        }
        if (hasDroit(CST_Droits.STI_DROIT_MAIN_D_OEUVRE)) {
            this.set("isCmdValiderEnabled", this.isEditable);
            this.set("isDeclarationEnabled", this.isEditable);
            this.set("isCommentEngagementEnabled", this.isEditable);
        } else {
            this.set("isCmdValiderEnabled", false);
            this.set("isDeclarationEnabled", false);
            this.set("isCommentEngagementEnabled", false);
        }
        /*
            Private Sub GestionDesDroits()
                If DicDroit.Exists(STI_DROIT_MAJ_COMPT) And taAction = tacCreation Then
                    cmdReprise.Enabled = True
                Else
                    cmdReprise.Enabled = False
                End If
                If DicDroit(CStr(STI_DROIT_MAIN_D_OEUVRE)) Then
                    cmdValider.Enabled = True
                    fraDeclaration.Enabled = True
                    txtcommentaireEngagement.Enabled = True
                End If
            End Sub
        */
    },
    categoryOeuvreChanged() {

        // En fonction de la catégorie d'oeuvre, définir le secteur
        this.setSecteurActivite();

        if (this.get("CATE_OEUV_CODE") == "SCD") {
            this.set("isContSACDEnabled", this.isEditable);
        } else {
            this.set("isContSACDEnabled", false);
            this.set("AFFA_CONT_SACD", null);
            this.set("AFFA_CONT_SACD_NOM", "");
        }
        // CodeVb6
        /*
           If RecupChampCbo(cboCategorie, "CATE_OEUV_GEST") = STI_OUI Then
                txtLibelle.Locked = True
                txtOeuvre.Locked = False
               cmdOeuvre.Enabled = True
            Else
                txtLibelle.Locked = False
                txtOeuvre.Text = ""
                txtOeuvre.Locked = True
                cmdOeuvre.Enabled = False
            End If

            If cboCategorie.BoundText = "SCD" Then
                cmdContSACD.Enabled = True
            Else
                txtContSACD = ""
                txtLibelleContSACD = ""
                cmdContSACD.Enabled = False
            End If

        */
    },
    selectTalent() {
        let serviceName = "Selector_TalentAffaire";
        let dataBindings = { DataMember: "TALE_ID", DataText: "AFFA_TALE_NOM", DataSelectionMember: "TALE_ID", DataSelectionText: "TALENT_DESCRIPTION" };
        // Important le dernier argument à true pour ne pas faire le JSON.parse
        // car on envoie du vrai JSON
        ListDataItem_Picker(serviceName, 'Talent : Sélection',
                                        '1150px', '600px', false, this.isEditable, dataBindings, true);
    }
    ,
    selectOeuvre() {
        let serviceName = "Selector_OeuvreAffaire";
        let dataBindings = { DataMember: "OEUV_ID", DataText: "AFFA_LIBE", DataSelectionMember: "OEUV_ID", DataSelectionText: "OEUV_TITR" };
        // Important le dernier argument à true pour ne pas faire le JSON.parse
        // car on envoie du vrai JSON
        ListDataItem_Picker(serviceName, 'Oeuvre : Sélection',
                                        '1150px', '600px', false, this.isEditable, dataBindings, true);
    },
    selectContractantCourant() {
        let serviceName = "Selector_ContractantCourantAffaire";
        let dataBindings = { DataMember: "AFFA_CONT_COUR_ID", DataText: "AFFA_CONT_COUR_NOM", DataSelectionMember: "CONT_ID", DataSelectionText: "CONT_NOM" };
        // Important le dernier argument à true pour ne pas faire le JSON.parse
        // car on envoie du vrai JSON
        ListDataItem_Picker(serviceName, 'Contractant courant : Sélection',
                                        '1150px', '600px', false, this.isEditable, dataBindings, true);
    },
    selectNewContractantCourant() {
        let serviceName = "Selector_ContractantCourantNewAffaire";
        let dataBindings = { DataMember: "AFFA_CONT_COUR_ID_NEW", DataText: "AFFA_CONT_COUR_NOM_NEW", DataSelectionMember: "CONT_ID", DataSelectionText: "CONT_NOM" };
        // Important le dernier argument à true pour ne pas faire le JSON.parse
        // car on envoie du vrai JSON
        ListDataItem_Picker(serviceName, 'Nouveau contractant courant : Sélection',
                                        '1150px', '600px', false, this.isEditable, dataBindings, true);
    },
    selectContractantSubroge() {
        let serviceName = "Selector_ContractantSubAffaire";
        let dataBindings = { DataMember: "AFFA_CONT_SUBR_ID", DataText: "AFFA_CONT_SUBR_NOM", DataSelectionMember: "CONT_ID", DataSelectionText: "CONT_NOM" };
        // Important le dernier argument à true pour ne pas faire le JSON.parse
        // car on envoie du vrai JSON
        ListDataItem_Picker(serviceName, 'Contractant surborgé : Sélection',
                                        '1150px', '600px', false, this.isEditable, dataBindings, true);
    },
    selectContractantSACD() {
        let serviceName = "Selector_ContractantSACDAffaire";
        let dataBindings = { DataMember: "AFFA_CONT_SACD", DataText: "AFFA_CONT_SACD_NOM", DataSelectionMember: "CONT_ID", DataSelectionText: "CONT_NOM" };
        // Important le dernier argument à true pour ne pas faire le JSON.parse
        // car on envoie du vrai JSON
        ListDataItem_Picker(serviceName, 'Contractant SACD : Sélection',
                                        '1150px', '600px', false, this.isEditable, dataBindings, true);
    },

    selectAffaireOrigine() {
        let serviceName = "Selector_AffaireOrigAffaire";
        let dataBindings = { DataMember: "AFFA_ORIG", DataText: "AFFA_ORIG_LIBE", DataSelectionMember: "AFFA_ID", DataSelectionText: "AFFA_LIBE" };
        // Important le dernier argument à true pour ne pas faire le JSON.parse
        // car on envoie du vrai JSON
        ListDataItem_Picker(serviceName, "Affaire origine : Sélection", '1150px', '600px', false, this.isEditable, dataBindings, true);
    },
    // Ici faire le refresh des grid (histo ag. Contr et liste des engagement)
    // car elles sotn en autoBind false
    dataBind() {
        this.gestionDroits();
        if (this.IsNewAffaire == false) {
            this.setSecteurActivite();
            this.setMetiCode();

        }
        this.setAffaireAccess();
        // on sélectionne par défaut le 1er onglet
        let tabStrip = $("#AffaireTabStrip").data("kendoTabStrip");
        let firstTab = tabStrip.tabGroup.children("li").eq(0);
        tabStrip.select(firstTab);
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/552
        if (this.IsNewAffaire)
            this.set("TRANSFERT_WEB_FRAME_ENABLED", this.isEditable);
    },
    idAffaire() {
        if (this.IsNewAffaire)
            return this.get("AFFA_ID_GENERE");
        else
            return this.get("AFFA_ID");
    },
    formTitle() {
        let title = "";
        if (this.IsNewAffaire) // En création
            title = "Ajout d'une affaire";
        else // En modification 
            title = kendo.format("Modification de {0}", this.AFFA_LIBE);
    },
    isPrintVisible() {
        return !this.isEditable;
    },
    setSecteurActivite() {
        let self = this;
        setElemProgress("SEAC_CODE_CATE_OEUV_CODE", true);
        $.post({
            url: urlAffaireSetSecteurActivite,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (affaireItem) {
                setElemProgress("SEAC_CODE_CATE_OEUV_CODE", false);
                // On met à jour le code métier
                self.set("SEAC_CODE", affaireItem.SEAC_CODE);
                // On met à jour le code métier libellé long avec le statut du manddat
                self.set("SEAC_CODE_CATE_OEUV_CODE", affaireItem.SEAC_CODE_CATE_OEUV_CODE);
                // Autres données nécessaires de la catégorie d'oeuvre
                self.set("CATE_OEUV_GEST", affaireItem.CATE_OEUV_GEST);
                self.set("CATE_OEUV_WEB", affaireItem.CATE_OEUV_WEB);
                self.set("CATE_OEUV_TYPE", affaireItem.CATE_OEUV_TYPE);
                // On met à jour l'activationd e la frameWeb
                self.set("TRANSFERT_WEB_FRAME_ENABLED", affaireItem.TRANSFERT_WEB_FRAME_ENABLED && self.isEditable);


                if (self.CATE_OEUV_GEST == "O") {
                    self.set("isLibelleEnabled", false);
                    self.set("isOuvreSelectorEnabled", self.isEditable);
                } else {
                    self.set("isLibelleEnabled", self.isEditable);
                    self.set("isOuvreSelectorEnabled", false);
                }

            }
        });
    },
    setTalent(itemTalent) {
        if (!itemTalent.TALE_ID) {
            return;
        }
        // Initialiser l'affaire avec certaines données issues du talent
        this.set("ASSI_CODE", itemTalent.ASSI_CODE);
        this.set("COMP_CODE", itemTalent.COMP_CODE);
        this.set("PRES_CODE", itemTalent.PRES_CODE);
        // On récupère les agents et les pourcentages de partage de la fiche Talent
        this.set("AFFA_AGIN_COUR_COD1", itemTalent.AGEN_CODE);
        this.set("AFFA_AGIN_COUR_COD2", itemTalent.TALE_AGEN_AUT1);
        this.set("AFFA_AGIN_COUR_COD3", itemTalent.TALE_AGEN_AUT2);

        if (itemTalent.TALE_AGEN_REFE_PCT == null) {
            this.set("AFFA_AGIN_COUR_PCT1", 100);
        } else {
            this.set("AFFA_AGIN_COUR_PCT1", itemTalent.TALE_AGEN_REFE_PCT);
        }
        this.set("AFFA_AGIN_COUR_PCT2", itemTalent.TALE_AGEN_PCT1);
        this.set("AFFA_AGIN_COUR_PCT3", itemTalent.TALE_AGEN_PCT2);
        // Refresh du meti code et du statut du mandat car dépend du talent
        this.setMetiCode();
        /*
            If txtTalent <> "" Then
                txtLibelleTalent.Text = Feuille.cAffaire.TalentDescription(txtTalent, strAgent, strAssistante, strComptable, strPresse, AgentAutre1:=strAgentAutre1, AgentAutre2:=strAgentAutre2, PctAgentRef:=strPctAgentRef, PctAgentAutre1:=strPctAgentAutre1, PctAgentAutre2:=strPctAgentAutre2)
            Else
                txtLibelleTalent.Text = ""
            End If
            If txtLibelleTalent.Text <> "" And txtTalent.Text <> tAffaire.TalentID Then
                cboAssistante.BoundText = strAssistante
                cboCompta.BoundText = strComptable
                cboPresse.BoundText = strPresse
        '        'PAD DEBUT INTEGRATION
        '        ' 09/02/2011
        '        cboJuridique.BoundText = str
        '        'FIN INTEGRATION
                'On récupère les agents et les pourcentages de partage de la fiche Talent
                'evolution faite le 13/11/2002 par Mc VRD
                cboAgentInt1.BoundText = strAgent
                cboAgentInt2.BoundText = strAgentAutre1
                cboAgentInt3.BoundText = strAgentAutre2
                If strPctAgentRef = "" Then
                    txtPctAgent1.Text = "100"
                Else
                    txtPctAgent1.Text = strPctAgentRef
                End If
                txtPctAgent2.Text = strPctAgentAutre1
                txtPctAgent3.Text = strPctAgentAutre2
                Call cboActivite_Change
            End If

        */
    },
    etatAffaire() {
        let self = this;
        setElemProgress("AFFA_ETAT", true);
        $.post({
            url: urlAffaireEtat,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (data) {
                setElemProgress("AFFA_ETAT", false);
                self.set("AFFA_ETAT", data);
            }
        });
    },
    setMetiCode() {
        let self = this;
        setElemProgress("METI_CODE_ACTI_WEB", true);
        $.post({
            url: urlAffaireSetMetierCode,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (affaireItem) {
                setElemProgress("METI_CODE_ACTI_WEB", false);
                // On met à jour le code métier
                self.set("METI_CODE", affaireItem.METI_CODE);
                // On met à jour le code métier libellé long avec le statut du manddat
                self.set("METI_CODE_ACTI_WEB", affaireItem.METI_CODE_ACTI_WEB);
                // On met à jour l'activationd e la frameWeb
                self.set("TRANSFERT_WEB_FRAME_ENABLED", affaireItem.TRANSFERT_WEB_FRAME_ENABLED && self.isEditable);
            }
        });
    },
    generateAffaireId() {
        let urlPopup = urlMvvmViewsPopupBaseUrl + "/affaireId.html";
        navigationContext.loadUrlPopupMvvm(urlPopup, "CreateIdAffaire", this, "Création d'un n° d'affaire", 280, 265);
    }
    , validationText() {
        if (this.get("AFFA_VALI_BOOL") == true) {
            return "Invalidation";
        } else {
            return "Valider";
        }
    }
    , validate() {
        let self = this;
        setElemProgress("AFFA_PANEL_VALIDATION", true);
        $.post({
            url: urlAffaire_Valider,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (data) {
                setElemProgress("AFFA_PANEL_VALIDATION", false);
                if (data.dataRule.IsValid == false) {
                    generateWithModal(data.dataRule.Message, "error");
                    return false;
                } else {
                    self.set("AFFA_VALI_BOOL", data.viewModel.AFFA_VALI_BOOL);
                    self.set("AFFA_OPER_VALI", data.viewModel.AFFA_OPER_VALI);
                    self.set("AFFA_DATE_VALI", data.viewModel.AFFA_DATE_VALI);
                }
            }
        });
    },
    terminate() {
        let self = this;
        setElemProgress("AFFA_PANEL_TERMINAISON", true);
        $.post({
            url: urlAffaire_Terminer,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (data) {
                setElemProgress("AFFA_PANEL_TERMINAISON", false);
                if (data.dataRule.IsValid == false) {
                    generateWithModal(data.dataRule.Message, "error");
                    return false;
                } else {
                    self.set("AFFA_TERM_OPER", data.viewModel.AFFA_TERM_OPER);
                    self.set("AFFA_TYPE_CLOT", data.viewModel.AFFA_TYPE_CLOT);
                    self.set("isTerminaisonEnabled", self.isEditable);
                    // On déclenche le changement du type de clot
                    self.typeTerminaisonChanged();
                    // Alimentée dans le service Affaire_Terminer pour rendre dispo dans la dropDown de type
                    // de terminaison d'affaire que les modes autorisés
                    console.log(" data.viewModel.AFFA_TYPE_CLOT_AUTORISES", data.viewModel.AFFA_TYPE_CLOT_AUTORISES);
                    DropDownSetFilters("AFFA_TYPE_CLOT", data.viewModel.AFFA_TYPE_CLOT_AUTORISES);
                }
            }
        });
    },
    typeTerminaisonChanged() {  
        /*
       Private Sub cboTypeTerminaison_Click()
           If Trim(cboTypeTerminaison) = "" Then
               txtDateTerminaison.Enabled = False
               txtDateTerminaison.Text = ""
               txtOperateurTerminaison = ""
               chkWeb.Enabled = True
           Else
               txtDateTerminaison.Enabled = True
               txtOperateurTerminaison = Operateur.Code
               If LirecboTypeTerminaison = STI_TYPE_CLOT_SANS Then
                   If chkWeb.Value = vbChecked Then Call MsgBox("Attention la terminaison annule le transfert de l'affaire sur le CV du talent.", vbExclamation)
                   chkWeb.Value = vbUnchecked
                   chkWeb.Enabled = False
               Else
                   chkWeb.Enabled = True
               End If
           End If
       End Sub
       */
        let STI_TYPE_CLOT_SANS = "SS";
        if (!this.AFFA_TYPE_CLOT) {
            this.set("isDateTerminaisonEnabled", false);
            this.set("AFFA_TERM_DATE", null);
            this.set("AFFA_TERM_OPER", null);
            this.set("AFFA_TRAN_WEB_BOOL", true);
        } else {
            this.set("isDateTerminaisonEnabled", this.isEditable);
            this.set("AFFA_TERM_OPER", currentUserProfile.UserLogin);
            // NBA le 07/06/2021 a partir d'aujourd'hui la terminison d'une affaire n'annule plus le trasfert de celle ci sur le cv
            if (this.AFFA_TYPE_CLOT == STI_TYPE_CLOT_SANS) {
                if (this.AFFA_TRAN_WEB_BOOL == true) {
                    showDialogOk("Attention la terminaison sans suite annule le transfert de l'affaire sur le CV du talent.");
                    this.set("AFFA_TRAN_WEB_BOOL", false);
                    this.set("TRANSFERT_WEB_FRAME_ENABLED", false);
                } else {
                    this.set("TRANSFERT_WEB_FRAME_ENABLED", this.isEditable);
                }
            }
            else
            {
                this.set("AFFA_TRAN_WEB_BOOL", true);
                this.set("TRANSFERT_WEB_FRAME_ENABLED", this.isEditable);
            }
        }
    },
    transfertWebChanged() {
        let self = this;
        setElemProgress("AFFA_PANEL_TRANSFERT_WEB", true);
        $.post({
            url: urlAffaire_TransfertWeb_Confirm,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (dataRule) {
                setElemProgress("AFFA_PANEL_TRANSFERT_WEB", false);
                if (dataRule.IsValid == false) {
                    showDialogYesNo(dataRule.Message, AffaireTransfertWeb);
                } else {
                    AffaireTransfertWeb();
                }
            }
        });
    }
    , transfertWeb(rep) {
        // ici, le rep est la réponse de l'utilisateur à la question
        // $"Cette action créera une ligne dans le CV du talent avec l'année de l'oeuvre ({oeuvre.OEUV_ANNE}), Etes-vous d'accord? \nDans le cas contraire l'année utilisée sera celle de l'affaire.";
        this.set("AFFA_CONFIRM_CVANNEE", rep);
        let self = this;
        setElemProgress("AFFA_PANEL_TRANSFERT_WEB", true);
        $.post({
            url: urlAffaire_TransfertWeb,
            data: this.getJSON(), //easy way to get a clean copy
            success: function (viewModel) {
                setElemProgress("AFFA_PANEL_TRANSFERT_WEB", false);
                self.set("ANNEE_CV", viewModel.ANNEE_CV);
                self.set("ANNEE_FIN_CV", viewModel.ANNEE_FIN_CV);
                self.set("AFFA_TRAN_DATE_DEMA", viewModel.AFFA_TRAN_DATE_DEMA);
            }
        });
    },
    archive() {

    },
    viewContrat() {
        //YTR:21/06/2018
        //Ticket:528
        //Si boutton appelé depuis l'ecran tabAffaire selectionner le tab 7 
        if (viewModelContext.ecranAppelant() == "TabAffaireListe") {
            selectTab(7);
        } else {
            //Sinon s'il est appelé depuis l'ecran talent affaire ouvrir dans popup
            navigationContext.loadUrlPopup(urlAffaireContrats, 'ListContratAffaire', 'Liste : Contrat', 1280, 900);
        }
    },
    viewClause() {
        if (viewModelContext.ecranAppelant() == "TabAffaireListe") {
            selectTab(9);
        } else
            navigationContext.loadUrlPopup(urlClauseAffaireListe, 'ListClauseAffaire', 'Liste : Clause', 1280, 900);
    },
    callModifContractant() {
        /*    
    If txtNouveauContCourant.Text = "" Then
        MsgBox "Aucun nouveau producteur n'a été saisi.", vbOKOnly, App.ProductName
        txtNouveauContCourant.SetFocus
    ElseIf Feuille.cAffaire.EcheanceRelancableExiste(tAffaire.Id) Then
        MsgBox "Cette affaire est utilisée dans une ou plusieurs échéances, son contractant ne peut pas être modifié.", vbExclamation, App.ProductName
    ElseIf chkValide.Value = vbChecked Then
        MsgBox "Cette affaire est validée, son contractant ne peut pas être modifié.", vbExclamation, App.ProductName
    Else
        Reponse = MsgBox("Etes-vous sûr de vouloir modifier le contractant de cette affaire ?", vbYesNo + vbQuestion, App.ProductName)
        If Reponse = vbYes Then
            txtContCour.Text = txtNouveauContCourant.Text
            Call RechargementEcran(False)
        End If
        */
        // on accepte de modifier le contractant de l'oeuvre si elle n'est utilisée dans aucune affaire sinon elle doit être mutée
        if (!this.AFFA_CONT_COUR_ID_NEW) {
            showDialogOk("Aucun nouveau contractant n'a été saisi.");
        } else if (this.AFFA_ECHE_RELANCABLE_EXIST) {
            showDialogOk("Cette affaire est utilisée dans une ou plusieurs échéances, son contractant ne peut pas être modifié.");
        }
        else if (this.AFFA_VALI_BOOL) {
            showDialogOk("Cette affaire est validée, son contractant ne peut pas être modifié.");
        } else {
            showDialogYesNo("Etes-vous sûr de vouloir modifier le contractant de cette affaire ?", fn_Affaire_ModifContractant_CallBack)
        }
    }
        , modifContractant(rep) {
            if (rep == true) { // L'utilisateur a répondu "Oui" dans la boîte de dialogue showDialogYesNo
                this.set("AFFA_CONT_ORIG_ID", this.AFFA_CONT_COUR_ID_NEW);
                this.set("AFFA_CONT_NOM", this.AFFA_CONT_COUR_NOM_NEW);
                this.set("AFFA_CONT_COUR_ID", this.AFFA_CONT_COUR_ID_NEW);
                this.set("AFFA_CONT_COUR_NOM", this.AFFA_CONT_COUR_NOM_NEW);
                // SST 18/08/2017 Bizarre normalement on doit jamais modifier l'origine mais c'est comme çà dans le vb6
                this.set("ModifierContractant", true);
                // On déclenche la sauvegarde
                this.beforeSave();
            } else {
                this.set("ModifierContractant", false);
            }
        }
        , callMuterContractant() {
            /*
                If txtNouveauContCourant.Text = "" Then
                    MsgBox "Aucun nouveau producteur n'a été saisi.", vbOKOnly, App.ProductName
                    txtNouveauContCourant.SetFocus
                ElseIf DicDroit.Exists(STI_DROIT_MUTER) Then
                        blContractantMute = True
                        bModif = True
                ElseIf MsgBox("Etes-vous sûr de vouloir muter le contractant de cette affaire ?", vbYesNo + vbQuestion, App.ProductName) = vbYes Then
                    bModif = True
                    blContractantMute = True
                Else
                    blContractantMute = False
                    bModif = False
                End If
                If bModif = True Then
                    Call RechargementEcran
                End If
                     If blContractantMute Then
                        .ContOrigine = LireTextBox(txtContCourOrig, stiDec)
                      Else
                        .ContOrigine = LireTextBox(txtContCour, stiDec)
                      End If
            */
            // on accepte de modifier le contractant de l'oeuvre si elle n'est utilisée dans aucune affaire sinon elle doit être mutée
            if (!this.AFFA_CONT_COUR_ID_NEW) {
                showDialogOk("Aucun nouveau contractant n'a été saisi.");
            } else if (hasDroit(CST_Droits.STI_DROIT_MUTER)) {
                this.muterContractant(true);
            }
            else {
                showDialogYesNo("Etes-vous sûr de vouloir muter le contractant de cette affaire ?", fn_Affaire_MuterContractant_CallBack);
            }
        }
        , muterContractant(rep) {
            if (rep == true) { // L'utilisateur a répondu "Oui" dans la boîte de dialogue showDialogYesNo
                this.set("MuterContractant", true); // utile côté C# pour écrire oui/non dans Historique_Contractant_Affaire
                this.modifContractant(true); // On modifie également les champs (car la mutation englobe la modif)
                // Attention !!!!! --> Surtout pas déclencher la sauvegarde car déjà fait dans modifContractant
                // this.beforeSave();
            } else {
                this.set("MuterContractant", false);
            }
        }

        , modifAgent() {
            /*
            If chkModifAgent.Value = vbChecked Then
                If Feuille.cAffaire.EcheanceRelancableExiste(tAffaire.Id) Then
                    Call MsgBox("Impossible de modifier le(s) agent(s) car des échéances existent sur cette affaire", vbCritical)
                    chkModifAgent.Value = vbUnchecked
                Else
                    blAgentModif = True
                    cboAgentInt1.Locked = False
                    cboAgentInt2.Locked = False
                    cboAgentInt3.Locked = False
                    cboAgentExt.Locked = False
                    txtPctAgent1.Locked = False
                    txtPctAgent2.Locked = False
                    txtPctAgent3.Locked = False
                    txtPctAgentExterne.Locked = False
                    chkModifAgent.Enabled = False
                    chkMutationAgent.Enabled = False
                End If
            End If
            */
            if (this.AFFA_ECHE_RELANCABLE_EXIST) {
                showDialogOk("Impossible de modifier le(s) agent(s) car des échéances existent sur cette affaire");
                this.set("ModifierAgent", false);
            } else {
                this.set("ModifierAgent", true);
            }

        }
        , muterAgent() {
            this.set("ModifierAgent", true); // On modifie également les champs (car la mutation englobe la modif)
            this.set("MuterAgent", true); // utile côté C# pour écrire oui/non dans Historique_Agent_Affaire
            /*
        If chkMutationAgent.Value = vbChecked Then
            blAgentMute = True
            cboAgentInt1.Locked = False
            cboAgentInt2.Locked = False
            cboAgentInt3.Locked = False
            cboAgentExt.Locked = False
            txtPctAgent1.Locked = False
            txtPctAgent2.Locked = False
            txtPctAgent3.Locked = False
            txtPctAgentExterne.Locked = False
            chkModifAgent.Enabled = False
            chkMutationAgent.Enabled = False
        End If
            */
        }
        , consignes() {
            let contentHtml = "";
            contentHtml += " <div>";
            contentHtml += " <h5>Le résumé de la rémunération du talent de cette affaire s'ajoutera aux résumés des affaires précédentes.</h5>";
            contentHtml += " <h5>Ainsi l'agent de ce talent disposera immédiatement des renseignements nécessaires à toute nouvelle négociation.</h5>";
            contentHtml += " <h5>Talent / Résumé / Impression.</h5>";
            contentHtml += " </div>";

            showOkMessage(contentHtml, "Aide résumé", 350);
        },
    printResume() {
        let reportDefintion = this.getReportConfig();

        //Heriter de viewModelReportBaseClass pour avoir la methode processReport()
        // extend la classe viewModel prédéfinie avec l'interface reportDefinition
        var bindingViewModelClass = viewModelReportBaseClass.extend(reportDefintion);
        let vmodel = new bindingViewModelClass(this);
        vmodel.set('reportTitle', "Résumé.");
        vmodel.processReport();
    },
    getReportConfig() {
        // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
        let paramArray = [
            //paramètres de la requete
            { paramName: "AFFA_ID", paramValue: this.AFFA_ID },
            { paramName: "AFFA_AGIN_COUR_COD1", paramValue: this.AFFA_AGIN_COUR_COD1 },
        ];
        let objReportConfig = {
            // Définition des membres de base
            reportName: "FicheResumeTalent",
            reportKendoTitle: this.reportTitle,
            reportParams: paramArray
        };
        return objReportConfig;
    },
    close() {
        // Cacher la zone Détails
        $("div#affaireList").slideDown();
        // Montrer la liste
        $("div#affaireDetails").slideUp();
    }
        , beforeSave(e) {

            //http://nbconseil-helpdesk.com/cockpit/tickets/edit/711
            if (!this.AFFA_CONT_COUR_ID) {
                generateWithModal("Le contractant est obligatoire.", "error");
                return;
            }

            // if (e c'est à dire un vrai click sur le bouton et pas un appel exemple this.beforeSave();
            if (e && this.AFFA_CONT_COUR_ID_NEW != null) {
                generateWithModal("Vous avez saisi un nouveau contractant, vous devez choisir le bouton Modifier ou Muter.", "error");
                return;
            }

            if (NeoValidate("#frmAffaireFiche") == false) {
                return;
            }
            //MCA 10/07/2018
            // reponse sur la fiche 442
            // Vérifier la modification du contratcant courant
            if (this.AFFA_PLAN_DECL && moment(this.AFFA_PLAN_DECL).format('D') != "1") {
                generateWithModal("Engagement date de déclaration : Vous devez sélectionner le 1er du mois.", "error");
                return false;
            }
            // post json to save to server database
            this.controleSaisieAvecForcage();
        }
        , controleSaisieAvecForcage() {
            ShowSpinner();
            $.post({
                url: urlAffaireSaisieForcage,
                data: this.getJSON(),
                success: function (rules) {
                    HideSpinner();
                    if (rules && rules.length > 0) {
                        // S'il y a certaines règles de saisie avec forçage, 
                        // il faut les faire accepter toutes par l'utilisateur
                        // avant de procéder à la sauvegarde
                        let rulesSummary = "";
                        rules.forEach(function (elem) {
                            rulesSummary += elem.Message + "<br>";
                        });
                        rulesSummary += "Voulez-vous forcer la sélection ?";
                        showDialogOkCancel(rulesSummary,SaveAffaireData);
                    } else {
                        // Si aucune règle de saisie avec forçage n'a été renvoyée
                        // Appeler le traitement d'écriture dans la base de données
                        //  EtatAffaireData();
                        SaveAffaireData()
                    }
                }
            });
        }
    //    etatAffaireData() {
    //    let self = this;
    //    ShowSpinner();
    //    $.post({
    //        url: urlAffaireEtat,
    //        data: this.getJSON(), //easy way to get a clean copy
    //        success: function (data) {
    //            HideSpinner();
    //            if (data == null) {
    //                SaveAffaireData();
    //            }
    //            else {
    //                showDialogOk(data, SaveAffaireData);
    //            }
    //        }
    //    });
    //}
    , save() {
        ShowSpinner()
        let self = this;
        $.post({
            url: urlAffaireSave,
            data: this.getJSON(),
            success: function (response) {
                HideSpinner();
                if (response.success == false) {
                    console.log("displaySaveErrors", response.errors);
                    displaySaveErrors(response.errors);
                } else {
                    // En mode création
                    if (self.IsNewAffaire) {
                        // Message success création de donnée
                        DataCreated("GridAffaire", response.itemId)
                        // Rafraîchir et en même temps filtrer l'enregistrement qu'on vient de créér
                        filterGridByItemId("GridAffaire", response.itemId)
                        // Fermer l'écran
                        self.close();
                    } else {
                        // Message success update de donnée
                        DataSaved();
                        // En mode mutation de contractant, ne pas fermer l'écran
                        // juste rafraichir l'historiques Contractant.
                        if (self.ModifierContractant == true) {
                            // reset du mode
                            self.set("ModifierContractant", false);
                            // reset des champs du nouveau contractant
                            self.set("AFFA_CONT_COUR_ID_NEW", null);
                            self.set("AFFA_CONT_COUR_NOM_NEW", null);

                            if (self.MuterContractant == true) {
                                // reset du mode
                                self.set("MuterContractant", false);
                                // rafraichir l'historiques Contractant
                                RefreshGrid("SubGridAffaireHistorique_Contractant_Affaire");
                            }
                        } else if (self.ModifierAgent == true) {
                            // reset du mode
                            self.set("ModifierAgent", false);
                            if (self.MuterAgent == true) {
                                // reset du mode
                                self.set("MuterAgent", false);
                                // rafraichir l'historiques agent
                                RefreshGrid("SubGridAffaireHistorique_Agent_Affaire");
                            }
                        } else {
                            // Sinon, fermer l'écran
                            self.close();
                        }
                        // Rafraîchir et en même temps filtrer l'enregistrement qu'on vient de mettre à jour
                        //filterGridByItemId("GridAffaire", response.itemId)
                        RefreshGridWithArgs("GridAffaire", "SelectDataRowOnLoad", "AFFA_ID", response.itemId);

                    }
                }
            }
        });
    },
    saveAffaireValidation() {
        ShowSpinner()
        $.post({
            url: urlAffaireSaveValidation,
            data: viewModelAffaire.getJSON(), //easy way to get a clean copy
            success: function (response) {
                HideSpinner()
                if (response.success == false) {
                    generateWithModal(response.message, "error");

                } else {

                    RefreshGridWithArgs("GridAffaire", "SelectDataRowOnLoad", "AFFA_ID", response.vm.AFFA_ID);
                }
            }
        });

    },
    metierListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListMetier",
                dataType: "json"
            }
        }
    }),
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        // 1. résoudre l'issue des dates avec toJSON sur lequel les équipes
        //    kendo n'ont tjours pas de réponse 
        // http://www.telerik.com/forums/observableobject-tojson-does-not-convert-date-objects-to-json
        item = toJsonDates(item); // Voir implémentation dans common.js

        item.AFFA_COMM_CONT = escapeHtmlTag(item.AFFA_COMM_CONT);
        item.AFFA_COMM_COMP = escapeHtmlTag(item.AFFA_COMM_COMP);
        item.AFFA_COMM_COMP_2 = escapeHtmlTag(item.AFFA_COMM_COMP_2);

        // Certaines dates, obligé de formater manuellement car ne contiennent pas
        // de préfixe DATE_ ni _DATE
        item.AFFA_DEBU_PREV = getJsonDate(item.AFFA_DEBU_PREV);
        item.AFFA_FIN_PREV = getJsonDate(item.AFFA_FIN_PREV);
        item.AFFA_DEBU_REEL = getJsonDate(item.AFFA_DEBU_REEL);
        item.AFFA_FIN_REEL = getJsonDate(item.AFFA_FIN_REEL);

        item.AFFA_PLAN_DECL = getJsonDate(item.AFFA_PLAN_DECL);
        item.AFFA_PLAN_TRAI = getJsonDate(item.AFFA_PLAN_TRAI);

        item.AFFA_AGIN_ORIG_PCT1 = toJsonInteger(item.AFFA_AGIN_ORIG_PCT1);
        item.AFFA_AGIN_ORIG_PCT2 = toJsonInteger(item.AFFA_AGIN_ORIG_PCT2);
        item.AFFA_AGIN_ORIG_PCT3 = toJsonInteger(item.AFFA_AGIN_ORIG_PCT3);
        item.AFFA_AGEX_ORIG_PCTG = toJsonInteger(item.AFFA_AGEX_ORIG_PCTG);
        item.AFFA_AGIN_COUR_PCT1 = toJsonInteger(item.AFFA_AGIN_COUR_PCT1);
        item.AFFA_AGIN_COUR_PCT2 = toJsonInteger(item.AFFA_AGIN_COUR_PCT2);
        item.AFFA_AGIN_COUR_PCT3 = toJsonInteger(item.AFFA_AGIN_COUR_PCT3);
        item.AFFA_AGEX_COUR_PCTG = toJsonInteger(item.AFFA_AGEX_COUR_PCTG);

        item.AFFA_COMM_TAUX = toJsonDecimal(item.AFFA_COMM_TAUX);
        item.AFFA_PREV_GLOB = toJsonDecimal(item.AFFA_PREV_GLOB);
        item.AFFA_PREV_DEVI = toJsonDecimal(item.AFFA_PREV_DEVI);
        delete item.DOSS_ARCHIVE;



        // 2. Alleéger le viewmodel à envoyer au serveur (exemple delete item.LabelProducteur)
        return item; //return the copy to be serialized
    },

    //Onglet Archive
    isCommentsVisible: false,

    isBtnArchiveEnabled() {
        return (!this.DOSS_ARCHIVE.IsNewDoss_Archive);
    },

    //boutton Archive pour afficher la liste des document du dossier 
    previewArchiveFolder: function () {
        let appContext = {
            UseKendoWindow: false,
            ClientApp: 'GDM',
            OPER_CODE_GDM: currentUserProfile.UserLogin,
            OPER_MDP_WEB_GDM: currentUserProfile.User_MDP_WEB,
            TenantID: currentUserProfile.UserSocieteLoginId,
            UseCase: "PREVIEW_FOLDER",
            dIdTal: this.DOSS_ARCHIVE.TALE_ARCH_ID,
            dType: this.DOSS_ARCHIVE.DOSS_TYPE,
            dRang: this.DOSS_ARCHIVE.DOSS_RANG,
            dNomTal: this.AFFA_TALE_NOM,
            dTitOeuv: this.DOSS_ARCHIVE.DOSS_TITR_OEUV
        };
        ViewGedAction(appContext);
    },
    previewArchiveBtnTitre() {
        return "  Archive numérique";
    },
    dateReferenceDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ListDateReference",
                dataType: "json",
            }
        }
    }),
    onChangeDateReference() {
        let self = this;
        switch (this.get("TYDR_CODE")) {
            case "SIG":
                this.setDateContrat();
                break;
            case "SOR":
                this.setDateSortieOeuvre();
                break;
        }

    },
    setDateContrat() {
        if (this.AFFA_ID != 0) {
            let self = this;
            setElemProgress("AFFA_DATE_DEBU_DROI", true);
            $.post({
                url: urlAffaireSetDateContrat,
                data: { idAffaire: this.AFFA_ID },
                success: function (data) {
                    setElemProgress("AFFA_DATE_DEBU_DROI", false);
                    if (data != null) {
                        // On met à jour la date du doc
                        self.set("AFFA_DATE_DEBU_DROI", data.result);
                    }
                }
            });
        }
    },
    setDateSortieOeuvre() {
        if (this.OEUV_ID != null) {
            let self = this;
            setElemProgress("AFFA_DATE_DEBU_DROI", true);
            $.post({
                url: urlAffaireSetDateSortieOeuvre,
                data: { idOeuvre: this.OEUV_ID },
                success: function (data) {
                    setElemProgress("AFFA_DATE_DEBU_DROI", false);
                    if (data != null) {
                        // On met à jour la date du doc
                        self.set("AFFA_DATE_DEBU_DROI", data.result);
                    }
                }
            });
        }
    },
    onChangeDureeDroit() {
        if (this.AFFA_DURE_DROI != null) {
            let dateDebut = this.AFFA_DATE_DEBU_DROI;
            let NBMonth = this.AFFA_DURE_DROI;
            let dateFin = moment(dateDebut).add(NBMonth, 'months').toDate();
            this.set("AFFA_DATE_FIN_DROI", dateFin)
        }
    },
});
