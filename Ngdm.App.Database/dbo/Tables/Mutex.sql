CREATE TABLE [dbo].[Mutex] (
    [IdMutex]                INT         NOT NULL,
    [SOCI_CODE]              VARCHAR (3) NULL,
    [IsBatchComptaRunning]   BIT         DEFAULT ((0)) NOT NULL,
    [IsBatchFactRunning]     BIT         DEFAULT ((0)) NOT NULL,
    [IsBatchEcritureRunning] BIT         DEFAULT ((0)) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdMutex] ASC)
);

