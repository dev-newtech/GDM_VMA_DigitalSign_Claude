CREATE TABLE [dbo].[TalentDocument] (
    [TaleDoc_ID]            DECIMAL (18)  IDENTITY (1, 1) NOT NULL,
    [TaleDoc_Nom]           VARCHAR (250) NULL,
    [TaleDoc_Type]          VARCHAR (250) NULL,
    [TaleDoc_ContentType]   VARCHAR (250) NULL,
    [TaleDoc_ContentLength] NUMERIC (11)  NULL,
    [TaleDoc_OPER_CODE]     VARCHAR (3)   NULL,
    [TaleDoc_DATE_CREA]     DATETIME      NULL,
    [TaleDoc_DATE_MODI]     DATETIME      NULL,
    [TaleDoc_DATE_SUPP]     DATETIME      NULL,
    [SOCI_CODE]             VARCHAR (3)   NULL,
    [TALE_ID]               NUMERIC (11)  NULL,
    [TDTY_CODE]             VARCHAR (3)   NULL,
    [AFFA_ID]               NUMERIC (11)  NULL,
    PRIMARY KEY CLUSTERED ([TaleDoc_ID] ASC),
    FOREIGN KEY ([TALE_ID], [SOCI_CODE]) REFERENCES [dbo].[Talent] ([TALE_ID], [SOCI_CODE]),
    CONSTRAINT [FK_Talent_Document_Type] FOREIGN KEY ([TDTY_CODE]) REFERENCES [dbo].[Type_Talent_Document] ([TDTY_CODE]),
    CONSTRAINT [FK_TalentDocument_Affaire] FOREIGN KEY ([SOCI_CODE], [AFFA_ID]) REFERENCES [dbo].[Affaire] ([SOCI_CODE], [AFFA_ID])
);







