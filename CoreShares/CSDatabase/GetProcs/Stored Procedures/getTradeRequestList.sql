/*
SELECT *
FROM TradeRequests
EXEC [GetProcs].[getTradeRequestList] 47
EXEC [GetProcs].[getTradeRequestList] 47, "233DD5C3-3DAD-48D7-A418-DFD90713C97E"
EXEC [GetProcs].[getTradeRequestList] 47, NULL, 25, NULL, NULL
EXEC [GetProcs].[getTradeRequestList] 47, NULL, 25, NULL, 1


*/
CREATE PROCEDURE [GetProcs].[getTradeRequestList]
(
	@InvestorID Int,
	@RecordUID uniqueidentifier = NULL,
	@PortfolioID Int = NULL,
	@Submitted bit = NULL, -- Used to filter submitted trades
	@SwitchInd bit = NULL -- Filter trades that invlove a switch from the market money account.
)
AS

DECLARE @TradeRequestID int = NULL

IF NOT @RecordUID IS NULL
BEGIN
 SET @TradeRequestID = ISNULL((SELECT TradeRequestID FROM TradeRequests WHERE @RecordUID = RecordUID),0)
END

SET NOCOUNT ON

SELECT TradeRequestID, tr.RecordUID, tr.PortfolioID, InstrumentID, TradeTypeID, tr.PaymentMethodID, RequestDateTime, 
		NoOfUnits, Amount, Percentage, SubmittedDateTime, CancelledDateTime, CancelledReason
FROM TradeRequests tr
	INNER JOIN Portfolios p ON p.PortfolioID = tr.PortfolioID
WHERE (@TradeRequestID IS NULL OR @TradeRequestID = TradeRequestID)
	AND (@InvestorID = p.InvestorID)
	AND (@PortfolioID IS NULL OR tr.PortfolioID = @PortfolioID)
	AND (@Submitted IS NULL OR (@Submitted = 1 AND SubmittedDateTime IS Not NULL) OR (@Submitted = 0 AND SubmittedDateTime IS NULL))
	AND (@SwitchInd IS NULL OR (@SwitchInd = 1 AND TradeTypeID = 3) OR (@SwitchInd = 0 AND TradeTypeID <> 3))

RETURN