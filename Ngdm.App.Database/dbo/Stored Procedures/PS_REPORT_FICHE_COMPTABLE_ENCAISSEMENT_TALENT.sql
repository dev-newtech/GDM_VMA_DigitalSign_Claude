-- =============================================
-- AUTHOR:		<AUTHOR,,AFA>
-- CREATE DATE: <CREATE ,,30/06/2017>
-- DESCRIPTION:	<DESCRIPTION,,PS_REPORT_FICHE_COMPTABLE_ENCAISSEMENT_TALENT>
-- =============================================

CREATE PROCEDURE PS_REPORT_FICHE_COMPTABLE_ENCAISSEMENT_TALENT
	-- ADD THE PARAMETERS FOR THE STORED PROCEDURE HERE
	@SociCode				varchar(3)	='001',
	@UserCode				varchar(3)	='STI',
	@IdAffaireDebut			varchar(50)	='0',
	@IdAffaireFin			varchar(50)	='0',
	@IdContractant			varchar(50)	='0',
	@IdTalent				varchar(50)	='0',
	@IdOeuvre				varchar(50)	='0',
	@DateEcheanceDebut		varchar(10)='',
	@DateEcheanceFin		varchar(10)='',
	@Tri					varchar(50)	='RANG',
	@TriDirection			varchar(50)	='ASC'
	
AS
BEGIN


	-- La déclarationd des variables locaux
	-- pour ces variables (qui ne sont pas des paramatres) il faut les concaténer au niveau du SQL dynamique 

	DECLARE @query					NVARCHAR(4000)=' '
	DECLARE @queryFilter			VARCHAR(1000)=' '
	DECLARE @queryOrder				VARCHAR(500)=' '
	DECLARE @ParmDefinition			NVARCHAR(1000)='';

	--QUERY ORDER
	SET @queryOrder=
	CASE WHEN UPPER(@Tri)='RANG'			THEN ' ORDER BY CONVERT(NUMERIC,AFFECTATION.ECHE_RANG) '+@TriDirection + ', ENCA_DATE '+@TriDirection
		 WHEN UPPER(@Tri)='STAT_ECHEANCE'	THEN ' ORDER BY Col_19_Value '+@TriDirection+' ,CONVERT(NUMERIC,AFFECTATION.ECHE_RANG) '+@TriDirection + ', ECHE_FARE_DATE_EXIG '+@TriDirection
		 WHEN UPPER(@Tri)='EXIG'			THEN ' ORDER BY ECHE_FARE_DATE_EXIG '+@TriDirection+',CONVERT(NUMERIC,AFFECTATION.ECHE_RANG) '+@TriDirection
		 WHEN UPPER(@Tri)='REMU'			THEN ' ORDER BY ECHEANCE.TYPE_REMU_CODE '+@TriDirection+',CONVERT(NUMERIC,AFFECTATION.ECHE_RANG) '+@TriDirection + ', ECHE_FARE_DATE_EXIG '+@TriDirection
		 WHEN UPPER(@Tri)='TYPE_EHEANCE'	THEN ' ORDER BY ECHE_TYPE '+@TriDirection+',CONVERT(NUMERIC,AFFECTATION.ECHE_RANG) '+@TriDirection + ', ECHE_FARE_DATE_EXIG '+@TriDirection
	END

	--Filtres
	
	If (@IdAffaireDebut != '0' And @IdAffaireFin != '0') 
	BEGIN
         If (@IdAffaireDebut < @IdAffaireFin)
            SET @queryFilter=@queryFilter
				+' AND AFFAIRE.AFFA_ID >= @IdAffaireDebut'
                +' AND AFFAIRE.AFFA_ID <= @IdAffaireFin '
         Else
            SET @queryFilter=@queryFilter
				+' AND AFFAIRE.AFFA_ID <= @IdAffaireDebut'
                +' AND AFFAIRE.AFFA_ID >= @IdAffaireFin '
     End


     If @IdTalent != '0' 
         SET @queryFilter=@queryFilter
		 +' AND ECHEANCE.TALE_ID=@IdTalent'
		 +' AND echeance.soci_code=@SociCode '

     If @IdContractant != '0'
		SET @queryFilter=@queryFilter
         +' AND ECHEANCE.CONT_ID=@IdContractant '
     
     If @IdOeuvre != '0'
		SET @queryFilter=@queryFilter
         +' AND AFFAIRE.OEUV_ID=@IdOeuvre '

     If LEN(@DateEcheanceDebut) > 0 
		SET @queryFilter=@queryFilter
         +' AND ENCA_DATE>=@DateEcheanceDebut '

     If LEN(@DateEcheanceFin) > 0 
		SET @queryFilter=@queryFilter
         +' AND ENCA_DATE<=@DateEcheanceFin '

    --donnees a traiter
