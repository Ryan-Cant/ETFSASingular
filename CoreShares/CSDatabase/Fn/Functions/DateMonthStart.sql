CREATE  FUNCTION [Fn].[DateMonthStart]
   (@dtDate DateTime)
RETURNS DateTime
AS
BEGIN
  DECLARE @dtReturnDate DateTime
  SET @dtReturnDate = CONVERT(VARCHAR(11), DATEADD( DD, -1 * (SELECT DAY(@dtDate) -1), @dtDate),106)
  RETURN @dtReturnDate
END