
CREATE FUNCTION [Fn].[GetInvestorID]
(
	@UserID Int
)
RETURNS Int
AS
BEGIN

	DECLARE @InvestorID Int

	SET @InvestorID = ISNULL((SELECT TOP 1 InvestorID FROM Investors WHERE @UserID = UserID),0)

	RETURN @InvestorID

END