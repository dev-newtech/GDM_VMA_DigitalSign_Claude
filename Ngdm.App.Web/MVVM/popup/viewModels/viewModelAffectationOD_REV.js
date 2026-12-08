var viewModelAffectationOD_REV = {};

var viewModelAffectationOD_REVClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    isdatabindCall: false,
    MVTF_REV_AUXI_NOM: null,
    formTitleTalent1() {
        return kendo.format(" Date : {0}  -- --  Type  : {1}", this.getJSON().MVTF_DATE_OPER, this.TYMO_CODE);
    },
    formTitleTalent2() {
        //this.get("MVTF_NATU_LIBE") : réactive car le libellé se charge au moment du databind() ;
        return kendo.format(" Nature : {0} -- --   Libellé  : {1}", this.get("MVTF_NATU_LIBE"), this.MVTF_LIBE_OPE1); },
    MVTF_REV_SENS_fn() {
        return ((viewModelMvtFond.MVTF_SENS_fn() == "C") ? "D" : "C")
    },
    isModePaieCheque() {
        if (this.get('MVTF_REV_MODE_REGL') == 'C' && this.isEditable) {
            //AfficheRib Rib, "    "
            this.set("MVTF_REV_NOM_BANQ", null)
            this.set("MVTF_REV_VIRT", null)
            this.set("MVTF_REV_SIG1", null)
            this.set("MVTF_REV_SIG2", null)
            // TxtDateValeur = ""
            return true;
        }
        else return false
    },
    isModePaieVir() {
        if (this.get('MVTF_REV_MODE_REGL') == 'V' && this.isEditable) {
            this.set("MVTF_REV_NUME_CHQ", null)
            this.set("MVTF_REV_VIRT", null)
            this.set("MVTF_REV_SIG1", currentUserProfile.SOCI_1ER_SIGN)
            this.set("MVTF_REV_SIG2", currentUserProfile.SOCI_2EME_SIGN)
            return true;
        }
        else return false
    },
    isModePaieEspece() {
        if (this.get('MVTF_REV_MODE_REGL') == 'E' && this.isEditable) {
            //        AfficheRib Rib, "    "
            this.set("MVTF_REV_NUME_CHQ", null)
            this.set("MVTF_REV_NOM_BANQ", null)
            return true;
        }
        else return false
    },
    compteGeneRevListDataSource: new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ServCompteUtilType",
                dataType: "json",
                data: {
                    //type_Mvt_Fond: null,
                    strTri: "COUT_LIBE",
                    typeCompte: null,
                    selection: null,
                    blCollectif: true
                }
            }
        }
    }),
    compteGeneRevChanged() {
        this.set("iban1", null)
        this.set("iban2", null)
        this.set("iban3", null)
        this.set("iban4", null)
        this.set("iban5", null)
        this.set("iban6", null)
        this.set("iban7", null)
        this.set("banque_Num", null)
        this.set("guichet_Num", null)
        this.set("cpte_Num", null)
        this.set("cle_Num", null)
        this.set("MVTF_REV_AUXI", null)
        this.set("MVTF_REV_AUXI_NOM", null)
        this.setCOUT_LIBE_And_NomREV();
    },
    setCOUT_LIBE_And_NomREV() {
        let self = this;
        let propCoutREV = "COUT_LIBE" + viewModelMvtFond.TYMO_CODE + "1";
        setElemProgress(propCoutREV, true);
        $.post({
            url: urlMvtFondsetCOUT_GENE,
            data: { coutGene: self.MVTF_REV_COUT_GENE },
            success: function (MvtFondItem) {
                setElemProgress(propCoutREV, false);
                self.set("COUT_LIBE", MvtFondItem.COUT_LIBE);
                self.set("COUT_BANC_NOM", MvtFondItem.COUT_BANC_NOM);
                self.set("TYCO_CODE", MvtFondItem.TYCO_CODE);

            }
        });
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
    selectAuxiliaire() {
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
                DataMember: "MVTF_REV_AUXI",
                DataText: "MVTF_REV_AUXI_NOM",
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
                                 DataMember: "MVTF_REV_AUXI",
                                 DataText: "MVTF_REV_AUXI_NOM",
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
                        DataMember: "MVTF_REV_AUXI",
                        DataText: "MVTF_REV_AUXI_NOM",
                        DataSelectionMember: "TALE_ID",
                        DataSelectionText: "TalentFullName"
                    });

                break;

        }
    },
    getAuxiliareAfterSelection: function (dataItemSelected) {
        let typeCpteUtili = this.TYCO_CODE;
        switch (typeCpteUtili) {
            case "CCA":
                this.set("MVTF_REV_NOM_BANQ", dataItemSelected.AYAN_BANC_NOM.substring(0, 30))
                if (dataItemSelected.AYAN_BANC_RIB != null) {
                    this.set("MVTF_REV_RIB", dataItemSelected.AYAN_BANC_RIB)
                }
                if (dataItemSelected.AYAN_BANC_IBAN != null) {
                    this.set("MVTF_REV_IBAN", dataItemSelected.AYAN_BANC_IBAN)
                }
                this.set("ConsigneRev", dataItemSelected.AYAN_CONS)
                break;
            case "CCO":
                this.set("ConsigneRev", null)
                this.set("MVTF_REV_NOM_BANQ", null)
                break;
            case "CTA":
                this.set("MVTF_REV_NOM_BANQ", dataItemSelected.TALE_BANC_NOM.substring(0, 30))
                if (dataItemSelected.TALE_BANC_RIB != null || dataItemSelected.TALE_BANC_RIB.trim().length > 0) {
                    this.set("MVTF_REV_RIB", dataItemSelected.TALE_BANC_RIB)
                }
                if (dataItemSelected.TALE_BANC_IBAN != null || dataItemSelected.TALE_BANC_IBAN.trim().length > 0) {
                    this.set("MVTF_REV_IBAN", dataItemSelected.TALE_BANC_IBAN)
                }
                this.set("ConsigneRev", dataItemSelected.TALE_CONS)
                break;
        }
        switch (typeCpteUtili) {
            case "CCA":
            case "CTA":
                this.set("MVTF_REV_NOM_BANQ", this.MVTF_REV_NOM_BANQ)
                if (this.MVTF_REV_RIB != null || this.MVTF_REV_RIB.trim().length > 0) {
                    this.set("banque_Num", this.MVTF_REV_RIB.split(" ")[0])
                    this.set("guichet_Num", this.MVTF_REV_RIB.split(" ")[1])
                    this.set("cpte_Num", this.MVTF_REV_RIB.split(" ")[2])
                    this.set("cle_Num", this.MVTF_REV_RIB.split(" ")[3])
                }
                if (this.MVTF_REV_IBAN != null || this.MVTF_REV_IBAN.trim().length > 0) {
                    this.set("iban1", this.MVTF_REV_IBAN.substring(0, 4))
                    this.set("iban2", this.MVTF_REV_IBAN.substring(4, 8))
                    this.set("iban3", this.MVTF_REV_IBAN.substring(8, 12))
                    this.set("iban4", this.MVTF_REV_IBAN.substring(12, 16))
                    this.set("iban5", this.MVTF_REV_IBAN.substring(16, 20))
                    this.set("iban6", this.MVTF_REV_IBAN.substring(20, 24))
                    this.set("iban7", this.MVTF_REV_IBAN.substring(24, 27))
                }
                this.set("ConsigneRev", this.ConsigneRev)
                break;
        }

        this.set("MVTF_REV_SIG1", currentUserProfile.SOCI_1ER_SIGN)
        this.set("MVTF_REV_SIG2", currentUserProfile.SOCI_2EME_SIGN)
    },
    databind() {
        this.setCOUT_LIBE_And_NomREV();
        this.setAuxiliaireInfo();
        if (this.get('MVTF_REV_MODE_REGL') == 'V' || this.get('MVTF_REV_MODE_REGL') == 'E') {
            this.set("MVTF_REV_SIG1", currentUserProfile.SOCI_1ER_SIGN)
            this.set("MVTF_REV_SIG2", currentUserProfile.SOCI_2EME_SIGN)
        }
        if (this.MVTF_REV_RIB != null) {
            if (this.MVTF_REV_RIB.trim().length > 0) {
                this.set("banque_Num", this.MVTF_REV_RIB.split(" ")[0])
                this.set("guichet_Num", this.MVTF_REV_RIB.split(" ")[1])
                this.set("cpte_Num", this.MVTF_REV_RIB.split(" ")[2])
                this.set("cle_Num", this.MVTF_REV_RIB.split(" ")[3])
            }
        }
        if (this.MVTF_REV_IBAN != null) {
            if (this.MVTF_REV_IBAN.trim().length > 0) {
                this.set("iban1", this.MVTF_REV_IBAN.substring(0, 4))
                this.set("iban2", this.MVTF_REV_IBAN.substring(4, 8))
                this.set("iban3", this.MVTF_REV_IBAN.substring(8, 12))
                this.set("iban4", this.MVTF_REV_IBAN.substring(12, 16))
                this.set("iban5", this.MVTF_REV_IBAN.substring(16, 20))
                this.set("iban6", this.MVTF_REV_IBAN.substring(20, 24))
                this.set("iban7", this.MVTF_REV_IBAN.substring(24, 27))
            }
        }
        if (this.MVTF_NATU == 'N') {
            this.set("MVTF_NATU_LIBE", "Normale");
        } else {
            this.set("MVTF_NATU_LIBE", "Annulation");
        }
    },
    setAuxiliaireInfo() {
        setElemProgress("MVTF_REV_AUXI_NOM", true);
        setElemProgress("ConsigneRev", true);
        let self = this;
        $.post({
            url: urlMvtFondSetAuxiliaireInfo,
            async: false,
            data: { coutGene: self.MVTF_REV_COUT_GENE, revAuxi: self.MVTF_REV_AUXI },
            success: function (itemAuxi) {
                setElemProgress("MVTF_REV_AUXI_NOM", false);
                setElemProgress("ConsigneRev", false);
                self.set("MVTF_REV_AUXI_NOM", itemAuxi.nomAuxiliare)
                self.set("MVTF_REV_IBAN", itemAuxi.MVTF_REV_IBAN)
                self.set("MVTF_REV_NOM_BANQ", itemAuxi.MVTF_REV_NOM_BANQ)
                self.set("ConsigneRev", itemAuxi.consign)
            }
        });
    },
    controleSaisie() {
        if (this.MVTF_REV_SIG1 == null && this.MVTF_REV_SIG2 != null) {
            this.set("MVTF_REV_SIG1", this.MVTF_REV_SIG2)
            this.set("MVTF_REV_SIG2", null)
        }
        if (this.MVTF_REV_SIG1 == null && this.MVTF_REV_SIG2 == null && this.MVTF_REV_MODE_REGL != "C") {
            showValidationError('Le Signataires est obligatoire');
            return false;
        }
        if (this.MVTF_REV_MODE_REGL == "C") {
            if (this.MVTF_REV_NUME_CHQ == null) {
                showValidationError('Le numéro du chéque est obligatoire');
                return false;
            }
        }
        else {
            if (this.MVTF_REV_MODE_REGL == "V") {
                if ((this.banque_Num == null) ||
                    (this.guichet_Num == null) ||
                    (this.cpte_Num == null) ||
                    (this.cle_Num == null)) {
                    showValidationError('Le rib est obligatoire');
                    return false;
                }
            }
        }
        if (this.get('MVTF_REV_AUXI') == null && (this.get("TYCO_CODE") == "CTA"
            || this.get("TYCO_CODE") == "CCO"
            || this.get("TYCO_CODE") == "CCA")) {
            showValidationError('Le champs auxiliare est obligatoire');
            return false;
        }
        if (this.MVTF_REV_NOM_BANQ == null && this.MVTF_REV_MODE_REGL == "V") {
            showValidationError('Le nom de la banque est obligatoire');
            return false;
        }

        if (this.MVTF_REV_VIRT == null && this.MVTF_REV_MODE_REGL == "E") {
            showValidationError('L\'Ordre de virement est obligatoire');
            return false;
        }
        return true
    },
    isCompteGeneraleSelected() {
        return (typeof this.get("MVTF_REV_COUT_GENE") != "undefined")
    },
    beforeSaveODRev() {
        if (NeoValidate("div#affectationOD_RevView")) {
            if (this.controleSaisie()) {

                this.save();
            }
        }
    },
    save: function () {
        // post json to save to server database
        setElemProgress("affectationOD_RevView", true);
        //rib
        this.set("MVTF_REV_RIB", this.banque_Num + " " + this.guichet_Num + " " + this.cpte_Num + " " + this.cle_Num);
        //iban
        this.set("MVTF_REV_IBAN", this.iban1 + this.iban2 + this.iban3 + this.iban4 + this.iban5 + this.iban6 + this.iban7)

        // http://nbconseil-helpdesk.com/cockpit/tickets/edit/438
        // SST / MCA  : pour ne pas avoir NULL dans le sens du REV MvtFond 
        // comme 20180500111
        this.set("MVTF_REV_SENS", this.MVTF_REV_SENS_fn());

        let item = this.getJSON();
        $.post({
            url: urlMvtFondSave,
            data: item,
            success: function (response) {
                setElemProgress("affectationOD_RevView", false);
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {
                    navigationContext.closeKendoWindow();
                    console.log('response', response)

                    let currentSelectionId = response.itemId;

                    RefreshGridWithArgs("GridMvtFond", "SelectDataRowOnLoad", "MVTF_NUME_OPER", currentSelectionId);
                    DataSaved();
                    $("div#MvtFondView").fadeOut();
                }
            }
        });
    },
    cancel() {
        navigationContext.closeKendoWindow();
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        item = toJsonDates(item); // Voir implémentation dans common.js
        item.MVTF_MONT = formatDecimal(item.MVTF_MONT);
        item.MVTF_SOLD = formatDecimal(item.MVTF_SOLD);
        item.ECHE_TALE_MONT = formatDecimal(item.ECHE_TALE_MONT);
        item.brutPaye = formatDecimal(item.brutPaye);
        item.soldeBrut = formatDecimal(item.soldeBrut);
        return item; //return the copy to be serialized
    },
});

