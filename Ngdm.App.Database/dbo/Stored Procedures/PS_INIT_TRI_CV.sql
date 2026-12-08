CREATE PROCEDURE [dbo].[PS_INIT_TRI_CV]
	@idTalent numeric,
	@sociCode varchar(3)

AS 
BEGIN 

--################################  CHAPITRE ################################


DELETE FROM Reference_CV_Tri_Chapitre where TALE_ID = @idTalent 
DELETE FROM Reference_CV_Tri_Secteur where TALE_ID = @idTalent 
DELETE FROM Reference_CV_Tri_Secteur_Chapitre where TALE_ID = @idTalent 


if not exists (Select TALE_ID from Reference_CV_Tri_Chapitre where TALE_ID = @idTalent )
BEGIN
	WITH T_REF_CV as (
	SELECT 
	Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
	 FROm Reference_CV
	 WHERE Reference_CV.SOCI_CODE = @sociCode
	 AND Reference_CV.TALE_ID=@idTalent
	 GROUP BY Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
	),
	T_CHAp AS (
	 SELECT 
	Chapitre.CHAP_CODE, Chapitre.CHAP_RANG as chapOrder
	FROm Chapitre
	 )

	INSERT INTO Reference_CV_Tri_Chapitre( 
	TALE_ID, 
	SOCI_CODE,
	CHAP_CODE,
	SORT)
	SELECT 
	ref.TALE_ID,
	ref.SOCI_CODE,
	Chapitre.CHAP_CODE,
	Chapitre.chapOrder
	FROM T_CHAp Chapitre,  T_REF_CV ref;

	-- ORDER BY ref.TALE_ID;
 End

 --################################  SECTEUR ################################
  if not exists (Select TALE_ID from Reference_CV_Tri_Secteur where TALE_ID = @idTalent )
BEGIN
WITH T_REF_CV as (
SELECT 
Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 FROm Reference_CV
 WHERE Reference_CV.SOCI_CODE = @sociCode
  AND Reference_CV.TALE_ID=@idTalent
 GROUP BY Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 ),
T_CHAp AS (
 SELECT 
Chapitre.CHAP_CODE, Chapitre.CHAP_RANG as chapOrder
FROm Chapitre
 ),
T_SEC AS (
 SELECT 
Secteur_Activite.SEAC_CODE,Secteur_Activite.SEAC_RANG as SeaOrder
FROm Secteur_Activite
where SEAC_RANG is not null
 )

INSERT INTO Reference_CV_Tri_Secteur( 
TALE_ID, 
SOCI_CODE,
CHAP_CODE,
SEAC_CODE,
SORT)
SELECT 
ref.TALE_ID,
ref.SOCI_CODE,
chap.CHAP_CODE,
sec.SEAC_CODE,
sec.SeaOrder
FROM T_SEC sec,T_CHAp chap, T_REF_CV ref
ORDER BY ref.TALE_ID, chap.CHAP_CODE, sec.SEAC_CODE;
END
--################################  SECTEUR_CHAPITRE ################################
  if not exists (Select TALE_ID from Reference_CV_Tri_Secteur_Chapitre where TALE_ID = @idTalent )
BEGIN
WITH T_REF_CV as (
SELECT 
Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 FROm Reference_CV
 WHERE Reference_CV.SOCI_CODE = @sociCode
  AND Reference_CV.TALE_ID=@idTalent
 GROUP BY Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 ),
T_CHAp AS (
 SELECT 
Chapitre.CHAP_CODE, Chapitre.CHAP_RANG as chapOrder
FROm Chapitre
 ),
T_SEC AS (
 SELECT 
Secteur_Activite.SEAC_CODE,Secteur_Activite.SEAC_RANG as SeaOrder
FROm Secteur_Activite
where SEAC_RANG is not null
 )

INSERT INTO Reference_CV_Tri_Secteur_Chapitre( 
TALE_ID, 
SOCI_CODE,
CHAP_CODE,
SEAC_CODE,
SORT)
SELECT 
ref.TALE_ID,
ref.SOCI_CODE,
chap.CHAP_CODE,
sec.SEAC_CODE,
ROW_NUMBER()  OVER(ORDER BY ref.TALE_ID, chap.CHAP_CODE, sec.SEAC_CODE) 
FROM T_SEC sec,T_CHAp chap, T_REF_CV ref
ORDER BY ref.TALE_ID, chap.CHAP_CODE, sec.SEAC_CODE;
END
END