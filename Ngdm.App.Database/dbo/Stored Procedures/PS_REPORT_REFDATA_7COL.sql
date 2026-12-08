CREATE PROCEDURE PS_REPORT_REFDATA_7COL
@TableName varchar(50),
@SociCode varchar(3),
@UserCode varchar(3)=''
AS
BEGIN

IF lower(@TableName) = lower('TVA_Talent')
BEGIN
	SELECT TTVA_CODE						AS REFDATA_ID, 
	TTVA_LIBE								AS REFDATA_LIBELLE,
	TTVA_TAUX								AS REFDATA_DATA_1,
	TTVA_CODE_TRAN							AS REFDATA_DATA_2,
	TTVA_DATE_TRAN							AS REFDATA_DATA_3,
	TTVA_SUPP								AS REFDATA_DATA_4,
	convert(varchar,  TTVA_SUPP_EFFE, 103 )	AS REFDATA_DATA_5,
	'Code'									AS Column1Header,
	'Libellé'								AS Column2Header,
	'Taux'									AS Column3Header,
	'Code transfert'						AS Column4Header,
	'Effet trans'							AS Column5Header,
	'Supp'									AS Column6Header,
	'Date d''effet'							AS Column7Header
	FROM TVA_Talent
	ORDER BY 2
END

END