SET @query= N' SELECT ECHE_FARE_NUME,AFFECTATION.ECHE_RANG,LEFT(CONVERT(varchar,ENCA_DATE,103),10) AS ENCA_DATE,AFFECTATION.AFFA_ID,'
			+' (CASE AFFECTATION.TYMO_CODE WHEN ''ODD'' THEN MVTF_LIBE_OPE1 + '' '' + MVTF_LIBE_OPE2 '
			+' WHEN ''EDT'' THEN MVTF_LIBE_OPE1 + '' '' + MVTF_LIBE_OPE2' 
			+' WHEN ''VDC'' THEN MVTF_LIBE_OPE1 + '' '' + MVTF_LIBE_OPE2'
			+' WHEN ''CNE'' THEN MVTF_PLAC_BANQ + '' '' + MVTF_NUME_CHQ + '' '' + MVTF_NOM_BANQ  + '' '' + MVTF_VILL_BANQ + '' '' + MVTF_REFE_TIRE'
			+' WHEN ''CHV'' THEN MVTF_PLAC_BANQ + '' '' + MVTF_NUME_CHQ + '' '' + MVTF_NOM_BANQ  + '' '' + MVTF_VILL_BANQ + '' '' + MVTF_REFE_TIRE'
			+' WHEN ''VIR'' THEN MVTF_NUME_CHQ  + '' '' + MVTF_NOM_BANQ + '' '' + MVTF_VILL_BANQ + '' '' + MVTF_REFE_TIRE'
			+' WHEN ''ODA'' THEN '
			+' ( SELECT MVT_FOND_CHA.MVTF_PLAC_BANQ + '' '' + MVT_FOND_CHA.MVTF_NUME_CHQ + '' '' + MVT_FOND_CHA.MVTF_NOM_BANQ + '' '' + '
			+' MVT_FOND_CHA.MVTF_VILL_BANQ + '' '' + MVT_FOND_CHA.MVTF_REFE_TIRE '
				+' FROM MVT_FOND MVT_FOND_CHA '
				+' WHERE MVT_FOND_CHA.TYMO_CODE=''CHA'' '
				+' AND MVT_FOND_CHA.MVTF_NUME_OPER=MVT_FOND.MVTF_CHA '
				+' AND MVT_FOND_CHA.SOCI_CODE=MVT_FOND.SOCI_CODE) '
			+' END) AS REF_ENCAISSEMENT,'
			+' ENCA_BRUT,ENCA_NET,ENCA_SENS,ECHE_LIBE,LEFT(CONVERT(varchar,ECHE_FARE_DATE_EXIG,103),10) AS ECHE_FARE_DATE_EXIG,ECHEANCE.TYPE_REMU_CODE , ECHE_TYPE,'
			+' AFFECTATION.TYMO_CODE,ECHE_FARE_STAT,'
			+' AYANT_DROIT.AYAN_NOM + '' '' + AYANT_DROIT.AYAN_PREN + '' '' + CONVERT(CHAR,ECHEANCE.ECHE_TIER_PAYE) AS CODE_NOM_AYANT_DROI,'
			+' TALE_PSEU_NOM + '' '' + TALE_PSEU_PREN + '' '' + CONVERT(CHAR,ECHEANCE.TALE_ID) AS HEADER_TALENT,'
			+' CONT1.CONT_NOM + '' '' + CONVERT(CHAR,ECHEANCE.CONT_ID) AS HEADER_CONTRACTANT, OEUV_TITR + '' '' + CONVERT(CHAR,AFFAIRE.OEUV_ID) AS HEADER_OEUVRE,'
			+' CASE ECHE_DATE_STAT WHEN ''C'' THEN CASE ECHE_MONT_STAT WHEN ''C'' THEN ''C'' ELSE ''I'' END ELSE ''I'' END AS Col_19_Value,SOCI_LIBE,TYPE_REMU_LIBE,'
			+' ACTIVITE.ACTI_LIBE,METI_LIBE,AFFAIRE.AFFA_AGIN_COUR_COD1,AFFA_COMM_MODE,CATE_OEUV_LIBE,SEAC_LIBE,AFFA_PREV_GLOB,AFFA_COMM_TAUX,CONT2.CONT_NOM + '' '' + CONVERT(CHAR,AFFAIRE.AFFA_CONT_SUBR_ID) AS SUBROGE'
			+' From '
			+' Affectation LEFT JOIN ECHEANCE ON ECHEANCE.AFFA_ID=AFFECTATION.AFFA_ID AND ECHEANCE.ECHE_RANG=AFFECTATION.ECHE_RANG AND ECHEANCE.SOCI_CODE = AFFECTATION.SOCI_CODE'
			+' LEFT JOIN MVT_FOND ON AFFECTATION.MVTF_NUME_OPER=MVT_FOND.MVTF_NUME_OPER AND MVT_FOND.TYMO_CODE=AFFECTATION.TYMO_CODE AND MVT_FOND.SOCI_CODE=AFFECTATION.SOCI_CODE'
			+' LEFT JOIN AFFAIRE ON AFFECTATION.AFFA_ID = AFFAIRE.AFFA_ID and AFFECTATION.SOCI_CODE = AFFAIRE.SOCI_CODE'
			+' LEFT JOIN TALENT ON TALENT.TALE_ID=ECHEANCE.TALE_ID and talent.soci_code=echeance.soci_code'
			+' LEFT JOIN CONTRACTANT as CONT1 ON CONT1.CONT_ID=AFFAIRE.AFFA_CONT_COUR_ID'
			+' LEFT JOIN CONTRACTANT as CONT2 ON CONT2.CONT_ID=AFFAIRE.AFFA_CONT_SUBR_ID'
			+' LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID=AFFAIRE.OEUV_ID LEFT JOIN SOCIETE ON SOCIETE.SOCI_CODE=ECHEANCE.SOCI_CODE'
			+' LEFT JOIN TYPE_REMUNERATION ON TYPE_REMUNERATION.TYPE_REMU_CODE=ECHEANCE.TYPE_REMU_CODE'
			+' LEFT JOIN AYANT_DROIT on AYANT_DROIT.AYAN_ID=ECHEANCE.ECHE_TIER_PAYE and ayant_droit.soci_code=echeance.soci_code'
			+' LEFT JOIN ACTIVITE ON AFFAIRE.ACTI_CODE=ACTIVITE.ACTI_CODE'
			+' LEFT JOIN METIER ON ACTIVITE.METI_CODE=METIER.METI_CODE'
			+' LEFT JOIN CATEGORIE_OEUVRE ON CATEGORIE_OEUVRE.CATE_OEUV_CODE=OEUVRE.CATE_OEUV_CODE'
			+' LEFT JOIN SECTEUR_ACTIVITE ON SECTEUR_ACTIVITE.SEAC_CODE=AFFAIRE.SEAC_CODE'
			+' WHERE '
			+' AFFECTATION.SOCI_CODE=@SociCode AND ENCA_TYPE=''TAL'' AND ECHEANCE.ECHE_ANNU=''N'' '
			+ @queryFilter
			+ @queryOrder


	SET @ParmDefinition = N' @SociCode varchar(3), @UserCode varchar(3), @IdAffaireDebut varchar(50), @IdAffaireFin varchar(50), @IdContractant varchar(50), @IdTalent varchar(50), @IdOeuvre varchar(50), @DateEcheanceDebut varchar(10), @DateEcheanceFin varchar(10), @Tri  varchar(50), @TriDirection varchar(50) '

	print @query
	
	EXECUTE sp_executesql @query,
			-- La déclaration des paramètres dynamiques
			@ParmDefinition, 
			-- Le passage des paramètres de la procédure stockére dans le sparamètres dynamiques
			@SociCode				= @SociCode				,
			@UserCode				= @UserCode				,
			@IdAffaireDebut			= @IdAffaireDebut		,	
			@IdAffaireFin			= @IdAffaireFin			,
			@IdContractant			= @IdContractant		,	
			@IdTalent				= @IdTalent				,
			@IdOeuvre				= @IdOeuvre				,
			@DateEcheanceDebut		= @DateEcheanceDebut	,	
			@DateEcheanceFin		= @DateEcheanceFin		,
			@Tri					= @Tri					,
			@TriDirection			= @TriDirection			
END