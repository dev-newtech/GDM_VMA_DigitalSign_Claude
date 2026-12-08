CREATE PROCEDURE PS_SET_OLD_GDM_RANG( 
@ItemId varchar(50),
@ItemType varchar(50)
)

AS 
BEGIN

IF @ItemType = 'Decompte'
BEGIN

		SELECT 
			item.CLAU_ID  AS ItemId, item.SOCI_CODE,
			MAX(ISNULL(item.DECO_RANG, 0)) AS MaxRang 
		INTO #Rang_Item_Decompte
		FROM Decompte item
		WHERE item.SOCI_CODE = '001'
		AND item.CLAU_ID = @ItemId
		GROUP BY item.CLAU_ID, item.SOCI_CODE;
  
		DELETE Rang_Decompte FROM Rang_Decompte   
		INNER JOIN #Rang_Item_Decompte ri ON ri.ItemId  = Rang_Decompte.CLAU_ID;

		INSERT INTO Rang_Decompte(CLAU_ID, RADE_COMP) 
		SELECT ri.ItemId, ri.MaxRang
		FROM #Rang_Item_Decompte ri
		
		DROP TABLE #Rang_Item_Decompte

END


IF @ItemType = 'Echeance'
BEGIN

		SELECT 
			item.AFFA_ID  AS ItemId, item.SOCI_CODE,
			MAX(ISNULL(item.ECHE_RANG, 0)) AS MaxRang 
		INTO #Rang_Item_Echeance
		FROM Echeance item
		WHERE item.SOCI_CODE = '001'
		AND item.AFFA_ID = @ItemId
		GROUP BY item.AFFA_ID, item.SOCI_CODE;
  
		DELETE Rang_echeance FROM Rang_echeance  
		INNER JOIN #Rang_Item_Echeance ri ON ri.ItemId  = Rang_echeance.AFFA_ID
		AND ri.SOCI_CODE = Rang_echeance.SOCI_CODE;

		INSERT INTO Rang_echeance(AFFA_ID, RAEC_COMP, SOCI_CODE) 
		SELECT ri.ItemId, ri.MaxRang, ri.SOCI_CODE
		FROM #Rang_Item_Echeance ri

		DROP TABLE #Rang_Item_Echeance

END


IF @ItemType = 'Facture_Commission'
BEGIN

		SELECT 
			item.ECHE_ID  AS ItemId, item.SOCI_CODE,
			MAX(ISNULL(item.FACO_RANG, 0)) AS MaxRang 
		INTO #Rang_Item_Facture_Commission
		FROM Facture_Commission item
		WHERE item.SOCI_CODE = '001'
		AND item.ECHE_ID = @ItemId
		GROUP BY item.ECHE_ID, item.SOCI_CODE;
  
		DELETE Rang_Facture_Commission FROM Rang_Facture_Commission  
		INNER JOIN #Rang_Item_Facture_Commission ri ON ri.ItemId  = Rang_Facture_Commission.ECHE_ID
		AND ri.SOCI_CODE = Rang_Facture_Commission.SOCI_CODE;

		INSERT INTO Rang_Facture_Commission(ECHE_ID, RAFA_COMM_COMP, SOCI_CODE) 
		SELECT ri.ItemId, ri.MaxRang, ri.SOCI_CODE
		FROM #Rang_Item_Facture_Commission ri

		DROP TABLE #Rang_Item_Facture_Commission

END



IF @ItemType = 'Facture_Talent'
BEGIN

		SELECT 
			item.ECHE_ID  AS ItemId, item.SOCI_CODE,
			MAX(ISNULL(item.FARE_RANG, 0)) AS MaxRang 
		INTO #Rang_Item_Facture_Talent
		FROM Facture_Remuneration item
		WHERE item.SOCI_CODE = '001'
		AND item.ECHE_ID = @ItemId
		GROUP BY item.ECHE_ID, item.SOCI_CODE;
  
		DELETE Rang_Facture_talent FROM Rang_Facture_talent  
		INNER JOIN #Rang_Item_Facture_Talent ri ON ri.ItemId  = Rang_Facture_talent.ECHE_ID
		AND ri.SOCI_CODE = Rang_Facture_talent.SOCI_CODE;

		INSERT INTO Rang_Facture_talent(ECHE_ID, RAFA_TALE_COMP, SOCI_CODE) 
		SELECT ri.ItemId, ri.MaxRang, ri.SOCI_CODE
		FROM #Rang_Item_Facture_Talent ri

		DROP TABLE #Rang_Item_Facture_Talent

END


END