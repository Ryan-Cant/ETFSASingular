

CREATE PROCEDURE UpdProcs.updRecurringTradeRequestDetail
(
  @RecurringTradeRequestDetailID int,
  @RecurringTradeRequestID int,
  @InstrumentID int,
  @Amount money
)
AS

-- Update statement
UPDATE RecurringTradeRequestDetails
SET
  RecurringTradeRequestID = @RecurringTradeRequestID,
  InstrumentID = @InstrumentID,
  Amount = @Amount
WHERE RecurringTradeRequestDetailID = @RecurringTradeRequestDetailID


RETURN