/*
Cher ami, le script SQL de calcul de TVA est prêt.

- POUR MOI TU DOIS VOIR QUE LES LIGNES AVEC CompteurTvaStocké = 0
(en jaune dans l'excel).
- Les autres ou  CompteurTvaStocké = CompteurTvaCalcule c'est Nickel 
- Les autres ou il y écart par contre, çà veut pas dire que forcément que le TVA stocké est faux car j'ai éxécuté le même script sur "20171219_GDM_PROD" il y avait aussi des écarts donc avant même la livraison de Gdm Web.

Il faudra se rapprocher de Céline pour nous valider que la somme des brut des encaissements talent utilisées suffit ou bien il nous manque quelque chose pour avoir l'égalité parfaite des lignes ayant CompteurTvaStocké <> 0.
*/
select talent.TALE_ID, talent.TALE_PSEU_NOM, talent.TALE_PSEU_PREN,Affectation.SOCI_CODE,
year(Affectation.ENCA_DATE) as Année,
 TVA_Talent_Compteur.TVAT_MONT as CompteurTvaStocké,   SUM(ISNULL(Affectation.ENCA_BRUT, 0)) as CompteurTvaCalcule 
 from Affectation
inner join Echeance on Affectation.ECHE_RANG = Echeance.ECHE_RANG and Affectation.AFFA_ID = echeance.AFFA_ID
 and Echeance.SOCI_CODE = Affectation.SOCI_CODE
inner join talent on  talent.TALE_ID = Echeance.TALE_ID and Echeance.SOCI_CODE = talent.SOCI_CODE
inner join TVA_Talent_Compteur on  talent.TALE_ID = TVA_Talent_Compteur.TALE_ID 
and TVA_Talent_Compteur.TVAT_ANNE = year(Affectation.ENCA_DATE) and TVA_Talent_Compteur.SOCI_CODE = talent.SOCI_CODE
where echeance.TYPE_REMU_CODE in ('DA', 'RA', 'RD', 'RM')
and Affectation.ENCA_TYPE = 'TAL'
and Affectation.SOCI_CODE = '001'
and echeance.ECHE_TIER_PAYE is null
and year(Affectation.ENCA_DATE) =2017
group by talent.TALE_ID, talent.TALE_PSEU_NOM, talent.TALE_PSEU_PREN, Affectation.SOCI_CODE,TVA_Talent_Compteur.TVAT_MONT,
 year(Affectation.ENCA_DATE)
order by talent.TALE_ID, talent.TALE_PSEU_NOM, talent.TALE_PSEU_PREN, year(Affectation.ENCA_DATE)