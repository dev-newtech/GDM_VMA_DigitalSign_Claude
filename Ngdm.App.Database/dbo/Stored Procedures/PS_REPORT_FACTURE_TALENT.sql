CREATE PROCEDURE [dbo].[PS_REPORT_FACTURE_TALENT]

	@SociCode					varchar(3)='001',
	@UserCode					varchar(3)='STI',
	@Duplicata					bit=0,
	@NumeroFactPrec				varchar(50)='',--num de la facture precedente
	@FARE_TIER_PAYE				VARCHAR(50)='',
	@FARE_ID					VARCHAR(50)
	
AS
BEGIN
		 If (isnull(@FARE_TIER_PAYE,'') = '' )
			BEGIN
				If (@Duplicata = 1)
				BEGIN

	SELECT
	FARE_MODE_REGL,
	 TALENT.TALE_ID,TALE_PSEU_NOM,TALE_PSEU_PREN ,TYPE_REMU_LIBE,ECHEANCE.TYPE_REMU_CODE,
	 FARE_NUME ,ECHE_LIBE,
	 case when @Duplicata = 1 then FARE_COMM else ECHE_FARE_COMM end as FARE_COMM ,
	 ACTI_LIBE,
	 CASE OEUV_TYPE 
	 WHEN  'FICIN' THEN 'Film cinéma'
     WHEN  'FITV'  THEN 'Film TV'
     WHEN  'THEA'  THEN 'Pièce de théatre'
     WHEN  'LIVRE' THEN 'Livre'
     WHEN  'DIV'   THEN 'Divers'
     ELSE  'Divers'
	 END as OEUV_TYPE,
	 AFFA_LIBE, ECHEANCE.AFFA_ID,
	 CONVERT(nchar(3),ECHE_RANG) as ECHE_RANG,
	 AFFAIRE.COMP_CODE +  ' / ' + AFFA_AGIN_COUR_COD1 as COMP_CODE_AGIN_COUR_COD1,
	 CONTRACTANT.CONT_ID,
	 (CASE WHEN CIVILITE.CIVI_SEXE = 'S' THEN '' ELSE CIVILITE.CIVI_CODE + ' ' + COALESCE(CONT_PREN, '') END) +  ' ' + CONT_NOM as CIVI_CODE ,
	 Adre.ADRE_ADR1,
	 CASE WHEN Adre.ADRE_ADR2 = '' AND Adre.ADRE_ADR3 <> '' THEN '-' ELSE coalesce(Adre.ADRE_ADR2, '-') END as ADRE_ADR2,
	 Adre.ADRE_ADR3,
	 Adre.ADRE_CP,Adre.ADRE_VILL,
	 CAST(DAY(FARE_DATE_EDIT) AS VARCHAR(2)) + ' ' + 
	 DATENAME(MM, FARE_DATE_EDIT) + ' ' + 
	 CAST(YEAR(FARE_DATE_EDIT) AS VARCHAR(4)) AS DateImpression,
	 --CONVERT(varchar,FARE_DATE_EDIT,106) as DateImpression,
	 LEFT(CONVERT(varchar,FARE_DATE_EDIT,103),10) as DateAppelEcheance,
	 case when FARE_DATE_EXIG > GETDATE() 
	 then 'Payable au plus tard le '+ LEFT(CONVERT(varchar,FARE_DATE_EXIG,103),10)
	 else 'Payable à réception ' end as Payable_Text,
	 LEFT(CONVERT(varchar,ECHE_DATE ,103),10) as ECHE_DATE,
	 case when @Duplicata=1 then LEFT(CONVERT(varchar,FARE_DATE_EXIG,103),10) else LEFT(CONVERT(varchar,ECHE_FARE_DATE_EXIG ,103),10) end as DATE_EXIG ,
	 case when @Duplicata=1 then FARE_TVA_TAUX else ECHE_TALE_TAUX_TVA end as TAUX_TVA ,
	 case when @Duplicata=1 then FARE_MONT_BRUT_HT else ECHE_TALE_MONT end as MONT ,
	 case when @Duplicata=1 then FARE_MONT_TVA else ECHE_FARE_MONT_TVA end as MONT_TVA,
	 case when @Duplicata=1 then FARE_MONT_TTC else ECHE_FARE_MONT_TTC end as MONT_TTC,
	 COMP_LIBE,PaysTalFisc.PAYS_LIBE as PAYS_LIBE,CONT_FISC,
	 @NumeroFactPrec as NumeroFactPrec,
	 





	 case FARE_STAT
     when 'FAC' then 'FACTURE'
     when 'AVO' then 'AVOIR'
     when 'AE' then 'APPEL ECHEANCE'
     when 'AAE' then 'AVOIR'
     End as FARE_STAT_1,
	 case FARE_STAT
	 when 'FAC' then ''
	 when 'AVO' then 'FACTURE'
	 when 'AE' then ''
	 when 'AAE' then 'APPEL ECHEANCE'
     End as FARE_STAT_2,
	 
	 case when @Duplicata=1 then FARE_CSG_DEDU else ECHE_FARE_CSG_DEDU end as CSG_DEDU ,
	 case when @Duplicata=1 then FARE_CSG_NON_DEDU else ECHE_FARE_CSG_NON_DEDU end as CSG_NON_DEDU ,
	 case when @Duplicata=1 then FARE_RETE_SOUR else ECHE_FARE_RETE_SOUR end as RETE_SOUR,
	 case when @Duplicata=1 then FARE_PLLT_SOCI_CONT_ADDI else ECHE_FARE_PLLT_SOCI_CONT_ADDI end as PLLT_SOCI_CONT_ADDI,
	 case when @Duplicata=1 then FARE_COTI_MALA_MAJO else ECHE_FARE_COTI_MALA_MAJO end as COTI_MALA_MAJO,
	 
	 
	 case when isnull(@FARE_TIER_PAYE,'') = '' then TALE_PSEU_PREN + ' ' + TALE_PSEU_NOM
	 else ' ' end AS TiersPaye_Full_Name,
	 
	 
	 ECHEANCE.LOCA_FISC_CODE,
	 case when isnull(@FARE_TIER_PAYE,'') = '' then  TALE_NUME_IDEN_TVA
	 else Null end as NUME_IDEN_TVA,
	 
	 CASE TALE_DCD WHEN 'O' THEN '(SUC)' ELSE '' END as TALE_DCD,
	 CONVERT(varchar(20), FARE_CSG_NON_DEDU) as TauxCSG,CONVERT(varchar(20), FARE_CSG_DEDU) as TauxCSGD,
	 CONVERT(varchar(20), FARE_RDS_NON_DEDU) as TauxRDS,CONVERT(varchar(20), FARE_PLLT_SOCI_CONT_ADDI) as TauxPSCAR,
	 CONVERT(varchar(20), TALE_RESI_FRAN ) as ResiFraTale, COMP_EMAIL,
	 




	 
	 CASE when (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						'C/o ' + Societe.SOCI_LIBE + char(10)+ Societe.SOCI_ADRE_LIG1 
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR1 else AdreTalCorr.ADRE_ADR1 END
					END
			 ELSE
				'C/o ' + Societe.SOCI_LIBE + char(10)+ Societe.SOCI_ADRE_LIG1 
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR1 else AdreTalCorr.ADRE_ADR1 END 
	 END as SOCI_ADRE_LIG1,



	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_LIG2
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR2 else AdreTalCorr.ADRE_ADR2 END
					END
			 ELSE
				Societe.SOCI_ADRE_LIG2
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR2 else AdreTalCorr.ADRE_ADR2 END
	 END as SOCI_ADRE_LIG2,


	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_LIG3
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR3 else AdreTalCorr.ADRE_ADR3 END
					END
			 ELSE
				Societe.SOCI_ADRE_LIG3
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR3 else AdreTalCorr.ADRE_ADR3 END
	 END as SOCI_ADRE_LIG3,


	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_CP
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_CP else AdreTalCorr.ADRE_CP END
					END
			 ELSE
				Societe.SOCI_ADRE_CP
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_CP else AdreTalCorr.ADRE_CP	END
	 END as SOCI_ADRE_CP,



	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_VILL
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_VILL else AdreTalCorr.ADRE_VILL END
					END
			 ELSE
				Societe.SOCI_ADRE_VILL
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_VILL else AdreTalCorr.ADRE_VILL END
	 END as SOCI_ADRE_VILL,


	 
	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						''
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN PaysTalFisc.PAYS_LIBE else PaysTalCorr.PAYS_LIBE END
					END
			 ELSE
				''
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN PaysTalFisc.PAYS_LIBE else PaysTalCorr.PAYS_LIBE END
	 END as Tale_PAYS_LIBE


					FROM ECHEANCE
        LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID and talent.soci_code=echeance.soci_code 
        LEFT JOIN TYPE_REMUNERATION ON ECHEANCE.TYPE_REMU_CODE = TYPE_REMUNERATION.TYPE_REMU_CODE 
        LEFT JOIN AFFAIRE ON AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID AND AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE
        LEFT JOIN ACTIVITE ON ACTIVITE.ACTI_CODE = AFFAIRE.ACTI_CODE 
        LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID 
		LEFT JOIN CONTACT_COMPTA ON CONTACT_COMPTA.COMP_CODE = ECHE_FARE_COMP_CODE AND CONTACT_COMPTA.SOCI_CODE = ECHEANCE.SOCI_CODE
					LEFT JOIN facture_remuneration ON ECHEANCE.ECHE_ID = facture_remuneration.ECHE_ID AND FARE_NUME = CAST(FACTURE_REMUNERATION.FARE_NUME AS varchar(10)) AND ECHEANCE.SOCI_CODE = facture_remuneration.SOCI_CODE
				    LEFT JOIN CONTRACTANT ON CONTRACTANT.CONT_ID =  ECHEANCE.CONT_ID
					LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'COR') as Adre ON Adre.CONT_ID = CONTRACTANT.CONT_ID
					LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'FIS') as AdreTalFisc ON AdreTalFisc.TALE_ID = ECHEANCE.TALE_ID and AdreTalFisc.soci_code=echeance.soci_code 
					LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'COR') as AdreTalCorr ON AdreTalCorr.TALE_ID = ECHEANCE.TALE_ID and AdreTalCorr.soci_code=echeance.soci_code 
					LEFT JOIN PAYS as PaysTalCorr ON PaysTalCorr.PAYS_CODE = AdreTalCorr.PAYS_CODE 
					LEFT JOIN PAYS as PaysTalFisc ON PaysTalFisc.PAYS_CODE = AdreTalFisc.PAYS_CODE 
					LEFT JOIN CIVILITE ON CIVILITE.CIVI_CODE = CONTRACTANT.CIVI_CODE 
					LEFT JOIN Societe ON Societe.SOCI_CODE= @SociCode 
					WHERE FACTURE_REMUNERATION.FARE_ID=@FARE_ID AND ECHEANCE.SOCI_CODE=@SociCode
				END
				Else
				BEGIN
					
						SELECT FARE_MODE_REGL,TALENT.TALE_ID,TALE_PSEU_NOM,TALE_PSEU_PREN ,TYPE_REMU_LIBE,ECHEANCE.TYPE_REMU_CODE,
	 FARE_NUME ,ECHE_LIBE,
	 case when @Duplicata=1 then FARE_COMM else ECHE_FARE_COMM end as FARE_COMM ,
	 ACTI_LIBE,
	 CASE OEUV_TYPE 
	 WHEN  'FICIN' THEN 'Film cinéma'
     WHEN  'FITV'  THEN 'Film TV'
     WHEN  'THEA'  THEN 'Pièce de théatre'
     WHEN  'LIVRE' THEN 'Livre'
     WHEN  'DIV'   THEN 'Divers'
     ELSE  'Divers'
	 END as OEUV_TYPE,
	 AFFA_LIBE, ECHEANCE.AFFA_ID,
	 CONVERT(nchar(3),ECHE_RANG) as ECHE_RANG,
	 AFFAIRE.COMP_CODE +  ' / ' + AFFA_AGIN_COUR_COD1 as COMP_CODE_AGIN_COUR_COD1,
	 CONTRACTANT.CONT_ID,
	 (CASE WHEN CIVILITE.CIVI_SEXE = 'S' THEN '' ELSE CIVILITE.CIVI_CODE + ' ' + COALESCE(CONT_PREN, '') END) +  ' ' + CONT_NOM as CIVI_CODE ,
	 Adre.ADRE_ADR1,
	 CASE WHEN Adre.ADRE_ADR2 = '' AND Adre.ADRE_ADR3 <> '' THEN '-' ELSE coalesce(Adre.ADRE_ADR2, '-') END as ADRE_ADR2,
	 Adre.ADRE_ADR3,
	 Adre.ADRE_CP,Adre.ADRE_VILL,
	 CAST(DAY(FARE_DATE_EDIT) AS VARCHAR(2)) + ' ' + 
	 DATENAME(MM, FARE_DATE_EDIT) + ' ' + 
	 CAST(YEAR(FARE_DATE_EDIT) AS VARCHAR(4)) AS DateImpression,
	 --CONVERT(varchar,FARE_DATE_EDIT,106) as DateImpression,
	 LEFT(CONVERT(varchar,FARE_DATE_EDIT,103),10) as DateAppelEcheance,
	 case when FARE_DATE_EXIG > GETDATE() 
	 then 'Payable au plus tard le '+ LEFT(CONVERT(varchar,FARE_DATE_EXIG,103),10)
	 else 'Payable à réception ' end as Payable_Text,
	 CONVERT(varchar,GETDATE(),106) as CurrentDate,
	 LEFT(CONVERT(varchar,ECHE_DATE ,103),10) as ECHE_DATE,
	 case when @Duplicata=1 then LEFT(CONVERT(varchar,FARE_DATE_EXIG,103),10) else LEFT(CONVERT(varchar,ECHE_FARE_DATE_EXIG ,103),10) end as DATE_EXIG ,
	 case when @Duplicata=1 then FARE_TVA_TAUX else ECHE_TALE_TAUX_TVA end as TAUX_TVA ,
	 case when @Duplicata=1 then FARE_MONT_BRUT_HT else ECHE_TALE_MONT end as MONT ,
	 case when @Duplicata=1 then FARE_MONT_TVA else ECHE_FARE_MONT_TVA end as MONT_TVA,
	 case when @Duplicata=1 then FARE_MONT_TTC else ECHE_FARE_MONT_TTC end as MONT_TTC,
	 COMP_LIBE,PaysTalFisc.PAYS_LIBE as PAYS_LIBE,CONT_FISC,
	 @NumeroFactPrec as NumeroFactPrec,

	 case FARE_STAT
     when 'FAC' then 'FACTURE'
     when 'AVO' then 'AVOIR'
     when 'AE' then 'APPEL ECHEANCE'
     when 'AAE' then 'AVOIR'
     End as FARE_STAT_1,
	 case FARE_STAT
	 when 'FAC' then ''
	 when 'AVO' then 'FACTURE'
	 when 'AE' then ''
	 when 'AAE' then 'APPEL ECHEANCE'
     End as FARE_STAT_2,
	 case when @Duplicata=1 then FARE_CSG_DEDU else ECHE_FARE_CSG_DEDU end as CSG_DEDU ,
	 case when @Duplicata=1 then FARE_CSG_NON_DEDU else ECHE_FARE_CSG_NON_DEDU end as CSG_NON_DEDU ,
	 case when @Duplicata=1 then FARE_RETE_SOUR else ECHE_FARE_RETE_SOUR end as RETE_SOUR,
	 case when @Duplicata=1 then FARE_PLLT_SOCI_CONT_ADDI else ECHE_FARE_PLLT_SOCI_CONT_ADDI end as PLLT_SOCI_CONT_ADDI,
	 case when @Duplicata=1 then FARE_COTI_MALA_MAJO else ECHE_FARE_COTI_MALA_MAJO end as COTI_MALA_MAJO,

	 case when isnull(@FARE_TIER_PAYE,'') = '' then TALE_PSEU_PREN + ' ' + TALE_PSEU_NOM
	 else '' end AS TiersPaye_Full_Name,


	 ECHEANCE.LOCA_FISC_CODE,
	 case when isnull(@FARE_TIER_PAYE,'') = '' then  TALE_NUME_IDEN_TVA
	 else Null end as NUME_IDEN_TVA,

	 CASE TALE_DCD WHEN 'O' THEN '(SUC)' ELSE '' END as TALE_DCD,
	 CONVERT(varchar(20), FARE_CSG_NON_DEDU) as TauxCSG,CONVERT(varchar(20), FARE_CSG_DEDU) as TauxCSGD,
	 CONVERT(varchar(20), FARE_RDS_NON_DEDU) as TauxRDS,CONVERT(varchar(20), FARE_PLLT_SOCI_CONT_ADDI) as TauxPSCAR,
	 CONVERT(varchar(20), TALE_RESI_FRAN ) as ResiFraTale, COMP_EMAIL,

	 
	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						'C/o ' + Societe.SOCI_LIBE + char(10)+ Societe.SOCI_ADRE_LIG1 
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR1 else AdreTalCorr.ADRE_ADR1 END
					END
			 ELSE
				'C/o ' + Societe.SOCI_LIBE + char(10)+ Societe.SOCI_ADRE_LIG1 
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR1 else AdreTalCorr.ADRE_ADR1 END 
	 END as SOCI_ADRE_LIG1,



	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_LIG2
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR2 else AdreTalCorr.ADRE_ADR2 END
					END
			 ELSE
				Societe.SOCI_ADRE_LIG2
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR2 else AdreTalCorr.ADRE_ADR2 END
	 END as SOCI_ADRE_LIG2,


	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_LIG3
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR3 else AdreTalCorr.ADRE_ADR3 END
					END
			 ELSE
				Societe.SOCI_ADRE_LIG3
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR3 else AdreTalCorr.ADRE_ADR3 END
	 END as SOCI_ADRE_LIG3,


	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_CP
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_CP else AdreTalCorr.ADRE_CP END
					END
			 ELSE
				Societe.SOCI_ADRE_CP
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_CP else AdreTalCorr.ADRE_CP	END
	 END as SOCI_ADRE_CP,



	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_VILL
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_VILL else AdreTalCorr.ADRE_VILL END
					END
			 ELSE
				Societe.SOCI_ADRE_VILL
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_VILL else AdreTalCorr.ADRE_VILL END
	 END as SOCI_ADRE_VILL,



	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						''
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN PaysTalFisc.PAYS_LIBE else PaysTalCorr.PAYS_LIBE END
					END
			 ELSE
				''
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN PaysTalFisc.PAYS_LIBE else PaysTalCorr.PAYS_LIBE END
	 END as Tale_PAYS_LIBE

					FROM ECHEANCE
					LEFT JOIN Facture_Remuneration on Facture_Remuneration.ECHE_ID=ECHEANCE.ECHE_ID
					LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID and talent.soci_code=echeance.soci_code 
        LEFT JOIN TYPE_REMUNERATION ON ECHEANCE.TYPE_REMU_CODE = TYPE_REMUNERATION.TYPE_REMU_CODE 
        LEFT JOIN AFFAIRE ON AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID AND AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE
        LEFT JOIN ACTIVITE ON ACTIVITE.ACTI_CODE = AFFAIRE.ACTI_CODE 
        LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID 
		LEFT JOIN CONTACT_COMPTA ON CONTACT_COMPTA.COMP_CODE = ECHE_FARE_COMP_CODE AND CONTACT_COMPTA.SOCI_CODE = ECHEANCE.SOCI_CODE
					LEFT JOIN CONTRACTANT ON CONTRACTANT.CONT_ID = ECHEANCE.CONT_ID
					LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'COR') as Adre ON Adre.CONT_ID = CONTRACTANT.CONT_ID
					LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'FIS') as AdreTalFisc ON AdreTalFisc.TALE_ID = ECHEANCE.TALE_ID and AdreTalFisc.soci_code=echeance.soci_code 
					LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'COR') as AdreTalCorr ON AdreTalCorr.TALE_ID = ECHEANCE.TALE_ID and AdreTalCorr.soci_code=echeance.soci_code 
					LEFT JOIN PAYS as PaysTalCorr ON PaysTalCorr.PAYS_CODE = AdreTalCorr.PAYS_CODE 
					LEFT JOIN PAYS as PaysTalFisc ON PaysTalFisc.PAYS_CODE = AdreTalFisc.PAYS_CODE 
					LEFT JOIN CIVILITE ON CIVILITE.CIVI_CODE = CONTRACTANT.CIVI_CODE 
					LEFT JOIN Societe ON Societe.SOCI_CODE= @SociCode 
					WHERE Facture_Remuneration.FARE_ID=@FARE_ID AND ECHEANCE.SOCI_CODE=@SociCode
				End 
			END
        Else
		BEGIN
            If (@Duplicata = 1 )
			BEGIN
				
						SELECT FARE_MODE_REGL,TALENT.TALE_ID,TALE_PSEU_NOM,TALE_PSEU_PREN ,TYPE_REMU_LIBE,ECHEANCE.TYPE_REMU_CODE,
	 FARE_NUME ,ECHE_LIBE,
	 case when @Duplicata=1 then FARE_COMM else ECHE_FARE_COMM end as FARE_COMM ,
	 ACTI_LIBE,
	 CASE OEUV_TYPE 
	 WHEN  'FICIN' THEN 'Film cinéma'
     WHEN  'FITV'  THEN 'Film TV'
     WHEN  'THEA'  THEN 'Pièce de théatre'
     WHEN  'LIVRE' THEN 'Livre'
     WHEN  'DIV'   THEN 'Divers'
     ELSE  'Divers'
	 END as OEUV_TYPE,
	 AFFA_LIBE, ECHEANCE.AFFA_ID,
	 CONVERT(nchar(3),ECHE_RANG) as ECHE_RANG,
	 AFFAIRE.COMP_CODE +  ' / ' + AFFA_AGIN_COUR_COD1 as COMP_CODE_AGIN_COUR_COD1,
	 CONTRACTANT.CONT_ID,
	 (CASE WHEN CIVILITE.CIVI_SEXE = 'S' THEN '' ELSE CIVILITE.CIVI_CODE + ' ' + COALESCE(CONT_PREN, '') END) +  ' ' + CONT_NOM as CIVI_CODE ,
	 Adre.ADRE_ADR1,
	 CASE WHEN Adre.ADRE_ADR2 = '' AND Adre.ADRE_ADR3 <> '' THEN '-' ELSE coalesce(Adre.ADRE_ADR2, '-') END as ADRE_ADR2,
	 Adre.ADRE_ADR3,
	 Adre.ADRE_CP,Adre.ADRE_VILL,
	 CAST(DAY(FARE_DATE_EDIT) AS VARCHAR(2)) + ' ' + 
	 DATENAME(MM, FARE_DATE_EDIT) + ' ' + 
	 CAST(YEAR(FARE_DATE_EDIT) AS VARCHAR(4)) AS DateImpression,
	 --CONVERT(varchar,FARE_DATE_EDIT,106) as DateImpression,
	 LEFT(CONVERT(varchar,FARE_DATE_EDIT,103),10) as DateAppelEcheance,
	 case when FARE_DATE_EXIG > GETDATE() 
	 then 'Payable au plus tard le '+ LEFT(CONVERT(varchar,FARE_DATE_EXIG,103),10)
	 else 'Payable à réception ' end as Payable_Text,
	 LEFT(CONVERT(varchar,ECHE_DATE ,103),10) as ECHE_DATE,
	 case when @Duplicata=1 then LEFT(CONVERT(varchar,FARE_DATE_EXIG,103),10) else LEFT(CONVERT(varchar,ECHE_FARE_DATE_EXIG ,103),10) end as DATE_EXIG ,
	 case when @Duplicata=1 then FARE_TVA_TAUX else ECHE_TALE_TAUX_TVA end as TAUX_TVA ,
	 case when @Duplicata=1 then FARE_MONT_BRUT_HT else ECHE_TALE_MONT end as MONT ,
	 case when @Duplicata=1 then FARE_MONT_TVA else ECHE_FARE_MONT_TVA end as MONT_TVA,
	 case when @Duplicata=1 then FARE_MONT_TTC else ECHE_FARE_MONT_TTC end as MONT_TTC,
	 COMP_LIBE,PaysTalFisc.PAYS_LIBE as PAYS_LIBE,CONT_FISC,
	 @NumeroFactPrec as NumeroFactPrec,

	 case FARE_STAT
     when 'FAC' then 'FACTURE'
     when 'AVO' then 'AVOIR'
     when 'AE' then 'APPEL ECHEANCE'
     when 'AAE' then 'AVOIR'
     End as FARE_STAT_1,
	 case FARE_STAT
	 when 'FAC' then ''
	 when 'AVO' then 'FACTURE'
	 when 'AE' then ''
	 when 'AAE' then 'APPEL ECHEANCE'
     End as FARE_STAT_2,
	 case when @Duplicata=1 then FARE_CSG_DEDU else ECHE_FARE_CSG_DEDU end as CSG_DEDU ,
	 case when @Duplicata=1 then FARE_CSG_NON_DEDU else ECHE_FARE_CSG_NON_DEDU end as CSG_NON_DEDU ,
	 case when @Duplicata=1 then FARE_RETE_SOUR else ECHE_FARE_RETE_SOUR end as RETE_SOUR,
	 case when @Duplicata=1 then FARE_PLLT_SOCI_CONT_ADDI else ECHE_FARE_PLLT_SOCI_CONT_ADDI end as PLLT_SOCI_CONT_ADDI,
	 case when @Duplicata=1 then FARE_COTI_MALA_MAJO else ECHE_FARE_COTI_MALA_MAJO end as COTI_MALA_MAJO,

	 case when isnull(@FARE_TIER_PAYE,'') = '' then TALE_PSEU_PREN + ' ' + TALE_PSEU_NOM
	 else AYAN_PREN + ' ' + AYAN_NOM end AS TiersPaye_Full_Name,


	 ECHEANCE.LOCA_FISC_CODE,
	 case when isnull(@FARE_TIER_PAYE,'') = '' then  TALE_NUME_IDEN_TVA
	 else AYAN_NUME_IDEN_TVA end as NUME_IDEN_TVA,

	 CASE TALE_DCD WHEN 'O' THEN '(SUC)' ELSE '' END as TALE_DCD,
	 CONVERT(varchar(20), FARE_CSG_NON_DEDU) as TauxCSG,CONVERT(varchar(20), FARE_CSG_DEDU) as TauxCSGD,
	 CONVERT(varchar(20), FARE_RDS_NON_DEDU) as TauxRDS,CONVERT(varchar(20), FARE_PLLT_SOCI_CONT_ADDI) as TauxPSCAR,
	 CONVERT(varchar(20), TALE_RESI_FRAN ) as ResiFraTale, COMP_EMAIL,

	 
	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						'C/o ' + Societe.SOCI_LIBE + char(10)+ Societe.SOCI_ADRE_LIG1 
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR1 else AdreTalCorr.ADRE_ADR1 END
					END
			 ELSE
				'C/o ' + Societe.SOCI_LIBE + char(10)+ Societe.SOCI_ADRE_LIG1 
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR1 else AdreTalCorr.ADRE_ADR1 END 
	 END as SOCI_ADRE_LIG1,



	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_LIG2
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR2 else AdreTalCorr.ADRE_ADR2 END
					END
			 ELSE
				Societe.SOCI_ADRE_LIG2
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR2 else AdreTalCorr.ADRE_ADR2 END
	 END as SOCI_ADRE_LIG2,


	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_LIG3
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR3 else AdreTalCorr.ADRE_ADR3 END
					END
			 ELSE
				Societe.SOCI_ADRE_LIG3
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR3 else AdreTalCorr.ADRE_ADR3 END
	 END as SOCI_ADRE_LIG3,


	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_CP
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_CP else AdreTalCorr.ADRE_CP END
					END
			 ELSE
				Societe.SOCI_ADRE_CP
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_CP else AdreTalCorr.ADRE_CP	END
	 END as SOCI_ADRE_CP,



	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_VILL
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_VILL else AdreTalCorr.ADRE_VILL END
					END
			 ELSE
				Societe.SOCI_ADRE_VILL
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_VILL else AdreTalCorr.ADRE_VILL END
	 END as SOCI_ADRE_VILL,



	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						''
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN PaysTalFisc.PAYS_LIBE else PaysTalCorr.PAYS_LIBE END
					END
			 ELSE
				''
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN PaysTalFisc.PAYS_LIBE else PaysTalCorr.PAYS_LIBE END
	 END as Tale_PAYS_LIBE

				FROM ECHEANCE
				LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID and talent.soci_code=echeance.soci_code 
        LEFT JOIN TYPE_REMUNERATION ON ECHEANCE.TYPE_REMU_CODE = TYPE_REMUNERATION.TYPE_REMU_CODE 
        LEFT JOIN AFFAIRE ON AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID AND AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE
        LEFT JOIN ACTIVITE ON ACTIVITE.ACTI_CODE = AFFAIRE.ACTI_CODE 
        LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID 
		LEFT JOIN CONTACT_COMPTA ON CONTACT_COMPTA.COMP_CODE = ECHE_FARE_COMP_CODE AND CONTACT_COMPTA.SOCI_CODE = ECHEANCE.SOCI_CODE
                LEFT JOIN facture_remuneration ON ECHEANCE.ECHE_ID = facture_remuneration.ECHE_ID AND FARE_NUME = CAST(FACTURE_REMUNERATION.FARE_NUME AS varchar(10))  AND ECHEANCE.SOCI_CODE = facture_remuneration.SOCI_CODE 
                LEFT JOIN CONTRACTANT ON CONTRACTANT.CONT_ID = FARE_TIER_PAYR 
				LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'COR') as Adre ON Adre.CONT_ID = CONTRACTANT.CONT_ID
				LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'FIS') as AdreTalFisc ON AdreTalFisc.AYAN_ID = ECHEANCE.ECHE_TIER_PAYE and AdreTalFisc.soci_code=echeance.soci_code 
				LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'COR') as AdreTalCorr ON AdreTalCorr.AYAN_ID = ECHEANCE.ECHE_TIER_PAYE and AdreTalCorr.soci_code=echeance.soci_code 
				LEFT JOIN AYANT_DROIT  ON AYANT_DROIT.AYAN_ID = ECHEANCE.ECHE_TIER_PAYE AND AYANT_DROIT.SOCI_CODE = ECHEANCE.SOCI_CODE 
				LEFT JOIN PAYS as PaysTalCorr ON PaysTalCorr.PAYS_CODE = AdreTalCorr.PAYS_CODE 
				LEFT JOIN PAYS as PaysTalFisc ON PaysTalFisc.PAYS_CODE = AdreTalFisc.PAYS_CODE 
				LEFT JOIN CIVILITE ON CIVILITE.CIVI_CODE = CONTRACTANT.CIVI_CODE 
				LEFT JOIN Societe ON Societe.SOCI_CODE= @SociCode 
				WHERE FACTURE_REMUNERATION.FARE_ID=@FARE_ID AND ECHEANCE.SOCI_CODE=@SociCode
			END
            Else
			BEGIN
				
						SELECT FARE_MODE_REGL,TALENT.TALE_ID,TALE_PSEU_NOM,TALE_PSEU_PREN ,TYPE_REMU_LIBE,ECHEANCE.TYPE_REMU_CODE,
	 FARE_NUME ,ECHE_LIBE,
	 case when @Duplicata=1 then FARE_COMM else ECHE_FARE_COMM end as FARE_COMM ,
	 ACTI_LIBE,
	 CASE OEUV_TYPE 
	 WHEN  'FICIN' THEN 'Film cinéma'
     WHEN  'FITV'  THEN 'Film TV'
     WHEN  'THEA'  THEN 'Pièce de théatre'
     WHEN  'LIVRE' THEN 'Livre'
     WHEN  'DIV'   THEN 'Divers'
     ELSE  'Divers'
	 END as OEUV_TYPE,
	 AFFA_LIBE, ECHEANCE.AFFA_ID,
	 CONVERT(nchar(3),ECHE_RANG) as ECHE_RANG,
	 AFFAIRE.COMP_CODE +  ' / ' + AFFA_AGIN_COUR_COD1 as COMP_CODE_AGIN_COUR_COD1,
	 CONTRACTANT.CONT_ID,
	 (CASE WHEN CIVILITE.CIVI_SEXE = 'S' THEN '' ELSE CIVILITE.CIVI_CODE + ' ' + COALESCE(CONT_PREN, '') END) +  ' ' + CONT_NOM as CIVI_CODE ,
	 Adre.ADRE_ADR1,
	 CASE WHEN Adre.ADRE_ADR2 = '' AND Adre.ADRE_ADR3 <> '' THEN '-' ELSE coalesce(Adre.ADRE_ADR2, '-') END as ADRE_ADR2,
	 Adre.ADRE_ADR3,
	 Adre.ADRE_CP,Adre.ADRE_VILL,
	 CAST(DAY(FARE_DATE_EDIT) AS VARCHAR(2)) + ' ' + 
	 DATENAME(MM, FARE_DATE_EDIT) + ' ' + 
	 CAST(YEAR(FARE_DATE_EDIT) AS VARCHAR(4)) AS DateImpression,
	 --CONVERT(varchar,FARE_DATE_EDIT,106) as DateImpression,
	 LEFT(CONVERT(varchar,FARE_DATE_EDIT,103),10) as DateAppelEcheance,
	 case when FARE_DATE_EXIG > GETDATE() 
	 then 'Payable au plus tard le '+ LEFT(CONVERT(varchar,FARE_DATE_EXIG,103),10)
	 else 'Payable à réception ' end as Payable_Text,
	 LEFT(CONVERT(varchar,ECHE_DATE ,103),10) as ECHE_DATE,
	 case when @Duplicata=1 then LEFT(CONVERT(varchar,FARE_DATE_EXIG,103),10) else LEFT(CONVERT(varchar,ECHE_FARE_DATE_EXIG ,103),10) end as DATE_EXIG ,
	 case when @Duplicata=1 then FARE_TVA_TAUX else ECHE_TALE_TAUX_TVA end as TAUX_TVA ,
	 case when @Duplicata=1 then FARE_MONT_BRUT_HT else ECHE_TALE_MONT end as MONT ,
	 case when @Duplicata=1 then FARE_MONT_TVA else ECHE_FARE_MONT_TVA end as MONT_TVA,
	 case when @Duplicata=1 then FARE_MONT_TTC else ECHE_FARE_MONT_TTC end as MONT_TTC,
	 COMP_LIBE,PaysCont.PAYS_LIBE,CONT_FISC,
	 @NumeroFactPrec as NumeroFactPrec,

	 case FARE_STAT
     when 'FAC' then 'FACTURE'
     when 'AVO' then 'AVOIR'
     when 'AE' then 'APPEL ECHEANCE'
     when 'AAE' then 'AVOIR'
     End as FARE_STAT_1,
	 case FARE_STAT
	 when 'FAC' then ''
	 when 'AVO' then 'FACTURE'
	 when 'AE' then ''
	 when 'AAE' then 'APPEL ECHEANCE'
     End as FARE_STAT_2,
	 case when @Duplicata=1 then FARE_CSG_DEDU else ECHE_FARE_CSG_DEDU end as CSG_DEDU ,
	 case when @Duplicata=1 then FARE_CSG_NON_DEDU else ECHE_FARE_CSG_NON_DEDU end as CSG_NON_DEDU ,
	 case when @Duplicata=1 then FARE_RETE_SOUR else ECHE_FARE_RETE_SOUR end as RETE_SOUR,
	 case when @Duplicata=1 then FARE_PLLT_SOCI_CONT_ADDI else ECHE_FARE_PLLT_SOCI_CONT_ADDI end as PLLT_SOCI_CONT_ADDI,
	 case when @Duplicata=1 then FARE_COTI_MALA_MAJO else ECHE_FARE_COTI_MALA_MAJO end as COTI_MALA_MAJO,

	 case when isnull(@FARE_TIER_PAYE,'') = '' then TALE_PSEU_PREN + ' ' + TALE_PSEU_NOM
	 else AYAN_PREN + ' ' + AYAN_NOM end AS TiersPaye_Full_Name,


	 ECHEANCE.LOCA_FISC_CODE,
	 case when isnull(@FARE_TIER_PAYE,'') = '' then  TALE_NUME_IDEN_TVA
	 else AYAN_NUME_IDEN_TVA end as NUME_IDEN_TVA,

	 CASE TALE_DCD WHEN 'O' THEN '(SUC)' ELSE '' END as TALE_DCD,
	 CONVERT(varchar(20), FARE_CSG_NON_DEDU) as TauxCSG,CONVERT(varchar(20), FARE_CSG_DEDU) as TauxCSGD,
	 CONVERT(varchar(20), FARE_RDS_NON_DEDU) as TauxRDS,CONVERT(varchar(20), FARE_PLLT_SOCI_CONT_ADDI) as TauxPSCAR,
	 CONVERT(varchar(20), TALE_RESI_FRAN ) as ResiFraTale, COMP_EMAIL,

	 
	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						'C/o ' + Societe.SOCI_LIBE + char(10)+ Societe.SOCI_ADRE_LIG1 
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR1 else AdreTalCorr.ADRE_ADR1 END
					END
			 ELSE
				'C/o ' + Societe.SOCI_LIBE + char(10)+ Societe.SOCI_ADRE_LIG1 
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR1 else AdreTalCorr.ADRE_ADR1 END 
	 END as SOCI_ADRE_LIG1,



	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_LIG2
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR2 else AdreTalCorr.ADRE_ADR2 END
					END
			 ELSE
				Societe.SOCI_ADRE_LIG2
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR2 else AdreTalCorr.ADRE_ADR2 END
	 END as SOCI_ADRE_LIG2,


	 CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_LIG3
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR3 else AdreTalCorr.ADRE_ADR3 END
					END
			 ELSE
				Societe.SOCI_ADRE_LIG3
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_ADR3 else AdreTalCorr.ADRE_ADR3 END
	 END as SOCI_ADRE_LIG3,


	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_CP
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_CP else AdreTalCorr.ADRE_CP END
					END
			 ELSE
				Societe.SOCI_ADRE_CP
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_CP else AdreTalCorr.ADRE_CP	END
	 END as SOCI_ADRE_CP,



	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						Societe.SOCI_ADRE_VILL
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_VILL else AdreTalCorr.ADRE_VILL END
					END
			 ELSE
				Societe.SOCI_ADRE_VILL
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN AdreTalFisc.ADRE_VILL else AdreTalCorr.ADRE_VILL END
	 END as SOCI_ADRE_VILL,



	  CASE when  (FARE_STAT = 'AE' Or FARE_STAT = 'AAE')
	 THEN  
			 CASE when  (Echeance.TYPE_REMU_CODE = 'RA' Or Echeance.TYPE_REMU_CODE = 'RD' Or Echeance.TYPE_REMU_CODE = 'RM' )
			 THEN  
					CASE when  (TALE_RESI_FRAN = 'O') THEN
						''
					ELSE
						CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN PaysTalFisc.PAYS_LIBE else PaysTalCorr.PAYS_LIBE END
					END
			 ELSE
				''
			 END
	 ELSE
		CASE TALE_FACT_ADRE_FISC WHEN 'O' THEN PaysTalFisc.PAYS_LIBE else PaysTalCorr.PAYS_LIBE END
	 END as Tale_PAYS_LIBE

				FROM ECHEANCE
				LEFT JOIN Facture_Remuneration on Facture_Remuneration.ECHE_ID=Echeance.ECHE_ID
				LEFT JOIN TALENT ON ECHEANCE.TALE_ID = TALENT.TALE_ID and talent.soci_code=echeance.soci_code 
        LEFT JOIN TYPE_REMUNERATION ON ECHEANCE.TYPE_REMU_CODE = TYPE_REMUNERATION.TYPE_REMU_CODE 
        LEFT JOIN AFFAIRE ON AFFAIRE.AFFA_ID = ECHEANCE.AFFA_ID AND AFFAIRE.SOCI_CODE = ECHEANCE.SOCI_CODE
        LEFT JOIN ACTIVITE ON ACTIVITE.ACTI_CODE = AFFAIRE.ACTI_CODE 
        LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID = AFFAIRE.OEUV_ID 
		LEFT JOIN CONTACT_COMPTA ON CONTACT_COMPTA.COMP_CODE = ECHE_FARE_COMP_CODE AND CONTACT_COMPTA.SOCI_CODE = ECHEANCE.SOCI_CODE
				LEFT JOIN CONTRACTANT ON CONTRACTANT.CONT_ID = ECHEANCE.ECHE_FARE_TIER_PAYR
				LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'COR') as Adre ON Adre.CONT_ID = CONTRACTANT.CONT_ID
				LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'FIS') as AdreTalFisc ON AdreTalFisc.AYAN_ID = ECHEANCE.ECHE_TIER_PAYE and AdreTalFisc.soci_code=echeance.soci_code 
				LEFT JOIN (select * from ADRESSE where ADRESSE.TYPE_ADRE_CODE = 'COR') as AdreTalCorr ON AdreTalCorr.AYAN_ID = ECHEANCE.ECHE_TIER_PAYE and AdreTalCorr.soci_code=echeance.soci_code 
				LEFT JOIN AYANT_DROIT  ON AYANT_DROIT.AYAN_ID = ECHEANCE.ECHE_TIER_PAYE AND AYANT_DROIT.SOCI_CODE = ECHEANCE.SOCI_CODE 
				LEFT JOIN PAYS as PaysCont ON PaysCont.PAYS_CODE = Adre.PAYS_CODE 
				LEFT JOIN PAYS as PaysTalCorr ON PaysTalCorr.PAYS_CODE = AdreTalCorr.PAYS_CODE 
				LEFT JOIN PAYS as PaysTalFisc ON PaysTalFisc.PAYS_CODE = AdreTalFisc.PAYS_CODE 
				LEFT JOIN CIVILITE ON CIVILITE.CIVI_CODE = CONTRACTANT.CIVI_CODE 
				LEFT JOIN Societe ON Societe.SOCI_CODE= @SociCode 
				WHERE FACTURE_REMUNERATION.FARE_ID=@FARE_ID AND ECHEANCE.SOCI_CODE=@SociCode
			END
        End
		

			
END