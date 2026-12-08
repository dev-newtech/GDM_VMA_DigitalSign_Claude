CREATE PROCEDURE PS_REPORT_REMU_SUPP_PAR_OEUVRE
	-- Add the parameters for the stored procedure here
	@SociCode varchar(3)='001',
	@OeuvreId varchar(50),
	@TypeClause varchar(50)='',
	@ListSousType varchar(50)='',
	@CodeCompteur char ='',
	@Tri varchar(50)='TALENT'
AS
BEGIN

SELECT
affaire.AFFA_ID, 
Clause.CLAU_ID as ID, 
Clause.TYCT_CODE as Type, 
Clause.STCO_CODE as SousType,
CAST(Clause.CLAU_TEXT as varchar(8000)) as Comment, 
CASE 
WHEN Clause.TYCT_CODE='ENT' THEN Compteur.CPTR_CUMU_ENTR  
WHEN Clause.TYCT_CODE='PAS' THEN Compteur.CPTR_CUMU_HERT  
ELSE Compteur.CPTR_CUMU_BENE  
END AS CUMULS, 
Clause.CPTR_ID, 
CLAU_DESI, 
affaire.tale_id, 
affaire.Oeuv_ID, 
OEUVRE.OEUV_TITR, 
ACTIVITE.ACTI_LIBE,  

TALENT.TALE_PSEU_NOM + ' ' + TALENT.TALE_PSEU_PREN AS NOM_PRENOM, 
(CLAU_DECO_REMU_TALE + CLAU_DECO_REMU_APPE) AS TotalRemuneration,  
(CLAU_DECO_COMM_APPE + CLAU_DECO_COMM_MONT) AS TotalCom,
LEFT(CONVERT(varchar,CPTR_DATE_DERN_CMPT,103),10) AS CPTR_DATE_DERN_CMPT,
LEFT(CONVERT(varchar,OEUV_DATE_SORT,103),10) AS OEUV_DATE_SORT
From Clause  
LEFT JOIN Compteur ON Clause.CPTR_ID = Compteur.CPTR_ID
INNER JOIN affaire ON Clause.AFFA_ID = affaire.AFFA_ID  
INNER JOIN oeuvre ON affaire.Oeuv_ID = oeuvre.Oeuv_ID  
INNER JOIN activite ON affaire.Acti_Code = activite.Acti_Code  
INNER JOIN Talent ON affaire.tale_id = Talent.tale_id  
WHERE affaire.Oeuv_ID = @OeuvreId
AND Clause.SOCI_CODE = @SociCode  
AND (Lower(@TypeClause)='' OR Lower(Clause.TYCT_CODE)=Lower(@TypeClause))
AND ((LEN (@ListSousType) >0 
	AND (CHARINDEX('PRO', UPPER(@ListSousType)) > 0 
		AND AFFAIRE.AFFA_PROL = 'O') 
	OR  (CHARINDEX('PRO', UPPER(@ListSousType)) = 0) 
		AND COMPTEUR.STCO_CODE in (SELECT ColumnValue FROM dbo.[FN_SERIAL_VALUES](@ListSousType)))
OR LEN (@ListSousType)=0)

AND (Lower(@CodeCompteur)='' OR Lower(Compteur.CPTR_ACTI) =Lower(@CodeCompteur))
GROUP BY  affaire.Oeuv_ID,  
affaire.tale_id, 
affaire.AFFA_ID, 
Clause.CLAU_ID, 
Clause.TYCT_CODE, 
Clause.STCO_CODE, 
CAST(Clause.CLAU_TEXT as varchar(8000)),
compteur.CPTR_CUMU_ENTR , 
compteur.CPTR_CUMU_HERT, 
compteur.CPTR_CUMU_BENE, 
Clause.CPTR_ID, CLAU_DESI, 
OEUVRE.OEUV_TITR, 
ACTIVITE.ACTI_LIBE, 
TALENT.TALE_PSEU_NOM + ' ' + TALENT.TALE_PSEU_PREN ,  
(CLAU_DECO_REMU_TALE + CLAU_DECO_REMU_APPE), 
(CLAU_DECO_COMM_APPE + CLAU_DECO_COMM_MONT), 
CPTR_DATE_DERN_CMPT, LEFT(CONVERT(varchar,OEUV_DATE_SORT,103),10) 

ORDER BY 

    (CASE @tri
    WHEN 'TALENT' THEN TALENT.TALE_PSEU_NOM + ' ' + TALENT.TALE_PSEU_PREN
    WHEN 'DATE_SORTIE' THEN LEFT(CONVERT(VARCHAR, OEUV_DATE_SORT, 103), 10)
    END)
	,      
	
	(CASE @tri
    WHEN 'TALENT' THEN LEFT(CONVERT(VARCHAR, OEUV_DATE_SORT, 103), 10)
    WHEN 'DATE_SORTIE' THEN TALENT.TALE_PSEU_NOM + ' ' + TALENT.TALE_PSEU_PREN
    END),      
	
	(CASE @tri
    WHEN 'TALENT' THEN affaire.AFFA_ID
    WHEN 'DATE_SORTIE' THEN affaire.AFFA_ID
    END);
	
END