-- =============================================
-- AUTHOR:		<AUTHOR,,AFA>
-- CREATE DATE: <CREATE ,,19/06/2017>
-- DESCRIPTION:	<DESCRIPTION,,PS_REPORT_REMU_SUPP_PAR_TALENT>
-- =============================================

CREATE PROCEDURE PS_REPORT_REMU_SUPP_PAR_TALENT
	-- ADD THE PARAMETERS FOR THE STORED PROCEDURE HERE
	@SociCode				varchar(3)	='',
	@UserCode				varchar(3)	='',
	@TypeClause				VARCHAR(50)	='',
	@SouTypeCompteur		varchar(50)	='',
	@IdTalent				varchar(50)	='0',
	@paramEtatCompteur		varchar(50)	='',
	@Tri					varchar(50)	=''
AS
BEGIN


	-- La déclarationd des variables locaux
	-- pour ces variables (qui ne sont pas des paramatres) il faut les concaténer au niveau du SQL dynamique 

	DECLARE @query					NVARCHAR(3700)=' '
	DECLARE @queryFilter			VARCHAR(200)=' '
	DECLARE @queryOrder				VARCHAR(100)=' '
	DECLARE @ParmDefinition			NVARCHAR(1000)='';

	--QUERY ORDER
	SET @queryOrder=
	CASE UPPER(@Tri)
		WHEN 'TITREOEUVRE' THEN ' ORDER BY OEUVRE.OEUV_TITR, OEUV_DATE_SORT, affaire.tale_id '
		ELSE ' ORDER BY OEUV_DATE_SORT, OEUVRE.OEUV_TITR, affaire.tale_id '
	END


	--QUERY FILTER (WHERE CLAUSE)
	if(LEN (@SouTypeCompteur) >0 )
	BEGIN 
		if(CHARINDEX('PRO', UPPER(@SouTypeCompteur)) > 0 )
			SET @queryFilter =' AND AFFAIRE.AFFA_PROL = ''O'' '
		ELSE 
			SET @queryFilter =' AND COMPTEUR.STCO_CODE in (SELECT ColumnValue FROM dbo.[FN_SERIAL_VALUES](@SouTypeCompteur)) '
	END

	SET @queryFilter = @queryFilter
	+ CASE @paramEtatCompteur 
		WHEN 'ACTIFS' THEN ' AND Compteur.CPTR_ACTI =''O'' '
		WHEN 'NON_ACTIFS' THEN ' AND Compteur.CPTR_ACTI =''N'' '
		ELSE ''
	END

    --donnees a traiter
SET @query= N' SELECT 
	affaire.AFFA_ID, Clause.CLAU_ID as ID, Clause.TYCT_CODE as Type, Clause.STCO_CODE as SousType,CAST(Clause.CLAU_TEXT as varchar(8000)) as Text, 
	''CUMULS'' =  CASE WHEN Clause.TYCT_CODE=''ENT'' THEN Compteur.CPTR_CUMU_ENTR  
			WHEN Clause.TYCT_CODE=''PAS'' THEN Compteur.CPTR_CUMU_HERT 
			ELSE Compteur.CPTR_CUMU_BENE  
		    END , 
	Clause.CPTR_ID, CLAU_DESI, affaire.tale_id, affaire.Oeuv_ID, OEUVRE.OEUV_TITR, ACTIVITE.ACTI_LIBE, 
	CATEGORIE_OEUVRE.CATE_OEUV_LIBE,(CLAU_DECO_REMU_TALE + CLAU_DECO_REMU_APPE) AS TotalRemuneration, 
	(CLAU_DECO_COMM_APPE + CLAU_DECO_COMM_MONT) AS TotalCom,LEFT(CONVERT(varchar,CPTR_DATE_DERN_CMPT,103),10) as CPTR_DATE_DERN_CMPT, LEFT(CONVERT(varchar,OEUV_DATE_SORT,103),10) as OEUV_DATE_SORT

From	Clause 
	LEFT JOIN Compteur ON Clause.CPTR_ID = Compteur.CPTR_ID 
	INNER JOIN affaire ON Clause.AFFA_ID = affaire.AFFA_ID
	INNER JOIN oeuvre ON affaire.Oeuv_ID = oeuvre.Oeuv_ID 
	INNER JOIN activite ON affaire.Acti_Code = activite.Acti_Code 
	INNER JOIN CATEGORIE_OEUVRE ON OEUVRE.CATE_OEUV_CODE  = CATEGORIE_OEUVRE.CATE_OEUV_CODE

WHERE 
	Clause.SOCI_CODE = @SociCode
	AND (@IdTalent = ''0'' OR affaire.tale_id = @IdTalent)
	AND (IsNull(@TypeClause, '''') = '''' OR CLAUSE.TYCT_CODE= @TypeClause) '
	+@queryFilter
	+' GROUP BY 
	affaire.tale_id, affaire.Oeuv_ID, affaire.AFFA_ID, Clause.CLAU_ID, Clause.TYCT_CODE, Clause.STCO_CODE,
	CAST(Clause.CLAU_TEXT as varchar(8000)),compteur.CPTR_CUMU_ENTR , compteur.CPTR_CUMU_HERT, compteur.CPTR_CUMU_BENE,
	Clause.CPTR_ID, CLAU_DESI, OEUVRE.OEUV_TITR, ACTIVITE.ACTI_LIBE, CATEGORIE_OEUVRE.CATE_OEUV_LIBE,
	(CLAU_DECO_REMU_TALE+CLAU_DECO_REMU_APPE), CLAU_DECO_COMM_APPE + CLAU_DECO_COMM_MONT, CPTR_DATE_DERN_CMPT, OEUV_DATE_SORT '
	+@queryOrder

	SET @ParmDefinition = N' @SociCode varchar(3), @UserCode varchar(3), @TypeClause VARCHAR(50), @SouTypeCompteur varchar(50), @IdTalent varchar(50), @paramEtatCompteur varchar(50), @Tri varchar(50)'

	print @query
	
	EXECUTE sp_executesql @query,
			-- La déclaration des paramètres dynamiques
			@ParmDefinition, 
			-- Le passage des paramètres de la procédure stockére dans le sparamètres dynamiques
			@SociCode			= @SociCode			,
			@UserCode			= @UserCode			,
			@TypeClause			= @TypeClause		,	
			@SouTypeCompteur	= @SouTypeCompteur	,
			@IdTalent			= @IdTalent			,
			@paramEtatCompteur	= @paramEtatCompteur	,
			@Tri				= @Tri
END