

CREATE PROCEDURE DelProcs.delRecurringTradeRequest
(
  @RecurringTradeRequestID int
)
AS

DELETE FROM RecurringTradeRequests WHERE RecurringTradeRequestID = @RecurringTradeRequestID


RETURN