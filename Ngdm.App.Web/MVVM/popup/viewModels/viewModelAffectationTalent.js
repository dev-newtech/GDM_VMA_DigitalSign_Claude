var viewModelAffectationTalent = {};

var viewModelAffectationTalentClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    // 17/04/2018
    // ce montant sert à encapsuler la valeur du  
    // enca_div{i}_mont pour qu'on puisse 
    // le sommer avec le totale du montant retenus 
    // ticket http://nbconseil-helpdesk.com/cockpit/tickets/edit/362
    montantDivIntermediaire: 0,
    Rubr_Libe: [],
    Rubr_Sens: [],
    //MontBrutDeBase: 0,
    MontImpoTot: 0,
    MontRetTot: 0,
    MontBrutTot: 0,
    MontDiversTot: 0,
    AjustTot: 0,
    brutLibe: null,
    signeClasseNET: null,
    signeClasseIMP: null,
    signeClasseRET: null,
    signeClasseBru: null,
    signeClasseAjust: null,
    brutLibeSigne: '+',
    signeClasseAjust: null,
    Rubr_Mont: [],
    isVisibleCumul: false,
    rubCodeREt: null,
    rubCodeLibeREt: null,
    propMontRet: null,
    callFrom: null,
    level: 1,
    levelPopupCumul: 3,
    formTitleTalent1() { //return kendo.format("<div class=\"col-md-12\"><div class=\"col-md-6\"><div class=\"form-group\">Affaire : {0}</div> <div class=\"form-group\">Echéance : {1}</div></div></div> ", this.AFFA_LIBE, this.ECHE_LIBE);
        return kendo.format("Affaire : {0}", this.AFFA_LIBE);
    },
    formTitleTalent2() {
        return kendo.format("Echéance : {0}", this.ECHE_LIBE);
    },
    brutPaye() {
        return (toDecimalValue(this.MontBrutDeBase()) - toDecimalValue(this.AjustTot()));
    },
    MontBrutDeBase() {

        return (toDecimalValue(this.MontRetTot()) + toDecimalValue(this.MontImpoTot()) //this.MontImpoTot()
            - ((this.get('Rubr_Sens[1]') == '-') ? (-toDecimalValue(this.get('ENCA_BRU1_MONT'))) : toDecimalValue(this.get('ENCA_BRU1_MONT')))
            - ((this.get('Rubr_Sens[2]') == '-') ? (-toDecimalValue(this.get('ENCA_BRU2_MONT'))) : toDecimalValue(this.get('ENCA_BRU2_MONT'))))
    },

    soldeBrut() {
        let brutPayeMont = (this.ENCA_SIGN == '-') ? (-toDecimalValue(this.brutPaye())) : toDecimalValue(this.brutPaye());
        if (this.get('ENCA_SENS') == 'C')
            return (toDecimalValue(this.ECHE_TALE_SOLD) - toDecimalValue(brutPayeMont))
        else
            return (toDecimalValue(this.ECHE_TALE_SOLD) + toDecimalValue(brutPayeMont))
    },
    recupListeModeleParTypeRemuDataSource() {
        let typeRemu = this.get("TYPE_REMU_CODE");
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/RecupListeModeleParTypeRemu",
                    dataType: "json",
                    data: {
                        typeRemu: typeRemu
                    }
                }
            }
        });
    },
    setSigneClasse(signeProp, clasCode, typeRemu) {
        let self = this;
        $.post({
            url: urlSetSigneClasse,
            data: { clasCode: clasCode, typeRemu: typeRemu },
            success: function (lstItem) {
                self.set(signeProp, lstItem.CLAS_SENS);
            }
        });
    },
    signeClasseAjust() {
        this.setSigneClasse("signeClasseAjust", "AJT", this.TYPE_REMU_CODE)
    },
    signeClasseBru() {
        this.setSigneClasse("signeClasseBru", "BRT", this.TYPE_REMU_CODE)
    },
    signeClasseRET() {
        this.setSigneClasse("signeClasseRET", "RET", this.TYPE_REMU_CODE)
    },
    signeClasseIMP() {
        this.setSigneClasse("signeClasseIMP", "IMP", this.TYPE_REMU_CODE)
    },
    signeClasseNET() {
        this.setSigneClasse("signeClasseNET", "NET", this.TYPE_REMU_CODE)
    },
    brutLibe() {
        return ('Brut de base ' + this.get("TYPE_REMU_CODE"))
    },
    AjustTot() {
        //this.set('ENCA_AJT_MONT', ((this.get('ENCA_AJT_MONT') == null) ? 0 : this.get('ENCA_AJT_MONT')))
        return (this.get('RUBR_Sens_Ajust') == '-') ? (-toDecimalValue(this.get('ENCA_AJT_MONT'))) : toDecimalValue((this.get('ENCA_AJT_MONT')));
    },
    MontBrutTot() { /*  ConvertEnMontant(ConvertEnMontant(MontantImposable) _
                          + ConvertEnMontant(txtMontRetTot)) */
        return toDecimalValue(toDecimalValue(this.MontImpoTot()) + toDecimalValue(this.MontRetTot()));
    },
    MontRetTot() {
        /*ConvertEnMontant(txtSigneRet(0) & txtMontRet(0)) + ConvertEnMontant(txtSigneRet(1) & txtMontRet(1)) + ConvertEnMontant(txtSigneRet(2) & txtMontRet(2)) + ConvertEnMontant(txtSigneRet(3) & txtMontRet(3)) + ConvertEnMontant(txtSigneRet(4) & txtMontRet(4))*/
        //NBA le 05/02/2019 Fiche 712 le CFT ne se solde pas j'ai ajouter la derniere ligne ENCA_RET5_MONT
        return (((this.Rubr_Sens[3] == '-') ? -toDecimalValue(this.get('ENCA_RET1_MONT')) : toDecimalValue(this.get('ENCA_RET1_MONT')))
            + ((this.Rubr_Sens[4] == '-') ? -toDecimalValue(this.get('ENCA_RET2_MONT')) : toDecimalValue(this.get('ENCA_RET2_MONT')))
            + ((this.Rubr_Sens[5] == '-') ? -toDecimalValue(this.get('ENCA_RET3_MONT')) : toDecimalValue(this.get('ENCA_RET3_MONT')))
            + ((this.Rubr_Sens[6] == '-') ? -toDecimalValue(this.get('ENCA_RET4_MONT')) : toDecimalValue(this.get('ENCA_RET4_MONT')))
            + ((this.Rubr_Sens[7] == '-') ? -toDecimalValue(this.get('ENCA_RET5_MONT')) : toDecimalValue(this.get('ENCA_RET5_MONT'))))
    },
    //17/04/2018
    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/362
    MontRetTotAvecRCN() {
        if (this.TYMO_CODE != "CNE" && this.TYMO_CODE != "VDC") {
            return toDecimalValue(this.MontRetTot());
        }
        else {
            return toDecimalValue(this.MontRetTot()) + toDecimalValue(this.get("montantDivIntermediaire"));
        }
    },
    //17/04/2018
    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/362
    changeMontantDiv(e) {
        let sourceElement = e.sender.element
        let data_rub_type = sourceElement.attr("data-rub-type");
        let data_rub_idDiv = sourceElement.attr("data-rub-div-id")
        let codeMontant = "ENCA_" + data_rub_type + data_rub_idDiv + "_MONT";
        let codeRubriqueCode = "ENCA_RUBR_" + data_rub_type + data_rub_idDiv + "_CODE";
        let montantEnCours = this.get(codeMontant);
        let codeEnCours = this.get(codeRubriqueCode);

        if ((this.TYMO_CODE == "CNE" || this.TYMO_CODE == "VDC") && codeEnCours == "RCN" && montantEnCours != 0)
            this.set("montantDivIntermediaire", montantEnCours);
    },
    //sert pour le calcul
    MontImpoTot() {
        /* MCA : 22/06/2018 
        // VB
          txtMontImpoTot = ConvertEnMontant(ConvertEnMontant(txtMontNetMvt) _
                     - ConvertEnMontant(txtMontDiversTot))
       'Montant qui sert au calcul de brut
          MontantImposable = ConvertEnMontant(txtMontImpoTot)
        If Right(sz, 1) = "O" Then
        'si elle est prise en compte le montant n'apparait pas à l'affichage
        'mais sert au calcul du brut
        MontantImposable = MontantImposable _
                           + (-1) * ConvertEnMontant(txtSigneImp(i) & txtMontImpo(i))
    Else
             'si elle n'est pas prise en compte le montant apparait pas à l'affichage
             'mais ne sert pas au calcul du brut
            txtMontImpoTot = txtMontImpoTot _
                             - (-1) * ConvertEnMontant(txtSigneImp(i) & txtMontImpo(i))
        End If
        */
        let MontantImposable = toDecimalValue(this.get('ENCA_NET')) - this.MontDiversTot()
        let rubriqueImpCode;
        let rubriqueImpPrisCompte;
        let montImpUnitaire;
        let rubriqueMontant;
        for (i = 1; i < 3; i++) {
            rubriqueImpCode = "ENCA_RUBR_IMP" + i + "_CODE";
            rubriqueImpPrisCompte = "Rubr_PRIS_CPTEIMP" + i;
            rubriqueMontant = "ENCA_IMP" + i + "_MONT";
            if ((this.get(rubriqueImpCode) != null || this.get(rubriqueImpCode) != "") && this.get(rubriqueImpPrisCompte) == "O") {
                montImpUnitaire=(this.Rubr_Sens[7 + i] == '-') ? -toDecimalValue(this.get(rubriqueMontant)) : toDecimalValue(this.get(rubriqueMontant));
                MontantImposable = MontantImposable - montImpUnitaire;
            }
        }


        //    return (((this.Rubr_Sens[8] == '-') ? -toDecimalValue(this.get('ENCA_IMP1_MONT')) : toDecimalValue(this.get('ENCA_IMP1_MONT')))
        //          + ((this.Rubr_Sens[9] == '-') ? -toDecimalValue(this.get('ENCA_IMP2_MONT')) : toDecimalValue(this.get('ENCA_IMP2_MONT'))))
        return MontantImposable;
    },
    //sert a l'affichage
    MontImpoTotAffiche() {
        /* MCA : 22/06/2018 
        // VB
          txtMontImpoTot = ConvertEnMontant(ConvertEnMontant(txtMontNetMvt) _
                     - ConvertEnMontant(txtMontDiversTot))
        If Right(sz, 1) = "O" Then
        'si elle est prise en compte le montant n'apparait pas à l'affichage
        'mais sert au calcul du brut
        MontantImposable = MontantImposable _
                           + (-1) * ConvertEnMontant(txtSigneImp(i) & txtMontImpo(i))
    Else
             'si elle n'est pas prise en compte le montant apparait pas à l'affichage
             'mais ne sert pas au calcul du brut
            txtMontImpoTot = txtMontImpoTot _
                             - (-1) * ConvertEnMontant(txtSigneImp(i) & txtMontImpo(i))
        End If
        */

        let MontImpoTotAffiche = toDecimalValue(this.get('ENCA_NET')) - this.MontDiversTot()
        let rubriqueImpCode;
        let rubriqueImpPrisCompte;
        let rubriqueMontant;
        for (i = 1; i < 3; i++) {
            rubriqueImpCode = "ENCA_RUBR_IMP" + i +"_CODE";
            rubriqueImpPrisCompte = "Rubr_PRIS_CPTEIMP" + i;
            rubriqueMontant= "ENCA_IMP"+i+"_MONT";
            if ((this.get(rubriqueImpCode) != null || this.get(rubriqueImpCode) != "") && this.get(rubriqueImpPrisCompte) == "N") {
                MontImpoTotAffiche += (this.Rubr_Sens[7 + i] == '-') ? -toDecimalValue(this.get(rubriqueMontant)) : toDecimalValue(this.get(rubriqueMontant));
            }
        }

        return (MontImpoTotAffiche);
    },
    MontDiversTot() {
        return (((this.get('Rubr_Sens[10]') == '-') ? -toDecimalValue(this.get('ENCA_DIV1_MONT')) : toDecimalValue(this.get('ENCA_DIV1_MONT')))
            + ((this.get('Rubr_Sens[11]') == '-') ? -toDecimalValue(this.get('ENCA_DIV2_MONT')) : toDecimalValue(this.get('ENCA_DIV2_MONT')))
            + ((this.get('Rubr_Sens[12]') == '-') ? -toDecimalValue(this.get('ENCA_DIV3_MONT')) : toDecimalValue(this.get('ENCA_DIV3_MONT')))
            + ((this.get('Rubr_Sens[13]') == '-') ? -toDecimalValue(this.get('ENCA_DIV4_MONT')) : toDecimalValue(this.get('ENCA_DIV4_MONT')))
            + ((this.get('Rubr_Sens[14]') == '-') ? -toDecimalValue(this.get('ENCA_DIV5_MONT')) : toDecimalValue(this.get('ENCA_DIV5_MONT')))
            + ((this.get('Rubr_Sens[15]') == '-') ? -toDecimalValue(this.get('ENCA_DIV6_MONT')) : toDecimalValue(this.get('ENCA_DIV6_MONT')))
            + ((this.get('Rubr_Sens[16]') == '-') ? -toDecimalValue(this.get('ENCA_DIV7_MONT')) : toDecimalValue(this.get('ENCA_DIV7_MONT'))))
    },
    ResteMvt() {/*ConvertEnMontant(ConvertEnMontant(txtMontMvtFond) - ConvertEnMontant(txtSigne & txtMontNetMvt))*/
        if (this.ENCA_SIGN == '-')
            return toDecimalValue(this.get('MVTF_MONT')) + toDecimalValue(this.get('ENCA_NET'));
        else
            return toDecimalValue(this.get('MVTF_MONT')) - toDecimalValue(this.get('ENCA_NET'));
    },
    getRubrique(code, libe, sens, montantEnabled, RubrPrisCPTE) {
        let self = this;
        let Rubrcode = self.get(code);
        if (Rubrcode != null && Rubrcode != "") {
            setElemProgress(libe, true);
            $.post({
                url: urlAffectaGetRubri,
                data: { code: Rubrcode },
                success: function (itemRubri) {
                    setElemProgress(libe, false);
                    if (self.isEditable == true)
                        self.set(montantEnabled, true)
                    self.set(libe, itemRubri.RUBR_LIBE);
                    self.set(sens, itemRubri.RUBR_SENS);
                    self.set(RubrPrisCPTE, itemRubri.RUBR_PRIS_CPTE);
                    // le bouton cumul est active dans le cas de retenues seuelment
                    let substring = "RET";
                    if (code.indexOf(substring) != -1) {
                        $("#btnCumul").text("Cumul : " + itemRubri.RUBR_CODE);
                        self.set("RUBR_CODE", itemRubri.RUBR_CODE);
                        self.set("rubCodeLibeREt", itemRubri.RUBR_CODE + "  " + itemRubri.RUBR_LIBE);
                        self.set("isVisibleCumul", true);
                        //ENCA_RET5_MONT
                        self.set("propMontRet", "ENCA_" + code.substring(10, 14) + "_MONT");
                    }
                }
            });
        }
        else {
            self.set(libe, null);
            self.set(sens, null);
            // ce test est fait que dans le cas de AJT car tous les autres préfixes des montants 
            // sont composés de 4 caractéres expl : RET1 , DIV1...
            let substring = "AJT";
            if (code.indexOf(substring) != -1) {
                self.set("ENCA_" + code.substring(10, 13) + "_MONT", null);
            }
            else {
                self.set("ENCA_" + code.substring(10, 14) + "_MONT", null);
            }
            self.set(montantEnabled, false);
            self.set("isVisibleCumul", false);
        }
    },
    fnChangeRubCode(e) {
        let data_rub_Libe_sens = ""
        let data_rub_type = "";
        let sourceElement = null;
        if (e.sender) {
            sourceElement = e.sender.element;
        } else {
            sourceElement = e;
        }
        data_rub_Libe_sens = sourceElement.attr("data-rub-Libe-Sens");
        data_rub_type = sourceElement.attr("data-rub-type");
        let data_rub_id;
        switch (data_rub_type) {
            case "AJT":
                data_rub_id = "";
                break;
            case "RET":
                data_rub_id = sourceElement.attr("data-rub-ret-id")

                break;
            case "BRU":
                data_rub_id = sourceElement.attr("data-rub-bru-id")
                break;
            case "IMP":
                data_rub_id = sourceElement.attr("data-rub-imp-id")
                break;
            case "DIV":
                data_rub_id = sourceElement.attr("data-rub-div-id")
                break;
        }
        this.getRubrique("ENCA_RUBR_" + data_rub_type + data_rub_id + "_CODE",
            "Rubr_Libe[" + data_rub_Libe_sens + "]",
            "Rubr_Sens[" + data_rub_Libe_sens + "]",
            "Rubr_Mont[" + data_rub_Libe_sens + "]",
            "Rubr_PRIS_CPTE" + data_rub_type + data_rub_id);
    },
    Cumul() {
        let urlPopup = urlMvvmViewsPopupBaseUrl + "/CumulAffectationTalent.html";
        let data = this.getJSON();
        data.echeDeb = null;
        data.echeFin = null;
        navigationContext.loadUrlPopupMvvm(urlPopup, 'PopupCumulAffectationTalent', data, 'Cumul', 500, 300, this.levelPopupCumul);//
    },
    fermerTal() {
        if (this.callFrom == "MvtFond") {
            navigationContext.closeKendoWindow();
            RefreshGridWithArgs("GridMvtFond", "SelectDataRowOnLoad", "MVTF_NUME_OPER", this.MVTF_NUME_OPER);
        } else {
            navigationContext.closeKendoWindow(2);
            RefreshGrid("GridAffectation");
        }
    },
    controleSaisie() {
        if (this.callFrom == "MvtFond") {
            if (this.ResteMvt() != 0) {
                showValidationError('Vous devez solder le mouvement de fond  avant de quitter les affectations');
                return false;
            }
        }
        if (this.soldeBrut() < 0) {
            showValidationError('Impossible d\'affecter une somme supérieure au solde de l\'échéance Talent.');
            return false;
        }
        if (Math.abs(this.get('ENCA_NET')) > Math.abs(this.get('MVTF_MONT'))) {
            showValidationError('Impossible d\'affecter une somme supérieure au solde du mouvement de fond.');
            return false;
        }
        if (Math.abs(this.soldeBrut()) > Math.abs(this.ECHE_TALE_MONT)) {
            showValidationError('Le solde de l\'échéance ne peut être supérieur au montant de départ.');
            return false;
        }
        return true;
    },
    recupListeRubriqueAjustementDataSource() {
        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/RecupListeRubrique",
                    dataType: "json",
                    data: {
                        ClasCode: "AJT",
                        typeRemu: this.get("TYPE_REMU_CODE")
                    }
                }
            }
        });
    },
    recupListeRubriqueBrutDataSource() {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/RecupListeRubrique",
                    dataType: "json",
                    data: {
                        ClasCode: "BRT",
                        typeRemu: this.TYPE_REMU_CODE
                    }
                }
            }
        });
    },
    recupListeRubriqueRetenueDataSource() {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/RecupListeRubrique",
                    dataType: "json",
                    data: {
                        ClasCode: "RET",
                        typeRemu: this.TYPE_REMU_CODE
                    }
                }
            }
        });
    },
    recupListeRubriqueImposableDataSource() {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/RecupListeRubrique",
                    dataType: "json",
                    data: {
                        ClasCode: "IMP",
                        typeRemu: this.TYPE_REMU_CODE
                    }
                }
            }
        });
    },
    recupListeRubriqueNetDataSource() {

        return new kendo.data.DataSource({
            transport: {
                read: {
                    url: urlWebApiRefDataBaseUrl + "/RecupListeRubrique",
                    dataType: "json",
                    data: {
                        ClasCode: "NET",
                        typeRemu: this.TYPE_REMU_CODE
                    }
                }
            }
        });
    },
    initRubrMont() {
        let array = [];
        let arrayLength = 17;
        for (var i = 0; i < arrayLength; i++) {
            array.push(false);
        }
        this.set('Rubr_Mont', array);



    },
    viderRubrique() {
        this.set("Rubr_Libe", []);
        this.set("Rubr_Sens", []);
        this.set("ENCA_RUBR_AJT_CODE", null);
        this.set("ENCA_RUBR_BRU1_CODE", null);
        this.set("ENCA_RUBR_BRU2_CODE", null);
        this.set("ENCA_RUBR_BRU3_CODE", null);
        this.set("ENCA_RUBR_DIV1_CODE", null);
        this.set("ENCA_RUBR_DIV2_CODE", null);
        this.set("ENCA_RUBR_DIV3_CODE", null);
        this.set("ENCA_RUBR_DIV4_CODE", null);
        this.set("ENCA_RUBR_DIV5_CODE", null);
        this.set("ENCA_RUBR_DIV6_CODE", null);
        this.set("ENCA_RUBR_DIV7_CODE", null);
        this.set("ENCA_RUBR_IMP1_CODE", null);
        this.set("ENCA_RUBR_IMP2_CODE", null);
        this.set("ENCA_RUBR_RET1_CODE", null);
        this.set("ENCA_RUBR_RET2_CODE", null);
        this.set("ENCA_RUBR_RET3_CODE", null);
        this.set("ENCA_RUBR_RET4_CODE", null);
        this.set("ENCA_RUBR_RET5_CODE", null);
    },
    fnChangeModele() {
        console.log("type remuneration =", this.TYPE_REMU_CODE);
        let self = this;
        this.viderRubrique();
        setElemProgress("affectationTalentView", false);
        $.post({
            url: urlSetRubriqueCode,
            data: { item: this.getJSON() },
            success: function (response) {
                setElemProgress("affectationTalentView", false);
                if (response.success == false) {
                    displaySaveErrors(response.errors);
                } else {

                    self.set("ENCA_RUBR_AJT_CODE", response.result.ENCA_RUBR_AJT_CODE);
                    self.set("ENCA_RUBR_BRU1_CODE", response.result.ENCA_RUBR_BRU1_CODE);
                    self.set("ENCA_RUBR_BRU2_CODE", response.result.ENCA_RUBR_BRU2_CODE);
                    self.set("ENCA_RUBR_BRU3_CODE", response.result.ENCA_RUBR_BRU3_CODE);
                    self.set("ENCA_RUBR_DIV1_CODE", response.result.ENCA_RUBR_DIV1_CODE);
                    self.set("ENCA_RUBR_DIV2_CODE", response.result.ENCA_RUBR_DIV2_CODE);
                    self.set("ENCA_RUBR_DIV3_CODE", response.result.ENCA_RUBR_DIV3_CODE);
                    self.set("ENCA_RUBR_DIV4_CODE", response.result.ENCA_RUBR_DIV4_CODE);
                    self.set("ENCA_RUBR_DIV5_CODE", response.result.ENCA_RUBR_DIV5_CODE);
                    self.set("ENCA_RUBR_DIV6_CODE", response.result.ENCA_RUBR_DIV6_CODE);
                    self.set("ENCA_RUBR_DIV7_CODE", response.result.ENCA_RUBR_DIV7_CODE);
                    self.set("ENCA_RUBR_IMP1_CODE", response.result.ENCA_RUBR_IMP1_CODE);
                    self.set("ENCA_RUBR_IMP2_CODE", response.result.ENCA_RUBR_IMP2_CODE);
                    self.set("ENCA_RUBR_RET1_CODE", response.result.ENCA_RUBR_RET1_CODE);
                    self.set("ENCA_RUBR_RET2_CODE", response.result.ENCA_RUBR_RET2_CODE);
                    self.set("ENCA_RUBR_RET3_CODE", response.result.ENCA_RUBR_RET3_CODE);
                    self.set("ENCA_RUBR_RET4_CODE", response.result.ENCA_RUBR_RET4_CODE);
                    self.set("ENCA_RUBR_RET5_CODE", response.result.ENCA_RUBR_RET5_CODE);
                    $("select[data-rub-type]").each(function (idx, e) {
                        self.fnChangeRubCode($(e));
                    });
                }
            }
        });
    },
    databind() {
        this.initRubrMont();
        // !true signifie false or undefiened.
        if (this.VisualiserCall != true)
            // obliger de saisir un modele
            this.mustSelectAffectationModele();
        let self = this;
        $("select[data-rub-type]").each(function (idx, e) {
            self.fnChangeRubCode($(e));
        });
    },
    mustSelectAffectationModele() {
        let dropDown = $("#drpDownAffectationModele").data("kendoDropDownList");
        // Auto-déployer la combobox
        dropDown.open()
    }
    , beforeSaveTalent() {
        if (NeoValidate("div#affectationTalentView")) {
            if (this.controleSaisie()) {
                //'MAJ Affectation
                //Call FeuilleAppelante.cAffectation.MAJAffectation(SoldeMvtf, taffectation, STI_FACT_TALENT, tSociete, txtSigne, Modification, IdAffectation, RangAffectation, TypeRemu, FeuilleAppelante.NatureMvtFond)
                //this.set("ENCA_BRUT", this.MontBrutDeBase());
                // Fiche http://nbconseil-helpdesk.com/cockpit/tickets/edit/741 
                // SST : 07/038/2019 - Attention l'ENCA BRUT de l'affectation prend le brut payé
                // et non pas le brut de base
                this.set("ENCA_BRUT", this.brutPaye());

                // MCA 16/10/2018 : fiche 666
                this.set("HTPaye", this.brutPaye());
                viewModelPopupContext.saveAffecta(this.getJSON(), viewModelMvtFond.getJSON(), "affectationTalentView");
            }
        }
    },

    save() {
    },
    cancel() {
        navigationContext.closeKendoWindow(this.get('level'));
    },
    getJSON() {
        let item = this.toJSON(); //easy way to get a clean copy
        item = toJsonDates(item); // Voir implémentation dans common.js
        item.MVTF_MONT = formatDecimal(item.MVTF_MONT);
        item.MVTF_SOLD = formatDecimal(item.MVTF_SOLD);
        item.ECHE_TALE_MONT = formatDecimal(item.ECHE_TALE_MONT);
        item.HTPaye = formatDecimal(item.HTPaye);
        item.soldeBrut = formatDecimal(item.soldeBrut);
        item.ECHE_COMM_CUMU = formatDecimal(item.ECHE_COMM_CUMU)
        item.ECHE_COMM_SOLD = formatDecimal(item.ECHE_COMM_SOLD)
        item.ECHE_COMM_MONT = formatDecimal(item.ECHE_COMM_MONT)
        item.ECHE_COMM_TAUX_TVA = formatDecimal(item.ECHE_COMM_TAUX_TVA)
        item.ECHE_TALE_CUMU = formatDecimal(item.ECHE_TALE_CUMU)
        item.ECHE_TALE_SOLD = formatDecimal(item.ECHE_TALE_SOLD)
        item.ENCA_NET = formatDecimal(item.ENCA_NET)
        item.ENCA_BRUT = formatDecimal(item.ENCA_BRUT)

        item.soldeHT = formatDecimal(item.soldeHT)

        item.ENCA_AJT_MONT = formatDecimal(item.ENCA_AJT_MONT);

        item.ENCA_BRU1_MONT = formatDecimal(item.ENCA_BRU1_MONT);
        item.ENCA_BRU2_MONT = formatDecimal(item.ENCA_BRU2_MONT);
        item.ENCA_BRU3_MONT = formatDecimal(item.ENCA_BRU3_MONT);

        item.ENCA_IMP1_MONT = formatDecimal(item.ENCA_IMP1_MONT);
        item.ENCA_IMP2_MONT = formatDecimal(item.ENCA_IMP2_MONT);



        item.ENCA_RET1_MONT = formatDecimal(item.ENCA_RET1_MONT);
        item.ENCA_RET2_MONT = formatDecimal(item.ENCA_RET2_MONT);
        item.ENCA_RET3_MONT = formatDecimal(item.ENCA_RET3_MONT);
        item.ENCA_RET4_MONT = formatDecimal(item.ENCA_RET4_MONT);
        item.ENCA_RET5_MONT = formatDecimal(item.ENCA_RET5_MONT);



        item.ENCA_DIV1_MONT = formatDecimal(item.ENCA_DIV1_MONT);
        item.ENCA_DIV2_MONT = formatDecimal(item.ENCA_DIV2_MONT);
        item.ENCA_DIV3_MONT = formatDecimal(item.ENCA_DIV3_MONT);
        item.ENCA_DIV4_MONT = formatDecimal(item.ENCA_DIV4_MONT);
        item.ENCA_DIV5_MONT = formatDecimal(item.ENCA_DIV5_MONT);
        item.ENCA_DIV6_MONT = formatDecimal(item.ENCA_DIV6_MONT);
        item.ENCA_DIV7_MONT = formatDecimal(item.ENCA_DIV7_MONT);

        item.Mont = formatDecimal(item.Mont);
        /* SST & MCA 20/11/17  : Enlever les objet complexe client side qui ont servi juste à la navigation */
        delete item.AfterSelectEcheanceFacturee;
        delete item.Rubr_Mont;
        delete item.affectationTypeListDataSource;

        return item; //return the copy to be serialized
    },
});

