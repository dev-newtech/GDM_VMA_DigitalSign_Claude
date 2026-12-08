using System;

namespace Ngdm.App.ViewModels.Core
{
    public partial class VMNoteDroitAuteur : ViewModelBase
    {
        public VMNoteDroitAuteur()
        {
        }

        public decimal? MntBrutHT { get; set; }
        public decimal? MntTTC { get; set; }
        public decimal? MntTVA1 { get; set; }
        public decimal? MntTVA2 { get; set; }
        public decimal? MntAgessa { get; set; }
        //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
        public decimal? MntAVD { get; set; }
        public decimal? MntAVP { get; set; }
        public decimal? MntCotFormationProf { get; set; }
        public decimal? MntCSGDeductible { get; set; }
        public decimal? MntCSGNonDeductible { get; set; }
        public decimal? MntRDSNonDeductible { get; set; }
        public decimal? MntRACD { get; set; }
        public decimal? MntRAAP { get; set; }
        public decimal? MntNet { get; set; }
        public decimal? MntNetPaye { get; set; }
        public decimal? MntNetImpossable { get; set; }
        public decimal? MntAcompteVerse { get; set; }
        public decimal? TauxTVA1 { get; set; }
        public decimal? TauxTVA2 { get; set; }
        public decimal? TauxAgessa { get; set; }
        //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
        public decimal? TauxAVD { get; set; }
        public decimal? TauxAVP { get; set; }
        public bool TauxAVPEnabled { get; set; } = true;
        public bool TauxAVDEnabled { get; set; } = false;
        public decimal TotalTalentDroitAuteur { get; set; }
        public decimal? TauxCotFormationProf { get; set; }
        public decimal? TauxCSGDeductible { get; set; }
        public decimal? TauxCSGNonDeductible { get; set; }
        public decimal? TauxRDSNonDeductible { get; set; }
        public decimal? TauxRACD { get; set; }
        public decimal? TauxRAAP { get; set; }
        public bool TauxRAAPVisible { get; set; } = true;
        public decimal? AssietteTVA1 { get; set; }
        public decimal? AssietteTVA2 { get; set; }
        public decimal? AssietteAgessa { get; set; }
        //NBA:le 22/01/2019 fiche 702 nouvelle regle Ursaf Agessa ajout deux chagres AVD et AVP
        public decimal? AssietteAVD { get; set; }
        public decimal? AssietteAVP { get; set; }
        public decimal? AssietteCotFormationProf { get; set; }
        public decimal? AssietteCSGDeductible { get; set; }
        public decimal? AssietteCSGNonDeductible { get; set; }
        public decimal? AssietteRDSNonDeductible { get; set; }
        public decimal? AssietteRACD { get; set; }
        public decimal? AssietteRAAP { get; set; }
        public decimal? MntAgessaPartPatronal { get; set; }
        public decimal? MntRACDPartPatronal { get; set; }
        public bool FlagTVA { get; set; }
        public decimal ECHE_ID { get; set; }
        public decimal AFFA_ID { get; set; }
        public DateTime? FARE_DATE_EDIT { get; set; }
        public string NumFact { get; set; }
        public Nullable<decimal> FARE_TIER_PAYE { get; set; }
        public Nullable<decimal> ECHE_RANG { get; set; }
        public string Nume_Cmd { get; set; }
    }
}
