

CREATE PROCEDURE [UpdProcs].[updTradeRequest]
(
	@TradeRequestID int,
	@InvestorID int,
	--@RecordUID uniqueidentifier,
	@SubmittedDateTime datetime,
	@CancelledDateTime datetime,
	@CancelledReason varchar(200)
)
AS
	-- Update statement
	UPDATE tr
	SET
	  SubmittedDateTime = @SubmittedDateTime,
		CancelledDateTime = @CancelledDateTime,
		CancelledReason = @CancelledReason
	FROM TradeRequests tr
	INNER JOIN Portfolios p ON tr.PortfolioID = p.PortfolioID
	WHERE TradeRequestID = @TradeRequestID
		AND p.InvestorID = @InvestorID

RETURN