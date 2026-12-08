-- Batch Diffusions TV : historique des diffusions qui concernent la société + erreurs du batch.
-- DITV_MODE   : CODE (trouvée par code CLEEMI) / TITRE (titre, réalisateur, acteurs)
-- DITV_STATUT : COMPTE / DEJA_COMPTE / A_VALIDER / ERREUR
-- Script rejouable : ne crée la table que si elle n'existe pas.
IF OBJECT_ID(N'[dbo].[DIFFUSION_TV]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DIFFUSION_TV] (
        [DITV_ID]            NUMERIC (18)   IDENTITY (1, 1) NOT NULL,
        [DITV_DATE_TRAIT]    DATETIME       NOT NULL,
        [SOCI_CODE]          VARCHAR (3)    NOT NULL,
        [CHAI_CODE]          VARCHAR (5)    NULL,
        [DITV_CHAINE]        VARCHAR (100)  NULL,
        [DITV_DATE_DIFF]     DATETIME       NULL,
        [DITV_TITRE]         VARCHAR (255)  NULL,
        [DITV_TYPE_PROG]     VARCHAR (100)  NULL,
        [DITV_SAISON]        VARCHAR (20)   NULL,
        [DITV_EPISODE]       VARCHAR (20)   NULL,
        [DITV_CLEEMI]        VARCHAR (50)   NULL,
        [OEUV_ID]            NUMERIC (18)   NULL,
        [DITV_OEUV_TITRE]    VARCHAR (100)  NULL,
        [CPTR_ID]            NUMERIC (18)   NULL,
        [DITV_MODE]          VARCHAR (10)   NULL,
        [DITV_STATUT]        VARCHAR (15)   NOT NULL,
        [DITV_MESSAGE]       VARCHAR (1000) NULL,
        [DITV_AFFAIRES]      VARCHAR (2000) NULL,
        [DITV_DATE_CREA]     DATETIME       NOT NULL CONSTRAINT [DF_DIFFUSION_TV_DATE_CREA] DEFAULT (getdate()),
        CONSTRAINT [PK_DIFFUSION_TV] PRIMARY KEY CLUSTERED ([DITV_ID] ASC)
    );
    CREATE NONCLUSTERED INDEX [IX_DIFFUSION_TV_SOCI_DATE]
        ON [dbo].[DIFFUSION_TV]([SOCI_CODE] ASC, [DITV_DATE_TRAIT] ASC);
END
GO
