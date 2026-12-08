--truncate table Reference_CV_Tri_Chapitre;
--truncate table Reference_CV_Tri_Secteur;
--truncate table Reference_CV_Tri_CategOeuv

--################################  CHAPITRE ################################

WITH T_REF_CV as (
SELECT 
Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 FROm Reference_CV
 WHERE Reference_CV.SOCI_CODE is not null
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
FROM T_CHAp Chapitre,  T_REF_CV ref

 ORDER BY ref.TALE_ID;

 --################################  SECTEUR ################################
  
WITH T_REF_CV as (
SELECT 
Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 FROm Reference_CV
 WHERE Reference_CV.SOCI_CODE is not null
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
FROM T_SEC sec,T_CHAp chap,   T_REF_CV ref

 ORDER BY ref.TALE_ID, chap.CHAP_CODE, sec.SEAC_CODE;

 --################################  CAT OEUVRE  ################################
  
WITH T_REF_CV as (
SELECT 
Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 FROm Reference_CV
 WHERE Reference_CV.SOCI_CODE is not null
 GROUP BY Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 ),
T_SEC AS (
SELECT
 Secteur_Activite.SEAC_CODE,Secteur_Activite.SEAC_RANG as SeaOrder
FROm Secteur_Activite
where SEAC_RANG is not null
 ),
 T_CAT AS (
 SELECT Categorie_Oeuvre.SEAC_CODE,
Categorie_Oeuvre.CATE_OEUV_CODE,Categorie_Oeuvre.CATE_OEUV_RANG as CatOrder
FROM Categorie_Oeuvre
INNER JOIN T_SEC ON T_SEC.SEAC_CODE = Categorie_Oeuvre.SEAC_CODE
where CATE_OEUV_RANG is not null
 )


--INSERT INTO Reference_CV_Tri_CategOeuv( 
--TALE_ID, 
--SOCI_CODE,
--SEAC_CODE,
--SORT)
SELECT 
ref.TALE_ID,
ref.SOCI_CODE,
cat.SEAC_CODE,
cat.CATE_OEUV_CODE,
cat.CatOrder
FROM T_CAT cat, T_REF_CV ref

 ORDER BY ref.TALE_ID, cat.SEAC_CODE,cat.CATE_OEUV_CODE



 --################################  SECTEUR_CHAPITRE ################################
WITH T_REF_CV as (
SELECT 
Reference_CV.TALE_ID, Reference_CV.SOCI_CODE
 FROm Reference_CV
  WHERE Reference_CV.SOCI_CODE is not null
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
ROW_NUMBER()  OVER(PARTITION BY ref.TALE_ID ORDER BY chap.CHAP_CODE, sec.SEAC_CODE) 
FROM T_SEC sec,T_CHAp chap, T_REF_CV ref
ORDER BY ref.TALE_ID, chap.CHAP_CODE, sec.SEAC_CODE;


--select   *  from Reference_CV_Tri_Secteur_Chapitre

--delete from Reference_CV_Tri_Secteur_Chapitre
