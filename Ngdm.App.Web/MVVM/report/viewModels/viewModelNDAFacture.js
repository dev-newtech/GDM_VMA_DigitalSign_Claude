
bindReportNDAFactureViewModel = function (dataItem) {

    // Responsable passage config report
    viewModelReportDefinitionClass = {

        // Responsable à envoi des param de l'édition
        getReportConfig: function () {
            // collection [  { paramName : "paramDateDebut", paramValue : "10/02/2015" }   ]
            let paramArray = [
                { paramName: "paramAffaireId", stiParam: "paramAffaireId", paramValue: this.AFFA_ID },
                { paramName: "paramRangEch", stiParam: "paramRangEch", paramValue: this.ECHE_RANG },
                { paramName: "paramTiersPaye", stiParam: "paramTiersPaye", paramValue: this.FARE_TIER_PAYE },
                { paramName: "NumFact", stiParam: "NumFact", paramValue: this.NumFact },
                { paramName: "paramDateImpression", stiParam: "paramDateImpression", paramValue: getJsonDate(this.FARE_DATE_EDIT) },
                { paramName: "paramMntTVA1", stiParam: "paramMntTVA1", paramValue: this.MntTVA1 },
                { paramName: "paramMntTVA2", stiParam: "paramMntTVA2", paramValue: this.MntTVA2 },
                { paramName: "paramMntTTC", stiParam: "paramMntTTC", paramValue: this.MntTTC },
                //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
                //{ paramName: "paramMntAgessa", paramValue: this.MntAgessa },
                { paramName: "paramMntAVD", stiParam: "paramMntAVD", paramValue: this.MntAVD },
                { paramName: "paramMntAVP", stiParam: "paramMntAVP", paramValue: this.MntAVP },
                { paramName: "paramTauxAVPEnabled", stiParam: "paramTauxAVPEnabled", paramValue: this.TauxAVPEnabled },
                { paramName: "paramTauxAVDEnabled", stiParam: "paramTauxAVDEnabled", paramValue: this.TauxAVDEnabled },
                { paramName: "paramMntCotFormationProf", stiParam: "paramMntCotFormationProf", paramValue: this.MntCotFormationProf },
                { paramName: "paramMntCSGDeductible", stiParam: "paramMntCSGDeductible", paramValue: this.MntCSGDeductible },
                { paramName: "paramMntCSGNonDeductible", stiParam: "paramMntCSGNonDeductible", paramValue: this.MntCSGNonDeductible },
                { paramName: "paramMntRDSNonDeductible", stiParam: "paramMntRDSNonDeductible", paramValue: this.MntRDSNonDeductible },
                { paramName: "paramMntRACD", stiParam: "paramMntRACD", paramValue: this.MntRACD },
                { paramName: "paramMntRAAP", stiParam: "paramMntRAAP", paramValue: this.MntRAAP },
                { paramName: "paramTauxRAAPVisible", stiParam: "paramTauxRAAPVisible", paramValue: this.TauxRAAPVisible },
                { paramName: "paramMntNet", stiParam: "paramMntNet", paramValue: this.MntNet },
                { paramName: "paramAcompte", stiParam: "paramAcompte", paramValue: this.MntAcompteVerse },
                { paramName: "paramMntNetPaye", stiParam: "paramMntNetPaye", paramValue: this.MntNetPaye },
                { paramName: "paramMntNetImpossable", stiParam: "paramMntNetImpossable", paramValue: this.MntNetImpossable },
                { paramName: "paramTauxTVA1", stiParam: "paramTauxTVA1", paramValue: this.TauxTVA1 },
                { paramName: "paramTauxTVA2", stiParam: "paramTauxTVA2", paramValue: this.TauxTVA2 },
                { paramName: "paramMntAgessaPartPatronal", stiParam: "paramMntAgessaPartPatronal", paramValue: this.MntAgessaPartPatronal },
                { paramName: "paramMntRACDPartPatronal", stiParam: "paramMntRACDPartPatronal", paramValue: this.MntRACDPartPatronal },
                { paramName: "paramMntBrutHT", stiParam: "paramMntBrutHT", paramValue: this.MntBrutHT },
                { paramName: "paramNumeroCmd", stiParam: "paramNumeroCmd", paramValue: this.Nume_Cmd },
            ];
            let objReportConfig = {
                // Définition des membres de base
                reportFolder: "ReportCompta",
                reportAppCode: "EDIT_NDA",
                reportName: 'FicheNoteDroitAuteur',
                reportKendoTitle: "Saisie NDA",
                reportParams: paramArray
            };
            return objReportConfig;
        },
        // Responsable au contrôle IHM (View)

        tauxRACDChanged() {
            if (!this.TauxRACD || this.TauxRACD == 0) {
                this.set('MntRACDPartPatronal', 0);
                this.set('TauxRACD', 0);
            }
            this.calculNDA();
        },
        closeNda() {
            navigationContext.closeKendoWindow(2);
        },
        calculNDA() {

            let PLAFOND_DROIT_AUTEUR_ANNUEL = 41136;

            this.set('MntTVA1', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteTVA1) / 100)) * (this.nombre(this.TauxTVA1) / 100));
            this.set('MntTVA2', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteTVA2) / 100)) * (this.nombre(this.TauxTVA2) / 100));

            this.set('MntTTC', this.nombre(this.MntBrutHT) + this.nombre(this.MntTVA1) - this.nombre(this.MntTVA2));

            //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
            //this.set('MntAgessa', (this.MntBrutHT * (this.AssietteAgessa / 100)) * (this.TauxAgessa / 100));
            this.set('MntAVD', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteAVD) / 100)) * (this.nombre(this.TauxAVD) / 100));
            //NBA  le 10/03/2019 fiche 744 AVP Modifiable

            this.set("AssietteAVD", 0);
            this.set("TauxAVDEnabled", false);

            if (this.nombre(this.TotalTalentDroitAuteur) > PLAFOND_DROIT_AUTEUR_ANNUEL) {
                // SST 20/01/2020 
                // http://nbconseil-helpdesk.com/cockpit/tickets/edit/823
                // Bloquer la case Assurance vieillesse plafonnée à 6.9 lorsque le montant global 
                // des droits d'auteur du talent atteint le montant de 41 136 € bruts.
                // Dans ce cas, le MntAVP sera 0 car plafond dépassé
                //this.set("TauxAVP = 6.9M;
                // SST: 06/02/2020
                //exactement mais juste une petite remarque ce n'est plus 6,9 
                // mais c'est 6,15 c'est une contante récuperer de la base  dans la GDM ->parametrage
                // charges sociales =>AVP
                this.set("AssietteAVP", 0);
                this.set("TauxAVPEnabled", false);
                this.set('MntAVP', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteAVP) / 100)) * (this.nombre(this.TauxAVP) / 100));
            }
            else {
                if (this.nombre(this.TotalTalentDroitAuteur) + this.nombre(this.MntBrutHT) > PLAFOND_DROIT_AUTEUR_ANNUEL) {
                    // SST 30/01/2020 : Suite demande supplémentaire ArtMedia du 29/01/2020 expliquée par NBA sur Skype
                    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/823 : NOUVELLE REGLE DE GESTION
                    // Si la somme entre le cumul droit d'auteur et le Brut Ht de la NDA en cours dépassent le plafond : 
                    // Dans ce cas, pour calculer MntAVP, ne pas utiliser la base du brut HT du NDA en cours 
                    // mais plutôt le reliquat entre le PLAFOND_DROIT_AUTEUR_ANNUEL et le cumul droit d'auteur
                    let baseBrutHT = PLAFOND_DROIT_AUTEUR_ANNUEL - this.nombre(this.TotalTalentDroitAuteur);
                    this.set('MntAVP', (baseBrutHT * (this.nombre(this.AssietteAVP) / 100)) * (this.nombre(this.TauxAVP) / 100));
                    this.set("TauxAVPEnabled", true);
                }
                else {
                    // SST 30/01/2020 : Suite demande supplémentaire ArtMedia du 29/01/2020 expliquée par NBA sur Skype
                    // http://nbconseil-helpdesk.com/cockpit/tickets/edit/823 : NOUVELLE REGLE DE GESTION
                    // Si la somme entre le cumul droit d'auteur et le Brut Ht de la NDA en cours ne dépassent pas le plafond : 
                    // Dans ce cas, le calcul ne change pas - ne pas toucher ni TauxAVP ni AssietteAVP
                    this.set('MntAVP', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteAVP) / 100)) * (this.nombre(this.TauxAVP) / 100));
                    this.set("TauxAVPEnabled", true);
                }
            }

            this.set('MntCotFormationProf', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteCotFormationProf) / 100)) * (this.nombre(this.TauxCotFormationProf) / 100));
            this.set('MntCSGDeductible', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteCSGDeductible) / 100)) * (this.nombre(this.TauxCSGDeductible) / 100));
            this.set('MntCSGNonDeductible', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteCSGNonDeductible) / 100)) * (this.nombre(this.TauxCSGNonDeductible) / 100));
            this.set('MntRDSNonDeductible', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteRDSNonDeductible) / 100)) * (this.nombre(this.TauxRDSNonDeductible) / 100));
            this.set('MntRACD', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteRACD) / 100)) * (this.nombre(this.TauxRACD) / 100));
            this.set('MntRAAP', (this.nombre(this.MntBrutHT) * (this.nombre(this.AssietteRAAP) / 100)) * (this.nombre(this.TauxRAAP) / 100));

            this.set('MntNet', this.nombre(this.MntTTC) - (this.nombre(this.MntAVD) + this.nombre(this.MntAVP) + this.nombre(this.MntCotFormationProf) + this.nombre(this.MntCSGDeductible) + this.nombre(this.MntCSGNonDeductible) + this.nombre(this.MntRDSNonDeductible) + this.nombre(this.MntRACD) + this.nombre(this.MntRAAP)));
            //alert(this.MntTTC);
            this.set('MntNetPaye', this.nombre(this.MntNet) - this.nombre(this.MntAcompteVerse));

            if (this.FlagTVA) {
                this.set('MntNetImpossable', this.nombre(this.MntNet) - this.nombre(this.MntTVA1) + this.nombre(this.MntCSGNonDeductible) + this.nombre(this.MntRDSNonDeductible));
            }
            else {
                this.set('MntNetImpossable', this.nombre(this.MntNet) + this.nombre(this.MntCSGNonDeductible) + this.nombre(this.MntRDSNonDeductible));
            }
            this.set('MntAgessaPartPatronal', this.nombre(this.MntBrutHT) * 1.1 / 100);

            if (this.nombre(this.TauxRACD) == 6) {
                this.set('MntRACDPartPatronal', this.nombre(this.MntBrutHT) * 2 / 100);
            }
            else {
                this.set('MntRACDPartPatronal', 0);
            }

            this.set('MntTVA1', this.round(this.MntTVA1));
            this.set('MntTVA2', this.round(this.MntTVA2));
            this.set('MntTTC', this.round(this.MntTTC));
            //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
            //this.set('MntAgessa', this.round(this.MntAgessa));
            this.set('MntAVD', this.round(this.MntAVD));
            this.set('MntAVP', this.round(this.MntAVP));
            this.set('MntCotFormationProf', this.round(this.MntCotFormationProf));
            this.set('MntCSGDeductible', this.round(this.MntCSGDeductible));
            this.set('MntCSGNonDeductible', this.round(this.MntCSGNonDeductible));
            this.set('MntRDSNonDeductible', this.round(this.MntRDSNonDeductible));
            this.set('MntRACD', this.round(this.MntRACD));
            this.set('MntRAAP', this.round(this.MntRAAP));
            this.set('MntNet', this.round(this.MntNet));
            this.set('MntNetPaye', this.round(this.MntNetPaye));
            this.set('MntNetImpossable', this.round(this.MntNetImpossable));
            this.set('MntAgessaPartPatronal', this.round(this.MntAgessaPartPatronal));
            this.set('MntRACDPartPatronal', this.round(this.MntRACDPartPatronal));
            /*
            Public Function CalculNDA()
    
        With t
            .MntBrutHT = Val(Replace(MontantHTBrut, ",", "."))
            .MntAcompteVersé = Val(Replace(MontantAcompteVersé, ",", "."))
            .TauxTVA1 = Val(Replace(TauxTVA1.Text, ",", "."))
            .TauxTVA2 = Val(Replace(TauxTVA2, ",", "."))
            .TauxAgessa = Val(Replace(TauxAgessa, ",", "."))
            .TauxCotFormationProf = Val(Replace(TauxCotFormationProf, ",", "."))
            .TauxCSGDeductible = Val(Replace(TauxCSGDéductible, ",", "."))
            .TauxCSGNonDeductible = Val(Replace(TauxCSGNonDéductible, ",", "."))
            .TauxRDSNonDeductible = Val(Replace(TauxRDSNonDéductible, ",", "."))
            .TauxRACD = Val(Replace(TauxRACD, ",", "."))
            .TauxRAAP = Val(Replace(TauxRAAP, ",", "."))
            .AssietteTVA1 = Val(Replace(AssietteTVA1, ",", "."))
            .AssietteTVA2 = Val(Replace(AssietteTVA2, ",", "."))
            .AssietteAgessa = Val(Replace(AssietteAgessa, ",", "."))
            .AssietteCotFormationProf = Val(Replace(AssietteCotFormationProf, ",", "."))
            .AssietteCSGDeductible = Val(Replace(AssietteCSGDéductible, ",", "."))
            .AssietteCSGNonDeductible = Val(Replace(AssietteCSGNonDéductible, ",", "."))
            .AssietteRDSNonDeductible = Val(Replace(AssietteRDSNonDéductible, ",", "."))
            .AssietteRACD = Val(Replace(AssietteRACD, ",", "."))
            .AssietteRAAP = Val(Replace(AssietteRAAP, ",", "."))
            
            .MntTVA1 = (.MntBrutHT * (.AssietteTVA1 / 100)) * (.TauxTVA1 / 100)
            .MntTVA2 = (.MntBrutHT * (.AssietteTVA2 / 100)) * (.TauxTVA2 / 100)
            
            .MntTTC = .MntBrutHT + .MntTVA1 - .MntTVA2
            
            .MntAgessa = (.MntBrutHT * (.AssietteAgessa / 100)) * (.TauxAgessa / 100)
            .MntCotFormationProf = (.MntBrutHT * (.AssietteCotFormationProf / 100)) * (.TauxCotFormationProf / 100)
            .MntCSGDeductible = (.MntBrutHT * (.AssietteCSGDeductible / 100)) * (.TauxCSGDeductible / 100)
            .MntCSGNonDeductible = (.MntBrutHT * (.AssietteCSGNonDeductible / 100)) * (.TauxCSGNonDeductible / 100)
            .MntRDSNonDeductible = (.MntBrutHT * (.AssietteRDSNonDeductible / 100)) * (.TauxRDSNonDeductible / 100)
            .MntRACD = (.MntBrutHT * (.AssietteRACD / 100)) * (.TauxRACD / 100)
            .MntRAAP = (.MntBrutHT * (.AssietteRAAP / 100)) * (.TauxRAAP / 100)
            
            .MntNet = .MntTTC - (.MntAgessa + .MntCotFormationProf + .MntCSGDeductible + .MntCSGNonDeductible + .MntRDSNonDeductible + .MntRACD + .MntRAAP)
            .MntNetPaye = .MntNet - .MntAcompteVersé
            
            If pFlagTVA Then
                .MntNetImpossable = .MntNet - .MntTVA1 + .MntCSGNonDeductible + .MntRDSNonDeductible
            Else
                .MntNetImpossable = .MntNet + .MntCSGNonDeductible + .MntRDSNonDeductible
            End If
            .MntAgessaPartPatronal = Round((.MntBrutHT * 1.1 / 100), 2)
            If TauxRACD = 6 Then
                .MntRACDPartPatronal = Round((.MntBrutHT * 2 / 100), 2)
            Else
                .MntRACDPartPatronal = Round(0, 2)
       
            End If
    
            MontantTVA1 = Round(.MntTVA1, 2)
            MontantTVA2 = Round(.MntTVA2, 2)
            MontantTTC = Round(.MntTTC, 2)
            MontantAgessa = Round(.MntAgessa, 2)
            MontantCotFormationProf = Round(.MntCotFormationProf, 2)
            MontantCSGDéductible = Round(.MntCSGDeductible, 2)
            MontantCSGNonDéductible = Round(.MntCSGNonDeductible, 2)
            MontantRDSNonDéductible = Round(.MntRDSNonDeductible, 2)
            MontantRACD = Round(.MntRACD, 2)
            MontantRAAP = Round(.MntRAAP, 2)
            MontantNET = Round(.MntNet, 2)
            MontantNETàPayer = Round(.MntNetPaye, 2)
            MontantNETImpossable = Round(.MntNetImpossable, 2)
            MontantAgessaPatronal = Round(.MntAgessaPartPatronal, 2)
            MontantRACDPatronal = Round(.MntRACDPartPatronal, 2)
        End With
    End Function
    
            */
        },

        // Valeur numérique d'un champ : vide, null ou non numérique = 0
        // (ex. taux RAPP vide : sinon tout le calcul donne NaN et le NET s'affiche à 0)
        nombre(value) {
            if (typeof value === "number") {
                return isNaN(value) ? 0 : value;
            }
            if (value === null || value === undefined || value === "") {
                return 0;
            }
            let n = parseFloat(String(value).replace(/\s/g, "").replace(",", "."));
            return isNaN(n) ? 0 : n;
        },

        round(value) {
            if (!value)
                return 0;
            return (kendo.parseFloat(value)).toFixed(2);
        }

    }
    // Binding MVVM de l'écran NDA Facture
    bindReportToViewModel(viewModelReportDefinitionClass, dataItem, "panelReportNDAFacture");
}




/*
var viewModelNDAFacture = {};
var viewModelNDAFactureClass = kendo.data.ObservableObject.extend({
    init: function (rawDataItem) {
        kendo.data.ObservableObject.fn.init.call(this, $.extend({}, {}, rawDataItem));
    },
    processReport() {
        //heriter de la classe reportViewModelBase
        // et continuer comme les rapports
        // Implémentée dans common.js
    }
})
*/