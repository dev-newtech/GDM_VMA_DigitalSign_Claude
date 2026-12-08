USE [NGDM];

GO



GO

ALTER TABLE [dbo].[TalentDocument] ADD [TDTY_CODE] VARCHAR (3)   NULL;

GO

ALTER TABLE [dbo].[TalentDocument] ADD CONSTRAINT 
[FK_Talent_Document_Type] FOREIGN KEY ([TDTY_CODE]) REFERENCES [dbo].[Type_Talent_Document] ([TDTY_CODE]);

GO
SET IDENTITY_INSERT [dbo].[Type_Talent_Document] ON 

GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'001', N'Mensurations', '13-01-2020', NULL, N'SYS', 1)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'002', N'Rib', '13-01-2020', NULL, N'SYS', 2)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'003', N'Passeport', '13-01-2020', NULL, N'SYS', 4)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'004', N'Carte d''identité', '13-01-2020', NULL, N'SYS', 6)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'005', N'CMB', '13-01-2020', NULL, N'SYS', 7)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'006', N'Carte vitale', '13-01-2020', NULL, N'SYS', 8)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'007', N'Permis de conduire', '13-01-2020', NULL, N'SYS', 13)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'008', N'Mandat', '13-01-2020', NULL, N'SYS', 14)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'009', N'Titre de séjour ', '13-01-2020', NULL, N'SYS', 15)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'010', N'Bulletin de salaire', '13-01-2020', NULL, N'SYS', 16)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'011', N'AEM', '13-01-2020', NULL, N'SYS', 17)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'012', N'Fiche Congés spectacle', '13-01-2020', NULL, N'SYS', 18)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'013', N'Note de droits d’auteur', '13-01-2020', NULL, N'SYS', 19)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'014', N'Décompte de BNC', '13-01-2020', NULL, N'SYS', 21)
GO
INSERT [dbo].[Type_Talent_Document] ([TDTY_CODE], [TDTY_LIBE], [TDTY_DATE_CREA], [TDTY_DATE_MODI], [TDTY_OPER_CODE], [TDTY_ID]) VALUES (N'015', N'Récapitulatif annuel', '13-01-2020', NULL, N'SYS', 22)
GO
SET IDENTITY_INSERT [dbo].[Type_Talent_Document] OFF
GO

USE NGDM_RefData;

SET IDENTITY_INSERT [dbo].[TableDesc] ON 

INSERT [dbo].[TableDesc] ([Id], [TableName], [Table_Title]) 
VALUES (42, N'Type_Talent_Document', N'Types de documents talent');

SET IDENTITY_INSERT [dbo].[TableDesc] OFF

INSERT [dbo].[ColumnDesc] ([Id_Table], [ModelAttri], [ViewModelAttri], [RefEntities], [Title], [IsVisibleList], [IsVisibleDetail]) VALUES (42, N'TDTY_CODE', N'CodeMain', NULL, N'Code', NULL, NULL)
INSERT [dbo].[ColumnDesc] ([Id_Table], [ModelAttri], [ViewModelAttri], [RefEntities], [Title], [IsVisibleList], [IsVisibleDetail]) VALUES (42, N'TDTY_LIBE', N'LibelleMain', NULL, N'Libellé', NULL, NULL)
INSERT [dbo].[ColumnDesc] ([Id_Table], [ModelAttri], [ViewModelAttri], [RefEntities], [Title], [IsVisibleList], [IsVisibleDetail]) VALUES (42, N'TDTY_DATE_CREA', N'CreateDate', NULL, N'Date de création', NULL, NULL)
INSERT [dbo].[ColumnDesc] ([Id_Table], [ModelAttri], [ViewModelAttri], [RefEntities], [Title], [IsVisibleList], [IsVisibleDetail]) VALUES (42, N'TDTY_DATE_MODI', N'UpdateDate', NULL, N'Date de modification', NULL, NULL)
INSERT [dbo].[ColumnDesc] ([Id_Table], [ModelAttri], [ViewModelAttri], [RefEntities], [Title], [IsVisibleList], [IsVisibleDetail]) VALUES (42, N'TDTY_OPER_CODE', N'UpdateUser', NULL, N'Opérateur', NULL, NULL)
INSERT [dbo].[ColumnDesc] ([Id_Table], [ModelAttri], [ViewModelAttri], [RefEntities], [Title], [IsVisibleList], [IsVisibleDetail]) VALUES (42, N'TDTY_TS', NULL, NULL, NULL, NULL, NULL)
INSERT [dbo].[ColumnDesc] ([Id_Table], [ModelAttri], [ViewModelAttri], [RefEntities], [Title], [IsVisibleList], [IsVisibleDetail]) VALUES (42, N'TDTY_ID', N'Id', NULL, NULL, NULL, NULL)







