
CREATE PROCEDURE PS_REPORT_RESUME
	-- Add the parameters for the stored procedure here
	@SociCode			varchar(3)='',
	@UserCode			varchar(3)='',
	@IdTalent           int=0,
    @CodeAgent          varchar(3)='',
	@STI_ADRESSE_CORRESP varchar(3)='COR',
	@STI_TYPE_CONTRAT_RESUME varchar(3)='RES'
AS
BEGIN
 
		 /*
		    szSQL = szSQL & " SELECT '" & CodeOperateur & "','" & TypeEdition & "','" & RempliTamponEditionResumeTalent & "', " _
         & " TALE_PSEU_NOM,TALE_PSEU_PREN,AFFA_LIBE,Affaire.AFFA_ID,CATE_OEUV_LIBE,SEAC_LIBE,METI_LIBE ,ACTI_LIBE, CONT_NOM,ADRE_TEL," _
 & " COTR_COMM " _
         & " FROM Contrat " _
         & " inner join Affaire on Affaire.AFFA_ID=Contrat.AFFA_ID AND Affaire.SOCI_CODE=Contrat.SOCI_CODE " _
         & " LEFT OUTER JOIN Categorie_Oeuvre on Affaire.CATE_OEUV_CODE=Categorie_Oeuvre.CATE_OEUV_CODE" _
         & " LEFT OUTER JOIN Secteur_Activite on Affaire.SEAC_CODE=Secteur_Activite.SEAC_CODE" _
         & " LEFT OUTER JOIN Metier on Affaire.METI_CODE=Metier.METI_CODE" _
         & " LEFT OUTER JOIN Activite on Affaire.ACTI_CODE=Activite.ACTI_CODE" _
         & " inner join contractant on Affaire.AFFA_CONT_COUR_ID=CONTRACTANT.CONT_ID" _
         & " LEFT OUTER JOIN adresse on Affaire.AFFA_CONT_COUR_ID=Adresse.CONT_ID AND Adresse.TYPE_ADRE_CODE ='" & STI_ADRESSE_CORRESP & "'" _
         & " inner join Talent on Affaire.TALE_ID = TALENT.TALE_ID " _
         & " Where  Affaire.SOCI_CODE = '" & strSociete & "'"
   If IdTalent <> "" Then
        szSQL = szSQL & " AND Affaire.TALE_ID='" & IdTalent & "'"
    End If
    If CodeAgent <> "" Then
        szSQL = szSQL & " AND AFFA_AGIN_COUR_COD1='" & CodeAgent & "'"
    End If
    If strFiltre <> "" Then
        szSQL = szSQL & " AND " & Filtre(strFiltre)
    End If
    szSQL = szSQL & " AND Contrat.COTY_CODE='" & STI_TYPE_CONTRAT_RESUME & "' ORDER BY TALE_PSEU_NOM ,TALE_PSEU_PREN, AFFAIRE.AFFA_ID DESC "

		 */

select 
TALE_PSEU_NOM,
TALE_PSEU_PREN,
AFFA_LIBE,
Affaire.AFFA_ID,
CATE_OEUV_LIBE,
SEAC_LIBE,
METI_LIBE,
ACTI_LIBE, 
CONT_NOM,
ADRE_TEL, 
COTR_COMM 
 FROM Contrat 
 inner join Affaire on Affaire.AFFA_ID=Contrat.AFFA_ID AND Affaire.SOCI_CODE=Contrat.SOCI_CODE
 LEFT OUTER JOIN Categorie_Oeuvre on Affaire.CATE_OEUV_CODE=Categorie_Oeuvre.CATE_OEUV_CODE
 LEFT OUTER JOIN Secteur_Activite on Affaire.SEAC_CODE=Secteur_Activite.SEAC_CODE
 LEFT OUTER JOIN Metier on Affaire.METI_CODE=Metier.METI_CODE
 LEFT OUTER JOIN Activite on Affaire.ACTI_CODE=Activite.ACTI_CODE
 inner join contractant on Affaire.AFFA_CONT_COUR_ID=CONTRACTANT.CONT_ID
 LEFT OUTER JOIN adresse on Affaire.AFFA_CONT_COUR_ID=Adresse.CONT_ID AND Adresse.TYPE_ADRE_CODE =@STI_ADRESSE_CORRESP
 inner join Talent on Affaire.TALE_ID = TALENT.TALE_ID 
 Where  Affaire.SOCI_CODE = @SociCode
 AND ((@IdTalent = 0) OR (Affaire.TALE_ID=@IdTalent))
 AND ((@CodeAgent = '') OR (AFFA_AGIN_COUR_COD1=@CodeAgent))
 AND Contrat.COTY_CODE=@STI_TYPE_CONTRAT_RESUME
 ORDER BY TALE_PSEU_NOM ,TALE_PSEU_PREN, AFFAIRE.AFFA_ID DESC

END