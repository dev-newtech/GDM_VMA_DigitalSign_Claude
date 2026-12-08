-- ##############################  ANALYSE ---
select   *from Mvt_fond where MVTF_MONT = 114 and TYMO_CODE  = 'ODD'
and MVTF_LIBE_OPE1 = 'REGUL THEATRE FONTAINE' and TYMO_CODE  = 'ODD'

select ENCA_HT, ENCA_TTC, ENCA_TVA, ENCA_BRUT, 
ECHE_RANG, AFFA_ID,    *from Affectation where Affectation.MVTF_NUME_OPER = '20190200047'
and affa_id = '20170100031' and ECHE_RANG = 27

select  ECHE_MONT, ECHE_COMM_SOLD, ECHE_COMM_CUMU, ECHE_COMM_SOLD, ECHE_COMM_MONT
, ECHE_COMM_TTC,  *from Echeance where affa_id = '20170100031' and ECHE_RANG = 27

-- ##############################  Correction ---



select   * from [735_before_Mvt_fond]  where MVTF_NUME_OPER = '20190200047'
and MVTF_LIBE_OPE1 = 'REGUL THEATRE FONTAINE' and TYMO_CODE  = 'ODD'
union 
select   * from [735_Mvt_fond]  where MVTF_NUME_OPER = '20190200047'
and MVTF_LIBE_OPE1 = 'REGUL THEATRE FONTAINE' and TYMO_CODE  = 'ODD'

select * from [735_before_Affectation]  where [735_before_Affectation].MVTF_NUME_OPER = '20190200047'
and affa_id = '20170100031' and ECHE_RANG = 27
union
select * from [735_Affectation]  where [735_Affectation].MVTF_NUME_OPER = '20190200047'
and affa_id = '20170100031' and ECHE_RANG = 27


select  ECHE_MONT, ECHE_COMM_SOLD, ECHE_COMM_CUMU from  [735_before_Echeance] 
 where affa_id = '20170100031' and ECHE_RANG = 27
union 
select   ECHE_MONT, ECHE_COMM_SOLD, ECHE_COMM_CUMU from  [735_Echeance]  where affa_id = '20170100031' and ECHE_RANG = 27

update Echeance set ECHE_COMM_SOLD = 76.79, ECHE_COMM_CUMU = 105.00
 where affa_id = '20170100031' and ECHE_RANG = 27

 SET IDENTITY_INSERT [dbo].Affectation ON 
 insert into Affectation (
  [AFFA_ID]
      ,[ECHE_RANG]
      ,[ENCA_TYPE]
      ,[FACT_NUME]
      ,[MVTF_NUME_OPER]
      ,[TYMO_CODE]
      ,[ENCA_SENS]
      ,[ENCA_SIGN]
      ,[ENCA_HT]
      ,[ENCA_TVA]
      ,[ENCA_TTC]
      ,[ENCA_LIBE]
      ,[ENCA_DATE]
      ,[ENCA_COMP]
      ,[ENCA_OPER_CODE]
      ,[ENCA_DATE_CREA]
      ,[ENCA_DATE_MODI]
      --,[ENCA_TS]
      ,[SOCI_CODE]
      ,[ENCA_MODL_CODE]
      ,[ENCA_BRUT]
      ,[ENCA_NET]
      ,[ENCA_RUBR_AJT_CODE]
      ,[ENCA_AJT_MONT]
      ,[ENCA_RUBR_BRU1_CODE]
      ,[ENCA_BRU1_MONT]
      ,[ENCA_RUBR_BRU2_CODE]
      ,[ENCA_BRU2_MONT]
      ,[ENCA_RUBR_BRU3_CODE]
      ,[ENCA_BRU3_MONT]
      ,[ENCA_RUBR_RET1_CODE]
      ,[ENCA_RET1_MONT]
      ,[ENCA_RUBR_RET2_CODE]
      ,[ENCA_RET2_MONT]
      ,[ENCA_RUBR_RET3_CODE]
      ,[ENCA_RET3_MONT]
      ,[ENCA_RUBR_RET4_CODE]
      ,[ENCA_RET4_MONT]
      ,[ENCA_RUBR_RET5_CODE]
      ,[ENCA_RET5_MONT]
      ,[ENCA_RUBR_IMP1_CODE]
      ,[ENCA_IMP1_MONT]
      ,[ENCA_RUBR_IMP2_CODE]
      ,[ENCA_IMP2_MONT]
      ,[ENCA_RUBR_DIV1_CODE]
      ,[ENCA_DIV1_MONT]
      ,[ENCA_RUBR_DIV2_CODE]
      ,[ENCA_DIV2_MONT]
      ,[ENCA_RUBR_DIV3_CODE]
      ,[ENCA_DIV3_MONT]
      ,[ENCA_RUBR_DIV4_CODE]
      ,[ENCA_DIV4_MONT]
      ,[ENCA_RUBR_DIV5_CODE]
      ,[ENCA_DIV5_MONT]
      ,[ENCA_RUBR_DIV6_CODE]
      ,[ENCA_DIV6_MONT]
      ,[ENCA_RUBR_DIV7_CODE]
      ,[ENCA_DIV7_MONT]
      ,[ENCA_ID]
      ,[ENCA_COMP_GENE]
      ,[ENCA_COMP_AUXI]
      ,[ENCA_NUME_ECRI])
