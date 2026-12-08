CREATE PROCEDURE PS_REPORT_REFDATA_8COL
@TableName varchar(50),
@SociCode varchar(3),
@UserCode varchar(3)=''
AS
BEGIN

IF lower(@TableName) = lower('Categorie_Oeuvre')
BEGIN
	SELECT CATE_OEUV_CODE AS REFDATA_ID, 
	CATE_OEUV_LIBE AS REFDATA_LIBELLE,
	SEAC_CODE AS REFDATA_DATA_1,
	CATE_OEUV_WEB AS REFDATA_DATA_2,
	CATE_OEUV_GEST AS REFDATA_DATA_3,
	CATE_OEUV_TYPE AS REFDATA_DATA_4,
	CATE_OEUV_SUPP AS REFDATA_DATA_5,
	CATE_OEUV_SUPP_EFFE AS REFDATA_DATA_6,
	'Code'							AS Column1Header,
	'Libellé'						AS Column2Header,
	 'Sect Act'							AS Column3Header,
	 'Web/Rg'                AS Column4Header,
	 'Gestion'							AS Column5Header,
	 'Type'						AS Column6Header,
	 'Supp'							AS Column7Header,
	 'Date d''effet'                AS Column8Header
	FROM Categorie_Oeuvre

	ORDER BY 2
END

END