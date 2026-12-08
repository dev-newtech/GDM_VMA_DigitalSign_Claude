CREATE PROCEDURE PS_REPORT_LIST_CONTRACTANTS
	-- Add the parameters for the stored procedure here
	--@SociCode varchar(3),
	@SociCode varchar(3)='001',
	@UserCode varchar(3)='STI',
	@Tri varchar(50)='ID_asc',
	@Comm bit=0,
	@Type_Cont varchar(50)='',
	@MauvaisPayeur varchar(50)='',
	@Supp varchar(1)='',
	@RepLeg varchar(50)=''
AS
BEGIN

 SELECT 
 CONT_ID,
   CASE CONT_TYPE WHEN 'P' THEN 'Personne'  
	WHEN 'S' THEN 'Société'
	ELSE 'Inconnu'
   END AS CONT_TYPE,
 CIVI_CODE,
 CONT_NOM,
 CONT_PREN, 
 CONT_REPR_LEGA,
 CONT_SIRE,
 CONT_FISC,
 QUAL_PAYE_LIBE,
 CONT_SUPP,
 CONT_COMP_ARTM,
   CASE @Comm WHEN 1 THEN CONT_COMM 
   ELSE ''
   END AS COMMENT,
 CONT_COMP_VMA 
 FROM CONTRACTANT
	LEFT JOIN QUALITE_PAYEUR 
    ON CONTRACTANT.QUAL_PAYE_CODE = QUALITE_PAYEUR.QUAL_PAYE_CODE 
	WHERE (@Type_Cont='' OR (lower(CONT_TYPE)=lower(@Type_Cont)))
	
    AND (@MauvaisPayeur='' OR lower(CONTRACTANT.QUAL_PAYE_CODE) =lower(@MauvaisPayeur))
	
	AND (@Supp='' OR lower(CONT_SUPP) =lower(@Supp))
	
	AND (@RepLeg='' OR lower(CONT_REPR_LEGA) =lower(@RepLeg) )
	
		 ORDER BY 
	     case when lower(@Tri) = lower('ID_asc') THEN CONT_ID END ASC ,
	     case when lower(@Tri) = lower('ID_desc') then CONT_ID end DESC,
	     case when lower(@Tri) = lower('Nom_asc') then CONT_NOM end ASC,
	     case when lower(@Tri) = lower('Nom_desc') then CONT_NOM end DESC
END