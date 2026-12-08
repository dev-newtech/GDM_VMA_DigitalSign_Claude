
CREATE PROCEDURE PS_REPORT_AFFA_TERM_NON_VALIDE
	-- ADD THE PARAMETERS FOR THE STORED PROCEDURE HERE

@SociCode			              varchar(3)='001',
@UserCode			              varchar(3)='',
@DateDebut			              varchar(10)='',
@DateFin  		                  varchar(10)='',
@SansAucuneEcheance               bit=0,
@SansEcheanceDepuis               bit=0,
@SansSaisieOperateurDepuis        bit=0,
@DateSansEcheanceDepuis           varchar(10)='',
@DateSansSaisieOperateurDepuis    varchar(10)='',
@TalentDCDToutesAffaires          bit=0,
@TalentDCDSansEcheances           bit=0,
@TalentDCDEcheanceNonFacturees    bit=0,
@Tri                              varchar(10)=''
AS

BEGIN
DECLARE @szSQL					NVARCHAR(4000);
DECLARE @ParmDefinition			NVARCHAR(2000);
DECLARE @szOrder                NVARCHAR(2000);
SET @szOrder =' ORDER BY AFFAIRE.AFFA_ID'
SET @szSQL=N'SELECT  
                   AFFAIRE.AFFA_ID, 
			       AFFA_LIBE, 
			       AFFA_CONT_NOM, 
			       OEUV_ID, 
			       AFFA_TALE_NOM, 
			       AFFAIRE.COMP_CODE,
			       AFFA_AGIN_COUR_COD1, 
			       AFFA_DATE_VALI, 
			       AGEN_NOM, 
			       AGEN_PREN, 
			       COMP_LIBE 
			   FROM AFFAIRE 
			   LEFT JOIN 
     		   AGENT ON AGEN_CODE = AFFA_AGIN_COUR_COD1 
			   AND AGENT.SOCI_CODE = AFFAIRE.SOCI_CODE 
			   LEFT JOIN 
			   CONTACT_COMPTA ON CONTACT_COMPTA.COMP_CODE = AFFAIRE.COMP_CODE 
			   AND CONTACT_COMPTA.SOCI_CODE = AFFAIRE.SOCI_CODE'

IF @TalentDCDEcheanceNonFacturees=1 Or @TalentDCDSansEcheances=1 Or @TalentDCDToutesAffaires=1
SET   @szSQL = @szSQL +' LEFT JOIN TALENT ON TALENT.TALE_ID = AFFAIRE.TALE_ID AND TALENT.SOCI_CODE = AFFAIRE.SOCI_CODE '

SET   @szSQL = @szSQL + ' WHERE AFFAIRE.SOCI_CODE = @SociCode AND AFFA_VALI = ''O'' AND (AFFA_TYPE_CLOT IS NULL OR AFFA_TYPE_CLOT ='''')'

IF @DateDebut <> '' And @DateFin <> ''   
SET   @szSQL = @szSQL +' AND AFFA_DATE_CREA >=  CONVERT(datetime, @DateDebut,103) AND AFFA_DATE_CREA <= CONVERT(datetime, @DateFin,103)' 

IF @SansAucuneEcheance=1
SET   @szSQL = @szSQL +' AND AFFAIRE.AFFA_ID NOT IN (SELECT ECHEANCE.AFFA_ID FROM ECHEANCE) '

IF @SansEcheanceDepuis=1                                                                                                 
SET   @szSQL = @szSQL +' AND (AFFAIRE.AFFA_ID IN (SELECT ECHEANCE.AFFA_ID FROM ECHEANCE WHERE ECHE_DATE_CREA <= CONVERT(datetime, @DateSansEcheanceDepuis,103)) OR AFFAIRE.AFFA_ID NOT IN (SELECT ECHEANCE.AFFA_ID FROM ECHEANCE)) '

IF @SansSaisieOperateurDepuis=1                                                                                               
SET   @szSQL = @szSQL +' AND AFFAIRE.AFFA_ID IN (SELECT AFFAIRE.AFFA_ID FROM AFFAIRE WHERE AFFA_DATE_MODI <= CONVERT(datetime, @DateSansSaisieOperateurDepuis,103))'
 
IF @TalentDCDToutesAffaires=1
SET   @szSQL = @szSQL +' AND TALE_DCD = ''O'''

IF @TalentDCDSansEcheances=1
SET   @szSQL = @szSQL +' AND TALE_DCD = ''O'' AND ((SELECT COUNT(ECHE_ID) FROM ECHEANCE WHERE ECHEANCE.SOCI_CODE = @SociCode AND AFFA_ID = AFFAIRE.AFFA_ID) = 0)'

IF @TalentDCDEcheanceNonFacturees=1
BEGIN 
SET   @szSQL = @szSQL +'  AND TALE_DCD = ''O'''
     
SET   @szSQL = @szSQL +'AND ( (SELECT COUNT(ECHE_ID) FROM ECHEANCE WHERE ECHEANCE.SOCI_CODE = @SociCode
                             AND ((ECHEANCE.ECHE_FACO_STAT NOT IN (''FAC'')) 
							 OR (ECHEANCE.ECHE_FARE_STAT NOT IN (''FAC'' , ''AE''))) 
                             AND AFFA_ID = AFFAIRE.AFFA_ID) > 0) '
END 
IF @Tri='MAJAGENT' 
SET @szOrder = ' ORDER BY AFFA_AGIN_COUR_COD1,AFFAIRE.AFFA_ID'
IF @Tri='MAJCOMP' 
SET @szOrder = ' ORDER BY COMP_CODE,AFFAIRE.AFFA_ID'
IF @Tri='MAJTALE' 
SET @szOrder = ' ORDER BY AFFA_TALE_NOM,AFFAIRE.AFFA_ID'
SET @szSQL = @szSQL + @szOrder      
 SET @ParmDefinition = N'@SociCode varchar(3),@UserCode varchar(3),@DateDebut varchar(10),@DateFin varchar(10),@SansAucuneEcheance bit,@SansEcheanceDepuis bit,@SansSaisieOperateurDepuis bit,@DateSansEcheanceDepuis varchar(10),@DateSansSaisieOperateurDepuis varchar(10),@TalentDCDToutesAffaires bit,@TalentDCDSansEcheances bit,@TalentDCDEcheanceNonFacturees bit,@Tri varchar(10)'    

 print @szSQL


EXECUTE sp_executesql @szSQL,
	-- La déclaration des paramètres dynamiques
    @ParmDefinition, 
	-- Le passage des paramètres de la procédure stockére dans le sparamètres dynamiques
	@SociCode                          =    @SociCode,
	@UserCode	                       =    @UserCode,
	@DateDebut	                       =    @DateDebut,
	@DateFin  	                       =    @DateFin,
	@SansAucuneEcheance                =    @SansAucuneEcheance,
	@SansEcheanceDepuis                =    @SansEcheanceDepuis,
	@SansSaisieOperateurDepuis         =    @SansSaisieOperateurDepuis,
	@DateSansEcheanceDepuis            =    @DateSansEcheanceDepuis,
	@DateSansSaisieOperateurDepuis     =    @DateSansSaisieOperateurDepuis,
	@TalentDCDToutesAffaires           =    @TalentDCDToutesAffaires,  
	@TalentDCDSansEcheances            =    @TalentDCDSansEcheances,  
	@TalentDCDEcheanceNonFacturees     =    @TalentDCDEcheanceNonFacturees,
	@Tri                               =    @Tri
	END