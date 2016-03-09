/*

EXEC [GetProcs].[getPortfolioList] 111

*/
CREATE PROCEDURE [GetProcs].[getPortfolioList]
(
	@InvestorID Int,
	@RecordUID uniqueidentifier = NULL,
	@PortfolioID Int = NULL
)
AS

--DECLARE @PortfolioID int = NULL
--DECLARE @InvestorID int = NULL

--SET @InvestorID = Fn.GetInvestorID(@UserID) -- ISNULL((SELECT InvestorID FROM Investors WHERE @UserID = UserID),0)

IF NOT @RecordUID IS NULL
BEGIN
 SET @PortfolioID = ISNULL((SELECT PortfolioID FROM Portfolios WHERE @RecordUID = RecordUID),0)
END


SET NOCOUNT ON


SELECT PortfolioID, RecordUID, InvestorID, PortfolioTypeID, PrimaryInd, 
		TermsAcceptedDate
FROM Portfolios p
WHERE (@PortfolioID IS NULL OR @PortfolioID = PortfolioID)
	AND @InvestorID = p.InvestorID


RETURN