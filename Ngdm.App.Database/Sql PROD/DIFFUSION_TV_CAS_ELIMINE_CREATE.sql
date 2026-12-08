-- Diffusions TV, popup « Cas des non retenues » (Compteurs > Diff. TV et Relance diff. TV) :
-- un cas présent dans cette table est éliminé, pour les deux sociétés. Le batch n'écrit plus de ligne « Non retenue »
-- pour ce cas (diffusion rejetée comme avant) et les lignes « Non retenue » déjà enregistrées avec ce cas sont masquées
-- dans les deux listes (DIFFUSION_TV et DIFFUSION_TV_TEMP).
-- CAS_CODE : code du cas (CasNonRetenuDiffusionTv dans ServiceCompteurs.cs), ex. CLAUSES_POURCENT, PILOTE...
-- Script rejouable : ne crée la table que si elle n'existe pas.
IF OBJECT_ID(N'[dbo].[DIFFUSION_TV_CAS_ELIMINE]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DIFFUSION_TV_CAS_ELIMINE] (
        [CAS_CODE]           VARCHAR (30)   NOT NULL,
        [CAS_DATE_ELIM]      DATETIME       NOT NULL CONSTRAINT [DF_DIFFUSION_TV_CAS_ELIMINE_DATE] DEFAULT (getdate()),
        [CAS_UTIL]           VARCHAR (100)  NULL,
        CONSTRAINT [PK_DIFFUSION_TV_CAS_ELIMINE] PRIMARY KEY CLUSTERED ([CAS_CODE] ASC)
    );
END
GO
