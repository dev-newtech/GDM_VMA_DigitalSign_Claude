var viewModelAffectationCommission = {};

var viewModelAffectationCommissionClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    HTPaye: 0,
    callFrom: null,
    level: 1,
    formTitleTalent1() { //return kendo.format("<div class=\"col-md-12\"><div class=\"col-md-6\"><div class=\"form-group\">Affaire : {0}</div> <div class=\"form-group\">Echéance : {1}</div></div></div> ", this.AFFA_LIBE, this.ECHE_LIBE);
        return kendo.format("Affaire : {0}", this.AFFA_LIBE);
    },
    formTitleTalent2() {
        return kendo.format("Echéance : {0}", this.ECHE_LIBE);
    },
    isNatureAnnulation() {
        if (this.get('MVTF_NATU') == 'A') {
            return false
        }
        else return true
    },
    compteGeneListCommDataSource:new kendo.data.DataSource({
        transport: {
            read: {
                url: urlWebApiRefDataBaseUrl + "/ServCompteUtilType",
                data: {
                    strTri: "COUT_GENE",
                    typeCompte: "GEN",
                    selection: "="
                },
                dataType: "json"
            }
        }
    })
    ,
    soldeDuTVA() {
        //    .TxtSoldeDuTVA = ConvertEnMontant(ConvertEnMontant(SoldeFacture) * ConvertEnMontant(TauxTVA) / 100)
        return toDecimalValue(toDecimalValue(this.ECHE_COMM_SOLD) * toDecimalValue(this.ECHE_COMM_TAUX_TVA) / 100);
    },
    soldeDuTTC() {
        //   .TxtSoldeDuTTC = ConvertEnMontant(ConvertEnMontant(SoldeFacture) + ConvertEnMontant(.TxtSoldeDuTVA))
        return toDecimalValue(toDecimalValue(this.ECHE_COMM_SOLD) + toDecimalValue(this.soldeDuTVA()));
    },
    restDuHT() {
        return this.get("soldeHT")
        //ConvertEnMontant(TxtSoldeDuHT) 
    },
    restDuTVA() {
        if (this.ENCA_SENS == "C")
            return  toDecimalValue( toDecimalValue(this.soldeDuTVA()) - toDecimalValue(this.get("ENCA_TVA"))) ;// ConvertEnMontant(TxtSoldeDuTVA)
        else
            return toDecimalValue(toDecimalValue(this.soldeDuTVA()) + toDecimalValue(this.get("ENCA_TVA")) );
    },
    restDuTTC () {
        if (this.ENCA_SENS == "C")
            return toDecimalValue(toDecimalValue(this.soldeDuTTC()) - toDecimalValue(this.get("ENCA_TTC"))) //ConvertEnMontant(TxtSoldeDuTTC) 
        else
            return toDecimalValue(toDecimalValue(this.soldeDuTTC()) + toDecimalValue(this.get("ENCA_TTC")))
    },
    ResteMvt() {
        if (this.ENCA_SENS == "C")
            return toDecimalValue(toDecimalValue(this.MVTF_MONT) - toDecimalValue(this.get("ENCA_NET")))

        else
            return toDecimalValue(toDecimalValue(this.MVTF_MONT) + toDecimalValue(this.get("ENCA_NET"))  )
    },
    soldeOD() {
        return this.restDuTTC()
    },
    controleSaisie() {
        if (toDecimalValue(this.ENCA_TTC) == 0) {
            showValidationError("Saisir montant");
            return false;
        }

        if (this.solder_BOOL == true && this.ENCA_COMP_GENE == null) {
            showValidationError("les Comptes sont  obligatoires");
            return false;
        }
        if (this.callFrom == "MvtFond") {
            if (this.ResteMvt() != 0) {
                showValidationError('Vous devez solder le mouvement de fond  avant de quitter les affectations');
                return false;
            }
        }
        if (viewModelMvtFond.COUT_GENE == this.ENCA_COMP_GENE
            && (viewModelMvtFond.AYAN_ID == this.ENCA_COMP_AUXI || viewModelMvtFond.CONT_ID == this.ENCA_COMP_AUXI)
            && (viewModelMvtFond.AYAN_ID != null || viewModelMvtFond.CONT_ID != null)) {
            showValidationError('Le compte crédité et le compte débité d\'une ODD doivent être différents');
            return false;
        }

        return true

    },
    miseAjourMontant() {
        let montantSaisi = toDecimalValue(this.ENCA_TTC);
        this.set('ENCA_TTC', montantSaisi)

        let MontantSigne = currentUserProfile.MontantSigne;
        if (MontantSigne == false) {
            if (this.ENCA_SENS == 'D') {
            //if (viewModelMvtFond.MVTF_SENS == 'D') {
                montantSaisi = -montantSaisi;
                this.set('ENCA_TTC', montantSaisi)
            }
        }
        else {
            if (this.ENCA_SIGN == '-') {
                montantSaisi = -montantSaisi;
                this.set('ENCA_TTC', montantSaisi)
            }
        }
        if (Math.abs(montantSaisi) > Math.abs(this.MVTF_MONT)) {
            showValidationError('Impossible d\'affecter une somme supérieure au solde du mouvement de fond');
            return false;
        }
        if (montantSaisi > this.soldeDuTTC()) {
            showValidationError('Impossible d\'affecter une somme supérieure au solde de l\'échéance commission.');
            return false;
        }


        //If bContinuer = False Then
        this.set("ENCA_TVA", toDecimalValue(toDecimalValue(montantSaisi) * toDecimalValue(this.ECHE_COMM_TAUX_TVA) / (100 + this.ECHE_COMM_TAUX_TVA)))
        this.set("ENCA_HT", toDecimalValue(toDecimalValue(montantSaisi) - toDecimalValue(this.get("ENCA_TVA"))))
        this.set("HTPaye", this.get("ENCA_HT"))// txtMontHT
        this.set("soldeHT", toDecimalValue(toDecimalValue(this.get("ECHE_COMM_SOLD")) - toDecimalValue(this.get("HTPaye"))))

        this.set("ENCA_NET", this.get("ENCA_TTC"))

        this.set("HTPaye", Math.abs(this.HTPaye))
        this.set("ENCA_TVA", Math.abs(this.ENCA_TVA))
        this.set("ENCA_HT", Math.abs(this.ENCA_HT))
        this.set("ENCA_NET", Math.abs(this.ENCA_NET))
        this.set("ENCA_TTC", Math.abs(this.ENCA_TTC))

        if (this.ECHE_COMM_MONT < this.get("soldeHT")) {
            showValidationError('Le solde de la facture ne peut être supérieur au montant de la facture.');
            return false;
        }

        return true;
    },
    fermerComm() {
        if (this.callFrom == "MvtFond") {
            navigationContext.closeKendoWindow();
            RefreshGridWithArgs("GridMvtFond", "SelectDataRowOnLoad", "MVTF_NUME_OPER", this.MVTF_NUME_OPER);
        } else {
            navigationContext.closeKendoWindow(2);
            RefreshGrid("GridAffectation");
        }
    },
    beforeSaveComm() {
        if (NeoValidate("div#affectationCommissionView")) {
            if (this.miseAjourMontant()) {
                if (this.controleSaisie()) {
                    this.set("soldeTTCPourODCalcule", this.soldeOD())
                    this.set("restDuTVACalcule", this.restDuTVA())
                    this.set("restDuHTCalcule", this.restDuHT())
                    viewModelPopupContext.saveAffecta(this.getJSON(), viewModelMvtFond.getJSON(), "affectationCommissionView");

                }
            }
        }
    },
    save() {
    },
    cancel() {
        navigationContext.closeKendoWindow(this.get('level'));
    },
    databind() {
        this.miseAjourMontant();
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        item = toJsonDates(item); // Voir implémentation dans common.js
        item.MVTF_MONT = formatDecimal(item.MVTF_MONT);
        item.MVTF_SOLD = formatDecimal(item.MVTF_SOLD);
        item.ECHE_TALE_MONT = formatDecimal(item.ECHE_TALE_MONT);
        item.brutPaye = formatDecimal(item.brutPaye);
        item.soldeBrut = formatDecimal(item.soldeBrut);
        item.ENCA_TVA = formatDecimal(item.ENCA_TVA);
        item.ENCA_HT = formatDecimal(item.ENCA_HT);
        item.ENCA_TTC = formatDecimal(item.ENCA_TTC);
        item.ECHE_COMM_CUMU = formatDecimal(item.ECHE_COMM_CUMU)
        item.ECHE_COMM_SOLD = formatDecimal(item.ECHE_COMM_SOLD)
        item.ECHE_COMM_MONT = formatDecimal(item.ECHE_COMM_MONT)
        item.ECHE_COMM_TAUX_TVA = formatDecimal(item.ECHE_COMM_TAUX_TVA)
        item.ECHE_TALE_CUMU = formatDecimal(item.ECHE_TALE_CUMU)
        item.ECHE_TALE_SOLD = formatDecimal(item.ECHE_TALE_SOLD)
        item.soldeTTCPourODCalcule = formatDecimal(item.soldeTTCPourODCalcule)
        item.restDuTVACalcule = formatDecimal(item.restDuTVACalcule)
        item.restDuHTCalcule = formatDecimal(item.restDuHTCalcule)
        item.ENCA_NET = formatDecimal(item.ENCA_NET)
        item.soldeHT = formatDecimal(item.soldeHT)
        item.HTPaye = formatDecimal(item.HTPaye)
        item.ENCA_BRUT = formatDecimal(item.ENCA_BRUT)
        item.Mont = formatDecimal(item.Mont)

        console.log("itemAffecta avant post serveur :", item)


        return item; //return the copy to be serialized
    },
});

