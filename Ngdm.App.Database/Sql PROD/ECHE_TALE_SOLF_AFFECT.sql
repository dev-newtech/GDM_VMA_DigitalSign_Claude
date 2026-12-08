select echeance.eche_id, affectation.ENCA_DATE_CREA,   
affectation.ENCA_BRUT, affectation.ENCA_AJT_MONT,
echeance.ECHE_TALE_MONT,  
echeance.ECHE_TALE_CUMU,
echeance.ECHE_TALE_SOLD,   affectation.MVTF_NUME_OPER
from  echeance 
inner join affectation on affectation.ECHE_RANG = echeance. ECHE_RANG
and affectation.AFFA_ID = echeance.AFFA_ID
where affectation.ENCA_AJT_MONT * -1  = echeance.ECHE_TALE_SOLD
and affectation.ENCA_TYPE = 'TAL'
AND ISNULL(affectation.ENCA_AJT_MONT, 0) >= 1
and affectation.ENCA_COMP = 'N'
order by affectation.ENCA_DATE_CREA



UPDATE affectation
SET affectation.ENCA_BRUT = affectation.ENCA_BRUT- affectation.ENCA_AJT_MONT
from  echeance 
inner join affectation on affectation.ECHE_RANG = echeance. ECHE_RANG
and affectation.AFFA_ID = echeance.AFFA_ID
where affectation.ENCA_AJT_MONT * -1  = echeance.ECHE_TALE_SOLD
and affectation.ENCA_TYPE = 'TAL'
AND ISNULL(affectation.ENCA_AJT_MONT, 0) >= 1
and affectation.ENCA_COMP = 'N'



UPDATE echeance
SET ECHE_TALE_CUMU = ECHE_TALE_CUMU + ECHE_TALE_SOLD,   
ECHE_TALE_SOLD = 0
from  echeance 
inner join affectation on affectation.ECHE_RANG = echeance. ECHE_RANG
and affectation.AFFA_ID = echeance.AFFA_ID
where affectation.ENCA_AJT_MONT * -1  = echeance.ECHE_TALE_SOLD
and affectation.ENCA_TYPE = 'TAL'
AND ISNULL(affectation.ENCA_AJT_MONT, 0) >= 1
and affectation.ENCA_COMP = 'N'


