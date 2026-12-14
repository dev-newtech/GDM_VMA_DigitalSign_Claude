viewModelContext = {

    // permet d'extraire des "vrais" booleen à partir de bolean (char(1) 'O' ou 'N')
    setDataItemBooleanProps: function (dataItem) {
        if (dataItem == null || "object" != typeof dataItem) return dataItem;
        for (var attr in dataItem) {
            if (attr.endsWith("_BOOL")) {
                // On extrait le nom de l'attribut (char(1) 'O' ou 'N')
                let boolStrAttribute = attr.replace("_BOOL", "");
                if (dataItem.hasOwnProperty(boolStrAttribute)) {
                    dataItem[attr] = dataItem[boolStrAttribute] == "O";
                }
            }
                // permet d'extraire des "I" / "C" à partir de bolean (char(1) 'I' ou 'C')
            else if (attr.endsWith("_CERT")) {
                // On extrait le nom de l'attribut (char(1) 'I' ou 'C')
                let boolStrAttribute = attr.replace("_CERT", "");
                if (dataItem.hasOwnProperty(boolStrAttribute)) {
                    dataItem[attr] = dataItem[boolStrAttribute] == "C";
                }
            }
        }
        return dataItem;
    }
    , bindOpenDatePicker(divParentId, dataItem) {

        $("#" + divParentId + " input[data-role='datepicker']").each(function (index, elem) {
            let dt = $(elem);
            // Dtruite le contrôle
            dt.data("kendoDatePicker").destroy();
            // On l erefabrique de nouveau
            dt.kendoDatePicker();
            var datepicker = dt.data("kendoDatePicker");
            datepicker.bind("open", bindOpenDt);
        });


    }
    , chargesSocialesDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiServiceBaseUrl + "/ListChargesSociales",
                dataType: "json"
            }
        }
    }),
    ecranAppelant: function () {
        let tabContent = getCurentTabDiv();
        if (!tabContent)
            return "";
        if (tabContent.length == 0)
            return "";
        return tabContent.attr("id");
    },
    // Rafraichir le binding d'un  Editor Grid Popup ouvert
    // aprés l'extension d'autre sprop/méthodes MVVM (Exemple popup OeuvreAchive)
    bindGridPopupEditor: function (dataItem) {
        let popupContainer = $(".k-popup-edit-form.k-window-content.k-content");
        // Bind popup Editor
        kendo.bind(popupContainer, dataItem);
        //e.container.data().kendoWindow.bind("deactivate", function () { console.log(1); });
    },
    getInfofacture: function (senderElement, numFact, idDiv) {
        let affectComboValue = (senderElement.TypeAffectationMono == null ||
            senderElement.TypeAffectationMono == "" || senderElement.TypeAffectationMono == "...") ? senderElement.ENCA_TYPE : senderElement.TypeAffectationMono;
        let self = this;
        //poster vers RechercheInfoFacture
        // récupérer l'échéance correspondate 
        // s'il n'existe pas : généer un erreur : data rules 
        // on success récupérer l'écheance dans dataItemSelected 
        // pour ne pas répéter le bloc du code 

        setElemProgress(idDiv, true);
        $.post({
            url: urlRechercheInfoFacture,
            data: { numFact: numFact, typeAffectationMono: affectComboValue },
            success: function (response) {
                setElemProgress(idDiv, false);
                let rules = response.dataRule;
                let dataItem = response.data;
                if (rules.Message) {
                    generateWithModal(rules.Message, "error");
                    return
                }
                else {
                    self.recupDataFromDataItemSelected(senderElement, dataItem)
                    senderElement.DoAfterGetInfoFacture(dataItem, senderElement)
                }
            }
        });
    },
    recupDataFromDataItemSelected(senderElement, dataItemSelected) {
        let typeMvtFond = viewModelContextSearch.ListModeMvtFond.get('CritereType');
        let typeAffectation = (!senderElement.TypeAffectationMono) ? senderElement.ENCA_TYPE : senderElement.TypeAffectationMono
        // si la vl du combo du mono affecta est Talent 
        //if (affectComboValue == 'T') {
        senderElement.set("TALENT_FULL_NAME", dataItemSelected.TALENT_FULL_NAME)
        senderElement.set("CONT_NOM", dataItemSelected.CONTRACTANT_NOM)
        senderElement.set("PAYEUR_NOM", dataItemSelected.PAYEUR_NOM)
        senderElement.set("AYANT_FULL_NAME", dataItemSelected.AYANT_FULL_NAME)
        senderElement.set("TYPE_REMU_CODE", dataItemSelected.TYPE_REMU_CODE)
        senderElement.set("ECHE_TALE_MONT", dataItemSelected.ECHE_TALE_MONT)
        senderElement.set("AFFA_LIBE", dataItemSelected.AFFA_LIBE)
        senderElement.set("ECHE_LIBE", dataItemSelected.ECHE_LIBE)
        senderElement.set("AFFA_ID", dataItemSelected.AFFA_ID)
        senderElement.set("ECHE_COMM_SOLD", dataItemSelected.ECHE_COMM_SOLD)
        senderElement.set("ECHE_COMM_MONT", dataItemSelected.ECHE_COMM_MONT)
        senderElement.set("ECHE_COMM_TAUX_TVA", dataItemSelected.ECHE_COMM_TAUX_TVA)
        senderElement.set("ECHE_FACO_TIER_PAYR", dataItemSelected.ECHE_FACO_TIER_PAYR)
        senderElement.set("CONT_ID", dataItemSelected.CONT_ID)
        senderElement.set("ECHE_RANG", dataItemSelected.ECHE_RANG)
        senderElement.set("ECHE_TALE_SOLD", dataItemSelected.ECHE_TALE_SOLD)
        senderElement.set("ECHE_TALE_CUMU", dataItemSelected.ECHE_TALE_CUMU)
        senderElement.set("ECHE_FARE_NUME", dataItemSelected.ECHE_FARE_NUME)
        senderElement.set("ECHE_FACO_NUME", dataItemSelected.ECHE_FACO_NUME)
        senderElement.set("TALE_ID", dataItemSelected.TALE_ID)
        senderElement.set("AYAN_ID", dataItemSelected.AYAN_ID)
        if (typeAffectation == "TAL")
            senderElement.set("FACT_NUME", dataItemSelected.ECHE_FARE_NUME)
        else
            senderElement.set("FACT_NUME", dataItemSelected.ECHE_FACO_NUME)
        //si multi affectation
        //http://nbconseil-helpdesk.com/cockpit/tickets/edit/240
        if (!senderElement.TypeAffectationMono) {
            let compteAuxi = (dataItemSelected.ECHE_FACO_TIER_PAYR == null) ? dataItemSelected.CONT_ID : dataItemSelected.ECHE_FACO_TIER_PAYR;
            senderElement.set("ENCA_COMP_AUXI", compteAuxi)
        }
    },
    // Binding MVVM de l'écran agent
    bindViewModel_Agent: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelAgentClass.extend();
        viewModelAgent = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#agentView"), viewModelAgent);

        // Icône "copier" dans les champs texte de la fiche
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#agentView");
        }
    },

    // Binding MVVM de l'écran Oeuvre Details
    bindViewModel_Oeuvre: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);

        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelOeuvreClass.extend();
        viewModelOeuvre = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#oeuvreDetails"), viewModelOeuvre);

        // Icône "copier" dans les champs texte de tous les onglets
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#oeuvreDetails");
        }
    },
    // Binding MVVM de l'écran Oeuvre Details
    bindViewModel_Mandat: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);

        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelMandatClass.extend();
        viewModelMandat = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#mandatView"), viewModelMandat);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#mandatView");
        }
        this.bindOpenDatePicker("mandatView", dataItem);
    },
    // Binding MVVM de l'écran Affaire Details
    bindViewModel_Affaire: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);

        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelAffaireClass.extend();
        viewModelAffaire = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#affaireDetails"), viewModelAffaire);

        // Icône "copier" dans les champs texte de tous les onglets et du pied de page
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#affaireDetails #AffaireTabStrip, form#frmAffaireFiche > div.container-fluid");
        }
    },
    // Binding MVVM de l'écran Talent Details
    bindViewModel_Talent: function (dataItem) {
        // cet objet sert à garder les anviennes prop values de l'objet avant
        // le bindong et avant la saisie utilisateur
        // peut aider bcp si on veut annuler une valeur
        // ou la comparer par rapport à l'ancienne valeur
        // Et extraire les vrais booleans
        talentRawDataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelTalentClass.extend();
        viewModelTalent = new viewModelClass(talentRawDataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#talentDetailView"), viewModelTalent);

        // Icône "copier" dans les champs texte de tous les onglets
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#talentDetailView");
        }
    },
    // Binding MVVM de l'écran Talent Details
    bindViewModel_Contractant: function (dataItem) {
        // cet objet sert à garder les anviennes prop values de l'objet avant
        // le bindong et avant la saisie utilisateur
        // peut aider bcp si on veut annuler une valeur
        // ou la comparer par rapport à l'ancienne valeur
        // Et extraire les vrais booleans
        contractantRawDataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelContractantClass.extend();
        viewModelContractant = new viewModelClass(contractantRawDataItem);
        // bind panel datail to viewModel
        //kendo.bind($("div#contractantDetails"), viewModelContractant);        
        //YTR on bind sur la div de la vue detail et non de la vue List
        kendo.bind($("div#contractantDetailView"), viewModelContractant);

        // Icône "copier" dans les champs texte de tous les onglets
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#contractantDetailView");
        }
    },
    // Binding MVVM de l'éditor OeuvreArchive
    bindViewModel_OeuvreArchive: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelDocumentArchiveFinanceClass.extend();
        viewModelDocumentArchiveFinance = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#DocumentArchiveFinanceView"), viewModelDocumentArchiveFinance);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#DocumentArchiveFinanceView");
        }
    },
    // Binding MVVM de l'écran Compteur Details
    bindViewModel_CompteurDetail: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelCompteurDetailClass.extend();
        viewModelCompteurDetail = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#compteurDetailView"), viewModelCompteurDetail);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#compteurDetailView");
        }
    },
    // Binding MVVM de l'écran comptage
    bindViewModel_Comptage: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelComptageClass.extend();
        viewModelComptage = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#comptageView"), viewModelComptage);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#comptageView");
        }
        // Event dtPicker
        this.bindOpenDatePicker("comptageView", dataItem);
    },
    // Binding MVVM de l'écran Echeance Details
    bindViewModel_Echeance: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelEcheanceClass.extend();
        viewModelEcheance = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#echeanceView"), viewModelEcheance); //

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#echeanceView");
        }
    },
    // Binding MVVM de l'écran Clause Details
    bindViewModel_Clause: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelClauseClass.extend();
        viewModelClause = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#clauseView"), viewModelClause); //

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#clauseView");
        }
    },
    // Binding MVVM de l'écran comptage
    bindViewModel_Decompte: function (dataItem) {
        // Area et écran appelant
        //if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelDecompteClass.extend();
        viewModelDecompte = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#decompteView"), viewModelDecompte);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#decompteView");
        }
    },
    // Binding MVVM de l'écran Facture Talent Details
    bindViewModel_FactureTalent: function (dataItem) {
        // charger les datasources
        this.chargesSocialesDataSource.read();

        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelFactureTalentClass.extend();
        viewModelFactureTalent = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#factureTalentView"), viewModelFactureTalent); //

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#factureTalentView");
        }
    },
    // Binding MVVM de l'écran Facture Commission Details
    bindViewModel_FactureCommission: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelFactureCommissionClass.extend();
        viewModelFactureCommission = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#factureCommissionView"), viewModelFactureCommission); //

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#factureCommissionView");
        }
    },
    bindViewModel_MvtFond: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelMvtFondClass.extend();
        viewModelMvtFond = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#MvtFondView"), viewModelMvtFond); //

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#MvtFondView");
        }
    },
    // Binding MVVM de l'écran Batch Comptabilité
    bindViewModel_BatchCompta: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);

        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelEcrituresComptablesClass.extend();
        viewModelEcrituresComptables = new viewModelClass(dataItem);

        // bind panel datail to viewModel
        kendo.bind($("div#panelEcrituresComptables"), viewModelEcrituresComptables);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#panelEcrituresComptables");
        }
    },
    bindViewModel_AffectationMultiple: function (dataItem) {

        let viewModelClass = viewModelAffectationMultipleClass.extend();
        viewModelAffectationMultiple = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#AffectationMultipleDetail"), viewModelAffectationMultiple);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#AffectationMultipleDetail");
        }
        viewModelAffectationMultiple.databind();
    },
    bindViewModel_GDABoite: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelBoiteClass.extend();
        viewModelBoite = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#BoiteView"), viewModelBoite);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#BoiteView");
        }
    },
    bindViewModel_GDTalentArchive: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelTalentArchiveClass.extend();
        viewModelTalentArchive = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#TalentArchiveView"), viewModelTalentArchive);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#TalentArchiveView");
        }
    },
    bindViewModel_DossierArchive: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelDossierArchiveClass.extend();
        viewModelDossierArchive = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#DossierArchiveAffView"), viewModelDossierArchive);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#DossierArchiveAffView");
        }
    },
    bindViewModel_DossierArchiveDec: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelDossierArchiveDecompteClass.extend();
        viewModelDossierArchiveDecompte = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#DossierArchiveDecView"), viewModelDossierArchiveDecompte);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#DossierArchiveDecView");
        }
    },
    bindViewModel_DocumentArchive: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelDocumentArchiveClass.extend();
        viewModelDocumentArchive = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#DocumentArchiveAffView"), viewModelDocumentArchive);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#DocumentArchiveAffView");
        }
    },
    bindViewModel_DocumentArchiveDecompte: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelDocumentArchiveDecompteClass.extend();
        viewModelDocumentArchiveDecompte = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#DocumentArchiveDecView"), viewModelDocumentArchiveDecompte);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#DocumentArchiveDecView");
        }
    },

    bindViewModel_DossierArchiveMandat: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelDossierArchiveMandatClass.extend();
        viewModelDossierArchiveMandat = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#DossierArchiveMandatView"), viewModelDossierArchiveMandat);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#DossierArchiveMandatView");
        }
    },
    bindViewModel_DocumentArchiveMandat: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();

        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelDocumentArchiveMandatClass.extend();
        viewModelDocumentArchiveMandat = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#DocumentArchiveMandatView"), viewModelDocumentArchiveMandat);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#DocumentArchiveMandatView");
        }
    },
    bindViewModel_RemiseDeCheques: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelRemiseDeChequesClass.extend();
        viewModelRemiseDeCheques = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#BorderauView"), viewModelRemiseDeCheques);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#BorderauView");
        }
    },
    bindViewModel_BordereauDetail: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelBordereauDetailClass.extend();
        viewModelBordereauDetail = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#BordereauDetailView"), viewModelBordereauDetail);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#BordereauDetailView");
        }
    },
    bindViewModel_AffaireContrats: function (dataItem) {
        // Area et écran appelant
        if (dataItem != null) dataItem.callingPage = this.ecranAppelant();
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelAffaireContratsClass.extend();
        viewModelAffaireContrats = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#ContratDetailView"), viewModelAffaireContrats);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#ContratDetailView");
        }
    },
    bindViewModel_ModeleContrat: function (dataItem) {
        // Extraire les vrais booleans
        dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelModeleContratClass.extend();
        viewModelModeleContrat = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#modeleContratView"), viewModelModeleContrat);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#modeleContratView");
        }
        viewModelModeleContrat.databind();
    },
    bindViewModel_ModeleRecapRevenuList: function () {
        // Extraire les vrais booleans
        //dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelRecapRevenuListClass.extend();
        viewModelRecapRevenuList = new viewModelClass();
        // bind panel datail to viewModel
        kendo.bind($("div#ModeleRecapRevenuList"), viewModelRecapRevenuList);
        viewModelRecapRevenuList.dataBind();
    },
    bindViewModel_ModeleRecapRevenu: function (dataItem) {
        // Extraire les vrais booleans
        //dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelRecapRevenuClass.extend();
        viewModelRecapRevenu = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#ModeleRecapRevenuDetail"), viewModelRecapRevenu);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#ModeleRecapRevenuDetail");
        }
        //viewModelRecapRevenuList.databind();
    },
    bindViewModel_ModeleRecapRevenuRubrique: function (dataItem) {
        // Extraire les vrais booleans
        //dataItem = this.setDataItemBooleanProps(dataItem);
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelRecapRevenuRubriqueClass.extend();
        viewModelRecapRevenuRubrique = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#RecapModeleRevenuRubrique"), viewModelRecapRevenuRubrique);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#RecapModeleRevenuRubrique");
        }
    },
    bindViewModel_CFCriteria: function () {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelCFCriteriaClass.extend();
        viewModelCFCriteria = new viewModelClass();
        // bind panel datail to viewModel
        kendo.bind($("div#CFCriteria"), viewModelCFCriteria);
        viewModelCFCriteria.dataBind();
    },
    bindViewModel_CompteUtilisable: function () {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelCompteUtilisableClass.extend();
        viewModelCompteUtilisable = new viewModelClass();
        // bind panel datail to viewModel
        kendo.bind($("div#CompteUtilisable"), viewModelCompteUtilisable);
        viewModelCompteUtilisable.dataBind();
    },
    bindViewModel_MvvmScafold: function () {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelMvvmScafoldClass.extend();
        viewModelMvvmScafold = new viewModelClass();
        // bind panel datail to viewModel
        kendo.bind($("div#MvvmScafoldView"), viewModelMvvmScafold);
        viewModelMvvmScafold.dataBind();
    },
    bindViewModel_TalentDocument: function (dataItem) {
        // extend la calsse viewModel prédéfinie avec les propriéts récupéré depuis
        // l'objet json issu de la vue
        let viewModelClass = viewModelTalentDocumentClass.extend();
        viewModelTalentDocument = new viewModelClass(dataItem);
        // bind panel datail to viewModel
        kendo.bind($("div#talentDocumentView"), viewModelTalentDocument);

        // Icône "copier" dans les champs texte
        if (typeof ajouterBoutonsCopier === "function") {
            ajouterBoutonsCopier("div#talentDocumentView");
        }
        viewModelTalentDocument.dataBind();
    },
}
