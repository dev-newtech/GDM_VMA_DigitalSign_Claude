

CREATE PROCEDURE ps_validationCompta
  @dateCompta  date = null, 
  @numLot    nvarchar(20) = null
  as
-- Facture_Commission
UPDATE Facture_Commission  SET FACO_COMP = 'O' WHERE FACO_NUME_ECRI = @numLot 

-- mvts de fonds
UPDATE Mvt_fond  SET MVTF_ETAT_CPTA = 'O',  MVTF_ETAT_CPTA_DATE = @dateCompta 
WHERE MVTF_NUME_ECRI = @numLot 

-- affectations
UPDATE Affectation 
SET ENCA_COMP = 'O' 
WHERE ENCA_NUME_ECRI = @numLot


-- table écritures
UPDATE ECRITURE
SET ECRI_EXPT = 'O'
WHERE ECRI_NUME_ECRI = @numLot

-- table bordereau
UPDATE Bordereau  
SET BORD_ETAT_COMP = 'O', 
BORD_ETAT_COMP_DATE = @dateCompta 
WHERE BORD_NUME_ECRI = @numLot