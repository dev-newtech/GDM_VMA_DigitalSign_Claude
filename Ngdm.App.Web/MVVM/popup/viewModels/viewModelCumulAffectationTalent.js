var viewModelCumulAffectationTalent = {};
var viewModelCumulAffectationTalentClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    toutesEhceances_BOOL: false,
    totale: 0,
    controleSaisie() {
        //if not checked 
        if (this.get('toutesEhceances_BOOL') == false) {
            if (this.echeDeb == null) {
                showDialogOk('Veuillez saisir l\'échéance initiale.');
                return false;
            }
            else if (this.echeFin == null) {
                showDialogOk('Veuillez saisir l\'échéance finale.');
                return false;
            }
            else if (this.echeDeb > this.echeFin) {
                showDialogOk('Le rang de début doit être inférieur au rang de la fin ');
                return false;
            }

        }
        return true;
    },
    btnCumulPopup() {
        if (!this.controleSaisie()) {
            return;
        }
       // let item = viewModelAffectationTalent.getJSON();
        let self = this.getJSON();
        setElemProgress("cumulAffectationTalentView", true);
        $.post({
            url: urlCumulRubr,
            data: self,
            success: function (itemResult) {
                setElemProgress("cumulAffectationTalentView", false);
                viewModelCumulAffectationTalent.set('totale', itemResult.SumRETMontant);
            }
        });
    },
    btnReprendre() {
        let propMontantRet = viewModelAffectationTalent.propMontRet;
        let self = this;
        viewModelAffectationTalent.set(propMontantRet, -1 * this.totale);
        navigationContext.closeKendoWindow(viewModelAffectationTalent.levelPopupCumul);
    },
    getJSON: function () {
        let item = this.toJSON(); //easy way to get a clean copy
        item = toJsonDates(item); // Voir implémentation dans common.js
        item.MVTF_MONT = formatDecimal(item.MVTF_MONT);
        item.ECHE_TALE_MONT = formatDecimal(item.ECHE_TALE_MONT);
        item.brutPaye = formatDecimal(item.brutPaye);
        item.soldeBrut = formatDecimal(item.soldeBrut);
        item.MVTF_SOLD = formatDecimal(item.MVTF_SOLD);
        item.ECHE_COMM_CUMU = formatDecimal(item.ECHE_COMM_CUMU)
        item.ECHE_COMM_SOLD = formatDecimal(item.ECHE_COMM_SOLD)
        item.ECHE_COMM_MONT = formatDecimal(item.ECHE_COMM_MONT)
        item.ECHE_COMM_TAUX_TVA = formatDecimal(item.ECHE_COMM_TAUX_TVA)
        item.ECHE_TALE_CUMU = formatDecimal(item.ECHE_TALE_CUMU)
        item.ECHE_TALE_SOLD = formatDecimal(item.ECHE_TALE_SOLD)
        item.ENCA_NET = formatDecimal(item.ENCA_NET)
        return item; //return the copy to be serialized
    },
});

