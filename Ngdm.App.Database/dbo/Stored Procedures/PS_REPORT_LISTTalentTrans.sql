CREATE PROCEDURE PS_REPORT_LISTTALENTTRANS
	-- Add the parameters for the stored procedure here
	@SociCode varchar(3)='001',
	@SociOrigineCode varchar(3)='',
	@UserCode varchar(3)='STI',
	@DateDebut varchar(10)='',
	@DateFin varchar(10)='',
	@AvecManda bit =0
	AS
BEGIN
IF (@AvecManda=0)
SELECT 
 CONVERT(char(10), HIST_TRAN_DATE, 103), 
 ht.SOCI_CODE,
  AGENT_SOCI_ORIG,
   rtrim(ltrim(ht.tale_pseu_nom)) + ' ' + case when ht.tale_pseu_pren is null 
 then '' else ht.tale_pseu_pren end ,
  SOCI_CODE_RECE, 
  AGENT_SOCI_RECE From HISTORIQUE_TRANSFERE as ht 
 WHERE ( ISNULL(@DateDebut, '') = '' OR ISNULL(@DateFin, '') = '' )OR (HIST_TRAN_DATE BETWEEN @DateDebut and @DateFin) 
 AND  ( ISNULL(@SociOrigineCode, '') = '' OR   ht.SOCI_CODE=@SociOrigineCode )
 ELSE
 SELECT  distinct 
 CONVERT(char(10), HIST_TRAN_DATE, 103), 
 ht.SOCI_CODE,
  AGENT_SOCI_ORIG, 
 rtrim(ltrim(ht.tale_pseu_nom)) + ' ' +
  case 
  when ht.tale_pseu_pren is null then '' 
  else ht.tale_pseu_pren end, 
 SOCI_CODE_RECE, 
 AGENT_SOCI_RECE 
 From HISTORIQUE_TRANSFERE as ht 
	 INNER JOIN talent as t 
	 on ht.tale_pseu_nom = t.tale_pseu_nom 
	 and ht.tale_pseu_pren = t.tale_pseu_pren  
	 INNER JOIN Mandat as m 
	 on m.tale_id = t.tale_id 
 WHERE 
	HIST_TRAN_DATE BETWEEN @DateDebut and @DateFin 
	AND  ( ISNULL(@SociOrigineCode, '') = '' OR   ht.SOCI_CODE=@SociOrigineCode )
	AND m.tyma_code= 'NOR'
END