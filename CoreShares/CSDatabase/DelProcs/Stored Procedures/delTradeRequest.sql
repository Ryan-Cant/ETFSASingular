

CREATE PROCEDURE DelProcs.delTradeRequest
(
  @TradeRequestID int
)
AS

DELETE FROM TradeRequests WHERE TradeRequestID = @TradeRequestID


RETURN