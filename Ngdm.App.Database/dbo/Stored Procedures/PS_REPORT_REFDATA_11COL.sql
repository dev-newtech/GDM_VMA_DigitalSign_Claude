CREATE PROCEDURE PS_REPORT_REFDATA_11COL
@TableName varchar(50),
@SociCode varchar(3),
@UserCode varchar(3)=''

AS
BEGIN

IF lower(@TableName) = lower('TVA')
BEGIN
	SELECT TVA_CODE AS REFDATA_ID, 
	TVA_LIBE AS REFDATA_LIBELLE,
	TVA_TAUX AS REFDATA_DATA_1,
	LOCA_FISC_CODE AS REFDATA_DATA_2,
	TVA_COMP_VENT AS REFDATA_DATA_3,
	TVA_COMP_TVA_COLL AS REFDATA_DATA_4,
	TVA_COMP_TVA_PAYE AS REFDATA_DATA_5,
	TVA_CODE_TRAN AS REFDATA_DATA_6,
	TVA_DATE_TRAN AS REFDATA_DATA_7,
	TVA_SUPP AS REFDATA_DATA_8,
	TVA_SUPP_EFFE AS REFDATA_DATA_9,
	'Code'		        AS Column1Header,
	'Libellé'	        AS Column2Header,
	'Taux'		        AS Column3Header,
	'Local. Fisc.'		AS Column4Header,
	'Vente'	            AS Column5Header,
	'TVA Coll'			AS Column6Header,
	'TVA à Payer'		AS Column7Header,
	'Code Trans.'		AS Column8Header,
	'Effet Trans.'		AS Column9Header,
	'Supp'	            AS Column10Header,
	'Date d''effet'	    AS Column11Header
	FROM TVA
	WHERE SOCI_CODE =@SociCode

	ORDER BY 2
END

END