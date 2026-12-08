CREATE TABLE [dbo].[Reference_CV_Tri_Secteur_Chapitre] (
    [Id]        INT          IDENTITY (1, 1) NOT NULL,
    [TALE_ID]   NUMERIC (11) NOT NULL,
    [CHAP_CODE] VARCHAR (3)  NOT NULL,
    [SEAC_CODE] VARCHAR (3)  NOT NULL,
    [SORT]      INT          NOT NULL,
    [SOCI_CODE] VARCHAR (3)  NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

