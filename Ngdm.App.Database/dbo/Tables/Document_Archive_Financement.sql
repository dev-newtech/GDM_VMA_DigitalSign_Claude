CREATE TABLE [dbo].[Document_Archive_Financement] (
    [SOCI_CODE]                     VARCHAR (3)   NOT NULL,
    [OEUV_ID]                       NUMERIC (11)  NOT NULL,
    [DOSS_TYPE]                     VARCHAR (3)   NOT NULL,
    [TYDF_CODE]                     VARCHAR (3)   NOT NULL,
    [DOAR_ID]                       NUMERIC (18)  IDENTITY (1, 1) NOT NULL,
    [TYCF_CODE]                     VARCHAR (3)   NULL,
    [DOSS_RANG]                     NUMERIC (18)  NULL,
    [DOAR_DESC]                     VARCHAR (200) NULL,
    [DOAR_COMM]                     TEXT          NULL,
    [DOAR_DATE_CLASS]               DATETIME      NULL,
    [DOAR_NUME_STAT]                CHAR (1)      NULL,
    [DOAR_DATE_NUME]                DATETIME      NULL,
    [DOAR_DATE_DOCU]                DATETIME      NULL,
    [DOAR_OPER_CODE]                VARCHAR (3)   NULL,
    [DOAR_REPR]                     CHAR (1)      NULL,
    [DOAR_NBRE_EXEM]                INT           NULL,
    [DOAR_DATE_CREA]                DATETIME      NULL,
    [DOAR_DATE_MODI]                DATETIME      NULL,
    [DOAR_TS]                       ROWVERSION    NULL,
    [DOAR_TYPE_FICHIER_ELECRONIQUE] VARCHAR (250) NULL,
    [DOAR_NOM_FICHIER_ELECRONIQUE]  VARCHAR (250) NULL,
    CONSTRAINT [PK_Document_Archive_Financement] PRIMARY KEY NONCLUSTERED ([OEUV_ID] ASC, [DOSS_TYPE] ASC, [TYDF_CODE] ASC, [DOAR_ID] ASC) WITH (FILLFACTOR = 90)
);





