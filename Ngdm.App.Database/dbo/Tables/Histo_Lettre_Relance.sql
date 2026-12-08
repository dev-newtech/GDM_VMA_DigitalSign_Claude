CREATE TABLE [dbo].[Histo_Lettre_Relance] (
    [ID]             NUMERIC (18)  IDENTITY (1, 1) NOT NULL,
    [SOCI_CODE]      VARCHAR (5)   NULL,
    [OPER_CODE]      VARCHAR (5)   NULL,
    [DATE_HISTO]     DATETIME      NULL,
    [TYPE_EDIT]      VARCHAR (20)  NULL,
    [DATE_DEBUT]     DATETIME      NULL,
    [DATE_FIN]       DATETIME      NULL,
    [CATE_OEUV]      VARCHAR (12)  NULL,
    [APPEL_COUT]     INT           NULL,
    [SOUS_TYPE_OEUV] VARCHAR (12)  NULL,
    [NUME_TEXT]      VARCHAR (3)   NULL,
    [CLAU_ID]        NUMERIC (18)  NULL,
    [CPTR_ID]        NUMERIC (18)  NULL,
    [CONT_ID]        NUMERIC (18)  NULL,
    [CONT_NOM]       VARCHAR (200) NULL
);

