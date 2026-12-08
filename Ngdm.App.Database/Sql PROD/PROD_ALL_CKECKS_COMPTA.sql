--001 Sql doit renvoyer aucune ligne
-- les factures commission créées dans GDM Web et qui n'ont pas de
-- FACO_MODE_COMP à ENGT
select FACO_NUME, FACO_MODE_REGL,FACO_MODE_COMP, FACO_DATE_CREA,  * from Facture_Commission  
where FACO_NUME is not null
and soci_code = '001'
and (FACO_MODE_COMP is null)
and convert(DATETIME, faco_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)

/*CORRECTIF
update Facture_Commission SET 
FACO_MODE_COMP = 'ENGT'
where FACO_NUME is not null
and (FACO_MODE_COMP is null)
and soci_code = '001'
and convert(DATETIME, faco_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
*/

-- 002 Sql doit renvoyer aucune ligne
-- les factures commission créées dans GDM Web et qui
-- ont FACO_MODE_REGL à null au lieu de blanc ''
select FACO_NUME, FACO_MODE_REGL,FACO_MODE_COMP, FACO_DATE_CREA,  * 
from Facture_Commission  
where FACO_NUME is not null
and (FACO_MODE_REGL is null)
and soci_code = '001'
and convert(DATETIME, faco_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)

/*CORRECTIF

update Facture_Commission SET 
FACO_MODE_REGL = ''
where FACO_NUME is not null
and (FACO_MODE_REGL is null)
and soci_code = '001'
and convert(DATETIME, faco_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
*/


