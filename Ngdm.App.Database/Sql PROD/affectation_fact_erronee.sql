

select  affectation.FACT_NUME, Facture_Remuneration.FARE_NUME, ECHEANCE.ECHE_FARE_NUME,
Affectation.ENCA_DATE_CREA,   *from Affectation
INNER JOIN ECHEANCE ON ECHEANCE.ECHE_RANG = Affectation.ECHE_RANG
and ECHEANCE.AFFA_ID = Affectation.AFFA_ID and ECHEANCE.SOCI_CODE = Affectation.SOCI_CODE
left join Facture_Remuneration on Facture_Remuneration.ECHE_ID = ECHEANCE.ECHE_ID
and  replace(Facture_Remuneration.FARE_NUME, '*', '') = replace(affectation.FACT_NUME, '*', '')
where affectation.ENCA_TYPE='TAL'
and ECHEANCE.SOCI_CODE = '001'
and affectation.ENCA_COMP =   'N'
and Facture_Remuneration.FARE_ID is null
order by Affectation.ENCA_DATE_CREA desc


update Affectation
set Affectation.FACT_NUME =  ECHEANCE.ECHE_FARE_NUME
from Affectation
INNER JOIN ECHEANCE ON ECHEANCE.ECHE_RANG = Affectation.ECHE_RANG
and ECHEANCE.AFFA_ID = Affectation.AFFA_ID and ECHEANCE.SOCI_CODE = Affectation.SOCI_CODE
left join Facture_Remuneration on Facture_Remuneration.ECHE_ID = ECHEANCE.ECHE_ID
and  replace(Facture_Remuneration.FARE_NUME, '*', '') = replace(affectation.FACT_NUME, '*', '')
where affectation.ENCA_TYPE='TAL'
and ECHEANCE.SOCI_CODE = '001'
and affectation.ENCA_COMP =   'N'
and Facture_Remuneration.FARE_ID is null

