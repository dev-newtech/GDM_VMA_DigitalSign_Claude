-- =============================================
-- AUTHOR:		<AUTHOR,,AFA>
-- CREATE DATE: <CREATE ,,02/06/2017>
-- DESCRIPTION:	<DESCRIPTION,,PS_REPORT_LETTRE_DU_COMPTEUR>
-- =============================================

CREATE PROCEDURE PS_REPORT_LETTRE_DU_COMPTEUR
	-- ADD THE PARAMETERS FOR THE STORED PROCEDURE HERE
	@SociCode			varchar(3)='',
	@UserCode			varchar(3)='',
	@DateDebut			varchar(10)='',
	@DateFin			varchar(10)='',
	@ListeDesPassages	bit=0,
	@CompteurId			VARCHAR(50)='',
	@TypeClause			VARCHAR(50)='',
	@NumTexte			VARCHAR(50)=''
	
AS
BEGIN
	-- La déclarationd des variables locaux
	-- pour ces variables (qui ne sont pas des paramatres) il faut les concaténer au niveau du SQL dynamique 

	DECLARE @query					NVARCHAR(2900)
	DECLARE @SelectClause			VARCHAR(100)=' '
	DECLARE @JoinLeft				VARCHAR(1000)=' '
	DECLARE @ParmDefinition			NVARCHAR(1000);

	IF @ListeDesPassages =1
	BEGIN
		SET @SelectClause=', CHAI.CHAI_LIBE AS COL_2_VALUE,LEFT(CONVERT(varchar,CMPT.CMPT_DATE,103),10) AS COL_3_VALUE '
		
		-- table d'origine et jointures si type de clause = "Passages"
		SET @JoinLeft=' LEFT JOIN CLAUSE CLAU ON CLAU.SOCI_CODE = @SociCode '

		IF @CompteurId <> ''
			SET @JoinLeft=@JoinLeft+' AND CLAU.CPTR_ID =@CompteurId '

		SET @JoinLeft =@JoinLeft+' AND CLAU.TYCT_CODE = @TypeClause 
			 LEFT JOIN COMPTAGE CMPT ON CMPT.CPTR_ID = CLAU.CPTR_ID 
			AND CMPT.CMPT_DATE >=@DateDebut  AND CMPT.CMPT_DATE <= @DateFin
			 LEFT JOIN CHAINE CHAI ON CHAI.CHAI_CODE = CMPT.CHAI_CODE '
		
	END	
	ELSE 
		SET @SelectClause=', '''' AS COL_2_VALUE,NULL AS COL_3_VALUE '	
	SET @query= N' SELECT TELE.TELE_ID, TELE.TELE_TEXT '+@SelectClause
		+' FROM TEXTE_LETTRE TELE '+@JoinLeft+'
		WHERE TELE.TELE_ID = @NumTexte '

		  SET @ParmDefinition = N' @SociCode varchar(3), @UserCode varchar(3),@DateDebut varchar(10), @DateFin varchar(10),@ListeDesPassages bit, @CompteurId VARCHAR(50),@TypeClause VARCHAR(50),@NumTexte VARCHAR(50)'

		  print @query

		  EXECUTE sp_executesql @query,
			-- La déclaration des paramètres dynamiques
			@ParmDefinition, 
			-- Le passage des paramètres de la procédure stockére dans le sparamètres dynamiques
			@SociCode			= @SociCode			,
			@UserCode			= @UserCode			,
			@DateDebut			= @DateDebut		,	
			@DateFin			= @DateFin			,
			@ListeDesPassages	= @ListeDesPassages	,
			@CompteurId			= @CompteurId		,
			@TypeClause			= @TypeClause		,	
			@NumTexte			= @NumTexte			
END