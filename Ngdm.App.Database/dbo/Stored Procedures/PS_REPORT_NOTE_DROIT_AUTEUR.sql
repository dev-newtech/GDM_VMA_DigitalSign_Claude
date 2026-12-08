

CREATE PROCEDURE [dbo].[PS_REPORT_NOTE_DROIT_AUTEUR]

	@SociCode				varchar(3)='',
	@UserCode				varchar(3)='',
	@MntTVA1				decimal(20,2)=0,
	@MntTVA2				decimal(20,2)=0,
	@MntTTC					decimal(20,2)=0,
	--@MntAgessa 				decimal(20,2)=0,
	@MntAVD 				decimal(20,2)=0,
	@MntAVP 				decimal(20,2)=0,
	@MntCotFormationProf	decimal(20,2)=0,
	@MntCSGDeductible	    decimal(20,2)=0,
	@MntCSGNonDeductible	decimal(20,2)=0,
	@MntRDSNonDeductible	decimal(20,2)=0,
	@MntRACD				decimal(20,2)=0,
	@MntRAAP				decimal(20,2)=0,
	@MntNet					decimal(20,2)=0,
	@Acompte				decimal(20,2)=0,
	@MntNETPayer			decimal(20,2)=0,
	@MntNetImpossable		decimal(20,2)=0,
	@TauxTVA1				decimal(20,2)=0,
	@TauxTVA2				decimal(20,2)=0,
	@MntAgessaPartPatronal	decimal(20,2)=0,
	@MntRACDPartPatronal	decimal(20,2)=0,
	@DateImpression         varchar(10)='',
	@AffaireId				numeric(20)=0,
	@RangEch				numeric(20)=0,
	@TiersPaye				varchar(50)='',
	@NumeroCmd				varchar(50)=''
