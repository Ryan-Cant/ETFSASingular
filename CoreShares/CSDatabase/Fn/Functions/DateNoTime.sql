/*
	EXEC fn.DateNoTime ('20081006 12:21')
*/

CREATE  FUNCTION [Fn].[DateNoTime]
	(
		@Date DateTime
	)
RETURNS DateTime
AS
BEGIN
	RETURN CONVERT(DateTime, CONVERT(VARCHAR(11), @Date, 111))
END