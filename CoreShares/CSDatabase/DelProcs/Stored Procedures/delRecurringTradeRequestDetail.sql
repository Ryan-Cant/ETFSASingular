

CREATE PROCEDURE DelProcs.delRecurringTradeRequestDetail
(
  @RecurringTradeRequestDetailID int
)
AS

DELETE FROM RecurringTradeRequestDetails WHERE RecurringTradeRequestDetailID = @RecurringTradeRequestDetailID


RETURN