--DECLARE @Soldee varchar(10) = 'SOLDEE';
DECLARE @Soldee varchar(10) = 'NON SOLDEE';
        --public const string STI_PLAFOND_ANNEE_EN_COURS = "PLAFOND_TVA_ANNEE_EN_COURS";          //correspond a psysPlafondTVAAnneeEnCours
        --public const string STI_PLAFOND_ANNEE_PRECEDENTE = "PLAFOND_TVA_ANNEE_PRECEDENTE";  

DECLARE @plafondAnneeEnCours  decimal;
DECLARE @plafondAnneePrec  decimal;


SELECT @plafondAnneeEnCours = CAST(PASY_DONN AS decimal) FROM PARAMETRES_SYSTEME 
WHERE PASY_NOM_DONN = 'PLAFOND_TVA_ANNEE_EN_COURS';

SELECT @plafondAnneePrec = CAST(PASY_DONN AS decimal) FROM PARAMETRES_SYSTEME 
WHERE PASY_NOM_DONN = 'PLAFOND_TVA_ANNEE_PRECEDENTE';

           

select  
'Jamais de TVA sur des échéance de talents non résidents en France' as Anomalie
,echeance.ECHE_DATE_CREA, echeance.ECHE_DATE_MODI, echeance.ECHE_ID, 
echeance.ECHE_RANG, echeance.TALE_ID, echeance.ECHE_FARE_DATE_EXIG, echeance.ECHE_TALE_SOLD,
 echeance.AFFA_ID, Echeance.ECHE_TALE_TAUX_TVA, echeance.SOCI_CODE  
	from 
