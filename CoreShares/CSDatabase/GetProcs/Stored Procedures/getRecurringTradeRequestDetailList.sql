
CREATE PROCEDURE GetProcs.getRecurringTradeRequestDetailList
AS

SET NOCOUNT ON

SELECT RecurringTradeRequestDetailID, RecurringTradeRequestID, InstrumentID, Amount
FROM RecurringTradeRequestDetails



RETURN