CREATE TABLE [dbo].[Talent_CV_Synchro] (
    [Id]                  INT            IDENTITY (1, 1) NOT NULL,
    [SynchCvDate]         DATETIME       DEFAULT (getdate()) NULL,
    [SynchCvMode]         VARCHAR (20)   DEFAULT ('Ngdm.App.Web') NOT NULL,
    [SynchCvUser]         VARCHAR (3)    NOT NULL,
    [SynchCvTaleId]       DECIMAL (18)   NOT NULL,
    [SynchCvTaleArchId]   DECIMAL (18)   NOT NULL,
    [SynchCvTaleFullName] NVARCHAR (250) NOT NULL,
    [SynchCvNbAffaires]   INT            DEFAULT ((0)) NOT NULL,
    [SynchCvJson]         NVARCHAR (MAX) DEFAULT ('') NOT NULL,
    [SynchCvSuccess]      BIT            DEFAULT ((0)) NOT NULL,
    [SynchCvMessage]      NVARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

