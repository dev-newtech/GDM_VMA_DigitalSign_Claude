CREATE TABLE [dbo].[TableDesc] (
    [Id]          INT           IDENTITY (1, 1) NOT NULL,
    [TableName]   VARCHAR (100) NULL,
    [Table_Title] VARCHAR (100) NULL,
    CONSTRAINT [PK_TableDesc] PRIMARY KEY CLUSTERED ([Id] ASC)
);





