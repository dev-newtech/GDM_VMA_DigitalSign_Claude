CREATE FUNCTION [dbo].[FN_ElimineAccentSQL]
(
@param varchar(60)
)
RETURNS varchar(60)
AS
BEGIN
	RETURN LTRIM(RTRIM(LOWER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(LOWER(@param), 'ê', 'e'), 'è', 'e'), 'ë', 'e'), 'é', 'e'), 'ô', 'o'), 'ö', 'o'), 'î', 'i'), 'ï', 'i'), 'à', 'a'), 'â', 'a'), '?', ''), '!', ''), '-', ' '), '.', ''), 'ç', 'c'), 'û', 'u'), '  ', ' '), ':', ''))))
END