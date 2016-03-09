

CREATE PROCEDURE InsProcs.insRecurringTradeRequest
(
  @RecurringTradeRequestID int OUTPUT,
  @PortfolioID int,
  @DebitOrderFrequencyID int,
  @EscalationPercentage money,
  @DebitOrderDate date,
  @StartDate date,
  @EndDate date,
  @SubmittedDateTime datetime
)
AS

DECLARE @ModifiedDate DateTime, @CreatedDate DateTime

SET @ModifiedDate = GetDate()
SET @CreatedDate = @ModifiedDate

-- Insert statement
INSERT INTO RecurringTradeRequests
(
  PortfolioID,
  DebitOrderFrequencyID,
  EscalationPercentage,
  DebitOrderDate,
  StartDate,
  EndDate,
  SubmittedDateTime,
  CreatedDateTime,
  ModifiedDateTime
)
VALUES
(
  @PortfolioID,
  @DebitOrderFrequencyID,
  @EscalationPercentage,
  @DebitOrderDate,
  @StartDate,
  @EndDate,
  @SubmittedDateTime,
  @CreatedDate,
  @ModifiedDate
)
SET @RecurringTradeRequestID = SCOPE_IDENTITY()


RETURN