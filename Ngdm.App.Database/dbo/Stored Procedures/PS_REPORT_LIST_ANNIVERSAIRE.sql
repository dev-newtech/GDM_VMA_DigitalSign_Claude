-- =============================================
-- Author:		<Author,,AFA>
-- Create date: <Create ,,25/08/2017>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE PS_REPORT_LIST_ANNIVERSAIRE
@SociCode			varchar(3)='001',
@UserCode			varchar(3)='STI',
@DateDebut			varchar(10)='25/09/2001',
@DateFin			varchar(10)='25/08/2002'
AS
BEGIN

IF Year(Cast(@DateDebut as date)) = Year(Cast(@DateFin as date)) 
BEGIN
SELECT 
 (MONTH(TALE_DATE_NAIS)*100) + DAY(TALE_DATE_NAIS) as COL_VALUE_1, 
 (MONTH(TALE_DATE_NAIS)*100) + DAY(TALE_DATE_NAIS) as COL_VALUE_2, 
TALE_PSEU_NOM , TALE_PSEU_PREN , 
LEFT(CONVERT(varchar,TALE_DATE_NAIS,103),10) as TALE_DATE_NAIS
FROM Talent 
WHERE SOCI_CODE = @SociCode 
AND NOT TALE_DATE_NAIS IS NULL 
AND (TALE_DCD is null or TALE_DCD ='N')
AND TALE_DATE_NAIS
between 
CAST(CAST(DAY(Cast(@DateDebut as date)) AS varchar(2)) 
+ '/' + CAST(MONTH(Cast(@DateDebut as date)) AS varchar(2)) 
+ '/' + CAST(YEAR(Cast(TALE_DATE_NAIS as date)) AS varchar(4)) AS DATE)
AND
CAST(CAST(DAY(Cast(@DateFin as date)) AS varchar(2)) 
+ '/' + CAST(MONTH(Cast(@DateFin as date)) AS varchar(2)) 
+ '/' + CAST(YEAR(Cast(TALE_DATE_NAIS as date)) AS varchar(4)) AS DATE)

ORDER BY COL_VALUE_2 , COL_VALUE_1, TALE_PSEU_NOM
END 

ELSE IF Year(Cast(@DateDebut as date)) < Year(Cast(@DateFin as date)) 
BEGIN
SELECT 
 (MONTH(TALE_DATE_NAIS)*100) + DAY(TALE_DATE_NAIS) as COL_VALUE_1, 
 (MONTH(TALE_DATE_NAIS)*100) + DAY(TALE_DATE_NAIS) as COL_VALUE_2, 
TALE_PSEU_NOM , TALE_PSEU_PREN , 
LEFT(CONVERT(varchar,TALE_DATE_NAIS,103),10) as TALE_DATE_NAIS
FROM Talent 
WHERE SOCI_CODE = @SociCode 
AND NOT TALE_DATE_NAIS IS NULL 
AND (TALE_DCD is null or TALE_DCD ='N')
AND
(TALE_DATE_NAIS
between 
CAST(CAST(DAY(Cast(@DateDebut as date)) AS varchar(2)) 
+ '/' + CAST(MONTH(Cast(@DateDebut as date)) AS varchar(2)) 
+ '/' + CAST(YEAR(Cast(TALE_DATE_NAIS as date)) AS varchar(4)) AS DATE)
AND
CAST(
'31/12/'
+ CAST(YEAR(Cast(TALE_DATE_NAIS as date)) AS varchar(4)) AS DATE)
OR 
TALE_DATE_NAIS
between 
CAST(
 '01/01/'
+CAST(YEAR(Cast(TALE_DATE_NAIS as date)) AS varchar(4)) AS DATE)
AND
CAST(CAST(DAY(Cast(@DateFin as date)) AS varchar(2)) 
+ '/' + CAST(MONTH(Cast(@DateFin as date)) AS varchar(2)) 
+ '/' + CAST(YEAR(Cast(TALE_DATE_NAIS as date)) AS varchar(4)) AS DATE)
)
ORDER BY COL_VALUE_2 , COL_VALUE_1, TALE_PSEU_NOM
END 

END