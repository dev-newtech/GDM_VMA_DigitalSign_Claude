-- =============================================
-- AUTHOR:		<AUTHOR,,AFA>
-- CREATE DATE: <CREATE ,,01/06/2017>
-- DESCRIPTION:	<DESCRIPTION,,PS_REPORT_AffairePourcentagesSansClausesPourcentages>
-- =============================================

CREATE PROCEDURE PS_REPORT_LIST_AFFAIRE_POURCENTAGES_SANS_CLAUSES_POUECENTAGES
	-- ADD THE PARAMETERS FOR THE STORED PROCEDURE HERE
	@SociCode			varchar(3)='',
	@UserCode			varchar(3)='',
	@DateSortie			varchar(10)='',
	@OeuvreCode			varchar(50)='',
	@CategorieOeuvre	VARCHAR(50)='',
	@TypeClause			VARCHAR(50)='',
	@SousTypeClause		VARCHAR(50)=''
AS
BEGIN
	-- La déclarationd des variables locaux
	-- pour ces variables (qui ne sont pas des paramatres) il faut les concaténer au niveau du SQL dynamique 

	DECLARE @query					NVARCHAR(3000)
	DECLARE @queryFilter			VARCHAR(1000)=' '
	DECLARE @ParmDefinition			NVARCHAR(1000);

	-- critères de sélection
	IF @OeuvreCode <>''
		SET @queryFilter =' AND OE.OEUV_ID = @OeuvreCode '
	ELSE 
	BEGIN
		SET @queryFilter=' AND (IsNull(@DateSortie , '''') ='''' OR OE.OEUV_DATE_SORT = @DateSortie)
		  AND (IsNull(@CategorieOeuvre , '''') ='''' OR OE.CATE_OEUV_CODE = @CategorieOeuvre) '
		If @TypeClause <> '' 
			If @SousTypeClause <> '' 
				SET @queryFilter=@queryFilter+' AND AF.AFFA_ID NOT IN (SELECT AFFA_ID FROM CLAUSE WHERE SOCI_CODE = @SociCode 
								   AND STCO_CODE = @SousTypeClause AND TYCT_CODE = @TypeClause ) '
			Else
				SET @queryFilter=@queryFilter+' AND AF.AFFA_ID NOT IN (SELECT AFFA_ID FROM CLAUSE WHERE SOCI_CODE = @SociCode 
								   AND TYCT_CODE = @TypeClause ) '
		Else
			SET @queryFilter=@queryFilter+' AND AF.AFFA_ID NOT IN (SELECT AFFA_ID FROM CLAUSE WHERE SOCI_CODE = @SociCode ) '
	END			
	SET @query= N' SELECT OE.OEUV_ID, OE.OEUV_TITR, LEFT(CONVERT(varchar,OE.OEUV_DATE_SORT,103),10) as OEUV_DATE_SORT, CO.CATE_OEUV_LIBE, AF.AFFA_ID,
		   AF.AFFA_PROL,TA.TALE_PSEU_PREN, TA.TALE_PSEU_NOM, CON.CONT_NOM, AC.ACTI_LIBE, 
		   ME.METI_LIBE, LEFT(CONVERT(varchar,AF.AFFA_DATE_FIN_DROI,103),10) as AFFA_DATE_FIN_DROI 
	FROM OEUVRE AS OE 
		LEFT JOIN CATEGORIE_OEUVRE AS CO ON CO.CATE_OEUV_CODE = OE.CATE_OEUV_CODE
        LEFT JOIN AFFAIRE AS AF ON AF.OEUV_ID = OE.OEUV_ID 
        LEFT JOIN TALENT AS TA ON TA.SOCI_CODE = AF.SOCI_CODE AND TA.TALE_ID = AF.TALE_ID
        LEFT JOIN CONTRACTANT AS CON ON CON.CONT_ID = AF.AFFA_CONT_COUR_ID
        LEFT JOIN ACTIVITE AS AC ON AC.ACTI_CODE = AF.ACTI_CODE
        LEFT JOIN METIER AS ME ON ME.METI_CODE = AF.METI_CODE
	WHERE AF.AFFA_CLAU_PCTG = ''O''
		  AND AF.SOCI_CODE = @SociCode
		  AND AFFA_TERM_DATE IS NULL'
		  +@queryFilter
		  +' GROUP BY OE.OEUV_ID, AF.AFFA_ID, OE.OEUV_TITR, OE.OEUV_DATE_SORT, CO.CATE_OEUV_LIBE,
		  AF.AFFA_PROL, TA.TALE_PSEU_PREN, TA.TALE_PSEU_NOM, CON.CONT_NOM, AC.ACTI_LIBE, 
		  ME.METI_LIBE, AF.AFFA_DATE_FIN_DROI '

		  SET @ParmDefinition = N' @SociCode varchar(3), @UserCode varchar(3),@DateSortie varchar(10) ,@OeuvreCode varchar(50) ,@CategorieOeuvre	VARCHAR(50) ,@TypeClause VARCHAR(50) ,@SousTypeClause VARCHAR(50)'

		  print @query

		  EXECUTE sp_executesql @query,
			-- La déclaration des paramètres dynamiques
			@ParmDefinition, 
			-- Le passage des paramètres de la procédure stockére dans le sparamètres dynamiques
			@SociCode			= @SociCode			,
			@UserCode			= @UserCode			,
			@DateSortie			= @DateSortie			,
			@OeuvreCode			= @OeuvreCode		,
			@CategorieOeuvre	= @CategorieOeuvre	,
			@TypeClause			= @TypeClause		,
			@SousTypeClause		= @SousTypeClause	
END