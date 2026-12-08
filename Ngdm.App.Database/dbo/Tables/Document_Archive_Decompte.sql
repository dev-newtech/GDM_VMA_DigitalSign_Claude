CREATE TABLE [dbo].[Document_Archive_Decompte] (
    [SOCI_CODE]                     VARCHAR (3)    NOT NULL,
    [TALE_ARCH_ID]                  NUMERIC (11)   NOT NULL,
    [DOSS_TYPE]                     VARCHAR (3)    NOT NULL,
    [DOSS_RANG]                     NUMERIC (18)   NOT NULL,
    [DOAR_ID]                       NUMERIC (18)   IDENTITY (1, 1) NOT NULL,
    [TYDD_CODE]                     VARCHAR (4)    NOT NULL,
    [CLAUSE_ID]                     NUMERIC (18)   NULL,
    [DECO_RANG]                     INT            NULL,
    [DOAA_COMM]                     VARCHAR (1000) NULL,
    [DOAA_DESC]                     VARCHAR (200)  NULL,
    [DOAA_DATE_CLASS]               DATETIME       NULL,
    [DOAA_NUME_STAT]                CHAR (1)       NULL,
    [DOAA_DATE_NUME]                DATETIME       NULL,
    [DOAA_DATE_DOCU]                DATETIME       NULL,
    [DOAA_ORIG]                     VARCHAR (1)    NULL,
    [DOAA_OPER_CODE]                VARCHAR (3)    NULL,
    [DOAA_DATE_CREA]                DATETIME       NULL,
    [DOAA_DATE_MODI]                DATETIME       NULL,
    [DOAA_A_COMPLEMENT]             VARCHAR (1)    NULL,
    [DOAA_DATE_CLASS_ANCIEN_DOC]    DATETIME       NULL,
    [DOAR_TS]                       ROWVERSION     NULL,
    [DOAA_NOM_FICHIER_ELECRONIQUE]  VARCHAR (250)  NULL,
    [DOAA_TYPE_FICHIER_ELECRONIQUE] VARCHAR (50)   NULL,
    CONSTRAINT [PK_Document_Archive_Decompte] PRIMARY KEY CLUSTERED ([TALE_ARCH_ID] ASC, [DOSS_TYPE] ASC, [DOSS_RANG] ASC, [DOAR_ID] ASC) WITH (FILLFACTOR = 90),
    CONSTRAINT [FK_Document_Archive_Decompte_Talent_Archive] FOREIGN KEY ([TALE_ARCH_ID]) REFERENCES [dbo].[Talent_Archive] ([TALE_ARCH_ID]),
    CONSTRAINT [PK_Document_Archive_Decompte_Dossier_Archive] FOREIGN KEY ([TALE_ARCH_ID], [DOSS_RANG], [DOSS_TYPE]) REFERENCES [dbo].[Dossier_Archive] ([TALE_ARCH_ID], [DOSS_RANG], [DOSS_TYPE])
);



