

CREATE PROCEDURE UpdProcs.updRecurringTradeRequest
(
  @RecurringTradeRequestID int,
  @PortfolioID int,
  @DebitOrderFrequencyID int,
  @EscalationPercentage money,
  @DebitOrderDate date,
  @StartDate date,
  @EndDate date,
  @SubmittedDateTime datetime
)
AS

DECLARE @ModifiedDate DateTime

SET @ModifiedDate = GetDate()

-- Update statement
UPDATE RecurringTradeRequests
SET
  PortfolioID = @PortfolioID,
  DebitOrderFrequencyID = @DebitOrderFrequencyID,
  EscalationPercentage = @EscalationPercentage,
  DebitOrderDate = @DebitOrderDate,
  StartDate = @StartDate,
  EndDate = @EndDate,
  SubmittedDateTime = @SubmittedDateTime,
  ModifiedDateTime = @ModifiedDate
WHERE RecurringTradeRequestID = @RecurringTradeRequestID


RETURN