var viewModelAffectationOD = {};

var viewModelAffectationODClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    //montSaisi: 0,
    solder_BOOL: false,
    formTitleTalent1() {
        return this.MVTF_LIBE_OPE1;
    },
    callFrom: null,
    level: 1,
    compteGeneODListDataSource() {
        /*
    ' limiter la sélection aux comptes collectifs
    Set recCompteGeneral = cService.ServCompteUtilType(CodeSociete, STI_BQ, "<>", False)
    ChargeCbo cboCompteGeneral, recCompteGeneral, "COUT_LIBE", "COUT_GENE"        
*/
        let typeCpte = "BQ";
        let selection = "<>"
        //console.log("typeMvtFond", typeMvtFond)
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/ServCompteUtilType",
                    dataType: "json",
                    data: {
                        //type_Mvt_Fond: null,
                        strTri: "COUT_LIBE",
                        typeCompte: typeCpte,
                        selection: selection
                    }
                }
            }
        })
    },
    fermerOD() {
        if (this.callFrom == "MvtFond") {
            navigationContext.closeKendoWindow();
            RefreshGridWithArgs("GridMvtFond", "SelectDataRowOnLoad", "MVTF_NUME_OPER", this.MVTF_NUME_OPER);
        } else {
            navigationContext.closeKendoWindow(2);
            RefreshGrid("GridAffectation");
        }
    },
    compteGeneChanged() {
        this.setCOUT_LIBE_And_Nom();
    },
    setCOUT_LIBE_And_Nom() {
        let self = this;
        let propCoutLibelle = "COUT_LIBE" + viewModelMvtFond.TypeAffectationMono;
        setElemProgress(propCoutLibelle, true);
        $.post({
            url: urlMvtFondsetCOUT_GENE,
            data: { coutGene: self.ENCA_COMP_GENE },
            success: function (MvtFondItem) {
                setElemProgress(propCoutLibelle, false);
                self.set("ENCA_COMP_GENE", MvtFondItem.COUT_GENE);
                self.set("COUT_LIBE", MvtFondItem.COUT_LIBE);
                self.set("COUT_BANC_NOM", MvtFondItem.COUT_BANC_NOM);
                self.set("TYCO_CODE", MvtFondItem.TYCO_CODE);
            }
        });
    },
    ResteMvt() {
        /*If taffectation.EncaSigne = "-" Then
               txtmontMvt = ConvertEnMontant(ConvertEnMontant(taffectation.EncaTTC) + ConvertEnMontant(txtmontMvt))
               txtResteMvt = ConvertEnMontant(ConvertEnMontant(txtmontMvt) - ConvertEnMontant(taffectation.EncaTTC))
               txtMontant = Abs(ConvertEnMontant(taffectation.EncaTTC))
           Else
               txtmontMvt = ConvertEnMontant(Abs(ConvertEnMontant(taffectation.EncaTTC)) + ConvertEnMontant(txtmontMvt))
               txtResteMvt = ConvertEnMontant(ConvertEnMontant(txtmontMvt) - Abs(ConvertEnMontant(taffectation.EncaTTC)))
               txtMontant = Abs(ConvertEnMontant(taffectation.EncaTTC))
           End If */
        if (this.ENCA_SIGN == '-')
            return (toDecimalValue(this.get('MVTF_MONT')) - toDecimalValue(this.get('ENCA_TTC')));
        else
            return (toDecimalValue(this.get('MVTF_MONT')) - Math.abs(toDecimalValue(this.get('ENCA_TTC'))));

    },
    isCompteCTA() {
        let typeCpteUtili = this.get("TYCO_CODE");
        return ("CTA" == typeCpteUtili)
    },
    isCompteCCA() {
        let typeCpteUtili = this.get("TYCO_CODE");
        return ("CCA" == typeCpteUtili)
    },
    isCompteCCO() {
        let typeCpteUtili = this.get("TYCO_CODE");
        return ("CCO" == typeCpteUtili)
    },
    isCpteother() {
        let typeCpteUtili = this.get("TYCO_CODE");
        let cpteOther = ("CCO" != typeCpteUtili && "CCA" != typeCpteUtili && "CTA" != typeCpteUtili);
        return cpteOther;
    },
    selectAuxiliaireOD() {
        let typeCpteUtili = this.get("TYCO_CODE");
        let serviceName;
        let dataBindings;
        switch (typeCpteUtili) {
            case "CCA":
                MvvmListSelector_Picker(
                this
              , urlAyDroitListe
              , "MvvmSelector_AyDroitEditionRelevDesOperCmptCour"
              , "Sélection d'un ayants droits"
              , "1150px"
              , "600px"
              , false
              , true
              , {
                  DataMember: "ENCA_COMP_AUXI",
                  DataText: "AuxNom",
                  DataSelectionMember: "AYAN_ID",
                  DataSelectionText: "AYANT_FULL_NAME"
              });
                break;
            case "CCO":
                MvvmListSelector_Picker(
                this
              , urlContractantListe
              , "MvvmSelector_Contractant"
              , "Contractants : Sélection",
              "1150px",
              "600px",
              false,
              true,
              {
                  DataMember: "ENCA_COMP_AUXI",
                  DataText: "AuxNom",
                  DataSelectionMember: "CONT_ID",
                  DataSelectionText: "CONT_NOM"
              });
                break;
            case "CTA":
                MvvmListSelector_Picker(
       this
     , urlTalentListe
     , "MvvmSelector_Talent"
     , "Talent : Sélection",
     "1150px",
     "600px",
     false,
     true,
     {
         DataMember: "ENCA_COMP_AUXI",
         DataText: "AuxNom",
         DataSelectionMember: "TALE_ID",
         DataSelectionText: "TALENT_DESCRIPTION"
     });
                break;

        }
    },
    AuxiliareNotEnabled() {
        let typeCpteUtili = this.get("TYCO_CODE");
        if (typeCpteUtili != "CCA" && typeCpteUtili != "CCO" && typeCpteUtili != "CTA")
        { return false }
        else
        { return true }
    },
    controleSaisie() {
        if (this.get('ENCA_TTC') == 0) {
            showValidationError('Le montant est obligatoire');
            return false;
        }
        if (this.callFrom == "MvtFond") {
            if (this.ResteMvt() != 0) {
                showValidationError('Vous devez solder le mouvement de fond  avant de quitter les affectations');
                return false;
            }
        }
        return true
    },
    setAuxiliaireInfo() {
        setElemProgress("ENCA_COMP_AUXI", true);
        let self = this;
        $.post({
            url: urlMvtFondSetAuxiliaireInfo,
            async: false,
            data: { coutGene: self.ENCA_COMP_GENE, revAuxi: self.ENCA_COMP_AUXI },
            success: function (itemAuxi) {
                setElemProgress("ENCA_COMP_AUXI", false);
                self.set("AuxNom", itemAuxi.nomAuxiliare);
            }
        });
    },
    databind() {
        if (this.ENCA_ID != 0) {
            this.setCOUT_LIBE_And_Nom();
            this.setAuxiliaireInfo();
        }
    },
    beforeSaveOD() {
        if (NeoValidate("div#affectationODView")) {
            if (this.controleSaisie()) {
                viewModelPopupContext.saveAffecta(this.getJSON(), viewModelMvtFond.getJSON(), "affectationODView");
            }
        }

    },

    cancel() {
        navigationContext.closeKendoWindow(this.get('level'));
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        item = toJsonDates(item); // Voir implémentation dans common.js
        item.MVTF_MONT = formatDecimal(item.MVTF_MONT);
        item.MVTF_SOLD = formatDecimal(item.MVTF_SOLD);
        item.ECHE_TALE_MONT = formatDecimal(item.ECHE_TALE_MONT);
        item.brutPaye = formatDecimal(item.brutPaye);
        item.soldeBrut = formatDecimal(item.soldeBrut);
        item.soldeHT = formatDecimal(item.soldeHT)
        item.ENCA_NET = formatDecimal(item.ENCA_NET);
        item.ENCA_BRUT = formatDecimal(item.ENCA_BRUT);
        item.ENCA_TTC = formatDecimal(item.ENCA_TTC);

        item.ECHE_COMM_SOLD = formatDecimal(item.ECHE_COMM_SOLD);
        item.ECHE_COMM_MONT = formatDecimal(item.ECHE_COMM_MONT);
        item.ECHE_TALE_SOLD = formatDecimal(item.ECHE_TALE_SOLD);
        item.Mont = formatDecimal(item.Mont);

        return item; //return the copy to be serialized
    },
});