-- 003 Sql doit renvoyer aucune ligne
-- Les échéance avec montant non certains
-- ( les boutons de facturation sur l'échéance VB 6 seront désactivés) 
select eche_date_crea, [ECHE_MONT_STAT], *  from echeance 
where soci_code = '001'
and convert(DATETIME, eche_date_crea, 102) >=  convert(DATETIME, '2018-03-01', 102)
and (ISNULL([ECHE_MONT_STAT], '') != 'C')

/*CORRECTIF

update echeance
SET [ECHE_MONT_STAT] = 'C'
where soci_code = '001'
and convert(DATETIME, eche_date_crea, 102) >=  convert(DATETIME, '2018-03-01', 102)
and (ISNULL([ECHE_MONT_STAT], '') != 'C')
*/

-- 004 Sql doit renvoyer aucune ligne
-- Les échéance non encore payées (ECHE_COMM_CUMU = 0)
-- et qui ont un solde faux
select eche_date_crea, affa_id , eche_rang,
 ECHE_COMM_SOLD,  ECHE_COMM_CUMU, ECHE_COMM_MONT  from echeance 
where soci_code = '001'
and convert(DATETIME, eche_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
and ECHE_COMM_CUMU = 0 --non encore payées
AND ECHE_COMM_SOLD != ECHE_COMM_MONT --qui ont un solde faux

-- vérifier on sait jmais la pertinence du ECHE_COMM_CUMU
--- select eche_date_crea,  eche_id, affa_id , eche_rang, ECHE_COMM_SOLD,  ECHE_COMM_CUMU, ECHE_COMM_MONT
--   from echeance where eche_id = 197234  -- AFFA_ID = 20140700741
--select faco_nume,   *from Facture_Commission
--where eche_id = 197234
--select enca_net, enca_date,   *from affectation where   fact_nume = '201801285'
--and enca_type = 'COM'

/*CORRECTIF

update echeance
SET [ECHE_COMM_SOLD] = ECHE_COMM_MONT
where soci_code = '001'
and convert(DATETIME, eche_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
and ECHE_COMM_CUMU = 0 --non encore payées
AND ECHE_COMM_SOLD != ECHE_COMM_MONT --qui ont un solde faux
*/


-- 005 Sql doit renvoyer aucune ligne
-- Les doublons dans les factures commission
select FACO_NUME, count(*)
 from Facture_Commission 
where soci_code = '001'
and convert(DATETIME, faco_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
group by FACO_NUME
having count(*) > 1 

/*CORRECTIF
*/

-- 006 Sql doit renvoyer aucune ligne
-- Les doublons dans les factures remu
select FARE_NUME, count(*)
 from Facture_Remuneration
where soci_code = '001'
and convert(DATETIME, fare_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
and FARE_STAT IN ( 'FAC', 'AVO')
group by FARE_NUME
having count(*) > 1 

/*CORRECTIF
*/

-- 007 Sql doit renvoyer aucune ligne
-- Contractant CONT_COMP_VMA et CONT_COMP_ARTM
-- jamais null

    select CONT_DATE_CREA, CONT_DATE_MODI,   * from  Contractant
  where CONT_COMP_VMA = ''
    select CONT_DATE_CREA, CONT_DATE_MODI,    * from  Contractant
  where CONT_COMP_ARTM = ''
  /*CORRECTIF

  UPDATE Contractant SET CONT_COMP_ARTM = NULL
  WHERE CONT_COMP_ARTM = ''
    UPDATE Contractant SET CONT_COMP_VMA = NULL
  WHERE CONT_COMP_VMA = ''

  */

  -- 007 Sql doit renvoyer aucune ligne
-- Jamais dess adresses NULL


    select   *from Adresse 
  where ADRE_ADR2 IS NULL

    select   *from Adresse 
  where ADRE_ADR3 IS NULL

    /*CORRECTIF

    update Adresse SET 
  ADRE_ADR2 = ''
  where ADRE_ADR2 IS NULL

    update Adresse SET 
  ADRE_ADR3 = ''
  where ADRE_ADR3 IS NULL
    */

	
  -- 008 Sql doit renvoyer aucune ligne
-- Cumuls et montants de l'échéance jamais nullL


    select   * from Echeance
  where ECHE_COMM_CUMU IS NULL

    select   * from Echeance
  where ECHE_TALE_CUMU IS NULL
    /*CORRECTIF

    update Echeance SET 
  ECHE_COMM_CUMU = 0
  where ECHE_COMM_CUMU IS NULL

    update Echeance SET 
  ECHE_TALE_CUMU = 0
  where ECHE_TALE_CUMU IS NULL
    */


		
  -- 009 Sql doit renvoyer aucune ligne
-- Les affectation compte contractant (411) sans compte Auxi

select enca_comp_gene,enca_comp_auxi,   * from affectation 
	where enca_comp_auxi ='' and enca_comp_gene = 411
	

    /*CORRECTIF

	UPDATE  a
	SET a.enca_comp_auxi = CASE WHEN e.ECHE_TIER_PAYR IS NULL
		THEN CAST(e.CONT_ID AS VARCHAR) ELSE CAST(e.ECHE_TIER_PAYR  AS VARCHAR) END
	FROM 
	affectation a INNER JOIN echeance e on e.ECHE_RANG = a.ECHE_RANg
	AND e.AFFA_ID = a.AFFA_ID
	where a.enca_comp_auxi ='' and a.enca_comp_gene = 411
	
    */

	
  -- 010 Sql doit renvoyer aucune ligne
-- Les affectation compte talent (460) sans compte Auxi

select enca_comp_gene,enca_comp_auxi,   * from affectation 
	where enca_comp_auxi ='' and enca_comp_gene = 460
	

    /*CORRECTIF

	UPDATE  a
	SET a.enca_comp_auxi = CASE WHEN e.ECHE_TIER_PAYR IS NULL
		THEN CAST(e.TALE_ID AS VARCHAR) ELSE CAST(e.ECHE_TIER_PAYR  AS VARCHAR) END
	FROM 
	affectation a INNER JOIN echeance e on e.ECHE_RANG = a.ECHE_RANg
	AND e.AFFA_ID = a.AFFA_ID
	where a.enca_comp_auxi ='' and a.enca_comp_gene = 460
	
    */



	
	
  -- 011 Sql doit renvoyer aucune ligne
-- Les affectation compte talent (460) sans compte Auxi

select enca_comp_gene,enca_comp_auxi,   * from affectation 
	where enca_comp_auxi ='' and enca_comp_gene = 461;
	

    /*CORRECTIF

	UPDATE  a
	SET a.enca_comp_auxi = CASE WHEN e.ECHE_TIER_PAYR IS NULL
		THEN CAST(e.TALE_ID AS VARCHAR) ELSE CAST(e.ECHE_TIER_PAYR  AS VARCHAR) END
	FROM 
	affectation a INNER JOIN echeance e on e.ECHE_RANG = a.ECHE_RANg
	AND e.AFFA_ID = a.AFFA_ID
	where a.enca_comp_auxi ='' and a.enca_comp_gene = 461
	
    */



	
  -- 012 Sql doit renvoyer aucune ligne
-- Incohérences echéance et facture commission
WITH t_last_Facture AS (
SELECT 
	Facture_Commission.ECHE_ID, MAX(Facture_Commission.FACO_ID) AS FACO_ID
	FROM Facture_Commission
	INNER JOIN Echeance on echeance.ECHE_ID = Facture_Commission.ECHE_ID
	GROUP BY Facture_Commission.ECHE_ID
)
select Facture_Commission.FACO_DATE_EDIT,   Facture_Commission.FACO_STAT,
 Facture_Commission.FACO_NUME , echeance.ECHE_FACO_NUME, * 
 from echeance 
inner join Facture_Commission on echeance.ECHE_ID = Facture_Commission.ECHE_ID 
AND ISNULL(Facture_Commission.FACO_NUME, '') != ''
 inner join t_last_Facture on t_last_Facture.ECHE_ID = Facture_Commission.ECHE_ID
 and t_last_Facture.FACO_ID = Facture_Commission.FACO_ID
WHERE echeance.SOCI_CODE = '001'
and convert(DATETIME, faco_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
and  ISNULL(Facture_Commission.FACO_NUME, '') != ISNULL(echeance.ECHE_FACO_NUME, '')
ORDER by Facture_Commission.FACO_DATE_CREA;

	

    /*CORRECTIF
	WITH t_last_Facture AS (
SELECT 
	Facture_Commission.ECHE_ID, MAX(Facture_Commission.FACO_ID) AS FACO_ID
	FROM Facture_Commission
	INNER JOIN Echeance on echeance.ECHE_ID = Facture_Commission.ECHE_ID
	GROUP BY Facture_Commission.ECHE_ID
)
Update echeance
SET 
			ECHE_FACO_RANG			= Facture_Commission.FACO_RANG,
            ECHE_FACO_STAT			= Facture_Commission.FACO_STAT,
            ECHE_FACO_MODE_REGL		= Facture_Commission.FACO_MODE_REGL,
            ECHE_FACO_DATE_EXIG		= Facture_Commission.FACO_DATE_EXIG,
            ECHE_FACO_NUME			= Facture_Commission.FACO_NUME,
            ECHE_FACO_MONN			= Facture_Commission.FACO_MONN_CODE,
            ECHE_FACO_COMM			= Facture_Commission.FACO_COMM,
            ECHE_FACO_REF			= Facture_Commission.FACO_REFE,
            ECHE_FACO_DATE_EDIT		= Facture_Commission.FACO_DATE_EDIT,
            ECHE_FACO_DATE_COMP		= Facture_Commission.FACO_DATE_COMP,
            ECHE_FACO_MODE_COMP		= Facture_Commission.FACO_MODE_COMP,
            LOCA_FISC_CODE			= Facture_Commission.LOCA_FISC_CODE,
            TVA_CODE				= Facture_Commission.TVA_CODE,
            ECHE_COMM_TAUX_TVA		= Facture_Commission.FACO_TVA_TAUX,
            ECHE_FACO_TIER_PAYR		= Facture_Commission.FACO_TIER_PAYR,
            ECHE_FACO_COMP_CODE		= Facture_Commission.COMP_CODE,
            ECHE_COMM_MONT			= Facture_Commission.FACO_MONT_HT,
            ECHE_COMM_MONT_TVA		= Facture_Commission.FACO_MONT_TVA,
            ECHE_COMM_TTC			= Facture_Commission.FACO_MONT_TTC,
            ECHE_FACO_COMP_VENT		= Facture_Commission.FACO_COMP_VENT,
            ECHE_FACO_COMP_TVA_COLL = Facture_Commission.FACO_COMP_TVA_COLL,
            ECHE_FACO_COMP_TVA_PAYE = Facture_Commission.FACO_COMP_TVA_PAYE,
            ECHE_FACO_DATE_RAPP		= Facture_Commission.FACO_DATE_RAPP,
            ECHE_FACO_NOMB_RAPP		= Facture_Commission.FACO_NOMB_RAPP,
            ECHE_TIER_PAYR			= Facture_Commission.FACO_TIER_PAYR,
            ECHE_FACO_NUME_PIEC		= Facture_Commission.FACO_NUME_PIEC,
            ECHE_FACO_JNAL			= Facture_Commission.FACO_JNAL
 from echeance 
inner join Facture_Commission on echeance.ECHE_ID = Facture_Commission.ECHE_ID 
AND ISNULL(Facture_Commission.FACO_NUME, '') != ''
 inner join t_last_Facture on t_last_Facture.ECHE_ID = Facture_Commission.ECHE_ID
 and t_last_Facture.FACO_ID = Facture_Commission.FACO_ID
WHERE echeance.SOCI_CODE = '001'
and convert(DATETIME, faco_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
and  ISNULL(Facture_Commission.FACO_NUME, '') != ISNULL(echeance.ECHE_FACO_NUME, '')
*/

-- 013 Sql doit renvoyer aucune ligne
-- Incohérences echéance et facture remu
WITH t_last_Facture AS (
SELECT 
	Facture_Remuneration.ECHE_ID, MAX(Facture_Remuneration.FARE_ID) AS FARE_ID
	FROM Facture_Remuneration
	INNER JOIN Echeance on echeance.ECHE_ID = Facture_Remuneration.ECHE_ID
	GROUP BY Facture_Remuneration.ECHE_ID
)
select Facture_Remuneration.FARE_DATE_EDIT,   Facture_Remuneration.FARE_STAT,
 Facture_Remuneration.FARE_NUME , echeance.ECHE_FARE_NUME, * 
 from echeance 
inner join Facture_Remuneration on echeance.ECHE_ID = Facture_Remuneration.ECHE_ID 
AND ISNULL(Facture_Remuneration.FARE_NUME, '') != ''
 inner join t_last_Facture on t_last_Facture.ECHE_ID = Facture_Remuneration.ECHE_ID
 and t_last_Facture.FARE_ID = Facture_Remuneration.FARE_ID
WHERE echeance.SOCI_CODE = '001'
and convert(DATETIME, FARE_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
and  ISNULL(Facture_Remuneration.FARE_NUME, '') != ISNULL(echeance.ECHE_FARE_NUME, '')
ORDER by Facture_Remuneration.FARE_DATE_CREA

	

    /*CORRECTIF
	WITH t_last_Facture AS (
SELECT 
	Facture_Remuneration.ECHE_ID, MAX(Facture_Remuneration.FARE_ID) AS FARE_ID
	FROM Facture_Remuneration
	INNER JOIN Echeance on echeance.ECHE_ID = Facture_Remuneration.ECHE_ID
	GROUP BY Facture_Remuneration.ECHE_ID
)
Update echeance
SET 
			ECHE_FARE_RANG = Facture_Remuneration.FARE_RANG,
            ECHE_FARE_STAT = Facture_Remuneration.FARE_STAT,
            ECHE_FARE_MODE_REGL = Facture_Remuneration.FARE_MODE_REGL,
            ECHE_FARE_DATE_EXIG = Facture_Remuneration.FARE_DATE_EXIG,
            ECHE_FARE_NUME = Facture_Remuneration.FARE_NUME,
            ECHE_FARE_MONN = Facture_Remuneration.FARE_MONN_CODE,
            ECHE_FARE_COMM = Facture_Remuneration.FARE_COMM,
            ECHE_FARE_REFE = Facture_Remuneration.FARE_REFE,
            ECHE_FARE_DATE_EDIT = Facture_Remuneration.FARE_DATE_EDIT,
            TTVA_CODE = Facture_Remuneration.TTVA_CODE,
            ECHE_TALE_ASSU_TVA = Facture_Remuneration.FARE_ASSU_TVA,
            ECHE_TALE_TAUX_TVA = Facture_Remuneration.FARE_TVA_TAUX,
            ECHE_TALE_TYPE_FACT = CASE Facture_Remuneration.FARE_STAT
			WHEN 'AE' THEN 'AE' WHEN 'AAE' THEN 'AE' WHEN 'DAE' THEN 'AE' WHEN 'DAA' THEN 'AE' ELSE 'FAC' END,
            ECHE_FARE_TIER_PAYR = Facture_Remuneration.FARE_TIER_PAYR,
            ECHE_TIER_PAYE = Facture_Remuneration.FARE_TIER_PAYE,
            ECHE_FARE_COMP_CODE = Facture_Remuneration.COMP_CODE,
            ECHE_FARE_MONT_TVA = Facture_Remuneration.FARE_MONT_TVA,
            ECHE_FARE_MONT_TTC = Facture_Remuneration.FARE_MONT_TTC,
            ECHE_FARE_DATE_RAPP = Facture_Remuneration.FARE_DATE_RAPP,
            ECHE_FARE_NOMB_RAPP = Facture_Remuneration.FARE_NOMB_RAPP,
            ECHE_FARE_CSG_DEDU = Facture_Remuneration.FARE_CSG_DEDU,
            ECHE_FARE_CSG_NON_DEDU = Facture_Remuneration.FARE_CSG_NON_DEDU,
            ECHE_FARE_RDS_NON_DEDU = Facture_Remuneration.FARE_RDS_NON_DEDU,
            ECHE_FARE_RETE_SOUR = Facture_Remuneration.FARE_RETE_SOUR,
            ECHE_FARE_COTI_MALA_MAJO = Facture_Remuneration.FARE_COTI_MALA_MAJO,
            ECHE_FARE_PLLT_SOCI_CONT_ADDI = Facture_Remuneration.FARE_PLLT_SOCI_CONT_ADDI
 from echeance 
inner join Facture_Remuneration on echeance.ECHE_ID = Facture_Remuneration.ECHE_ID 
AND ISNULL(Facture_Remuneration.FARE_NUME, '') != ''
 inner join t_last_Facture on t_last_Facture.ECHE_ID = Facture_Remuneration.ECHE_ID
 and t_last_Facture.FARE_ID = Facture_Remuneration.FARE_ID
WHERE echeance.SOCI_CODE = '001'
and convert(DATETIME, FARE_date_crea, 102) >=  convert(DATETIME, '2018-01-01', 102)
and  ISNULL(Facture_Remuneration.FARE_NUME, '') != ISNULL(echeance.ECHE_FARE_NUME, '')

*/


-- 014 Sql doit renvoyer aucune ligne
-- Affetctaion TALENT à cause de bug ont pris idTierPayeur au 
-- mieu de tier payé

select affectation.ENCA_DATE_CREA,    affectation.ENCA_COMP_AUXI as AyantDroit_ERROR, 
Echeance.ECHE_TIER_PAYE as AyantDroit_SUCCESS ,   * 
from affectation 
inner join Facture_Remuneration on Facture_Remuneration.FARE_NUME = affectation.FACT_NUME
inner join Echeance on Facture_Remuneration.ECHE_ID = Echeance.ECHE_ID
where affectation.ENCA_COMP_AUXI  = cast(Echeance.ECHE_TIER_PAYR as varchar)
and affectation.SOCI_CODE = '001'
and ENCA_TYPE = 'TAL'
order by affectation.ENCA_DATE_CREA desc




-- 015 Sql doit renvoyer aucune ligne
-- Affetctaion GDM Web garde le "*" dans le factnume 
-- contrairement à vb6 de prod
-- vb6 de dev fait la même chose
select ENCA_DATE, FACT_NUME, Affectation.ENCA_COMP,  *
from Affectation
where FACT_NUME like '%*'
and SOCI_CODE = '001'
and enca_comp = 'N'
and convert(DATETIME, ENCA_DATE, 102) >=  convert(DATETIME, '2018-01-01', 102)
--and enca_type= 'COM'
order by Affectation.ENCA_DATE desc


/*CORRECTIF

	update Affectation
	set FACT_NUME = REPLACE(FACT_NUME, '*' , '')
	from Affectation
where FACT_NUME like '%*'
and SOCI_CODE = '001'
and enca_comp = 'N'
and convert(DATETIME, ENCA_DATE, 102) >=  convert(DATETIME, '2018-01-01', 102)

*/




-- 016 Sql doit renvoyer aucune ligne
-- Longueur Champs MvtFond
select  * from 
Mvt_fond   
where 
soci_code = '001'
and (len(MVTF_LIBE_OPE1) > 30 or len(MVTF_LIBE_OPE2) > 30)



/*CORRECTIF

update Mvt_fond  set 
-----remplacement au cas par cas 
MVTF_LIBE_OPE2 = 'remplacement au cas par cas .....'
where MVTF_NUME_OPER =  '20180400760'
and tymo_code = 'VIR'

*/


-- 017 Sql doit renvoyer aucune ligne
-- LEche_faco_nume avec espaces
select 
ECHE_ID, ECHE_FACO_NUME
FROM Echeance  
WHERE 
(ECHE_FACO_NUME  like ' %' OR ECHE_FACO_NUME  like '% ' )


/*CORRECTIF

update Echeance  set ECHE_FACO_NUME = LTRIM(RTRIM(ECHE_FACO_NUME))
WHERE 
(ECHE_FACO_NUME  like ' %' OR ECHE_FACO_NUME  like '% ' )

*/

-- 018 Sql doit renvoyer aucune ligne
-- les affectation avec des montant (ENCA_DIV1_MONT ... ) null doit etre 0

select ENCA_DIV1_MONT ,ENCA_DATE,
ENCA_DIV1_MONT  
	   ENCA_DIV2_MONT ,
	   ENCA_DIV3_MONT ,
	   ENCA_DIV4_MONT ,
	   ENCA_DIV5_MONT ,
	   ENCA_DIV6_MONT ,
	   ENCA_DIV7_MONT ,
	   ENCA_IMP1_MONT ,
	   ENCA_IMP2_MONT ,
	   ENCA_AJT_MONT  ,
	   ENCA_BRU1_MONT ,
	   ENCA_BRU2_MONT ,
	   ENCA_RET1_MONT ,
	   ENCA_RET2_MONT ,
	   ENCA_RET3_MONT ,
	   ENCA_RET4_MONT ,
	   ENCA_RET5_MONT ,


* from Affectation
where (
ENCA_DIV1_MONT IS NULL
OR ENCA_DIV2_MONT IS NULL
OR ENCA_DIV3_MONT IS NULL
OR ENCA_DIV4_MONT IS NULL
OR ENCA_DIV5_MONT IS NULL
OR ENCA_DIV6_MONT IS NULL
OR ENCA_DIV7_MONT IS NULL
OR ENCA_IMP1_MONT IS NULL
OR ENCA_IMP2_MONT IS NULL
OR ENCA_AJT_MONT  IS NULL
OR ENCA_BRU1_MONT IS NULL
OR ENCA_BRU2_MONT IS NULL
OR ENCA_RET1_MONT IS NULL
OR ENCA_RET2_MONT IS NULL
OR ENCA_RET3_MONT IS NULL
OR ENCA_RET4_MONT IS NULL
OR ENCA_RET5_MONT IS NULL
)
and convert(date,ENCA_DATE,103) >= CONVERT(date,'01/01/2018',103)

/*CORRECTIF
update  Affectation 
set    ENCA_DIV1_MONT= case when ENCA_DIV1_MONT is null then 0 else ENCA_DIV1_MONT end,
	   ENCA_DIV2_MONT= case when ENCA_DIV2_MONT is null then 0 else ENCA_DIV2_MONT end,
	   ENCA_DIV3_MONT= case when ENCA_DIV3_MONT is null then 0 else ENCA_DIV3_MONT end,
	   ENCA_DIV4_MONT= case when ENCA_DIV4_MONT is null then 0 else ENCA_DIV4_MONT end,
	   ENCA_DIV5_MONT= case when ENCA_DIV5_MONT is null then 0 else ENCA_DIV5_MONT end,
	   ENCA_DIV6_MONT= case when ENCA_DIV6_MONT is null then 0 else ENCA_DIV6_MONT end,
	   ENCA_DIV7_MONT= case when ENCA_DIV7_MONT is null then 0 else ENCA_DIV7_MONT end,
	   ENCA_IMP1_MONT= case when ENCA_IMP1_MONT is null then 0 else ENCA_IMP1_MONT end,
	   ENCA_IMP2_MONT= case when ENCA_IMP2_MONT is null then 0 else ENCA_IMP2_MONT end,
	   ENCA_AJT_MONT = case when ENCA_AJT_MONT is null then 0 else ENCA_AJT_MONT end,
	   ENCA_BRU1_MONT= case when ENCA_BRU1_MONT is null then 0 else ENCA_BRU1_MONT end,
	   ENCA_BRU2_MONT= case when ENCA_BRU2_MONT is null then 0 else ENCA_BRU2_MONT end,
	   ENCA_RET1_MONT= case when ENCA_RET1_MONT is null then 0 else ENCA_RET1_MONT end,
	   ENCA_RET2_MONT= case when ENCA_RET2_MONT is null then 0 else ENCA_RET2_MONT end,
	   ENCA_RET3_MONT= case when ENCA_RET3_MONT is null then 0 else ENCA_RET3_MONT end,
	   ENCA_RET4_MONT= case when ENCA_RET4_MONT is null then 0 else ENCA_RET4_MONT end,
	   ENCA_RET5_MONT= case when ENCA_RET5_MONT is null then 0 else ENCA_RET5_MONT end

where (
ENCA_DIV1_MONT IS NULL
OR ENCA_DIV2_MONT IS NULL
OR ENCA_DIV3_MONT IS NULL
OR ENCA_DIV4_MONT IS NULL
OR ENCA_DIV5_MONT IS NULL
OR ENCA_DIV6_MONT IS NULL
OR ENCA_DIV7_MONT IS NULL
OR ENCA_IMP1_MONT IS NULL
OR ENCA_IMP2_MONT IS NULL
OR ENCA_AJT_MONT  IS NULL
OR ENCA_BRU1_MONT IS NULL
OR ENCA_BRU2_MONT IS NULL
OR ENCA_RET1_MONT IS NULL
OR ENCA_RET2_MONT IS NULL
OR ENCA_RET3_MONT IS NULL
OR ENCA_RET4_MONT IS NULL
OR ENCA_RET5_MONT IS NULL
)
and convert(date,ENCA_DATE,103) >= CONVERT(date,'01/01/2018',103)

*/



-- 018 Sql doit renvoyer aucune ligne
-- Les MvtFond rec doivent être EN_ATTENTE = 0 et MVTF_REV_SENS jamais null si MVTF_SENS = C
	select MVTF_REV_SENS,  MVTF_EN_ATTENTE, *
	from Mvt_fond
	where TYMO_CODE = 'REV'
	and MVTF_REV_SENS is null
	and MVTF_SENS = 'C'


/*CORRECTIF
	UPDATE  Mvt_fond
	Set Mvt_fond.MVTF_EN_ATTENTE = 0, MVTF_REV_SENS = 'D'
	from Mvt_fond
	where TYMO_CODE = 'REV'
	and MVTF_REV_SENS is null
	and MVTF_SENS = 'C'
	*/

	
-- 019 Sql doit renvoyer aucune ligne
-- On ne doit trouver aucun MvtFond non comptabilisé avec EN_ATTENTE null
-- a partir de 01/05/2018
	select MVTF_REV_SENS,  MVTF_EN_ATTENTE, *
	from Mvt_fond
	where  TYMO_CODE IN ('ODA', 'ODD', 'REV')
	and MVTF_EN_ATTENTE is  null
	and convert(DATETIME, MVTF_DATE_OPER, 102) >=  convert(DATETIME, '2018-05-01', 102)
	and ISNULL(MVTF_ETAT_CPTA, 'N')  = 'N'



/*CORRECTIF
	UPDATE  Mvt_fond
	Set Mvt_fond.MVTF_EN_ATTENTE = 0 
	from Mvt_fond
	where  TYMO_CODE IN ('ODA', 'ODD', 'REV')
	and MVTF_EN_ATTENTE is  null
	and convert(DATETIME, MVTF_DATE_OPER, 102) >=  convert(DATETIME, '2018-05-01', 102)
	and ISNULL(MVTF_ETAT_CPTA, 'N')  = 'N'

	*/
-- 020 Sql doit renvoyer aucune ligne
-- On ne doit trouver aucun Facture_Commission  comptabilisé avec FACO_NUME_ECRI null
-- a partir de 01/01/2018
		select FACO_DATE_COMP,FACO_DATE_EDIT,FACO_COMP,* from Facture_Commission
	where FACO_COMP = 'O'
	and ISNULL(Facture_Commission.FACO_NUME_ECRI,0)=0
	 
	and convert(DATETIME, FACO_DATE_EDIT, 102) >=  convert(DATETIME, '2018-01-01', 102)
	order by Facture_Commission.FACO_DATE_EDIT desc

	/*CORRECTIF
	UPDATE  Facture_Commission
	Set FACO_COMP='N'
	from Facture_Commission
    where FACO_COMP = 'O'
	and ISNULL(Facture_Commission.FACO_NUME_ECRI,0)=0
	and convert(DATETIME, FACO_DATE_EDIT, 102) >=  convert(DATETIME, '2018-01-01', 102)

	*/
	-- 021 Sql doit renvoyer aucune ligne
	-- On doit avoir aucune  affectation
	-- dont enca_comp_auxi et enca_comp_gene sont null 
	select * from affectation  where enca_comp_gene is null
	select * from affectation  where enca_comp_auxi is null
	/*CORRECTIF
	update  affectation  set enca_comp_auxi  = ''
	where enca_comp_auxi is null
	*/




-- 021 Sql doit renvoyer aucune ligne
-- On ne doit trouver aucune Affectation tel que  enca_net ( en mode OD ) = 0

	select Affectation.ENCA_DATE_CREA, ENCA_NET,ENCA_TTC ,ENCA_SENS,MVTF_SENS ,ENCA_SIGN,* 
	from Affectation
	inner join Mvt_fond on Mvt_fond.MVTF_NUME_OPER=Affectation.MVTF_NUME_OPER and Mvt_fond.TYMO_CODE=Affectation.TYMO_CODE
	where ENCA_NET=0
	and ENCA_TYPE='OD'
	order by Affectation.ENCA_DATE_CREA desc;
	
	/*CORRECTIF
	update Affectation
	set ENCA_NET = case when ENCA_SIGN='-' and ENCA_SENS = MVTF_SENS then ENCA_TTC  
	                    when ENCA_SIGN='-' and ENCA_SENS != MVTF_SENS then -ENCA_TTC 
						when ENCA_SIGN='+' and ENCA_SENS=MVTF_SENS then -ENCA_TTC  
						when ENCA_SIGN='+' and ENCA_SENS!=MVTF_SENS then ENCA_TTC  
						 end  

	from Affectation
	inner join Mvt_fond on Mvt_fond.MVTF_NUME_OPER=Affectation.MVTF_NUME_OPER and Mvt_fond.TYMO_CODE=Affectation.TYMO_CODE
	where ENCA_NET=0
	and ENCA_TYPE='OD'

	*/
	
-- 022 Sql doit renvoyer aucune ligne
-- MAJ DES INFO FARE_XXX DES ECHEANCES AVEC LES DATA DE LA DERNIERE FACTURE

WITH T_LAST_FACT AS(
select f.ECHE_ID, max(f.fare_id) as fare_id
from Echeance e inner join Facture_Remuneration f on e.ECHE_ID  = f.ECHE_ID
group by f.ECHE_ID
)
select Echeance.*
from Echeance
inner join T_LAST_FACT on echeance.ECHE_ID  = T_LAST_FACT.ECHE_ID
inner join Facture_Remuneration on T_LAST_FACT.fare_id  = Facture_Remuneration.fare_id
WHERE 
convert(DATETIME, Facture_Remuneration.FARE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
AND (Echeance.TTVA_CODE != Facture_Remuneration.TTVA_CODE 

	OR Echeance.ECHE_TALE_TAUX_TVA != Facture_Remuneration.FARE_TVA_TAUX
	OR Echeance.ECHE_FARE_MONT_TVA != Facture_Remuneration.FARE_MONT_TVA
    OR  Echeance.ECHE_FARE_MONT_TTC != Facture_Remuneration.FARE_MONT_TTC 
	);


/*
WITH T_LAST_FACT AS(
select f.ECHE_ID, max(f.fare_id) as fare_id
from Echeance e inner join Facture_Remuneration f on e.ECHE_ID  = f.ECHE_ID
group by f.ECHE_ID
)
update  Echeance
set 
	Echeance.TTVA_CODE = Facture_Remuneration.TTVA_CODE,
	ECHE_TALE_TAUX_TVA = Facture_Remuneration.FARE_TVA_TAUX,
	ECHE_FARE_MONT_TVA = Facture_Remuneration.FARE_MONT_TVA,
     ECHE_FARE_MONT_TTC = Facture_Remuneration.FARE_MONT_TTC
from Echeance
inner join T_LAST_FACT on echeance.ECHE_ID  = T_LAST_FACT.ECHE_ID
inner join Facture_Remuneration on T_LAST_FACT.fare_id  = Facture_Remuneration.fare_id
WHERE 
convert(DATETIME, Facture_Remuneration.FARE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
AND (Echeance.TTVA_CODE != Facture_Remuneration.TTVA_CODE 

	OR Echeance.ECHE_TALE_TAUX_TVA != Facture_Remuneration.FARE_TVA_TAUX
	OR Echeance.ECHE_FARE_MONT_TVA != Facture_Remuneration.FARE_MONT_TVA
    OR  Echeance.ECHE_FARE_MONT_TTC != Facture_Remuneration.FARE_MONT_TTC 
	)
	*/


	
-- 023 Sql doit renvoyer aucune ligne
-- MAJ DES INFO ECHEANCES Non assujetties
	
	--select  Echeance.ECHE_DATE_CREA,  Echeance.ECHE_DATE_MODI,   *from Echeance
	--where Echeance.ECHE_TALE_ASSU_TVA = 'N'
	--AND (
	--convert(DATETIME, ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
	--OR convert(DATETIME, ECHE_DATE_MODI, 102) >=  convert(DATETIME, '2018-01-01', 102)
	--)
	--AND (
	--ISNULL(TTVA_CODE, 0) != 0  
	--OR  ISNULL(ECHE_TALE_TAUX_TVA, 0) != 0 )

/*
update Echeance
SET 
TTVA_CODE = null,
ECHE_TALE_TAUX_TVA  = 0,
ECHE_FARE_MONT_TVA = 0 
from Echeance
where Echeance.ECHE_TALE_ASSU_TVA = 'N'
AND (
convert(DATETIME, ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
OR convert(DATETIME, ECHE_DATE_MODI, 102) >=  convert(DATETIME, '2018-01-01', 102)
)
AND (
ISNULL(TTVA_CODE, 0) != 0  
OR  ISNULL(ECHE_TALE_TAUX_TVA, 0) != 0 )

*/
	
-- 024 Sql doit renvoyer aucune ligne
-- ECHEANCES assujettie alors qu'elles ne doivent pas l'être

--select  echeance.TTVA_CODE, echeance.ECHE_TALE_TAUX_TVA, echeance.ECHE_TALE_ASSU_TVA, 
--echeance.* from echeance 
-- where echeance.TTVA_CODE is null 
-- and echeance.ECHE_TALE_ASSU_TVA = 'O'
-- and echeance.ECHE_TALE_TAUX_TVA = 0
--and echeance.SOCI_CODE = '001'

--AND (
--convert(DATETIME, ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
--OR convert(DATETIME, ECHE_DATE_MODI, 102) >=  convert(DATETIME, '2018-01-01', 102)
--)
--order by echeance.ECHE_DATE_MODI
/*
update Echeance
SET 
ECHE_TALE_ASSU_TVA = 'N'
from echeance 
 where echeance.TTVA_CODE is null 
 and echeance.ECHE_TALE_ASSU_TVA = 'O'
 and echeance.ECHE_TALE_TAUX_TVA = 0
and echeance.SOCI_CODE = '001'
AND (
convert(DATETIME, ECHE_DATE_CREA, 102) >=  convert(DATETIME, '2018-01-01', 102)
OR convert(DATETIME, ECHE_DATE_MODI, 102) >=  convert(DATETIME, '2018-01-01', 102)
)
*/

	
-- 025 Sql doit renvoyer aucune ligne
-- acun talent ne doit avoir TALE_SEXE=null
select t.tale_id, t.TALE_SEXE
from Talent t LEFT JOIN Civilite c on c.CIVI_CODE = t.CIVI_CODE and c.CIVI_SEXE =  t.TALE_SEXE
where 
c.CIVI_ID is null;
/*
WITH t_maj as (
select t.tale_id, t.TALE_SEXE
from Talent t LEFT JOIN Civilite c on c.CIVI_CODE = t.CIVI_CODE and c.CIVI_SEXE =  t.TALE_SEXE
where 
c.CIVI_ID is null
)
UPDATE t 
SET t.TALE_SEXE = c.CIVI_SEXE
from Talent t INNER JOIN Civilite c on c.CIVI_CODE = t.CIVI_CODE
INNER JOIN t_maj on t_maj.tale_id = t.tale_id
 */
 -- 026 Sql doit renvoyer aucune ligne
-- aucune affectation dont le num de facture !=Echeance.ECHE_FARE_NUME


-- WITH lastData (ECHE_ID,fare_id, FARE_NUME)  AS (
--select f.ECHE_ID, max(f.fare_id) as fare_id
--, max(CAST(replace(f.FARE_NUME, '*', '') AS decimal)) as FARE_NUME
--from Echeance e inner join Facture_Remuneration f on e.ECHE_ID  = f.ECHE_ID
--where isnull(f.FARE_NUME, '') != ''
--group by f.ECHE_ID
--)
select ENCA_COMP_GENE,ENCA_COMP_AUXI,Echeance.ECHE_TIER_PAYE,Echeance.TALE_ID, Echeance.SOCI_CODE,Affectation.SOCI_CODE,
Affectation.MVTF_NUME_OPER,Affectation.TYMO_CODE, Affectation.ENCA_DATE_CREA, Echeance.ECHE_ID, Echeance.AFFA_ID, 
 Echeance.ECHE_RANG,
Echeance.ECHE_FARE_NUME,Affectation.FACT_NUME
from Affectation 
inner join Echeance  on Affectation.ECHE_RANG = Echeance.ECHE_RANG
and Affectation.AFFA_ID = Echeance.AFFA_ID  and Affectation.SOCI_CODE=Echeance.SOCI_CODE

where 
(replace(Affectation.FACT_NUME, '*', '') != replace(  Echeance.ECHE_FARE_NUME, '*', '') )
AND Affectation.ENCA_TYPE = 'TAL'
and Affectation.SOCI_CODE = '001'
and convert(datetime, Affectation.ENCA_DATE_CREA, 103)
>=convert(datetime, '2018-01-01', 103)
order by Affectation.ENCA_DATE_CREA


--)
/* update Affectation 
set FACT_NUME=Echeance.ECHE_FARE_NUME
, ENCA_COMP_AUXI= isnull(Echeance.ECHE_TIER_PAYE,Echeance.TALE_ID)
,ENCA_COMP_GENE= case when Echeance.ECHE_TIER_PAYE is null  then '460' else '461'end
from Affectation 
inner join Echeance  on Affectation.ECHE_RANG = Echeance.ECHE_RANG
and Affectation.AFFA_ID = Echeance.AFFA_ID  and Affectation.SOCI_CODE=Echeance.SOCI_CODE
where 
(replace(Affectation.FACT_NUME, '*', '') != replace(  Echeance.ECHE_FARE_NUME, '*', '') )
AND Affectation.ENCA_TYPE = 'TAL'
and Affectation.SOCI_CODE = '001'
and convert(datetime, Affectation.ENCA_DATE_CREA, 103)
>=convert(datetime, '2018-01-01', 103);*/ 

/*
 -- 026 Sql doit renvoyer aucune ligne
 on doit pas avoir aucune affectation tel que enca_brut = 0 
 et elle est une annulation talent  
*/
select enca_brut , * 
from Affectation aff
left join Mvt_fond mvtf on mvtf.MVTF_NUME_OPER= aff.MVTF_NUME_OPER
and mvtf.TYMO_CODE= aff.TYMO_CODE 
and mvtf.SOCI_CODE= aff.SOCI_CODE
where enca_brut=0 
and mvtf.TYMO_CODE='ODD'
and mvtf.MVTF_NATU='A'
and aff.ENCA_TYPE='TAL'
and CONVERT(date,mvtf.MVTF_DATE_CREA,103) >  CONVERT(date,'01/01/2018',103) 

