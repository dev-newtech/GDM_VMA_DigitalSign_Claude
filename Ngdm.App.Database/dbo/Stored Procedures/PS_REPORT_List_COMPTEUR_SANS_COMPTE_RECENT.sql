-- =============================================
-- AUTHOR:		<AUTHOR,,AFA>
-- CREATE DATE: <CREATE ,,12/06/2017>
-- DESCRIPTION:	<DESCRIPTION,,PS_REPORT_List_COMPTEUR_SANS_COMPTE_RECENT>
-- =============================================

CREATE PROCEDURE PS_REPORT_List_COMPTEUR_SANS_COMPTE_RECENT
	-- ADD THE PARAMETERS FOR THE STORED PROCEDURE HERE
	@SociCode				varchar(3)='',
	@UserCode				varchar(3)='',
	@CategorieOeuvre		varchar(50)='',
	@TypeClause				VARCHAR(50)='',
	@DateSansDecompteDebut	varchar(10)='',
	@DateSansDecompteFin	varchar(10)='',
	@IntervalEntreeMin		varchar(50)='',
	@IntervalEntreeMax		varchar(50)='',
	@IntervalCout			varchar(50)='',
	@DateSortieDebut		varchar(10)='',
	@DateSortieFin			varchar(10)='',
	@RechercheModule		varchar(50)='',
	@RechercheDetail		varchar(50)='',
	@SouTypeCompteur		varchar(50)=''
	
