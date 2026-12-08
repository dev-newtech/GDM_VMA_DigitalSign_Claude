
CREATE procedure PS_GENERATE_COL_DESC

( @idTable int, @tableName varchar(100) )

AS
BEGIN
select   'INSERT INTO [dbo].[ColumnDesc] ([Id_Table], [ModelAttri]) VALUES (' + cast(@idTable as varchar(2)) + ',  ''' + sc.name  +  ''')'
    from sys.tables st
    inner join sys.columns sc on st.object_id = sc.object_id
    where st.name = @tableName
END