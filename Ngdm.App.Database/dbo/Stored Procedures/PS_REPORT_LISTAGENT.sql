-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE PS_REPORT_LISTAGENT
	-- Add the parameters for the stored procedure here
	@SociCode varchar(3), 
	@UserCode varchar(3)
AS
BEGIN

         SELECT  AGEN_CODE,AGEN_TYPE,CIVI_CODE,AGEN_NOM,AGEN_PREN,ASSI_LIBE,AGEN_SUPP,AGEN_SUPP_EFFE 
         FROM AGENT LEFT JOIN ASSISTANTE ON AGENT.ASSI_CODE = ASSISTANTE.ASSI_CODE AND ASSISTANTE.SOCI_CODE = AGENT.SOCI_CODE
         WHERE AGENT.SOCI_CODE = @SociCode
		 
END