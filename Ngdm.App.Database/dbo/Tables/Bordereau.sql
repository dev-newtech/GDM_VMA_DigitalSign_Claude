CREATE TABLE [dbo].[Bordereau] (
    [SOCI_CODE]           VARCHAR (3)     NOT NULL,
    [BORD_ID]             NUMERIC (18)    NOT NULL,
    [BORD_BANQ]           VARCHAR (11)    NULL,
    [BORD_PLAC]           VARCHAR (1)     NULL,
    [BORD_DATE]           DATETIME        NULL,
    [BORD_ETAT_IMP]       VARCHAR (1)     NULL,
    [BORD_ETAT_IMP_DATE]  DATETIME        NULL,
    [BORD_MONT]           NUMERIC (15, 2) NULL,
    [BORD_NB_CHQ]         NUMERIC (18)    NULL,
    [BORD_ETAT_COMP]      VARCHAR (1)     NULL,
    [BORD_ETAT_COMP_DATE] DATETIME        NULL,
    [BORD_COMP_RDC]       VARCHAR (1)     NULL,
    [BORD_FLAG]           VARCHAR (3)     NULL,
    [BORD_NUME_ECRI]      NUMERIC (18)    NULL,
    [BORD_OPER_CODE]      VARCHAR (3)     NULL,
    [BORD_DATE_CREA]      DATETIME        NULL,
    [BORD_DATE_MODI]      DATETIME        NULL,
    [BORD_TS]             ROWVERSION      NULL,
    CONSTRAINT [PK_Bordereau] PRIMARY KEY NONCLUSTERED ([SOCI_CODE] ASC, [BORD_ID] ASC) WITH (FILLFACTOR = 90),
    CONSTRAINT [FK_Bordereau_Compte_utilisable] FOREIGN KEY ([SOCI_CODE], [BORD_BANQ]) REFERENCES [dbo].[Compte_utilisable] ([SOCI_CODE], [COUT_GENE])
);

