CREATE FUNCTION [dbo].[FN_SERIAL_VALUES]
(
@SousTypeCode varchar(50)
)
RETURNS @returntable TABLE
(
	ColumnValue varchar(50)
)
AS
BEGIN

		DECLARE @TcODE TABLE
		(
			SousTypeCode varchar(50)
		)
		INSERT INTO @TcODE SELECT @SousTypeCode;
		;WITH Vals AS (
				SELECT  SousTypeCode,
						CAST('<d>' + REPLACE(SousTypeCode, ',', '</d><d>') + '</d>' AS XML) XmlColumn
				FROM    @TcODE
		)
		INSERT INTO @returntable
		SELECT  C.value('.','varchar(max)') ColumnValue 
		FROM    Vals 
		CROSS APPLY Vals.XmlColumn.nodes('/d') AS T(C)

	RETURN
END