CREATE PROCEDURE PS_REPORT_MANDAT_SANS
	-- Add the parameters for the stored procedure here
	@SociCode varchar(3)='001',
	@AgentCode varchar(50) = '',
	@StatCode varchar(50) = '',
	@Tri varchar(50) = '',
	@TriDirection varchar(50)='ASC'

AS
BEGIN

declare @szSQL  nvarchar(4000)
declare @szOrder varchar(250)
declare @choixDate varchar(250)

DECLARE @ParmDefinition nvarchar(500);


SET @szSQL = 'SELECT 
  TALENT.CIVI_CODE,
  TALE_PSEU_PREN,
  TALE_PSEU_NOM,
  TALENT.TALE_ID,
  TALENT.AGEN_CODE, 
  TALENT.ASSI_CODE, 
  PRES_CODE, 
  COMP_CODE,  
  STAT_TALE_CODE, 
  TALE_RESI_FRAN,
  TALE_DATE_NAIS,
  AGENT.CIVI_CODE,
  AGEN_PREN,
  AGEN_NOM,
  TALE_TRAN_WEB ,
  TALENT.TALE_AGEN_REFE_PCT
  FROM  TALENT  
  left JOIN MANDAT 
  ON MANDAT.TALE_ID=talent.TALE_ID 
  and MANDAT.soci_code=talent.soci_code 
  LEFT JOIN CIVILITE 
  ON CIVILITE.CIVI_CODE=TALENT.CIVI_CODE  
  LEFT JOIN AGENT 
  ON AGENT.AGEN_CODE=TALENT.AGEN_CODE 
  AND AGENT.SOCI_CODE=TALENT.SOCI_CODE  
  WHERE 
  
  TALENT.SOCI_CODE = @SociCode 
  AND mand_id Is Null
  AND (LOWER(@AgentCode)='''' OR LOWER(TALENT.AGEN_CODE)=LOWER(@AgentCode))
  AND (LOWER(@StatCode)=''''  OR  LOWER(TALENT.STAT_TALE_CODE) =LOWER(@StatCode))'
  
   SET @szOrder = '';

	   If @Tri = 'TALENT'
	   BEGIN
			SET @szOrder = @szOrder + ' ORDER BY TALE_PSEU_NOM ' + @TriDirection + ', TALE_PSEU_PREN '+@TriDirection +''
	   END
	   If @Tri = 'STAT'
	   BEGIN
			SET @szOrder = @szOrder + ' ORDER BY STAT_TALE_CODE ' + @TriDirection + ', TALE_PSEU_NOM '+@TriDirection +', TALE_PSEU_PREN '+@TriDirection +''
	   END
	   If @Tri = 'AGENT'
	   BEGIN
			SET @szOrder = @szOrder + ' ORDER BY TALENT.AGEN_CODE  ' + @TriDirection + ', TALE_PSEU_NOM '+@TriDirection +', TALE_PSEU_PREN '+@TriDirection +''
	   END
		SET @szSQL = @szSQL + @szOrder;


		print @szSQL

SET @ParmDefinition = N'@SociCode varchar(3), 	@AgentCode varchar(5),	@StatCode varchar(5), 	@Tri varchar(25), 	@TriDirection varchar(25) '

EXECUTE sp_executesql 
   -- L'ordre SQL final
    @szSQL,
	-- La déclarationd e sparamètres dynamiques
    @ParmDefinition ,

		-- Add the parameters for the stored procedure here
	@SociCode  = @SociCode  ,
	@AgentCode  = @AgentCode ,
	@StatCode  = @StatCode ,
	@Tri  = @Tri ,
	@TriDirection  = @TriDirection 

END