
CREATE PROCEDURE [UpdProcs].[updSchedulerTradeRequest]
(
	@PortfolioID int,
	@TradeTypeID INT,
	@InstrumentID int,
	@PaymentMethodID int,
	@SubmittedDateTime datetime
)
AS
-- Update statement
UPDATE RecurringTradeRequests
SET SubmittedDateTime = @SubmittedDateTime
WHERE PortfolioID = @PortfolioID
	AND @PaymentMethodID = 3
	AND @TradeTypeID = 1

-- Update statement
UPDATE TradeRequests
SET SubmittedDateTime = @SubmittedDateTime
WHERE PortfolioID = @PortfolioID
	AND InstrumentID = @InstrumentID
	AND PaymentMethodID = @PaymentMethodID
	AND @PaymentMethodID <> 3

RETURN