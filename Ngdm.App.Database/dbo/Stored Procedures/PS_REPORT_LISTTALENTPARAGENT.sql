CREATE PROCEDURE PS_REPORT_LISTTALENTPARAGENT
	-- Add the parameters for the stored procedure her
	@SociCode varchar(3)='001', 
	@UserCode varchar(3)='STI',
	@AgentCode varchar(50)='',
	@BSansFrais bit=0
AS
BEGIN
 
 SELECT  
   rtrim(ltrim(tale_pseu_nom)) As tale_pseu_nom,
   tale_pseu_pren ,
   TALE_NUM_SS, 
   TALE_FRAIS_REEL_ACCE,
   TALE_FRAIS_REEL_REFU  
   From Talent 
   WHERE SOCI_CODE=@SociCode
   AND AGEN_CODE=@AgentCode
   AND  (@BSansFrais=0 OR TALE_FRAIS_REEL_ACCE ='N' 
   AND TALE_FRAIS_REEL_REFU='N')
   
END