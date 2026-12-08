CREATE TABLE [dbo].[ColumnDesc] (
    [Id]              INT           IDENTITY (1, 1) NOT NULL,
    [Id_Table]        INT           NOT NULL,
    [ModelAttri]      VARCHAR (MAX) NULL,
    [ViewModelAttri]  VARCHAR (MAX) NULL,
    [RefEntities]     VARCHAR (MAX) NULL,
    [Title]           VARCHAR (MAX) NULL,
    [IsVisibleList]   BIT           NULL,
    [IsVisibleDetail] BIT           NULL,
    CONSTRAINT [PK_ColumnDesc] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ColumnDesc_TableDesc] FOREIGN KEY ([Id_Table]) REFERENCES [dbo].[TableDesc] ([Id])
);



