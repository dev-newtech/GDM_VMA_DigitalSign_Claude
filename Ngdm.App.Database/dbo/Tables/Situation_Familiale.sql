CREATE TABLE [dbo].[Situation_Familiale] (
    [STFM_ID]        INT          IDENTITY (1, 1) NOT NULL,
    [STFM_LIBE]      VARCHAR (50) NOT NULL,
    [STFM_SUPP]      CHAR (1)     NULL,
    [STFM_SUPP_EFFE] DATETIME     NULL,
    [STFM_OPER_CODE] CHAR (3)     NULL,
    [STFM_DATE_CREA] DATETIME     NULL,
    [STFM_DATE_MODI] DATETIME     NULL,
    [STFM_TS]        ROWVERSION   NULL
);

