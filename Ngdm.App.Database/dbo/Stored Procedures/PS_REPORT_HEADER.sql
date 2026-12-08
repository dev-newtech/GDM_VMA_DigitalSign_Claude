-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE PS_REPORT_HEADER
	-- Add the parameters for the stored procedure here
	@SociCode varchar(3)
AS
BEGIN
             SELECT 
		SOCIETE.SOCI_LIBE, 
		 SOCIETE.SOCI_ADRE_LIG1 
		 + IIF(ISNULL(SOCIETE.SOCI_ADRE_LIG2, '') = '', '',  char(10)  + SOCIETE.SOCI_ADRE_LIG2)
		 + IIF(ISNULL(SOCIETE.SOCI_ADRE_LIG3, '') = '', '', char(10)  + SOCIETE.SOCI_ADRE_LIG3)
		 + char(10)  + SOCIETE.SOCI_ADRE_CP  
		 + '  '+ SOCIETE.SOCI_ADRE_VILL
		 + char(10)  + 'Tél : '   + SOCIETE.SOCI_ADRE_TELE + '       Fax : '   + SOCIETE.SOCI_ADRE_FAX
		 AS SOCI_ADRESSE
         FROM SOCIETE
         WHERE SOCIETE.SOCI_CODE = @SociCode
		 
END




--select IIF(1 = 1 , 'ok',  'ko')

--drop procedure PS_REPORT_SOCIETE