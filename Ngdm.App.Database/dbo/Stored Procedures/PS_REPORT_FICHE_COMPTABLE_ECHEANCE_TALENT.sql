-- =============================================
-- AUTHOR:		<AUTHOR,,AFA>
-- CREATE DATE: <CREATE ,,29/06/2017>
-- DESCRIPTION:	<DESCRIPTION,,PS_REPORT_FICHE_COMPTABLE_ECHEANCE_TALENT>
-- =============================================

CREATE PROCEDURE PS_REPORT_FICHE_COMPTABLE_ECHEANCE_TALENT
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
	CASE WHEN UPPER(@Tri)='RANG'			THEN ' ORDER BY CONVERT(NUMERIC,ECHE_RANG) '+@TriDirection
		 WHEN UPPER(@Tri)='STAT_ECHEANCE'	THEN ' ORDER BY Col_14_Value '+@TriDirection+' ,CONVERT(NUMERIC,ECHE_RANG) '+@TriDirection
		 WHEN UPPER(@Tri)='EXIG'			THEN ' ORDER BY Col_15_Value '+@TriDirection+',CONVERT(NUMERIC,ECHE_RANG) '+@TriDirection
		 WHEN UPPER(@Tri)='REMU'			THEN ' ORDER BY ECHEANCE.TYPE_REMU_CODE '+@TriDirection+',CONVERT(NUMERIC,ECHE_RANG) '+@TriDirection
		 WHEN UPPER(@Tri)='TYPE_EHEANCE'	THEN ' ORDER BY ECHE_TYPE '+@TriDirection+',CONVERT(NUMERIC,ECHE_RANG) '+@TriDirection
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
         +' AND ECHE_DATE>=@DateEcheanceDebut '

     If LEN(@DateEcheanceFin) > 0 
		SET @queryFilter=@queryFilter
         +' AND ECHE_DATE<=@DateEcheanceFin '

    --donnees a traiter
		SET @query= N' SELECT SOCI_LIBE,ACTIVITE.ACTI_LIBE,METI_LIBE,AFFAIRE.AFFA_AGIN_COUR_COD1,AFFA_COMM_MODE,'
		+' TALE_PSEU_NOM + '' '' + TALE_PSEU_PREN + '' '' + CONVERT(CHAR,AFFAIRE.TALE_ID) AS HEADER_TALENT ,'
		+' CONT1.CONT_NOM + '' '' + CONVERT(CHAR,AFFAIRE.AFFA_CONT_COUR_ID) AS HEADER_CONTRACTANT,'
		+' OEUV_TITR + '' '' + CONVERT(CHAR,AFFAIRE.OEUV_ID) AS HEADER_OEUVRE,CATE_OEUV_LIBE,SEAC_LIBE,'
		+' LEFT(CONVERT(varchar,AFFAIRE.AFFA_DATE_CREA,103),10) AS AFFA_DATE_CREA,ECHE_RANG,ECHE_FARE_NUME,'
		+' CASE ECHE_DATE_STAT WHEN ''C'' THEN'
		+' 	CASE ECHE_MONT_STAT WHEN ''C'' THEN ''C'''
		+' 	ELSE ''I'' END'
		+' ELSE ''I'' END AS Col_14_Value ,'
		+' (case ECHEANCE.ECHE_FACO_STAT WHEN ''FAC'' '
		+'    THEN LEFT(CONVERT(varchar,ECHE_FACO_DATE_EXIG,103),10) '
		+'    ELSE LEFT(CONVERT(varchar,ECHE_DATE,103),10) END) AS Col_15_Value,ECHEANCE.TYPE_REMU_CODE,'
		+' ECHE_TYPE,ECHE_LIBE,AFFAIRE.AFFA_ID,AFFA_PREV_GLOB,0,'
		+' (CASE ECHE_TALE_RELA WHEN ''A'' THEN Null ELSE ECHE_TALE_CUMU END) AS ECHE_TALE_CUMU,'
		+' (CASE ECHE_TALE_RELA WHEN ''A'' THEN Null ELSE ECHE_TALE_SOLD END) AS ECHE_TALE_SOLD,'
		+' (CASE ECHE_TALE_RELA WHEN ''A'' THEN Null ELSE ECHE_TALE_MONT END) AS ECHE_TALE_MONT,'
		+' AFFA_COMM_TAUX,TYPE_REMU_LIBE,ECHE_FARE_DATE_RAPP,ECHE_FARE_STAT,'
		+' AYANT_DROIT.AYAN_NOM + '' '' + AYANT_DROIT.AYAN_PREN + '' '' + '
		+' CONVERT(CHAR,ECHEANCE.ECHE_TIER_PAYE) AS CODE_NOM_AYAN_DROI,ECHE_TALE_TAUX_TVA ,'
		+' CONT2.CONT_NOM + '' '' + CONVERT(CHAR,AFFAIRE.AFFA_CONT_SUBR_ID) AS SUBROGE'
		+' FROM'
		+' AFFAIRE'
		+' LEFT JOIN TALENT ON TALENT.TALE_ID=AFFAIRE.TALE_ID and talent.soci_code=affaire.soci_code'
		+' LEFT JOIN CONTRACTANT as CONT1 ON CONT1.CONT_ID=AFFAIRE.AFFA_CONT_COUR_ID'
		+' LEFT JOIN CONTRACTANT as CONT2 ON CONT2.CONT_ID=AFFAIRE.AFFA_CONT_SUBR_ID'
		+' LEFT JOIN OEUVRE ON OEUVRE.OEUV_ID=AFFAIRE.OEUV_ID'
		+' LEFT JOIN ECHEANCE ON AFFAIRE.AFFA_ID=ECHEANCE.AFFA_ID AND ECHEANCE.SOCI_CODE = AFFAIRE.SOCI_CODE'
		+' LEFT JOIN SOCIETE ON SOCIETE.SOCI_CODE=AFFAIRE.SOCI_CODE '
		+' LEFT JOIN ACTIVITE ON AFFAIRE.ACTI_CODE=ACTIVITE.ACTI_CODE'
		+' LEFT JOIN METIER ON ACTIVITE.METI_CODE=METIER.METI_CODE '
		+' LEFT JOIN CATEGORIE_OEUVRE ON CATEGORIE_OEUVRE.CATE_OEUV_CODE=OEUVRE.CATE_OEUV_CODE '
		+' LEFT JOIN SECTEUR_ACTIVITE ON SECTEUR_ACTIVITE.SEAC_CODE=AFFAIRE.SEAC_CODE '
		+' LEFT JOIN TYPE_REMUNERATION ON TYPE_REMUNERATION.TYPE_REMU_CODE=ECHEANCE.TYPE_REMU_CODE '
		+' LEFT JOIN AYANT_DROIT on AYANT_DROIT.AYAN_ID=ECHEANCE.ECHE_TIER_PAYE and ayant_droit.soci_code=echeance.soci_code'
		+' WHERE'
		+' AFFAIRE.SOCI_CODE = @SociCode '
		+' AND ECHEANCE.ECHE_ANNU=''N'' '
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