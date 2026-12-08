CREATE TABLE [dbo].[Rang_Decompte] (
    [CLAU_ID]   NUMERIC (18) NULL,
    [RADE_COMP] NUMERIC (18) NULL,
    [RADE_TS]   ROWVERSION   NULL,
    CONSTRAINT [FK_Rang_Clause_Clause] FOREIGN KEY ([CLAU_ID]) REFERENCES [dbo].[Clause] ([CLAU_ID])
);