AS
BEGIN

	SELECT 
	CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_PREN + ' ' + adrt.ADRE_NOM ELSE adra.ADRE_PREN + ' ' + adra.ADRE_NOM END AS Talent_Full_ADRE,





	(CASE WHEN LTRIM(RTRIM(CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_ADR1 ELSE adra.ADRE_ADR1 END))<>'' THEN CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_ADR1 ELSE adra.ADRE_ADR1 END + char(10) ELSE '' END +
    CASE WHEN LTRIM(RTRIM(CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_ADR2 ELSE adra.ADRE_ADR2 END))<>'' THEN CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_ADR2 ELSE adra.ADRE_ADR2 END + char(10) ELSE '' END +
    CASE WHEN LTRIM(RTRIM(CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_ADR3 ELSE adra.ADRE_ADR3 END))<>'' THEN CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_ADR3 ELSE adra.ADRE_ADR3 END + char(10) ELSE '' END +
    CASE WHEN LTRIM(RTRIM(CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_CP ELSE adra.ADRE_CP END))<>'' THEN CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_CP ELSE adra.ADRE_CP END +' ' ELSE '' END +
    CASE WHEN LTRIM(RTRIM(CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_VILL ELSE adra.ADRE_VILL END))<>'' THEN CASE WHEN isnull(@TiersPaye,'') = '' THEN adrt.ADRE_VILL ELSE adra.ADRE_VILL END ELSE '' END +
   

    CASE WHEN LTRIM(RTRIM(pT.PAYS_LIBE))<>'' THEN char(10)+pT.PAYS_LIBE ELSE '' END) as Talent_ADRESSE_FISCAL, /*adrt.ADRE_ADR1, adrt.ADRE_ADR2, adrt.ADRE_ADR3, adrt.ADRE_CP, adrt.ADRE_VILL,*/
    adrC.ADRE_PREN + ' ' + adrC.ADRE_NOM AS Contractant_Full_ADRE/*CONT_PREN + '' '' + CONT_NOM*/, (CASE WHEN LTRIM(RTRIM(adrC.ADRE_ADR1))<>'' THEN adrC.ADRE_ADR1+ char(10) ELSE '' END +
    CASE WHEN LTRIM(RTRIM(adrC.ADRE_ADR2))<>'' THEN adrC.ADRE_ADR2+ char(10) ELSE '' END +
    CASE WHEN LTRIM(RTRIM(adrC.ADRE_ADR3))<>'' THEN adrC.ADRE_ADR3+ char(10) ELSE '' END +
    CASE WHEN LTRIM(RTRIM(adrC.ADRE_CP))<>'' THEN adrC.ADRE_CP+' ' ELSE '' END +
    CASE WHEN LTRIM(RTRIM(adrC.ADRE_VILL))<>'' THEN adrC.ADRE_VILL ELSE '' END +
    CASE WHEN LTRIM(RTRIM(pC.PAYS_LIBE))<>'' THEN char(10)+pC.PAYS_LIBE ELSE '' END) as Contractant_ADRESSE_FISCAL, /*adrC.ADRE_ADR1, adrC.ADRE_ADR2, adrC.ADRE_ADR3, adrC.ADRE_CP, adrC.ADRE_VILL,*/ 
    convert(char(10), getdate(), 103) as Date_Courante,
    @DateImpression as Date_Impression,
    aff.AFFA_ID, AFFA_LIBE,CATE_OEUV_LIBE, ACTI_LIBE,
	CASE WHEN  isnull(@TiersPaye,'') = '' THEN t.TALE_NUM_SS ELSE ay.AYAN_NUM_SS END as NUM_SS, ECHE_LIBE,ECHE_TALE_MONT,
	e.ECHE_FARE_NUME,
	Round(@MntTVA1, 2) as MntTVA1,
	Round(-@MntTVA2, 2) as MntTVA2,
	Round(@MntTTC, 2) as MntTTC,
	Round(-@MntAVD, 2) as MntAVD,
	Round(-@MntAVP, 2) as MntAVP,
	Round(-@MntCSGDeductible, 2) as MntCSGDeductible,
	Round(-@MntCSGNonDeductible, 2) as MntCSGNonDeductible,
	Round(-@MntRDSNonDeductible, 2) as MntRDSNonDeductible,
	Round(-@MntRACD, 2) as MntRACD,
	Round(@MntNet, 2)as MntNet,
	Round(-@Acompte, 2) as Acompte,
	Round(@MntNetPayer, 2) as MntNetPaye,
	Round(@MntNetImpossable, 2) as MntNetImpossable,
	Round(@TauxTVA1, 2) as TauxTVA1,
	Round(@TauxTVA2, 2) as TauxTVA2,
	Round(-@MntCotFormationProf, 2) as MntCotFormationProf,
	--CASE @MntRAAP  WHEN 0 THEN 0 ELSE Round(@MntAgessaPartPatronal, 2) END as MntAgessaPartPatronal,
	Round(@MntAgessaPartPatronal, 2)  as MntAgessaPartPatronal,
	CASE @MntRACD  WHEN 0 THEN 0 ELSE Round(@MntRACDPartPatronal, 2) END  as MntRACDPartPatronal,
	Round(-@MntRAAP, 2) as MntRAAP ,
	@NumeroCmd as Nume_Cmd

	FROM echeance e 
			LEFT JOIN affaire aff on e.AFFA_ID=aff.AFFA_ID and aff.SOCI_CODE=@SociCode 
			LEFT JOIN Categorie_oeuvre co on co.CATE_OEUV_CODE=aff.CATE_OEUV_CODE 
			LEFT JOIN activite a on a.METI_CODE=aff.METI_CODE and a.ACTI_CODE=aff.ACTI_CODE 
			LEFT JOIN contractant c on c.CONT_ID=aff.AFFA_CONT_COUR_ID 
			LEFT JOIN adresse adrC on adrC.CONT_ID=case when isnull(e.eche_fare_tier_payr,1)<>1 then e.eche_fare_tier_payr else aff.AFFA_CONT_COUR_ID end and adrC.REPE_CODE='CON' and adrC.TYPE_ADRE_CODE='FIS' 
			LEFT JOIN adresse adrt on adrt.TALE_ID=aff.TALE_ID /*and adrt.REPE_CODE=''TLV''*/ and adrt.TYPE_ADRE_CODE='FIS'
			LEFT JOIN talent t on aff.TALE_ID=t.TALE_ID
			LEFT JOIN PAYS pC on pC.PAYS_CODE=adrC.PAYS_CODE 
			LEFT JOIN PAYS pT on pT.PAYS_CODE=adrT.PAYS_CODE 


			 LEFT JOIN adresse adra on adra.AYAN_ID=e.ECHE_TIER_PAYE /*and adrt.REPE_CODE=''AYV''*/ and adra.TYPE_ADRE_CODE='FIS' and adra.SOCI_CODE=@SociCode 
			 LEFT JOIN ayant_droit ay on e.ECHE_TIER_PAYE=ay.AYAN_ID and ay.SOCI_CODE=@SociCode 


			 WHERE e.AFFA_ID=@AffaireId AND e.ECHE_RANG=@RangEch AND e.SOCI_CODE=@SociCode 

END