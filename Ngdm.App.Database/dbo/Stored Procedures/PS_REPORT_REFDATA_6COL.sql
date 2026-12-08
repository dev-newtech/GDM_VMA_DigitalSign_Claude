CREATE PROCEDURE PS_REPORT_REFDATA_6COL
	@TableName varchar(50),
	@SociCode varchar(3),
	@UserCode varchar(3)=''
AS
BEGIN
	
IF lower(@TableName) = lower('Activite')
BEGIN
SELECT 
		ACTI_CODE								AS REFDATA_ID,
		ACTI_LIBE								AS REFDATA_LIBELLE,
		METI_CODE								AS REFDATA_DATA_1, 
		ACTI_WEB								AS REFDATA_DATA_2, 
		ACTI_SUPP								AS REFDATA_DATA_3,
		convert(varchar,  ACTI_SUPP_EFFE, 103 )	AS REFDATA_DATA_4,
		'Code'									AS Column1Header,
		'Libellé'								AS Column2Header,
		'Métier'								AS Column3Header,
		'Web'									AS Column4Header,
		'Supp'									AS Column5Header,
		'Date d''effet'							AS Column6Header
	FROM 
		Activite
	order by 2
END

IF lower(@TableName) = lower('Rubrique')
BEGIN
SELECT 
		rubrique.RUBR_CODE						AS REFDATA_ID,
		classe.CLAS_LIBE						AS REFDATA_LIBELLE,
		type_remuneration.TYPE_REMU_LIBE		AS REFDATA_DATA_1, 
		rubrique.RUBR_LIBE						AS REFDATA_DATA_2, 
		rubrique.RUBR_SENS						AS REFDATA_DATA_3,
		rubrique.RUBR_PRIS_CPTE					AS REFDATA_DATA_4,
		'Code rubrique'							AS Column1Header,
		'Classe'								AS Column2Header,
		'Type rénumération'						AS Column3Header,
		'Rubrique'								AS Column4Header,
		'Sens rubrique'							AS Column5Header,
		'Prise en compte dans le brute payé'	AS Column6Header
	FROM 
		Rubrique rubrique,
		Classe classe,
		Type_remuneration type_remuneration
	WHERE 
		rubrique.CLAS_CODE=classe.CLAS_CODE
		AND type_remuneration.TYPE_REMU_CODE=rubrique.TYPE_REMU_CODE
	order by 2,3,1
END

IF lower(@TableName) = lower('Type_remuneration')
BEGIN
SELECT 
		TYPE_REMU_CODE									AS REFDATA_ID,
		TYPE_REMU_LIBE									AS REFDATA_LIBELLE,
		MODL_CODE										AS REFDATA_DATA_1, 
		TTVA_CODE										AS REFDATA_DATA_2, 
		TYPE_REMU_SUPP									AS REFDATA_DATA_3,
		convert(varchar,  TYPE_REMU_SUPP_EFFE, 103 )	AS REFDATA_DATA_4,
		'Code'											AS Column1Header,
		'Libellé Métier'								AS Column2Header,
		'Modèle'										AS Column3Header,
		'Code TVA'										AS Column4Header,
		'Supp'									AS Column5Header,
		'Date d''effet'									AS Column6Header
	FROM 
		Type_remuneration
	order by 2
END

END