CREATE PROCEDURE PS_REPORT_LIST_MANDAT_AVEC
	-- Add the parameters for the stored procedure here
	@SociCode varchar(3)='001',
	@MetiCode varchar(50)='',
	@TypeMand varchar(50)='',
	@AgentCode varchar(50)='',
	@StatCode varchar (50)='',
	@Tri varchar(50)='METIER',
	@TriDirection varchar(50)='ASC'
AS
BEGIN
declare @szSQL  nvarchar(4000)
declare @szOrder varchar(250)


DECLARE @ParmDefinition nvarchar(500);
 SET @szSQL='SELECT 
 TALE_PSEU_NOM + '' '' + TALE_PSEU_PREN    AS TALENT_NOM, 
 AGEN_CODE,
 MANDAT.METI_CODE , 
 MANDAT.TYMA_CODE , 
 MANDAT.MAND_DATE_DEBU , 
 MANDAT.MAND_DURE_INIT , 
 MANDAT.MAND_PREA_1 , 
 MANDAT.MAND_DURE_TACI , 
 MANDAT.MAND_PREA_2 , 
 MANDAT.MAND_DATE_FIN , 
 MANDAT.MAND_DATE_RESI , 
 MANDAT.MAND_RELA_SIGN , 
 TALE_REPR , 
 MAND_TACI_RECO,
 STAT_TALE_LIBE 
 FROM MANDAT 
 LEFT JOIN TALENT 
 ON MANDAT.TALE_ID=TALENT.TALE_ID 
 AND MANDAT.SOCI_CODE = TALENT.SOCI_CODE 
 LEFT JOIN STATUT_TALENT 
 ON STATUT_TALENT.STAT_TALE_CODE=TALENT.STAT_TALE_CODE
 WHERE TALENT.SOCI_CODE=@SociCode  
 AND MANDAT.TYMA_CODE <> ''SIG'' 
 AND (@MetiCode ='''' OR LOWER(METI_CODE             )=LOWER(@MetiCode))
 AND (@TypeMand ='''' OR LOWER(TYMA_CODE             )=LOWER(@TypeMand))
 AND (@AgentCode='''' OR LOWER(AGEN_CODE             )=LOWER(@AgentCode))
 AND (@StatCode=''''  OR LOWER(TALENT.STAT_TALE_CODE )=LOWER(@StatCode)) '

  If @Tri = 'METIER'
	   BEGIN
			SET @szOrder = ' ORDER BY METI_CODE  ' + @TriDirection + ', TALE_PSEU_NOM ASC '
		END
	   If @Tri = 'TALENT'
	   BEGIN
			SET @szOrder =  ' ORDER BY TALE_PSEU_NOM ' + @TriDirection + ', METI_CODE ASC'
	   END
	   If @Tri = 'MANDAT'
	   BEGIN
			SET @szOrder = ' ORDER BY TYMA_CODE ' + @TriDirection + ', TALE_PSEU_NOM ASC'
	   END
	   If @Tri = 'STAT'
	   BEGIN
			SET @szOrder = ' ORDER BY STAT_TALE_LIBE ' + @TriDirection + ', TALE_PSEU_NOM ASC'
	   END
	   If @Tri = 'AGENT'
	   BEGIN
			SET @szOrder = ' ORDER BY AGEN_CODE ' + @TriDirection + ', TALE_PSEU_NOM ASC'
	   END
		SET @szSQL = @szSQL + @szOrder;


		print @szSQL

SET @ParmDefinition = N'@SociCode varchar(3), @AgentCode varchar(5), @MetiCode varchar(5),@TypeMand varchar(5),	@StatCode varchar(5), 	@Tri varchar(25), 	@TriDirection varchar(5) '

EXECUTE sp_executesql 
   -- L'ordre SQL final
    @szSQL,
	-- La déclarationd e sparamètres dynamiques
    @ParmDefinition ,

		-- Add the parameters for the stored procedure here
	@SociCode  = @SociCode  ,
	@AgentCode  = @AgentCode ,
	@MetiCode=@MetiCode,
	@TypeMand=@TypeMand,
	@StatCode  = @StatCode ,
	@Tri  = @Tri ,
	@TriDirection  = @TriDirection 

 END