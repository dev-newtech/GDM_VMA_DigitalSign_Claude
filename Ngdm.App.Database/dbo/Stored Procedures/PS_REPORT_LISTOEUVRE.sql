-- =============================================
-- AUTHOR:		<AUTHOR,,AFA>
-- CREATE DATE: <CREATE ,,11/05/2017>
-- DESCRIPTION:	<DESCRIPTION,,>
-- =============================================
CREATE PROCEDURE PS_REPORT_LISTOEUVRE
	-- ADD THE PARAMETERS FOR THE STORED PROCEDURE HERE

@SociCode			varchar(3)='',
@UserCode			varchar(3)='',
@PRESENTATION		BIT=0,
@TYPEDATE			VARCHAR(50)='CREATION',
@DATEDEBUT			VARCHAR(10)='',
@DATEFIN			VARCHAR(10)='',
@CATEGORIEOEUVRE	VARCHAR(50)='',
@PRODUCTEUR			VARCHAR(50)='',
@TRI				VARCHAR(50)='ALPH_TITR_OEUV'


AS

BEGIN
-- La déclarationd des variables locaux
	-- pour ces variables (qui ne sont pas des paramatres) il faut les concaténer au niveau du SQL dynamique 

	DECLARE @szSQL					NVARCHAR(3600)
	DECLARE @szSQLOrder				VARCHAR(100)=' '
	DECLARE @szSQLFilter			VARCHAR(400)=' '
	DECLARE @ParmDefinition			NVARCHAR(1000);
	
	-- critères de sélection

	IF @CATEGORIEOEUVRE <> '' 
	SET @szSQLFilter = @szSQLFilter+' AND OEUVRE.CATE_OEUV_CODE =@CATEGORIEOEUVRE '

	IF @PRODUCTEUR != '' 
	SET @szSQLFilter = ' AND (CASE OEUVRE.OEUV_TYPE WHEN ''LIVRE'' THEN OEUVRE.OEUV_EDIT ELSE OEUVRE.OEUV_PROD_DROI END) = @PRODUCTEUR '
	
	

	-- NBA le 17/10/2013 Fiche 1743 donner la choix entre date sortie et la date modif OEUVRE.OEUV_DATE_SORT a la place de OEUVRE.OEUV_DATE_MODI
	IF LOWER(@TYPEDATE) = LOWER('SORTIE')
	SET @szSQLFilter =  @szSQLFilter+'  AND OEUVRE.OEUV_DATE_SORT IS NOT NULL AND OEUVRE.OEUV_DATE_SORT <> '''' '

	print @szSQLFilter

	-- Tri option (order by )
		SET @szSQLOrder = 
		CASE lower(@Tri) 
			WHEN lower('DATE_CREAT_OEUV')		THEN ' ORDER BY OEUVRE.CATE_OEUV_CODE,OEUVRE.OEUV_DATE_CREA '
			WHEN lower('ALPH_PROD_COUR_OEUV')	THEN ' ORDER BY OEUVRE.CATE_OEUV_CODE,Report_Col_3_Value '
			ELSE ' ORDER BY OEUVRE.CATE_OEUV_CODE,OEUVRE.OEUV_TITR '
		END 

		-- si oeuvres rattachées, elles doivent être triées par leur titre
		IF(@PRESENTATION=1)
		SET @szSQLOrder =@szSQLOrder +' , B.OEUV_TITR '

	SET @szSQL= N'SELECT OEUVRE.OEUV_TYPE, OEUVRE.OEUV_TITR, OEUVRE.OEUV_ID, 
							(CASE OEUVRE.OEUV_TYPE 
							WHEN ''FICIN'' THEN CONTRACTANT.CONT_NOM 
							WHEN ''FITV'' THEN  CONTRACTANT.CONT_NOM 
							WHEN ''THEA'' THEN CONTRACTANT.CONT_NOM 
							WHEN ''LIVRE'' THEN OEUVRE.OEUV_EDIT 
							ELSE '''' END) AS Report_Col_3_Value, OEUVRE.OEUV_REAL AS Metteur_En_Scene, (CASE WHEN OEUVRE.OEUV_AUTE = '''' THEN '''' 
							WHEN OEUVRE.OEUV_COAU = '''' THEN OEUVRE.OEUV_AUTE 
							ELSE CONCAT(OEUVRE.OEUV_AUTE, '' / '', OEUVRE.OEUV_COAU) END) AS Auteur_CoAuteur, OEUVRE.OEUV_OPER_CODE AS Report_Col_8_Value, 
							(CASE WHEN LOWER(@TYPEDATE) = LOWER(''CREATION'') THEN LEFT(CONVERT(varchar,OEUVRE.OEUV_DATE_MODI,103),10)
							ELSE LEFT(CONVERT(varchar,OEUVRE.OEUV_DATE_SORT,103),10)
							END) AS DATE_CREATION_SORTIE,
							OEUVRE.OEUV_DATE_CREA,
							CATE_OEUV_LIBE,
							(CASE OEUVRE.OEUV_TYPE WHEN ''FICIN'' THEN DIST_LIBE 
							WHEN ''FITV'' THEN CHAI_LIBE 
							WHEN ''LIVRE'' THEN OEUVRE.OEUV_COLL 
							ELSE '''' END) AS Report_Col_6_Value,(CASE OEUVRE.OEUV_TYPE WHEN ''FICIN'' THEN ''Producteur'' 
							WHEN ''FITV'' THEN ''Producteur''
							WHEN ''THEA'' THEN ''Producteur'' 
							WHEN ''LIVRE'' THEN ''EDITEUR''
							ELSE '''' END) AS Report_Col_3_Title,
							(CASE OEUVRE.OEUV_TYPE 
							WHEN ''FICIN'' THEN ''Distributeur''
							WHEN ''FITV'' THEN ''CHAÎNE''
							WHEN ''LIVRE'' THEN ''COLLECTION''
							ELSE '''' END) AS Report_Col_6_Title,
							OEUVRE.CATE_OEUV_CODE,
							(CASE OEUVRE.OEUV_TYPE WHEN ''FICIN'' THEN ''Film cinéma'' 
							WHEN ''FITV'' THEN ''Film TV'' 
							WHEN ''THEA'' THEN ''Pièce de théatre''
							WHEN ''LIVRE'' THEN ''Livre'' 
							WHEN ''DIV'' THEN ''Divers'' 
							ELSE ''AUTRE'' END) AS OEUV_SOUS_CATE,
							B.OEUV_ID, B.OEUV_TITR,  
							(CASE WHEN @PRESENTATION=1 THEN ''O''
							ELSE ''N''
							END)
			FROM OEUVRE 
				LEFT JOIN CATEGORIE_OEUVRE ON CATEGORIE_OEUVRE.CATE_OEUV_CODE = OEUVRE.CATE_OEUV_CODE
				LEFT JOIN CONTRACTANT ON CONTRACTANT.CONT_ID = OEUVRE.OEUV_PROD_DROI
				LEFT JOIN DISTRIBUTEUR ON DISTRIBUTEUR.DIST_CODE = OEUVRE.DIST_CODE
				LEFT JOIN CHAINE ON CHAINE.CHAI_CODE = OEUVRE.CHAI_CODE
				LEFT JOIN OEUVRE B ON B.OEUV_REGR = OEUVRE.OEUV_ID 
				WHERE
							@DATEDEBUT<=
							CASE LOWER(@TYPEDATE)
							WHEN
							LOWER(''CREATION'') THEN OEUVRE.OEUV_DATE_CREA 
							ELSE
								OEUVRE.OEUV_DATE_SORT
							END
							AND
							@DATEFIN >=
							CASE LOWER(@TYPEDATE)
							WHEN
							LOWER(''CREATION'') THEN OEUVRE.OEUV_DATE_CREA 
							ELSE
								OEUVRE.OEUV_DATE_SORT
							END '
							+@szSQLFilter
							+@szSQLOrder
SET @ParmDefinition = N' @SociCode varchar(3),@UserCode varchar(3),@PRESENTATION BIT, @TYPEDATE VARCHAR(50), @DATEDEBUT VARCHAR(10),@DATEFIN VARCHAR(10),@CATEGORIEOEUVRE VARCHAR(50),@PRODUCTEUR VARCHAR(50),@TRI VARCHAR(50)'

--print @szSQL


EXECUTE sp_executesql @szSQL,
	-- La déclaration des paramètres dynamiques
    @ParmDefinition, 
	-- Le passage des paramètres de la procédure stockére dans le sparamètres dynamiques
	@SociCode			=@SociCode			,
	@UserCode			=@UserCode			,
	@PRESENTATION		=@PRESENTATION		,
	@TYPEDATE			=@TYPEDATE			,
	@DATEDEBUT			=@DATEDEBUT			,
	@DATEFIN			=@DATEFIN			,
	@CATEGORIEOEUVRE	=@CATEGORIEOEUVRE	,
	@PRODUCTEUR			=@PRODUCTEUR		,
	@TRI				=@TRI				
END