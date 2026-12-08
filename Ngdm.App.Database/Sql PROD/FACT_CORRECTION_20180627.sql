

-- 022 Sql doit renvoyer aucune ligne
-- On ne doit trouver aucune Facture_Remuneration 
-- non assujetti et posséde TTVA_CODE 


drop table  #fact

	/*generique   Facture_Remuneration */
select 
FARE_ID, FARE_MONT_BRUT_HT, FARE_COMP,  Facture_Remuneration.TTVA_CODE, 
  FARE_TVA_TAUX, 0.00 AS FARE_TVA_TAUX_NEW, 
 FARE_MONT_TVA, 0.00 AS FARE_MONT_TVA_NEW, 
 FARE_MONT_TTC, ISNULL(FARE_MONT_BRUT_HT,0) - 
 ISNULL(FARE_CSG_DEDU,0) - ISNULL(FARE_CSG_NON_DEDU,0) - ISNULL(FARE_RDS_NON_DEDU,0) 
 - ISNULL(FARE_PLLT_SOCI_CONT_ADDI,0) - ISNULL(FARE_COTI_MALA_MAJO,0) AS FARE_MONT_TTC_NEW

  into #fact
from Facture_Remuneration
inner join Echeance on echeance.ECHE_ID  = Facture_Remuneration.ECHE_ID
where ISNULL(FARE_ASSU_TVA, 'N') ='N'
and Facture_Remuneration.TTVA_CODE is not null
and Facture_Remuneration.SOCI_CODE = '001'
order by Facture_Remuneration.FARE_DATE_CREA


	
select  Facture_Remuneration.*  
INTO Facture_Remuneration_20180627_01
from Facture_Remuneration 
inner join #fact on #fact.fare_id  = Facture_Remuneration.fare_id 


	/*CORRECTIF*/
	/*
update  Facture_Remuneration
set 
	Facture_Remuneration.TTVA_CODE = NULL,
  Facture_Remuneration.FARE_TVA_TAUX = 0.00, 
 Facture_Remuneration.FARE_MONT_TVA = 0.00, 
 Facture_Remuneration.FARE_MONT_TTC=  ISNULL(Facture_Remuneration.FARE_MONT_BRUT_HT,0) - 
 ISNULL(Facture_Remuneration.FARE_CSG_DEDU,0) - ISNULL(Facture_Remuneration.FARE_CSG_NON_DEDU,0) - ISNULL(Facture_Remuneration.FARE_RDS_NON_DEDU,0) 
 - ISNULL(Facture_Remuneration.FARE_PLLT_SOCI_CONT_ADDI,0) - ISNULL(Facture_Remuneration.FARE_COTI_MALA_MAJO,0)
 from Facture_Remuneration
inner join  Facture_Remuneration_20180627_01 on Facture_Remuneration_20180627_01.fare_id = Facture_Remuneration.fare_id
*/

 --########################################################################


-- 024 Sql doit renvoyer aucune ligne
-- les facture dont le talent/echeance est non assujetti et sont assujetties

drop table  #fact

	/*generique   Facture_Remuneration */
select  Facture_Remuneration.eche_id, Facture_Remuneration.fare_id,  Facture_Remuneration.fare_nume, 
  Facture_Remuneration.fare_stat,  Facture_Remuneration.FARE_DATE_CREA, Talent.TALE_TVA, 
echeance.ECHE_TALE_ASSU_TVA, Facture_Remuneration.FARE_ASSU_TVA,
Echeance.TTVA_CODE,Facture_Remuneration.TTVA_CODE as TVA_CODE_FARE,  Echeance.ECHE_TALE_TAUX_TVA,
FARE_MONT_BRUT_HT, FARE_COMP,  
  FARE_TVA_TAUX, 0.00 AS FARE_TVA_TAUX_NEW, 
 FARE_MONT_TVA, 0.00 AS FARE_MONT_TVA_NEW, 
 FARE_MONT_TTC, ISNULL(FARE_MONT_BRUT_HT,0) - 
 ISNULL(FARE_CSG_DEDU,0) - ISNULL(FARE_CSG_NON_DEDU,0) - ISNULL(FARE_RDS_NON_DEDU,0) 
 - ISNULL(FARE_PLLT_SOCI_CONT_ADDI,0) - ISNULL(FARE_COTI_MALA_MAJO,0) AS FARE_MONT_TTC_NEW 
  into #fact
from Facture_Remuneration
inner join Echeance on echeance.ECHE_ID  = Facture_Remuneration.ECHE_ID  AND ISNULL(echeance.ECHE_TALE_ASSU_TVA, 'N') = 'N'
inner join affaire on affaire.affa_id = echeance.affa_id
inner join Talent on affaire.tale_id = Talent.tale_id  AND ISNULL(Talent.TALE_TVA, 'N') = 'N'
where FARE_ASSU_TVA = 'O'
and Facture_Remuneration.soci_code = '001'
and convert(DATETIME, FARE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
order by Facture_Remuneration.FARE_DATE_CREA
	
select  Facture_Remuneration.*  
INTO Facture_Remuneration_20180627_02
from Facture_Remuneration 
inner join #fact on #fact.fare_id  = Facture_Remuneration.fare_id 

/*
update  Facture_Remuneration
set 
Facture_Remuneration.FARE_ASSU_TVA = 'N',
	Facture_Remuneration.TTVA_CODE = NULL,
  Facture_Remuneration.FARE_TVA_TAUX = 0.00, 
 Facture_Remuneration.FARE_MONT_TVA = 0.00, 
 Facture_Remuneration.FARE_MONT_TTC=  ISNULL(Facture_Remuneration.FARE_MONT_BRUT_HT,0) - 
 ISNULL(Facture_Remuneration.FARE_CSG_DEDU,0) - ISNULL(Facture_Remuneration.FARE_CSG_NON_DEDU,0) 
 - ISNULL(Facture_Remuneration.FARE_RDS_NON_DEDU,0) 
 - ISNULL(Facture_Remuneration.FARE_PLLT_SOCI_CONT_ADDI,0) - ISNULL(Facture_Remuneration.FARE_COTI_MALA_MAJO,0)
from Facture_Remuneration
inner join  Facture_Remuneration_20180627_02 on Facture_Remuneration_20180627_02.fare_id = Facture_Remuneration.fare_id
*/
-- 025 Sql doit renvoyer aucune ligne
-- les echéances dont le talent/echeance est non assujetti et qui dont des factures sont assujetties

-- #############################################################

-- SAUVEGARDE DES ECHEANCES A RECTIFIER
select  Echeance.* 
INTO Echeance_20180627_01
from Echeance
inner join (select distinct eche_id from Facture_Remuneration_20180627_01)  eche on eche.eche_id = Echeance.eche_id

select  Echeance.* 
INTO Echeance_20180627_02
from Echeance
inner join (select distinct eche_id from Facture_Remuneration_20180627_02)  eche on eche.eche_id = Echeance.eche_id
