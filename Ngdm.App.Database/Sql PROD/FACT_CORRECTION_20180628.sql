

select  Facture_Remuneration.*  
into #fact
from  Echeance inner join Affaire on Affaire.AFFA_ID = Echeance.AFFA_ID
inner join type_remuneration on Echeance.TYPE_REMU_CODE = type_remuneration.TYPE_REMU_CODE
inner join Talent on Talent.TALE_ID = Affaire.TALE_ID
inner join Facture_Remuneration on echeance.ECHE_ID  = Facture_Remuneration.ECHE_ID
left JOIN TVA_TALENT ON TVA_TALENT.TTVA_CODE = type_remuneration.TTVA_CODE and TVA_TALENT.TVA_Tale_ID = Talent.TALE_ID
where 
(TVA_TALENT.TVA_Tale_ID is null) -- jamais de TVA
-- non soldee
and ECHE_TALE_SOLD  <>  0
AND (
convert(DATETIME, ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
OR convert(DATETIME, ECHE_DATE_MODI, 102) >=  convert(DATETIME, '2018-01-01', 102)
)
and Echeance.SOCI_CODE = '001'
and (Echeance.TTVA_CODE is not null)
and talent.TALE_TVA = 'N'
--and echeance.affa_id = 19990130005
order by Echeance.AFFA_ID, Echeance.ECHE_RANG

	
select  Facture_Remuneration.*  
INTO Facture_Remuneration_20180628
from Facture_Remuneration 
inner join #fact on #fact.fare_id  = Facture_Remuneration.fare_id 


	/*CORRECTIF*/

update  Facture_Remuneration
set 
	Facture_Remuneration.TTVA_CODE = NULL,
  Facture_Remuneration.FARE_TVA_TAUX = 0.00, 
 Facture_Remuneration.FARE_MONT_TVA = 0.00, 
 Facture_Remuneration.FARE_MONT_TTC=  ISNULL(Facture_Remuneration.FARE_MONT_BRUT_HT,0) - 
 ISNULL(Facture_Remuneration.FARE_CSG_DEDU,0) - ISNULL(Facture_Remuneration.FARE_CSG_NON_DEDU,0) - ISNULL(Facture_Remuneration.FARE_RDS_NON_DEDU,0) 
 - ISNULL(Facture_Remuneration.FARE_PLLT_SOCI_CONT_ADDI,0) - ISNULL(Facture_Remuneration.FARE_COTI_MALA_MAJO,0)
 from Facture_Remuneration
inner join  Facture_Remuneration_20180628 on Facture_Remuneration_20180628.fare_id = Facture_Remuneration.fare_id




select  Echeance.*  
into #eche
from  Echeance inner join Affaire on Affaire.AFFA_ID = Echeance.AFFA_ID
inner join type_remuneration on Echeance.TYPE_REMU_CODE = type_remuneration.TYPE_REMU_CODE
inner join Talent on Talent.TALE_ID = Affaire.TALE_ID
left JOIN TVA_TALENT ON TVA_TALENT.TTVA_CODE = type_remuneration.TTVA_CODE and TVA_TALENT.TVA_Tale_ID = Talent.TALE_ID
where 
(TVA_TALENT.TVA_Tale_ID is null) -- jamais de TVA
-- non soldee
and ECHE_TALE_SOLD  <>  0
AND (
convert(DATETIME, ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
OR convert(DATETIME, ECHE_DATE_MODI, 102) >=  convert(DATETIME, '2018-01-01', 102)
)
and Echeance.SOCI_CODE = '001'
and (Echeance.TTVA_CODE is not null)
and talent.TALE_TVA = 'N'
--and echeance.affa_id = 19990130005
order by Echeance.AFFA_ID, Echeance.ECHE_RANG




-- SAUVEGARDE DES ECHEANCES A RECTIFIER
select  Echeance.* 
INTO Echeance_20180628
from Echeance
inner join (select distinct eche_id from #eche)  eche 
on eche.eche_id = Echeance.eche_id


update Echeance
SET 
ECHE_TALE_ASSU_TVA = 'N',
TTVA_CODE = null,
ECHE_TALE_TAUX_TVA  = 0,
ECHE_FARE_MONT_TVA = 0 
from Echeance
inner join (select distinct eche_id from Echeance_20180628) 
as eche  on eche.eche_id = Echeance.eche_id
