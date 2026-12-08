

CREATE PROCEDURE [dbo].[PS_DELETE_COMPTEUR]
	@CPTR_ID numeric,
	@sociCode varchar(3)
AS 
BEGIN 

DELETE dec 
FROM dbo.Decompte dec 
INNER JOIN dbo.Clause cl on  dec.CLAU_ID=cl.CLAU_ID 
WHERE cl.CPTR_ID = @CPTR_ID

DELETE FROM dbo.Clause WHERE CPTR_ID = @CPTR_ID and SOCI_CODE=@sociCode

DELETE Comptage WHERE CPTR_ID = @CPTR_ID 
DELETE FROM dbo.Compteur WHERE CPTR_ID = @CPTR_ID
END


--###################################################################################