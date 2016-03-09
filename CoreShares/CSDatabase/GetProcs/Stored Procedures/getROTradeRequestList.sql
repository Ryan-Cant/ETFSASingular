/*

EXEC [GetProcs].[getROTradeRequestList] 25, NULL, NULL
EXEC [GetProcs].[getROTradeRequestList] 25, NULL, 1


*/
CREATE PROCEDURE [GetProcs].[getROTradeRequestList]
(
	@PortfolioID Int,
	@Submitted bit = NULL, -- Used to filter submitted trades
	@SwitchInd bit = NULL -- Filter trades that invlove a switch from the market money account.
)
AS

SET NOCOUNT ON


SELECT TradeRequestID, tr.RecordUID, tr.PortfolioID, InstrumentID, TradeTypeID,-- tr.PaymentMethodID,
		RequestDateTime, NoOfUnits, Amount, Percentage, SubmittedDateTime, CancelledDateTime, CancelledReason
FROM TradeRequests tr
WHERE	@PortfolioID = PortfolioID
	AND (@Submitted IS NULL OR (@Submitted = 1 AND SubmittedDateTime IS Not NULL) OR (@Submitted = 0 AND SubmittedDateTime IS NULL))
	AND (@SwitchInd IS NULL OR (@SwitchInd = 1 AND TradeTypeID = 3) OR (@SwitchInd = 0 AND TradeTypeID <> 3))


RETURN