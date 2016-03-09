/*

	SELECT dbo.FormatDate('20050509 15:30', 'dd-MMM-yy HH:mm')

*/



CREATE FUNCTION [Fn].[FormatDate] 
(@date datetime, @format varchar(50))  
	RETURNS VARCHAR(50) AS  
BEGIN 

DECLARE @pos AS INTEGER
DECLARE @char AS VARCHAR(1)

-- Replace Year
	SET @pos = CHARINDEX('yyyy', @format)
	WHILE @pos > 0
	BEGIN
		SET @format = STUFF(@format, @pos, 4, DATENAME(yyyy, @date))
		SET @pos = CHARINDEX('yyyy', @format)
	END
	
	SET @pos = CHARINDEX('yy', @format)
	WHILE @pos > 0
	BEGIN
		SET @format = STUFF(@format, @pos, 2, RIGHT(DATENAME(yyyy, @date) ,2))
		--PRINT @format
		SET @pos = CHARINDEX('yy', @format)
	END

-- Replace Month
	SET @pos = CHARINDEX('MMMM', @format)
	WHILE @pos > 0
	BEGIN
		SET @format = STUFF(@format, @pos, 4, DATENAME(month, @date))
		SET @pos = CHARINDEX('MMMM', @format)
	END
	
	SET @pos = CHARINDEX('MMM', @format)
	WHILE @pos > 0
	BEGIN
		SET @format = STUFF(@format, @pos, 3, LEFT(DATENAME(month, @date), 3))
		SET @pos = CHARINDEX('MMM', @format)
	END

	SET @pos = CHARINDEX('MM', @format)
	WHILE @pos > 0
	BEGIN
		SET @format = STUFF(@format, @pos, 2, RIGHT(('0' + CAST(DATEPART(month, @date) AS VARCHAR(2))), 2))
		SET @pos = CHARINDEX('MM', @format)
	END
	
	SET @pos = CHARINDEX('M', @format)
	WHILE @pos > 0
	BEGIN
-- account for MArch and deceMBer
		SET @char = SUBSTRING(@format, @pos + 1, 1)
		IF (@char <> 'a') AND (@char <> 'b')
			BEGIN
				SET @format = STUFF(@format, @pos, 1, CAST(DATEPART(month, @date) AS VARCHAR(2)))
				SET @pos = CHARINDEX('M', @format)
			END
		ELSE
			BEGIN
				SET @pos = CHARINDEX('M', @format, @pos + 1)
			END
	END
-- Replace Day
	SET @pos = CHARINDEX('dddd', @format)
	WHILE @pos > 0
	BEGIN
		SET @format = STUFF(@format, @pos, 4, DATENAME(weekday, @date))
		SET @pos = CHARINDEX('dddd', @format)
	END
	
	SET @pos = CHARINDEX('ddd', @format)
	WHILE @pos > 0
	BEGIN
		SET @format = STUFF(@format, @pos, 3, LEFT(DATENAME(weekday, @date), 3))
		SET @pos = CHARINDEX('ddd', @format)
	END

	SET @pos = CHARINDEX('dd', @format)
	WHILE @pos > 0
	BEGIN
		SET @format = STUFF(@format, @pos, 2, RIGHT(('0' + DATENAME(day, @date)), 2))
		SET @pos = CHARINDEX('dd', @format)
	END

	SET @pos = CHARINDEX('d', @format)
	WHILE @pos > 0
	BEGIN
		-- account for DEcember, sunDAy --> saturDAy, weDNesday
		SET @char = SUBSTRING(@format, @pos + 1, 1)
		IF (@char <> 'e') AND (@char <> 'a') AND (@char <> 'n')
			BEGIN
				SET @format = STUFF(@format, @pos, 1, CAST(DATEPART(day, @date) AS VARCHAR(2)))
				SET @pos = CHARINDEX('d', @format)
			END
		ELSE
			BEGIN
				SET @pos = CHARINDEX('d', @format, @pos + 1)
			END
	END


IF @format = '--' OR @format = '  ' OR @format = '//' SET @format = 'No Date' 

RETURN @format

END