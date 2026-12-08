CREATE PROCEDURE PS_REPORT_REFDATA_2COL
@TableName varchar(50),
@SociCode varchar(3),
@UserCode varchar(3)=''

AS
BEGIN

IF lower(@TableName) = lower('Sport')
BEGIN
	SELECT Sport.SPOR_CODE AS REFDATA_ID, Sport.SPOR_LIBE AS REFDATA_LIBELLE
	FROM Sport
	ORDER BY 2
END

IF lower(@TableName) = lower('Categorie_Professionnelle')
BEGIN
SELECT Categorie_Professionnelle.CAPR_CODE AS REFDATA_ID, Categorie_Professionnelle.CAPR_LIBE AS REFDATA_LIBELLE
	FROM Categorie_Professionnelle
	ORDER BY 2
END

IF lower(@TableName) = lower('Specialite')
BEGIN
SELECT Specialite.SPEC_CODE AS REFDATA_ID, Specialite.SPEC_LIBE AS REFDATA_LIBELLE
	FROM Specialite
	ORDER BY 2
END

IF lower(@TableName) = lower('Type_Contrat')
BEGIN
SELECT Type_Contrat.COTY_CODE AS REFDATA_ID, Type_Contrat.COTY_LIBE AS REFDATA_LIBELLE
	FROM Type_Contrat
	ORDER BY 2
END

IF lower(@TableName) = lower('Type_Document_Mandat')
BEGIN
SELECT Type_Document_Mandat.TYDM_CODE AS REFDATA_ID, Type_Document_Mandat.TYDM_LIBE AS REFDATA_LIBELLE
	FROM Type_Document_Mandat
	ORDER BY 2
END

IF lower(@TableName) = lower('Type_Document_Decompte')
BEGIN
SELECT Type_Document_Decompte.TYDD_CODE AS REFDATA_ID, Type_Document_Decompte.TYDD_LIBE AS REFDATA_LIBELLE
	FROM Type_Document_Decompte
	ORDER BY 2
END

IF lower(@TableName) = lower('Classe')
BEGIN
SELECT Classe.CLAS_CODE AS REFDATA_ID, Classe.CLAS_LIBE AS REFDATA_LIBELLE
	FROM Classe
	ORDER BY 2
END

IF lower(@TableName) = lower('Cheveux')
BEGIN
SELECT Cheveux.CHEV_CODE AS REFDATA_ID, Cheveux.CHEV_LIBE AS REFDATA_LIBELLE
	FROM Cheveux
	ORDER BY 2
END

IF lower(@TableName) = lower('Yeux')
BEGIN
SELECT Yeux.YEUX_CODE AS REFDATA_ID, Yeux.YEUX_LIBE AS REFDATA_LIBELLE
	FROM Yeux
	ORDER BY 2
END

IF lower(@TableName) = lower('Langue')
BEGIN
SELECT Langue.LANG_CODE AS REFDATA_ID, Langue.LANG_LIBE AS REFDATA_LIBELLE
	FROM Langue
	ORDER BY 2
END

IF lower(@TableName) = lower('Monnaie')
BEGIN
SELECT Monnaie.MONN_CODE AS REFDATA_ID, Monnaie.MONN_LIBE AS REFDATA_LIBELLE
	FROM Monnaie
	ORDER BY 2
END

IF lower(@TableName) = lower('Nationalite')
BEGIN
SELECT Nationalite.NATI_CODE AS REFDATA_ID, Nationalite.NATI_LIBE AS REFDATA_LIBELLE
	FROM Nationalite
	ORDER BY 2
END
IF lower(@TableName) = lower('Pays')
BEGIN
SELECT Pays.PAYS_CODE AS REFDATA_ID, Pays.PAYS_LIBE AS REFDATA_LIBELLE
	FROM Pays
	ORDER BY 2
END

IF lower(@TableName) = lower('Situation_Familiale')
BEGIN
SELECT Situation_Familiale.STFM_OPER_CODE AS REFDATA_ID, Situation_Familiale.STFM_LIBE AS REFDATA_LIBELLE
	FROM Situation_Familiale
	ORDER BY 2
END

END