CREATE PROCEDURE PS_REPORT_REFDATA_5COL
@TableName varchar(50),
@SociCode varchar(3),
@UserCode varchar(3)='',
@STI_BQ varchar(3)
AS
BEGIN

IF lower(@TableName) = lower('Civilite')
BEGIN
SELECT 
			CIVI_CODE								AS REFDATA_ID, 
			CIVI_LIBE								AS REFDATA_LIBELLE, 
			CIVI_SEXE								AS REFDATA_DATA_1,
			CIVI_SUPP								AS REFDATA_DATA_2, 
			convert(varchar,  CIVI_SUPP_EFFE, 103 )	AS REFDATA_DATA_3,
			'Code'									AS Column1Header,
			'Libellé'								AS Column2Header,
			'Sexe'									AS Column3Header,
			'Supp'									AS Column4Header,
			'Date d''effet'							AS Column5Header
	FROM 
		Civilite
	ORDER BY 2
END

IF lower(@TableName) = lower('Chaine')
BEGIN
SELECT 
		CHAI_CODE								AS REFDATA_ID, 
		CHAI_LIBE								AS REFDATA_LIBELLE, 
		CHAI_HERT								AS REFDATA_DATA_1, 
		CHAI_SUPP								AS REFDATA_DATA_2, 
		convert(varchar,  CHAI_SUPP_EFFE, 103 )	AS REFDATA_DATA_3,
		'Code'									AS Column1Header,
		'Libellé'								AS Column2Header,
		'Hertz.'								AS Column3Header,
		'Supp'									AS Column4Header,
		'Date d''effet'							AS Column5Header
	FROM 
		Chaine
	ORDER BY 2
END

-- Liste des comptes 
IF lower(@TableName) = lower('Compte_utilisable_compte')
BEGIN
SELECT 
		COUT_GENE			AS REFDATA_ID, 
		COUT_LIBE			AS REFDATA_LIBELLE, 
		COUT_SIGL_MOTC		AS REFDATA_DATA_1, 
		TYCO_CODE			AS REFDATA_DATA_2, 
		COUT_SUPP			AS REFDATA_DATA_3,
		'N° compte'			AS Column1Header,
		'Libellé'			AS Column2Header,
		'Sigle / Mot clé'	AS Column3Header,
		'Type Cpte'			AS Column4Header,
		'Supp'				AS Column5Header
	FROM 
		Compte_utilisable
	WHERE 
		SOCI_CODE=@SociCode
	ORDER BY 1
END

-- Liste des banques
IF lower(@TableName) = lower('Compte_utilisable_banque') 
BEGIN
SELECT 
	compte_utilisable.COUT_GENE						AS REFDATA_ID,
	compte_utilisable.COUT_BANC_NOM					AS REFDATA_LIBELLE,
	(journal.JNAL_CODE + ' / ' + journal.JNAL_LIBE)	AS REFDATA_DATA_1,
	compte_utilisable.COUT_BANC_RIB					AS REFDATA_DATA_2,
	compte_utilisable.COUT_BANC_ADR1 + char(10) 
	+ compte_utilisable.COUT_BANC_CP + '  ' 
	+ compte_utilisable.COUT_BANC_VILL				AS REFDATA_DATA_3,
	'N° compte'										AS Column1Header,
	'Nom de la banque'								AS Column2Header,
	'Journal code / libellé'						AS Column3Header,
	'RIB'											AS Column4Header,
	'Adresse'										AS Column5Header

FROM 
	COMPTE_UTILISABLE AS compte_utilisable 
	LEFT JOIN JOURNAL AS journal 
	ON journal.JNAL_CPTE_BANQ = compte_utilisable.COUT_GENE 
WHERE
	compte_utilisable.SOCI_CODE=@SociCode 
	AND compte_utilisable.TYCO_CODE=@STI_BQ
END


IF lower(@TableName) = lower('Journal')
BEGIN
SELECT 
		JNAL_CODE			AS REFDATA_ID,
		JNAL_LIBE			AS REFDATA_LIBELLE,
		TYJO_CODE			AS REFDATA_DATA_1, 
		JNAL_CPTE_BANQ		AS REFDATA_DATA_2, 
		JNAL_SUPP			AS REFDATA_DATA_3,
		'Code'				AS Column1Header,
		'Libellé'			AS Column2Header,
		'Type journal'		AS Column3Header,
		'Compte de banque'	AS Column4Header,
		'Supp'				AS Column5Header
	FROM 
		Journal 
	WHERE 
		SOCI_CODE=@SociCode
END

IF lower(@TableName) = lower('Localisation_fiscale')
BEGIN
SELECT 
		loc_fisc.LOCA_FISC_CODE									AS REFDATA_ID,
		loc_fisc.LOCA_FISC_LIBE									AS REFDATA_LIBELLE,
		tva_def.TVA_CODE										AS REFDATA_DATA_1, 
		loc_fisc.LOCA_FISC_SUPP									AS REFDATA_DATA_2, 
		convert(varchar,  loc_fisc.LOCA_FISC_SUPP_EFFE, 103 )	AS REFDATA_DATA_3,
		'Code'													AS Column1Header,
		'Libellé'												AS Column2Header,
		'Code TVA Defaut'										AS Column3Header,
		'Supp'													AS Column4Header,
		'Date d''effet'											AS Column5Header
	FROM 
		Localisation_fiscale loc_fisc,
		TVA_defaut tva_def 
	WHERE 
		SOCI_CODE=@SociCode 
		AND tva_def.LOCA_FISC_CODE=loc_fisc.LOCA_FISC_CODE 
	order by 2
END




IF lower(@TableName) = lower('Secteur_Activite')
BEGIN
SELECT 
		SEAC_CODE								AS REFDATA_ID,
		SEAC_LIBE								AS REFDATA_LIBELLE,
		SEAC_RANG								AS REFDATA_DATA_1, 
		SEAC_SUPP								AS REFDATA_DATA_2, 
		convert(varchar,  SEAC_SUPP_EFFE, 103 ) AS REFDATA_DATA_3,
		'Code'									AS Column1Header,
		'Libellé'								AS Column2Header,
		'Rang CV'								AS Column3Header,
		'Supp'									AS Column4Header,
		'Date d''effet'							AS Column5Header
	FROM 
		Secteur_Activite
	order by 2
END


IF lower(@TableName) = lower('Sous_Type_Compteur')
BEGIN
SELECT 
		STCO_CODE								AS REFDATA_ID,
		STCO_LIBE								AS REFDATA_LIBELLE,
		TYCT_CODE								AS REFDATA_DATA_1, 
		STCO_SUPP								AS REFDATA_DATA_2, 
		convert(varchar,  STCO_DATE_SUPP, 103 ) AS REFDATA_DATA_3,
		'Code'									AS Column1Header,
		'Libellé'								AS Column2Header,
		'Type compteur'							AS Column3Header,
		'Supp'									AS Column4Header,
		'Date d''effet'							AS Column5Header
	FROM 
		Sous_Type_Compteur
	order by 3
END

END