

CREATE PROCEDURE InsProcs.insRecurringTradeRequestDetail
(
  @RecurringTradeRequestDetailID int OUTPUT,
  @RecurringTradeRequestID int,
  @InstrumentID int,
  @Amount money
)
AS

-- Insert statement
INSERT INTO RecurringTradeRequestDetails
(
  RecurringTradeRequestID,
  InstrumentID,
  Amount
)
VALUES
(
  @RecurringTradeRequestID,
  @InstrumentID,
  @Amount
)
SET @RecurringTradeRequestDetailID = SCOPE_IDENTITY()


RETURN