AS
BEGIN

	-- La déclarationd des variables locaux
	-- pour ces variables (qui ne sont pas des paramatres) il faut les concaténer au niveau du SQL dynamique 

	DECLARE @query					NVARCHAR(2900)=' '
	DECLARE @JoinLeft				VARCHAR(50)=' '
	DECLARE @queryFilter			VARCHAR(1500)=' '
	DECLARE @ParmDefinition			NVARCHAR(1000)='';

	-- table d'origine et jointures si type de clause = "Passages"
	If UPPER(@TypeClause) <> 'PAS' 
		SET @JoinLeft=' AND CG.CMPT_RANG = 1 '

	--criteres de selection
	--NBA fiche 1821 le 21/05/2014
        If @DateSansDecompteFin <> ''
            SET @queryFilter=@queryFilter+' AND (CM.CPTR_DATE_DERN_CMPT > @DateSansDecompteDebut AND CM.CPTR_DATE_DERN_CMPT < @DateSansDecompteFin ) '
        Else
			SET @queryFilter=@queryFilter+' AND CM.CPTR_DATE_DERN_CMPT > @DateSansDecompteDebut '
       
	--si toutes les oeuvres avec une catégorie d'oeuvre spécifique
	if @categorieoeuvre <> '' 
		set @queryfilter = @queryfilter +' and oe.cate_oeuv_code = @categorieoeuvre '
	 
	--NBA fiche 1821 le 21/05/2014 test sur conditionsouTypeCompteur
	If CHARINDEX('PRO', UPPER(@SouTypeCompteur)) > 0 
	    SET @queryFilter = @queryFilter +' AND AF.AFFA_PROL = ''O'' '
	Else If UPPER(@CategorieOeuvre) = 'RES'
	    SET @queryFilter = @queryFilter +' AND AF.AFFA_PROL <> ''O'' '
	ELSE IF Len(@SouTypeCompteur)>0
			SET @queryFilter = @queryFilter +'  AND CM.STCO_CODE IN (SELECT ColumnValue FROM dbo.[FN_SERIAL_VALUES](@SouTypeCompteur) ) '

	--sans les affaires liées aux clauses de type spécifique
    If @TypeClause <> ''
	BEGIN
        SET @queryFilter = @queryFilter +' AND AF.AFFA_ID IN (SELECT CLAUSE.AFFA_ID FROM CLAUSE WHERE CLAUSE.SOCI_CODE = @SociCode '
		SET @queryFilter = @queryFilter +' AND CLAUSE.TYCT_CODE = @TypeClause ) AND CL.TYCT_CODE = @TypeClause '
	END
    Else
        SET @queryFilter = @queryFilter +' AND AF.AFFA_ID IN (SELECT CLAUSE.AFFA_ID FROM CLAUSE WHERE CLAUSE.SOCI_CODE = @SociCode ) '
    
	
    If UPPER(@TypeClause) = 'PAS' 
        SET @queryFilter = @queryFilter +' AND CG.chai_code in (SELECT Top 1 chai_code FROM COMPTage WHERE CPTR_ID = cg.CPTR_ID ORDER BY CMPT_Date DESC ) '
	
	--NBA fiche 1821 le 21/05/2014
    --que les compteurs Actifs
    SET @queryFilter = @queryFilter +' AND CM.CPTR_ACTI =''O'' '
    
	--NBA fiche 1821 le 21/05/2014 test sur l'interval des entrées
	IF (isnull(@IntervalEntreeMin,'')='')
		SET @queryFilter = @queryFilter
    ELSE If UPPER(@IntervalEntreeMin)		='0'
		SET @queryFilter = @queryFilter +' AND (CM.CPTR_CUMU_ENTR >= 0 or CM.CPTR_CUMU_ENTR is null) '
	ELSE 
        SET @queryFilter = @queryFilter +' AND CM.CPTR_CUMU_ENTR > @IntervalEntreeMin '
    
	IF (isnull(@IntervalEntreeMax,'')='')
		SET @queryFilter = @queryFilter
    ELSE If UPPER(@IntervalEntreeMax)	='0'
		SET @queryFilter = @queryFilter +' AND (CM.CPTR_CUMU_ENTR = 0 or CM.CPTR_CUMU_ENTR is null) '
	ELSE 
        SET @queryFilter = @queryFilter +' AND CM.CPTR_CUMU_ENTR < @IntervalEntreeMax '

    --NBA fiche 1821 le 21/05/2014 test sur l'interval des couts
	
	SET @queryFilter = @queryFilter+
	CASE UPPER(@IntervalCout)
		WHEN 'TR1' THEN ' AND (CG.CMPT_COUT_FILM = 0.00  or CG.CMPT_COUT_FILM is null ) '
		WHEN 'TR2' THEN ' AND (CG.CMPT_COUT_FILM > 0 AND CG.CMPT_COUT_FILM < 2000000 ) '
		WHEN 'TR3' THEN ' AND (CG.CMPT_COUT_FILM > 2000000 AND CG.CMPT_COUT_FILM < 5000000 ) '
		WHEN 'TR4' THEN ' AND (CG.CMPT_COUT_FILM > 5000000 AND CG.CMPT_COUT_FILM < 10000000 ) '
		WHEN 'TR5' THEN ' AND CG.CMPT_COUT_FILM > 100000000 '
		ELSE ' '
	END

	--NBA fiche 1821 le 21/05/2014 test sur l'interval des dates sorties
    If @DateSortieDebut <> '' 
	BEGIN
        If @DateSortieFin <> '' 
            SET @queryFilter = @queryFilter+' AND CM.CPTR_DATE_SORT > @DateSortieDebut AND CM.CPTR_DATE_SORT < @DateSortieFin '
        Else
            SET @queryFilter = @queryFilter+' AND CM.CPTR_DATE_SORT > @DateSortieDebut '
    END
	--NBA fiche 1821 le 21/05/2014 test sur conditionRecherche

	if(@RechercheDetail<>'')
		SET @queryFilter = @queryFilter+
		Case UPPER(@RechercheModule)
		        WHEN 'TALENT' THEN 
		            ' AND LOWER([dbo].[FN_ElimineAccentSQL](TA.TALE_PSEU_NOM+'' ''+TA.TALE_PSEU_PREN)) = LOWER([dbo].[FN_ElimineAccentSQL](@RechercheDetail)) '
		        WHEN 'CONTRACTANT' THEN
		            ' AND LOWER([dbo].[FN_ElimineAccentSQL](CON.CONT_NOM+'' ''+CON.CONT_PREN)) = LOWER([dbo].[FN_ElimineAccentSQL](@RechercheDetail)) '
		        WHEN 'OEUVRE' THEN
		            ' AND LOWER([dbo].[FN_ElimineAccentSQL](OE.OEUV_TITR)) = LOWER([dbo].[FN_ElimineAccentSQL](@RechercheDetail)) '
				ELSE ' '
		END

	SET @query= N' SELECT CON.CONT_ID,OE.OEUV_ID, OE.OEUV_TITR, LEFT(CONVERT(varchar,OE.OEUV_DATE_SORT,103),10) as OEUV_DATE_SORT,' 
	SET @query=@query+' CO.CATE_OEUV_LIBE, AF.AFFA_ID, TA.TALE_PSEU_PREN, '
	SET @query=@query+' TA.TALE_PSEU_NOM, CON.CONT_NOM, ME.METI_LIBE, CM.CPTR_ID, '
	SET @query=@query+' CM.TYCT_CODE, CM.STCO_CODE,LEFT(CONVERT(varchar,CM.CPTR_DATE_DERN_CMPT,103),10) as CPTR_DATE_DERN_CMPT, AF.AFFA_DATE_FIN_DROI, '
	SET @query=@query+' LEFT(CONVERT(varchar,CM.CPTR_APPE_DATE,103),10) as CPTR_APPE_DATE, CPTR_CUMU_ENTR, CMPT_COUT_FILM, CH.CHAI_LIBE, '
	SET @query=@query+' CPTR_CUMU_COUT, max(CG.CMPT_Date) '

	SET @query=@query+' FROM OEUVRE AS OE '
	SET @query=@query+' LEFT JOIN CATEGORIE_OEUVRE AS CO ON CO.CATE_OEUV_CODE = OE.CATE_OEUV_CODE '
    SET @query=@query+' LEFT JOIN AFFAIRE AS AF ON AF.OEUV_ID = OE.OEUV_ID '
    SET @query=@query+' LEFT JOIN TALENT AS TA ON TA.SOCI_CODE = AF.SOCI_CODE AND TA.TALE_ID = AF.TALE_ID '
    SET @query=@query+' LEFT JOIN CONTRACTANT AS CON ON CON.CONT_ID = AF.AFFA_CONT_COUR_ID '
    SET @query=@query+' LEFT JOIN METIER AS ME ON ME.METI_CODE = AF.METI_CODE '
    SET @query=@query+' LEFT JOIN CLAUSE AS CL ON CL.AFFA_ID = AF.AFFA_ID AND CL.SOCI_CODE = AF.SOCI_CODE '
    SET @query=@query+' LEFT JOIN COMPTEUR AS CM ON CM.CPTR_ID = CL.CPTR_ID '
    SET @query=@query+' LEFT JOIN COMPTage AS CG ON CM.CPTR_ID = CG.CPTR_ID '
			+@JoinLeft
			+' LEFT JOIN Chaine AS CH ON Ch.CHAI_CODE = CG.CHAI_CODE '

    SET @query=@query +' WHERE AF.AFFA_CLAU_PCTG = ''O'' AND AF.SOCI_CODE = @SociCode '
	SET @query=@query +' AND AF.AFFA_TERM_DATE IS NULL AND (CL.CLAU_DATE_TERM IS NULL OR CL.CLAU_DATE_TERM > LEFT(CONVERT(varchar,GETDATE(),103),10) ) '
					  +@queryFilter
					  +' GROUP BY CON.CONT_ID,CON.CONT_NOM,OE.OEUV_ID, AF.AFFA_ID, CM.CPTR_ID, CM.TYCT_CODE, CM.STCO_CODE, OE.OEUV_TITR,'
    SET @query=@query +' OE.OEUV_DATE_SORT, CO.CATE_OEUV_LIBE,TA.TALE_PSEU_PREN, TA.TALE_PSEU_NOM,'
    SET @query=@query +' ME.METI_LIBE, CM.CPTR_DATE_DERN_CMPT, AF.AFFA_DATE_FIN_DROI, CM.CPTR_APPE_DATE,CM.CPTR_APPE_DATE, CPTR_CUMU_ENTR, CMPT_COUT_FILM, CH.CHAI_LIBE,CPTR_CUMU_COUT '
	SET @query=@query +' ORDER BY CON.CONT_NOM, AF.AFFA_ID '
						
		  SET @ParmDefinition = N' @SociCode varchar(3),  @UserCode varchar(3),  @CategorieOeuvre varchar(50),  @TypeClause VARCHAR(50),  @DateSansDecompteDebut varchar(10),  @DateSansDecompteFin varchar(10),  @IntervalEntreeMin varchar(50),  @IntervalEntreeMax varchar(50),  @IntervalCout varchar(50),  @DateSortieDebut varchar(10),  @DateSortieFin varchar(10),  @RechercheModule varchar(50),  @RechercheDetail varchar(50),  @SouTypeCompteur varchar(50)'

		  print @query
		  EXECUTE sp_executesql @query,
			-- La déclaration des paramètres dynamiques
			@ParmDefinition, 
			-- Le passage des paramètres de la procédure stockére dans le sparamètres dynamiques
			@SociCode				= @SociCode				,
			@UserCode				= @UserCode				,
			@CategorieOeuvre		= @CategorieOeuvre		,
			@TypeClause				= @TypeClause			,
			@DateSansDecompteDebut	= @DateSansDecompteDebut,
			@DateSansDecompteFin	= @DateSansDecompteFin	,
			@IntervalEntreeMin		= @IntervalEntreeMin	,
			@IntervalEntreeMax		= @IntervalEntreeMax	,
			@IntervalCout			= @IntervalCout			,
			@DateSortieDebut		= @DateSortieDebut		,
			@DateSortieFin			= @DateSortieFin		,
			@RechercheModule		= @RechercheModule		,
			@RechercheDetail		= @RechercheDetail		,
			@SouTypeCompteur		= @SouTypeCompteur		

END