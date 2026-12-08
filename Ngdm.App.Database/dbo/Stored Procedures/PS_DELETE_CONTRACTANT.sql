
CREATE PROCEDURE [dbo].[PS_DELETE_CONTRACTANT]
	@CONT_ID numeric,
	@sociCode varchar(3)
AS
BEGIN 
DELETE FROM dbo.Facture_Commission WHERE FACO_TIER_PAYR = @CONT_ID AND SOCI_CODE =@sociCode
--DELETE FROM dbo.Oeuvre WHERE OEUV_PROD_DROI = @CONT_ID --> Voir C# 
--DELETE FROM dbo.Oeuvre WHERE OEUV_PROD_INIT = @CONT_ID --> Voir C# 
DELETE FROM dbo.Echeance WHERE ECHE_TIER_PAYR = @CONT_ID AND SOCI_CODE =@sociCode
DELETE FROM dbo.Echeance WHERE CONT_ID = @CONT_ID AND SOCI_CODE =@sociCode
DELETE FROM dbo.Facture_Remuneration WHERE FARE_TIER_PAYR = @CONT_ID AND SOCI_CODE =@sociCode
DELETE FROM dbo.Historique_Producteur WHERE CONT_ID = @CONT_ID 

DELETE FROM dbo.Contractant WHERE CONT_ID = @CONT_ID 


END


--###################################################################################