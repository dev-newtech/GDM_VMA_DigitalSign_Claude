-- =============================================
-- Author:		<Author,,AFA>
-- Create date: <Create ,,11/05/2017>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE PS_REPORT_LISTTALENT_NON_SIMPLIFIE

	@SociCode		varchar(3)	='',
	@UserCode		varchar(3)	='',
	@Specialite		varchar(50)	='',
	@Inclusexclus	varchar(50)	='',
	@Agent			varchar(50)	='',
	@DateDebut		varchar(10)	='',
	@DateFin		varchar(10)	='',
	@Statut			varchar(50)	='',
	@Sexe			char		='',
	@Presse			varchar(50)	='',
	@Comptable		varchar(50)	='',
	@NomTalent		varchar(50)	='',
	@PrenomTalent	varchar(50)	='',
	@Tri			varchar(50)	=''
AS
BEGIN
	-- La déclarationd des variables locaux
	-- pour ces variables (qui ne sont pas des paramatres) il faut les concaténer au niveau du SQL dynamique 
	DECLARE @query					NVARCHAR(4000)
	DECLARE @JoinLeft				VARCHAR(150)	=' '
	DECLARE @FilterNomPrenomTalent	VARCHAR(10)		=''
	DECLARE @FilterSpecialite		VARCHAR(100)	=' '
	DECLARE @FilterInclusexclus		VARCHAR(100)	=' '
	DECLARE @TriOption				VARCHAR(100)	=' '
	DECLARE @ParmDefinition			NVARCHAR(1000);

	-- preparation des criteres de filtres
	IF @NomTalent !=''
		BEGIN
		IF @PrenomTalent !='' 
			SET @FilterNomPrenomTalent = 'NOMPRENOM'
		ELSE 
			SET @FilterNomPrenomTalent = 'NOM'
		END


	If @Specialite <> '' 
		BEGIN
		If lower(@Specialite) = lower('Sans')
			SET @FilterSpecialite=' AND SPECIALITE_TALENT.SPEC_CODE is null '
		Else
			SET @FilterSpecialite=' AND SPECIALITE_TALENT.SPEC_CODE= @Specialite '
		END

	SET @FilterInclusexclus= 
		CASE lower(@Inclusexclus) 
			WHEN lower('Inclus') THEN ' AND SPECIALITE_TALENT.SPTA_LIST = ''O'' '
			WHEN lower('Exclus') THEN ' AND SPECIALITE_TALENT.SPTA_LIST = ''N'' '
			ELSE '  '
		END


	IF @Specialite !='' OR @Inclusexclus !='' 
		SET @JoinLeft = ' LEFT JOIN SPECIALITE_TALENT ON SPECIALITE_TALENT.TALE_ID=TALENT.TALE_ID AND SPECIALITE_TALENT.SOCI_CODE=TALENT.SOCI_CODE '

		-- Tri option (order by )
		SET @TriOption = 
		CASE lower(@Tri) 
			WHEN lower('TALENT')	THEN ' ORDER BY TALE_PSEU_NOM '
			WHEN lower('AGENT')		THEN ' ORDER BY TALENT.AGEN_CODE,TALE_PSEU_NOM '
			WHEN lower('DATE_NAIS')	THEN ' ORDER BY TALE_DATE_NAIS,TALE_PSEU_NOM '
			ELSE '  '
		END 

	SET @query= N' SELECT TALENT.CIVI_CODE, TALE_PSEU_PREN, TALE_PSEU_NOM, TALENT.TALE_ID, TALENT.ASSI_CODE, PRES_CODE, COMP_CODE, 
					STAT_TALE_CODE, TALE_RESI_FRAN,LEFT(CONVERT(varchar,TALE_DATE_NAIS,103),10) AS TALE_DATE_NAIS,TALE_TRAN_WEB,TALENT.AGEN_CODE,TALE_AGEN_REFE_PCT,TALENT.TALE_AGEN_AUT1,
					TALE_AGEN_PCT1,TALENT.TALE_AGEN_AUT2,TALE_AGEN_PCT2
			FROM  TALENT LEFT JOIN CIVILITE ON CIVILITE.CIVI_CODE=TALENT.CIVI_CODE '
			+@JoinLeft+
			' WHERE TALENT.SOCI_CODE = @SociCode
			AND ('''+@FilterNomPrenomTalent+'''='''' 
				OR [dbo].[FN_ElimineAccentSQL](TALE_PSEU_NOM) = [dbo].[FN_ElimineAccentSQL](@NomTalent))
			AND (lower('''+@FilterNomPrenomTalent+''') != lower(''NOMPRENOM'') 
				OR [dbo].[FN_ElimineAccentSQL](TALE_PSEU_PREN) = [dbo].[FN_ElimineAccentSQL](@PrenomTalent))
			AND (IsNull(@Agent, '''') = '''' OR (TALENT.AGEN_CODE=@Agent
										OR TALENT.TALE_AGEN_AUT1 = @Agent
										OR TALENT.TALE_AGEN_AUT2 = @Agent))
			AND (IsNull(@DateDebut, '''') = '''' OR (LEFT(CONVERT(varchar,TALE_DATE_NAIS,103),10)>=@DateDebut))
			AND (IsNull(@DateFin, '''') = '''' OR (LEFT(CONVERT(varchar,TALE_DATE_NAIS,103),10)<=@DateFin))
			AND (IsNull(@Statut, '''') = '''' OR (STAT_TALE_CODE=@Statut))
			AND (IsNull(@Sexe, '''') = '''' OR (CIVI_SEXE=@Sexe)) '+@FilterSpecialite 
			+' AND (IsNull(@Presse, '''') = '''' OR (PRES_CODE=@Presse))
			AND (IsNull(@Comptable, '''') = '''' OR (COMP_CODE=@Comptable)) '
			+@FilterInclusexclus
			+' GROUP BY TALENT.CIVI_CODE, TALE_PSEU_PREN, TALE_PSEU_NOM, TALENT.TALE_ID, TALENT.ASSI_CODE, PRES_CODE, COMP_CODE, 
					STAT_TALE_CODE, TALE_RESI_FRAN,TALE_DATE_NAIS,TALE_TRAN_WEB,TALENT.AGEN_CODE,TALE_AGEN_REFE_PCT,TALENT.TALE_AGEN_AUT1,
					TALE_AGEN_PCT1,TALENT.TALE_AGEN_AUT2,TALE_AGEN_PCT2 '
			+@TriOption

	SET @ParmDefinition = N' @SociCode varchar(3), @UserCode varchar(3), @Specialite  varchar(50),  @Inclusexclus varchar(50),  @Agent   varchar(50),  @DateDebut  varchar(10),  @DateFin  varchar(10),  @Statut   varchar(50),  @Sexe   char,  @Presse   varchar(50),  @Comptable  varchar(50),  @NomTalent  varchar(50),  @PrenomTalent varchar(50), @Tri varchar(50)'
	
	--print @query

	EXECUTE sp_executesql @query,
	-- La déclaration des paramètres dynamiques
    @ParmDefinition, 
	-- Le passage des paramètres de la procédure stockére dans le sparamètres dynamiques
	@SociCode				= @SociCode				,
	@UserCode				= @UserCode				,
	@Specialite				= @Specialite			,
	@Inclusexclus			= @Inclusexclus			,
	@Agent					= @Agent				,
	@DateDebut				= @DateDebut			,
	@DateFin				= @DateFin				,
	@Statut					= @Statut				,
	@Sexe					= @Sexe					,
	@Presse					= @Presse				,
	@Comptable				= @Comptable			,
	@NomTalent				= @NomTalent			,
	@PrenomTalent			= @PrenomTalent			,
	@Tri					=@Tri		

END