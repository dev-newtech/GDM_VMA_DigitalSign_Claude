

select Affectation.ENCA_DATE_CREA,  Affectation.ENCA_COMP_GENE, Affectation.ENCA_COMP_AUXI,
 tal_affect.AYAN_NOM as tal_affect,
tal_eche.AYAN_ID,  tal_eche.AYAN_NOM as talent_echeance,
 Echeance.ECHE_TIER_PAYE  as ayant_eche, Echeance.affa_id, Echeance.ECHE_RANG,
 Affectation.ENCA_TYPE, Affectation.FACT_NUME
from  Affectation 
inner join Mvt_fond on Mvt_fond.MVTF_NUME_OPER = Affectation.MVTF_NUME_OPER
INNER JOIN ECHEANCE ON ECHEANCE.ECHE_RANG = Affectation.ECHE_RANG
and ECHEANCE.AFFA_ID = Affectation.AFFA_ID and ECHEANCE.SOCI_CODE = Affectation.SOCI_CODE
left JOIN ayant_droit tal_eche on tal_eche.AYAN_ID = ECHEANCE.ECHE_TIER_PAYE
left JOIN ayant_droit tal_affect on tal_affect.AYAN_ID = Affectation.ENCA_COMP_AUXI
where 
 Affectation.ENCA_COMP_AUXI is not null
and ISNUMERIC(affectation.ENCA_COMP_AUXI) = 1 
and affectation.ENCA_COMP =   'N'
and affectation.tymo_code ='VDC' 
and affectation.soci_code='001'
and affectation.ENCA_TYPE='TAL'
 AND ENCA_COMP_GENE = '460'
  AND Echeance.ECHE_TIER_PAYE is  not null
  AND Affectation.ENCA_COMP_AUXI != cast(tal_eche.AYAN_ID as varchar)
--and Mvt_fond.MVTF_NUME_OPER = '20181204080'
order by tal_eche.AYAN_NOM



select Affectation.ENCA_DATE_CREA,  Affectation.ENCA_COMP_GENE, Affectation.ENCA_COMP_AUXI,
 tal_affect.TALE_PSEU_NOM as tal_affect,
tal_eche.TALE_ID,  tal_eche.TALE_PSEU_NOM as talent_echeance,
 Echeance.ECHE_TIER_PAYE  as ayant_eche, Echeance.affa_id, Echeance.ECHE_RANG,
 Affectation.ENCA_TYPE, Affectation.FACT_NUME
from  Affectation 
inner join Mvt_fond on Mvt_fond.MVTF_NUME_OPER = Affectation.MVTF_NUME_OPER
INNER JOIN ECHEANCE ON ECHEANCE.ECHE_RANG = Affectation.ECHE_RANG
and ECHEANCE.AFFA_ID = Affectation.AFFA_ID and ECHEANCE.SOCI_CODE = Affectation.SOCI_CODE
left JOIN Talent tal_eche on tal_eche.TALE_ID = ECHEANCE.TALE_ID
left JOIN Talent tal_affect on tal_affect.TALE_ID = Affectation.ENCA_COMP_AUXI
where 
 Affectation.ENCA_COMP_AUXI is not null
and ISNUMERIC(affectation.ENCA_COMP_AUXI) = 1 
and affectation.ENCA_COMP =   'N'
and affectation.tymo_code ='VDC' 
and affectation.soci_code='001'
and affectation.ENCA_TYPE='TAL'
-- AND ENCA_COMP_GENE = '460'
  AND Echeance.ECHE_TIER_PAYE is  null
  AND Affectation.ENCA_COMP_AUXI != cast(tal_eche.TALE_ID as varchar)