select  [AFFA_ID]
      ,[ECHE_RANG]
      ,[ENCA_TYPE]
      ,[FACT_NUME]
      ,[MVTF_NUME_OPER]
      ,[TYMO_CODE]
      ,[ENCA_SENS]
      ,[ENCA_SIGN]
      ,[ENCA_HT]
      ,[ENCA_TVA]
      ,[ENCA_TTC]
      ,[ENCA_LIBE]
      ,[ENCA_DATE]
      ,[ENCA_COMP]
      ,[ENCA_OPER_CODE]
      ,[ENCA_DATE_CREA]
      ,[ENCA_DATE_MODI]
      --,[ENCA_TS]
      ,[SOCI_CODE]
      ,[ENCA_MODL_CODE]
      ,[ENCA_BRUT]
      ,[ENCA_NET]
      ,[ENCA_RUBR_AJT_CODE]
      ,[ENCA_AJT_MONT]
      ,[ENCA_RUBR_BRU1_CODE]
      ,[ENCA_BRU1_MONT]
      ,[ENCA_RUBR_BRU2_CODE]
      ,[ENCA_BRU2_MONT]
      ,[ENCA_RUBR_BRU3_CODE]
      ,[ENCA_BRU3_MONT]
      ,[ENCA_RUBR_RET1_CODE]
      ,[ENCA_RET1_MONT]
      ,[ENCA_RUBR_RET2_CODE]
      ,[ENCA_RET2_MONT]
      ,[ENCA_RUBR_RET3_CODE]
      ,[ENCA_RET3_MONT]
      ,[ENCA_RUBR_RET4_CODE]
      ,[ENCA_RET4_MONT]
      ,[ENCA_RUBR_RET5_CODE]
      ,[ENCA_RET5_MONT]
      ,[ENCA_RUBR_IMP1_CODE]
      ,[ENCA_IMP1_MONT]
      ,[ENCA_RUBR_IMP2_CODE]
      ,[ENCA_IMP2_MONT]
      ,[ENCA_RUBR_DIV1_CODE]
      ,[ENCA_DIV1_MONT]
      ,[ENCA_RUBR_DIV2_CODE]
      ,[ENCA_DIV2_MONT]
      ,[ENCA_RUBR_DIV3_CODE]
      ,[ENCA_DIV3_MONT]
      ,[ENCA_RUBR_DIV4_CODE]
      ,[ENCA_DIV4_MONT]
      ,[ENCA_RUBR_DIV5_CODE]
      ,[ENCA_DIV5_MONT]
      ,[ENCA_RUBR_DIV6_CODE]
      ,[ENCA_DIV6_MONT]
      ,[ENCA_RUBR_DIV7_CODE]
      ,[ENCA_DIV7_MONT]
      ,[ENCA_ID]
      ,[ENCA_COMP_GENE]
      ,[ENCA_COMP_AUXI]
      ,[ENCA_NUME_ECRI] from [735_Affectation]  where [735_Affectation].MVTF_NUME_OPER = '20190200047'
and affa_id = '20170100031' and ECHE_RANG = 27
 SET IDENTITY_INSERT [dbo].Affectation OFF


