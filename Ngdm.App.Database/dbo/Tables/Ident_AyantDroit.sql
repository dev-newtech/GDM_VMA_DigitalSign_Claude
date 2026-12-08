CREATE TABLE [dbo].[Ident_AyantDroit] (
    [SOCI_CODE] VARCHAR (3)  NOT NULL,
    [IDAD_COMP] NUMERIC (18) NOT NULL,
    [IDAD_TS]   ROWVERSION   NULL,
    CONSTRAINT [FK_Ident_AyantDroit_Societe] FOREIGN KEY ([SOCI_CODE]) REFERENCES [dbo].[Societe] ([SOCI_CODE])
);

