CREATE FUNCTION [Fn].[DateMonthEnd]
   (@dtDate DateTime)
RETURNS DateTime
AS
BEGIN
  DECLARE @dtReturnDate DateTime

	SET @dtReturnDate = DateAdd(d, -1, fn.DateMonthStart(DATEAdd(M,1,@dtDate)))
  RETURN @dtReturnDate
END