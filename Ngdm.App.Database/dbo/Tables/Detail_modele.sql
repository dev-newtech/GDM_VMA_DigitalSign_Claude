CREATE TABLE [dbo].[Detail_modele] (
    [DEMO_ID]        NUMERIC (18) IDENTITY (1, 1) NOT NULL,
    [MORE_ID]        NUMERIC (18) NULL,
    [CLAS_CODE]      VARCHAR (3)  NULL,
    [RUBR_CODE]      VARCHAR (3)  NULL,
    [DEMO_RANG_DETA] NUMERIC (18) NULL,
    [DEMO_SENS]      VARCHAR (1)  NULL,
    [DEMO_TS]        ROWVERSION   NULL,
    CONSTRAINT [PK_DETAIL_MODELE] PRIMARY KEY NONCLUSTERED ([DEMO_ID] ASC) WITH (FILLFACTOR = 90),
    CONSTRAINT [FK_Detail_modele_Classe] FOREIGN KEY ([CLAS_CODE]) REFERENCES [dbo].[Classe] ([CLAS_CODE]),
    CONSTRAINT [FK_Detail_modele_Modele_recap_revenu] FOREIGN KEY ([MORE_ID]) REFERENCES [dbo].[Modele_recap_revenu] ([MORE_ID]),
    CONSTRAINT [FK_Detail_modele_Rubrique] FOREIGN KEY ([RUBR_CODE]) REFERENCES [dbo].[Rubrique] ([RUBR_CODE])
);

