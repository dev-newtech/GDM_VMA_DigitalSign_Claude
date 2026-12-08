CREATE PROCEDURE [dbo].[PS_REPORT_RESUME_TALENT]

	@SociCode					varchar(3)='001',
	@UserCode					varchar(3)='STI',
	@TALE_ID					VARCHAR(50)='0',
	@AFFA_AGIN_COUR_COD1		varchar(50)='',

	--filtre
	@TALE_PSEU_NOM				varchar(50)='',
	@CONT_NOM					varchar(50)='',
	@AFFA_LIBE					varchar(50)='',
	@TALE_PSEU_PREN				varchar(50)='',
	@AFFA_ID					varchar(50)='0'
	

	
AS
BEGIN
	--Case "talent"
    --strFind = strFind & " ( Talent.TALE_PSEU_NOM LIKE '" & tabListe(l, 1) & "' ) AND "
		IF isnull(@TALE_PSEU_NOM,'') <> ''
		BEGIN 
			SELECT
			TALE_PSEU_NOM,TALE_PSEU_PREN,AFFA_LIBE,Affaire.AFFA_ID,CATE_OEUV_LIBE,SEAC_LIBE,METI_LIBE ,ACTI_LIBE, CONT_NOM,ADRE_TEL,
			 COTR_COMM 
			 FROM Contrat 
			 inner join Affaire on Affaire.AFFA_ID=Contrat.AFFA_ID AND Affaire.SOCI_CODE=Contrat.SOCI_CODE
			 LEFT OUTER JOIN Categorie_Oeuvre on Affaire.CATE_OEUV_CODE=Categorie_Oeuvre.CATE_OEUV_CODE
			 LEFT OUTER JOIN Secteur_Activite on Affaire.SEAC_CODE=Secteur_Activite.SEAC_CODE
			 LEFT OUTER JOIN Metier on Affaire.METI_CODE=Metier.METI_CODE
			 LEFT OUTER JOIN Activite on Affaire.ACTI_CODE=Activite.ACTI_CODE
			 inner join contractant on Affaire.AFFA_CONT_COUR_ID=CONTRACTANT.CONT_ID
			 LEFT OUTER JOIN adresse on Affaire.AFFA_CONT_COUR_ID=Adresse.CONT_ID AND Adresse.TYPE_ADRE_CODE ='COR'
			 inner join Talent on Affaire.TALE_ID = TALENT.TALE_ID
			 Where  Affaire.SOCI_CODE =@SociCode
			 
			 --@TALE_ID
			 AND (@TALE_ID= '0' or Affaire.TALE_ID=@TALE_ID )
			 --@AFFA_AGIN_COUR_COD1
			 AND (isnull(@AFFA_AGIN_COUR_COD1,'') = ''  or AFFA_AGIN_COUR_COD1=@AFFA_AGIN_COUR_COD1 )
			 AND Contrat.COTY_CODE='RES'
			 AND Talent.TALE_PSEU_NOM LIKE @TALE_PSEU_NOM
			 ORDER BY TALE_PSEU_NOM,Affaire.AFFA_ID
		END
		 --Case "contractant"
         --strFind = strFind & " ( Contractant.CONT_NOM LIKE '" & tabListe(l, 1) & "' ) AND "
		ELSE IF isnull(@CONT_NOM,'') <> ''
		BEGIN 
			SELECT
			TALE_PSEU_NOM,TALE_PSEU_PREN,AFFA_LIBE,Affaire.AFFA_ID,CATE_OEUV_LIBE,SEAC_LIBE,METI_LIBE ,ACTI_LIBE, CONT_NOM,ADRE_TEL,
			 COTR_COMM 
			 FROM Contrat 
			 inner join Affaire on Affaire.AFFA_ID=Contrat.AFFA_ID AND Affaire.SOCI_CODE=Contrat.SOCI_CODE
			 LEFT OUTER JOIN Categorie_Oeuvre on Affaire.CATE_OEUV_CODE=Categorie_Oeuvre.CATE_OEUV_CODE
			 LEFT OUTER JOIN Secteur_Activite on Affaire.SEAC_CODE=Secteur_Activite.SEAC_CODE
			 LEFT OUTER JOIN Metier on Affaire.METI_CODE=Metier.METI_CODE
			 LEFT OUTER JOIN Activite on Affaire.ACTI_CODE=Activite.ACTI_CODE
			 inner join contractant on Affaire.AFFA_CONT_COUR_ID=CONTRACTANT.CONT_ID
			 LEFT OUTER JOIN adresse on Affaire.AFFA_CONT_COUR_ID=Adresse.CONT_ID AND Adresse.TYPE_ADRE_CODE ='COR'
			 inner join Talent on Affaire.TALE_ID = TALENT.TALE_ID
			 Where  Affaire.SOCI_CODE =@SociCode
			 
			 --@TALE_ID
			 AND (@TALE_ID= '0' or Affaire.TALE_ID=@TALE_ID )
			 --@AFFA_AGIN_COUR_COD1
			 AND (isnull(@AFFA_AGIN_COUR_COD1,'') = ''  or AFFA_AGIN_COUR_COD1=@AFFA_AGIN_COUR_COD1 )
			 AND Contrat.COTY_CODE='RES'
			 AND Contractant.CONT_NOM LIKE @CONT_NOM
			 ORDER BY TALE_PSEU_NOM,Affaire.AFFA_ID
		 END
		  --Case "affaire"
         --strFind = strFind & " ( AFFA_LIBE LIKE '" & tabListe(l, 1) & "' ) AND "
		ELSE IF isnull(@AFFA_LIBE,'') <> ''
		BEGIN 
			SELECT
			TALE_PSEU_NOM,TALE_PSEU_PREN,AFFA_LIBE,Affaire.AFFA_ID,CATE_OEUV_LIBE,SEAC_LIBE,METI_LIBE ,ACTI_LIBE, CONT_NOM,ADRE_TEL,
			 COTR_COMM 
			 FROM Contrat 
			 inner join Affaire on Affaire.AFFA_ID=Contrat.AFFA_ID AND Affaire.SOCI_CODE=Contrat.SOCI_CODE
			 LEFT OUTER JOIN Categorie_Oeuvre on Affaire.CATE_OEUV_CODE=Categorie_Oeuvre.CATE_OEUV_CODE
			 LEFT OUTER JOIN Secteur_Activite on Affaire.SEAC_CODE=Secteur_Activite.SEAC_CODE
			 LEFT OUTER JOIN Metier on Affaire.METI_CODE=Metier.METI_CODE
			 LEFT OUTER JOIN Activite on Affaire.ACTI_CODE=Activite.ACTI_CODE
			 inner join contractant on Affaire.AFFA_CONT_COUR_ID=CONTRACTANT.CONT_ID
			 LEFT OUTER JOIN adresse on Affaire.AFFA_CONT_COUR_ID=Adresse.CONT_ID AND Adresse.TYPE_ADRE_CODE ='COR'
			 inner join Talent on Affaire.TALE_ID = TALENT.TALE_ID
			 Where  Affaire.SOCI_CODE =@SociCode
			 
			 --@TALE_ID
			 AND (@TALE_ID= '0' or Affaire.TALE_ID=@TALE_ID )
			 --@AFFA_AGIN_COUR_COD1
			 AND (isnull(@AFFA_AGIN_COUR_COD1,'') = ''  or AFFA_AGIN_COUR_COD1=@AFFA_AGIN_COUR_COD1 )
			 AND Contrat.COTY_CODE='RES'
			 AND AFFA_LIBE LIKE @AFFA_LIBE
			 ORDER BY TALE_PSEU_NOM,Affaire.AFFA_ID
		 END
		 --Case "prenom"
         --strFind = strFind & " ( Talent.TALE_PSEU_PREN LIKE '" & tabListe(l, 1) & "' ) AND "
		ELSE IF isnull(@TALE_PSEU_PREN,'') <> ''
		BEGIN 
			SELECT
			TALE_PSEU_NOM,TALE_PSEU_PREN,AFFA_LIBE,Affaire.AFFA_ID,CATE_OEUV_LIBE,SEAC_LIBE,METI_LIBE ,ACTI_LIBE, CONT_NOM,ADRE_TEL,
			 COTR_COMM 
			 FROM Contrat 
			 inner join Affaire on Affaire.AFFA_ID=Contrat.AFFA_ID AND Affaire.SOCI_CODE=Contrat.SOCI_CODE
			 LEFT OUTER JOIN Categorie_Oeuvre on Affaire.CATE_OEUV_CODE=Categorie_Oeuvre.CATE_OEUV_CODE
			 LEFT OUTER JOIN Secteur_Activite on Affaire.SEAC_CODE=Secteur_Activite.SEAC_CODE
			 LEFT OUTER JOIN Metier on Affaire.METI_CODE=Metier.METI_CODE
			 LEFT OUTER JOIN Activite on Affaire.ACTI_CODE=Activite.ACTI_CODE
			 inner join contractant on Affaire.AFFA_CONT_COUR_ID=CONTRACTANT.CONT_ID
			 LEFT OUTER JOIN adresse on Affaire.AFFA_CONT_COUR_ID=Adresse.CONT_ID AND Adresse.TYPE_ADRE_CODE ='COR'
			 inner join Talent on Affaire.TALE_ID = TALENT.TALE_ID
			 Where  Affaire.SOCI_CODE =@SociCode
			 
			 --@TALE_ID
			 AND (@TALE_ID= '0' or Affaire.TALE_ID=@TALE_ID )
			 --@AFFA_AGIN_COUR_COD1
			 AND (isnull(@AFFA_AGIN_COUR_COD1,'') = ''  or AFFA_AGIN_COUR_COD1=@AFFA_AGIN_COUR_COD1 )
			 AND Contrat.COTY_CODE='RES'
			 AND Talent.TALE_PSEU_PREN LIKE @TALE_PSEU_PREN
			 ORDER BY TALE_PSEU_NOM,Affaire.AFFA_ID
		 END
		  --Case "IdAffaire"
         --strFind = strFind & " ( AFFAIRE.AFFA_ID =" & tabListe(l, 1) & " ) AND "
		ELSE IF @AFFA_ID <> '0'
		BEGIN 
			SELECT
			TALE_PSEU_NOM,TALE_PSEU_PREN,AFFA_LIBE,Affaire.AFFA_ID,CATE_OEUV_LIBE,SEAC_LIBE,METI_LIBE ,ACTI_LIBE, CONT_NOM,ADRE_TEL,
			 COTR_COMM 
			 FROM Contrat 
			 inner join Affaire on Affaire.AFFA_ID=Contrat.AFFA_ID AND Affaire.SOCI_CODE=Contrat.SOCI_CODE
			 LEFT OUTER JOIN Categorie_Oeuvre on Affaire.CATE_OEUV_CODE=Categorie_Oeuvre.CATE_OEUV_CODE
			 LEFT OUTER JOIN Secteur_Activite on Affaire.SEAC_CODE=Secteur_Activite.SEAC_CODE
			 LEFT OUTER JOIN Metier on Affaire.METI_CODE=Metier.METI_CODE
			 LEFT OUTER JOIN Activite on Affaire.ACTI_CODE=Activite.ACTI_CODE
			 inner join contractant on Affaire.AFFA_CONT_COUR_ID=CONTRACTANT.CONT_ID
			 LEFT OUTER JOIN adresse on Affaire.AFFA_CONT_COUR_ID=Adresse.CONT_ID AND Adresse.TYPE_ADRE_CODE ='COR'
			 inner join Talent on Affaire.TALE_ID = TALENT.TALE_ID
			 Where  Affaire.SOCI_CODE =@SociCode
			 
			 --@TALE_ID
			 AND (@TALE_ID= '0' or Affaire.TALE_ID=@TALE_ID )
			 --@AFFA_AGIN_COUR_COD1
			 AND (isnull(@AFFA_AGIN_COUR_COD1,'') = ''  or AFFA_AGIN_COUR_COD1=@AFFA_AGIN_COUR_COD1 )
			 AND Contrat.COTY_CODE='RES'
			 AND AFFAIRE.AFFA_ID = @AFFA_ID
			 ORDER BY TALE_PSEU_NOM,Affaire.AFFA_ID
		 END
		 		
END