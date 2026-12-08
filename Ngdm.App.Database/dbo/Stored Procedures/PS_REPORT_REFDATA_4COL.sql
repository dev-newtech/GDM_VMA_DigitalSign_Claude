CREATE PROCEDURE PS_REPORT_REFDATA_4COL
@TableName varchar(50),
@SociCode varchar(3),
@UserCode varchar(3)=''
AS
BEGIN
--------------------------------------------------------------------------------------------------
IF lower(@TableName) = lower('Assistante')
BEGIN

	SELECT 
	 ASSI_CODE						AS REFDATA_ID,
	 ASSI_LIBE						AS REFDATA_LIBELLE,
	 ASSI_SUPP						AS REFDATA_DATA_1,
	 ASSI_SUPP_EFFE					AS REFDATA_DATA_2,
	 'Code'							AS Column1Header,
	 'Libellé'						AS Column2Header,
	 'Supp'							AS Column3Header,
	 'Date d''effet' AS Column4Header
	FROM Assistante
	WHERE SOCI_CODE=@SociCode
	ORDER BY 2
	
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------	------------------------------------------------
IF  lower(@TableName) = lower('CHARGES_SOCIALES')
BEGIN
	SELECT CHAR_SOCI_CODE AS REFDATA_ID, 
	CHAR_SOCI_LIBE AS REFDATA_LIBELLE,
	CHAR_SOCI_TAUX*100 AS REFDATA_DATA_1,
	CHAR_SOCI_POUR_BRUT*100 AS REFDATA_DATA_2,
	 'Code'							AS Column1Header,
	 'Libellé'						AS Column2Header,
	 'Taux'							AS Column3Header,
	 '% Brut'                AS Column4Header

	FROM CHARGES_SOCIALES
	ORDER BY 2
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------
IF lower(@TableName) = lower('Contact_compta')
BEGIN
	SELECT COMP_CODE AS REFDATA_ID, 
	COMP_LIBE AS REFDATA_LIBELLE,
	COMP_SUPP AS REFDATA_DATA_1,
	COMP_SUPP_EFFE AS REFDATA_DATA_2,
	 'Code'							AS Column1Header,
	 'Libellé'						AS Column2Header,
	 'Supp'							AS Column3Header,
	 'Date d''effet' AS Column4Header

	FROM Contact_compta
	WHERE SOCI_CODE=@SociCode
	ORDER BY 2
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------
IF lower(@TableName) = lower('Contact_juridique')
BEGIN
	SELECT JURI_CODE AS REFDATA_ID, 
	JURI_LIBE AS REFDATA_LIBELLE,
	JURI_SUPP AS REFDATA_DATA_1,
	JURI_SUPP_EFFE AS REFDATA_DATA_2,
	 'Code'							AS Column1Header,
	 'Libellé'						AS Column2Header,
	 'Supp'							AS Column3Header,
	 'Date d''effet' AS Column4Header

	FROM Contact_juridique
	WHERE SOCI_CODE=@SociCode
	ORDER BY 2
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------
IF lower(@TableName) = lower('Distributeur')
BEGIN
	SELECT DIST_CODE AS REFDATA_ID, 
	DIST_LIBE AS REFDATA_LIBELLE,
	DIST_SUPP AS REFDATA_DATA_1,
	DIST_SUPP_EFFE AS REFDATA_DATA_2,
	 'Code'							AS Column1Header,
	 'Libellé'						AS Column2Header,
	 'Supp'							AS Column3Header,
	 'Date d''effet' AS Column4Header

	FROM Distributeur
	ORDER BY 2
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------
IF lower(@TableName) = lower('Metier')
BEGIN
	SELECT METI_CODE AS REFDATA_ID, 
	METI_LIBE AS REFDATA_LIBELLE,
	METI_SUPP AS REFDATA_DATA_1,
	METI_SUPP_EFFE AS REFDATA_DATA_2,
	 'Code'							AS Column1Header,
	 'Libellé'						AS Column2Header,
	 'Supp'							AS Column3Header,
	 'Date d''effet' AS Column4Header

	FROM Metier
	ORDER BY 2
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------
IF lower(@TableName) = lower('Contact_presse')
BEGIN
	SELECT PRES_CODE AS REFDATA_ID, 
	PRES_LIBE AS REFDATA_LIBELLE,
	PRES_SUPP AS REFDATA_DATA_1,
	PRES_SUPP_EFFE AS REFDATA_DATA_2,
	 'Code'							AS Column1Header,
	 'Libellé'						AS Column2Header,
	 'Supp'							AS Column3Header,
	 'Date d''effet' AS Column4Header

	FROM Contact_presse
	WHERE SOCI_CODE=@SociCode
	ORDER BY 2
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------
IF lower(@TableName) = lower('Remuneration_Metier')
BEGIN
	SELECT Remuneration_Metier.METI_CODE AS REFDATA_ID, 
     Metier.METI_LIBE AS REFDATA_LIBELLE,
	Remuneration_Metier.TYPE_REMU_CODE AS REFDATA_DATA_1,
	Type_remuneration.TYPE_REMU_LIBE AS REFDATA_DATA_2,
	 'Code Métier'							AS Column1Header,
	 'Libellé Métier'						AS Column2Header,
	 'Code rému.'							AS Column3Header,
	 'Libellé rémunération' AS Column4Header
	FROM Remuneration_Metier,Metier,Type_remuneration
	WHERE Remuneration_Metier.METI_CODE=Metier.METI_CODE AND Type_remuneration.TYPE_REMU_CODE=Remuneration_Metier.TYPE_REMU_CODE
	ORDER BY 2
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------
IF lower(@TableName) = lower('Repertoire')
BEGIN
	SELECT Repertoire.REPE_CODE AS REFDATA_ID, 
	Repertoire.REPE_LIBE AS REFDATA_LIBELLE,
	Repertoire.REPE_SYST AS REFDATA_DATA_1,
	Societe.SOCI_LIBE + ' ('+Repertoire.SOCI_CODE+')' AS REFDATA_DATA_2,
	 'Code répertoire'							AS Column1Header,
	 'Libellé répertoire'						AS Column2Header,
	 'Répetoire Système'							AS Column3Header,
	 'Société (code)' AS Column4Header

	FROM Repertoire,Societe
	WHERE Repertoire.SOCI_CODE=@SociCode AND 
	Repertoire.SOCI_CODE=Societe.SOCI_CODE
	ORDER BY 2
END
--------------------------------------------------------------------------------------------------
--------------------------------------------------------------------------------------------------
END