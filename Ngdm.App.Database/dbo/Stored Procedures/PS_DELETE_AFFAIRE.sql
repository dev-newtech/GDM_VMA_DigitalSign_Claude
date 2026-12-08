CREATE PROCEDURE [dbo].[PS_DELETE_AFFAIRE]
	@Affa_ID numeric,
	@sociCode varchar(3)
AS 
BEGIN 

DELETE FROM dbo.Contrat WHERE AFFA_ID = @Affa_ID

DELETE FROM dbo.Clause_Materiel WHERE AFFA_ID = @Affa_ID
DELETE FROM dbo.Affectation WHERE AFFA_ID = @Affa_ID
--DELETE FROM dbo.Echeance WHERE AFFA_ID = @Affa_ID

--Suppression du details planning ainsi du planning
DELETE dt 
FROM dbo.Detail_Planning dt 
INNER JOIN dbo.Planning p on  dt.PLAN_ID=p.PLAN_ID 
WHERE p.AFFA_ID = @Affa_ID 

DELETE FROM dbo.Planning WHERE AFFA_ID = @Affa_ID

--Suppression des decompte ainsi des clauses
DELETE dec 
FROM dbo.Decompte dec INNER JOIN Clause cl on dec.CLAU_ID=cl.CLAU_ID
WHERE cl.AFFA_ID = @Affa_ID

DELETE rg 
FROM dbo.Rang_Decompte rg INNER JOIN Clause cl on rg.CLAU_ID=cl.CLAU_ID
WHERE cl.AFFA_ID = @Affa_ID

DELETE FROM dbo.Clause WHERE AFFA_ID = @Affa_ID

DELETE FROM dbo.Affaire WHERE AFFA_ID = @Affa_ID

END

--###################################################################################