--and Mvt_fond.MVTF_NUME_OPER = '20190300469'
order by tal_eche.TALE_PSEU_NOM


 
update Affectation
SET 
Affectation.ENCA_COMP_GENE= case when Echeance.ECHE_TIER_PAYE is null THEN 460
ELSE 461 END ,
Affectation.ENCA_COMP_AUXI = case when Echeance.ECHE_TIER_PAYE is null THEN tal_eche.AYAN_ID
ELSE Echeance.ECHE_TIER_PAYE END ,
Affectation.FACT_NUME = case when Facture_Remuneration.FARE_ID is null THEN ECHE_FARE_NUME ELSE Affectation.FACT_NUME  END
from  Affectation 
inner join Mvt_fond on Mvt_fond.MVTF_NUME_OPER = Affectation.MVTF_NUME_OPER
INNER JOIN ECHEANCE ON ECHEANCE.ECHE_RANG = Affectation.ECHE_RANG
and ECHEANCE.AFFA_ID = Affectation.AFFA_ID and ECHEANCE.SOCI_CODE = Affectation.SOCI_CODE
left join Facture_Remuneration on Facture_Remuneration.ECHE_ID = ECHEANCE.ECHE_ID 
and replace(Facture_Remuneration.FARE_NUME, '*', '') = replace(affectation.FACT_NUME, '*', '') 
left JOIN ayant_droit tal_eche on tal_eche.AYAN_ID = ECHEANCE.ECHE_TIER_PAYE
left JOIN ayant_droit tal_affect on tal_affect.AYAN_ID = Affectation.ENCA_COMP_AUXI
where 
 Affectation.ENCA_COMP_AUXI is not null
and ISNUMERIC(affectation.ENCA_COMP_AUXI) = 1 
and affectation.ENCA_COMP =   'N'
and affectation.tymo_code ='VDC' 
and affectation.soci_code='001'
and affectation.ENCA_TYPE='TAL'
 AND ENCA_COMP_GENE = '460'
  AND Echeance.ECHE_TIER_PAYE is  not null
  AND Affectation.ENCA_COMP_AUXI != cast(tal_eche.AYAN_ID as varchar)
--and Mvt_fond.MVTF_NUME_OPER = '20181204080'
  
update Affectation

SET 
Affectation.ENCA_COMP_GENE= case when Echeance.ECHE_TIER_PAYE is null THEN 460
ELSE 461 END ,
Affectation.ENCA_COMP_AUXI = case when Echeance.ECHE_TIER_PAYE is null THEN tal_eche.TALE_ID
ELSE Echeance.ECHE_TIER_PAYE END ,
Affectation.FACT_NUME = case when Facture_Remuneration.FARE_ID is null  THEN ECHE_FARE_NUME ELSE Affectation.FACT_NUME  END
from  Affectation 
inner join Mvt_fond on Mvt_fond.MVTF_NUME_OPER = Affectation.MVTF_NUME_OPER
INNER JOIN ECHEANCE ON ECHEANCE.ECHE_RANG = Affectation.ECHE_RANG
and ECHEANCE.AFFA_ID = Affectation.AFFA_ID and ECHEANCE.SOCI_CODE = Affectation.SOCI_CODE

left join Facture_Remuneration on Facture_Remuneration.ECHE_ID = ECHEANCE.ECHE_ID
and replace(Facture_Remuneration.FARE_NUME, '*', '') = replace(affectation.FACT_NUME, '*', '') 

left JOIN Talent tal_eche on tal_eche.TALE_ID = ECHEANCE.TALE_ID
left JOIN Talent tal_affect on tal_affect.TALE_ID = Affectation.ENCA_COMP_AUXI
where 
 Affectation.ENCA_COMP_AUXI is not null
and ISNUMERIC(affectation.ENCA_COMP_AUXI) = 1 
and affectation.ENCA_COMP =   'N'
and affectation.tymo_code ='VDC' 
and affectation.soci_code='001'
and affectation.ENCA_TYPE='TAL'
 --AND ENCA_COMP_GENE = '460'
  AND Echeance.ECHE_TIER_PAYE is  null
  AND Affectation.ENCA_COMP_AUXI != cast(tal_eche.TALE_ID as varchar)