Talent   
inner join Echeance on Echeance.TALE_ID = Talent.TALE_ID
where ISNULL(Talent.TALE_RESI_FRAN, 'N') = 'N'
and isnull(Echeance.ECHE_TALE_TAUX_TVA,0) != 0
and ISNULL(talent.TALE_DCD, 'N') = 'N'
and convert(DATETIME, Echeance.ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
and CASE WHEN ISNULL(echeance.ECHE_TALE_SOLD, 0) = 0  THEN 'SOLDEE' ELSE 'NON SOLDEE' END  = @Soldee

UNION

select
'Jamais de TVA sur des échéances DROIT AUTEUR non opté pour la tva et résid. FR' as Anomalie
,echeance.ECHE_DATE_CREA, echeance.ECHE_DATE_MODI, echeance.ECHE_ID, 
echeance.ECHE_RANG, echeance.TALE_ID, echeance.ECHE_FARE_DATE_EXIG, echeance.ECHE_TALE_SOLD,
 echeance.AFFA_ID, Echeance.ECHE_TALE_TAUX_TVA, echeance.SOCI_CODE  
from Echeance 
inner join Talent on Echeance.TALE_ID = Talent.TALE_ID
where echeance.TYPE_REMU_CODE = 'DA'
and ISNULL(Talent.TALE_RESI_FRAN, 'N') = 'O'
and ISNULL(Talent.TALE_TVA, 'N') = 'N'
and isnull(Echeance.ECHE_TALE_TAUX_TVA,0) != 0
and talent.TALE_DCD = 'N'
and convert(DATETIME, Echeance.ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
and CASE WHEN ISNULL(echeance.ECHE_TALE_SOLD, 0) = ISNULL(echeance.ECHE_TALE_MONT, 0)   THEN 'NON SOLDEE' ELSE 'SOLDEE' END = @Soldee AND ISNULL(echeance.ECHE_TALE_MONT, 0) != 0


UNION

select
'Jamais d''échéance sans TVA sur des échéances DROIT AUTEUR qui a opté pour la tva et résid. FR' as Anomalie
,echeance.ECHE_DATE_CREA, echeance.ECHE_DATE_MODI, echeance.ECHE_ID, 
echeance.ECHE_RANG, echeance.TALE_ID, echeance.ECHE_FARE_DATE_EXIG, echeance.ECHE_TALE_SOLD,
 echeance.AFFA_ID, Echeance.ECHE_TALE_TAUX_TVA, echeance.SOCI_CODE  
from Echeance 
inner join Talent on Echeance.TALE_ID = Talent.TALE_ID
where ISNULL(Talent.TALE_RESI_FRAN, 'N') = 'O'
and echeance.TYPE_REMU_CODE = 'DA'
and ISNULL(Talent.TALE_TVA, 'N') = 'O'
and isnull(Echeance.ECHE_TALE_TAUX_TVA,0) = 0
and talent.TALE_DCD = 'N'
and convert(DATETIME, Echeance.ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
and CASE WHEN ISNULL(echeance.ECHE_TALE_SOLD, 0) = ISNULL(echeance.ECHE_TALE_MONT, 0)   THEN 'NON SOLDEE' ELSE 'SOLDEE' END = @Soldee AND ISNULL(echeance.ECHE_TALE_MONT, 0) != 0



select
'Jamais d''échéance NON DROIT AUTEUR avec TVA si talent résid. FR et pas dépassé ni le plafond Y-1 ni le plafond Y  ' as Anomalie,
Talent.TALE_PSEU_NOM, Talent.TALE_PSEU_PREN
,echeance.ECHE_DATE_CREA, echeance.ECHE_DATE_MODI, echeance.ECHE_ID, 
echeance.ECHE_RANG, echeance.TALE_ID, echeance.ECHE_FARE_DATE_EXIG, echeance.ECHE_TALE_SOLD,
 echeance.AFFA_ID, Echeance.ECHE_TALE_TAUX_TVA
 , ISNULL(TVA_TALENT_COMPTEUR_EN_COURS.TVAT_MONT, 0) as TvaCompteurEnCours,  @plafondAnneeEnCours as PlafondEnCours
 , ISNULL(TVA_TALENT_COMPTEUR_PREC.TVAT_MONT, 0) as TvaCompteurPrec,  @plafondAnneePrec as PlafondPrec, 
  echeance.SOCI_CODE  
from Echeance 
inner join Talent on Echeance.TALE_ID = Talent.TALE_ID
left join TVA_TALENT_COMPTEUR AS TVA_TALENT_COMPTEUR_EN_COURS on TVA_TALENT_COMPTEUR_EN_COURS.TVAT_ANNE = 2018 
and TVA_TALENT_COMPTEUR_EN_COURS.SOCI_CODE = Talent.SOCI_CODE
and TVA_TALENT_COMPTEUR_EN_COURS.TALE_ID = Talent.TALE_ID
left join TVA_TALENT_COMPTEUR AS TVA_TALENT_COMPTEUR_PREC on TVA_TALENT_COMPTEUR_PREC.TVAT_ANNE = 2017 
and TVA_TALENT_COMPTEUR_PREC.SOCI_CODE = Talent.SOCI_CODE
and TVA_TALENT_COMPTEUR_PREC.TALE_ID = Talent.TALE_ID
where ISNULL(Talent.TALE_RESI_FRAN, 'N') = 'O' -- talent résid.
and echeance.TYPE_REMU_CODE != 'DA' -- échéance NON DROIT AUTEUR 
and isnull(Echeance.ECHE_TALE_TAUX_TVA,0) > 0 -- avec TVA
and talent.TALE_DCD = 'N'
and (
ISNULL(TVA_TALENT_COMPTEUR_PREC.TVAT_MONT, 0) <  @plafondAnneePrec  --pas dépassé le plafond Y-1
and
ISNULL(TVA_TALENT_COMPTEUR_EN_COURS.TVAT_MONT, 0) <  @plafondAnneeEnCours )  --pas dépassé le plafond Y

and convert(DATETIME, Echeance.ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
and CASE WHEN ISNULL(echeance.ECHE_TALE_SOLD, 0) = ISNULL(echeance.ECHE_TALE_MONT, 0)   THEN 'NON SOLDEE' ELSE 'SOLDEE' END = @Soldee AND ISNULL(echeance.ECHE_TALE_MONT, 0) != 0



select
'Jamais d''échéance NON DROIT AUTEUR sans TVA si talent résid. FR et dépassé le plafond Y-1' as Anomalie,
Talent.TALE_PSEU_NOM, Talent.TALE_PSEU_PREN
,echeance.ECHE_DATE_CREA, echeance.ECHE_DATE_MODI, echeance.ECHE_ID, echeance.TYPE_REMU_CODE,
echeance.ECHE_RANG, echeance.TALE_ID, echeance.ECHE_FARE_DATE_EXIG, echeance.ECHE_TALE_SOLD,
 echeance.AFFA_ID, Echeance.ECHE_TALE_TAUX_TVA
 , ISNULL(TVA_TALENT_COMPTEUR_EN_COURS.TVAT_MONT, 0) as TvaCompteurEnCours,  @plafondAnneeEnCours as PlafondEnCours
 , ISNULL(TVA_TALENT_COMPTEUR_PREC.TVAT_MONT, 0) as TvaCompteurPrec,  @plafondAnneePrec as PlafondPrec, 
  echeance.SOCI_CODE  
from Echeance 
inner join Type_remuneration on Type_remuneration.TYPE_REMU_CODE = echeance.TYPE_REMU_CODE 
inner join Talent on Echeance.TALE_ID = Talent.TALE_ID
left join TVA_TALENT_COMPTEUR AS TVA_TALENT_COMPTEUR_EN_COURS on TVA_TALENT_COMPTEUR_EN_COURS.TVAT_ANNE = 2018 
and TVA_TALENT_COMPTEUR_EN_COURS.SOCI_CODE = Talent.SOCI_CODE
and TVA_TALENT_COMPTEUR_EN_COURS.TALE_ID = Talent.TALE_ID
left join TVA_TALENT_COMPTEUR AS TVA_TALENT_COMPTEUR_PREC on TVA_TALENT_COMPTEUR_PREC.TVAT_ANNE = 2017 
and TVA_TALENT_COMPTEUR_PREC.SOCI_CODE = Talent.SOCI_CODE
and TVA_TALENT_COMPTEUR_PREC.TALE_ID = Talent.TALE_ID
where ISNULL(Talent.TALE_RESI_FRAN, 'N') = 'O' -- talent résid.
and echeance.TYPE_REMU_CODE != 'DA' -- échéance NON DROIT AUTEUR 
and Type_remuneration.TTVA_CODE IS NOT NULL -- Non IT, PF, SL
and isnull(Echeance.ECHE_TALE_TAUX_TVA,0) = 0 -- avec TVA
and talent.TALE_DCD = 'N'

and (
ISNULL(TVA_TALENT_COMPTEUR_PREC.TVAT_MONT, 0) >=  @plafondAnneePrec  --pas dépassé le plafond Y-1
OR
ISNULL(TVA_TALENT_COMPTEUR_EN_COURS.TVAT_MONT, 0) >=  @plafondAnneeEnCours )  --pas dépassé le plafond Y

and convert(DATETIME, Echeance.ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
and CASE WHEN ISNULL(echeance.ECHE_TALE_SOLD, 0) = ISNULL(echeance.ECHE_TALE_MONT, 0)   THEN 'NON SOLDEE' ELSE 'SOLDEE' END = @Soldee AND ISNULL(echeance.ECHE_TALE_MONT, 0) != 0