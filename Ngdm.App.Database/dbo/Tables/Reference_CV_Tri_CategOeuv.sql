CREATE TABLE [dbo].[Reference_CV_Tri_CategOeuv] (
    [Id]            INT          IDENTITY (1, 1) NOT NULL,
    [TALE_ID]       NUMERIC (11) NOT NULL,
    [SEAC_CODE]     VARCHAR (3)  NOT NULL,
    [OEUV_CAT_CODE] VARCHAR (3)  NOT NULL,
    [SORT]          INT          NOT NULL,
    [SOCI_CODE]     VARCHAR (3)  NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

