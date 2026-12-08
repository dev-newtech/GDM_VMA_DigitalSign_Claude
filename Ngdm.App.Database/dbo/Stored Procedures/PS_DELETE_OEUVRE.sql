
CREATE PROCEDURE [dbo].[PS_DELETE_OEUVRE]
	(@Oeuv_ID numeric,
	@sociCode varchar(3)
	)
AS
BEGIN 
--DELETE FROM dbo.Affaire WHERE OEUV_ID = @Oeuv_ID AND SOCI_CODE =@sociCode
DELETE FROM dbo.Echeance WHERE OEUV_ID = @Oeuv_ID AND SOCI_CODE =@sociCode
DELETE FROM dbo.Historique_Producteur WHERE OEUV_ID = @Oeuv_ID 
DELETE FROM dbo.Historique_Titre WHERE OEUV_ID = @Oeuv_ID 
DELETE FROM dbo.Distinction WHERE OEUV_ID = @Oeuv_ID AND SOCI_CODE =@sociCode
DELETE FROM dbo.Reference_CV WHERE OEUV_ID = @Oeuv_ID AND SOCI_CODE =@sociCode
DELETE FROM dbo.Oeuvre WHERE OEUV_ID = @Oeuv_ID 

END


--###################################################################################