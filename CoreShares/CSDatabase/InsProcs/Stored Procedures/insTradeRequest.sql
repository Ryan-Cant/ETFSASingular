

CREATE PROCEDURE [InsProcs].[insTradeRequest]
(
  @TradeRequestID int OUTPUT,
	@RecordUID uniqueidentifier,
	@InvestorID int,
  @PortfolioID int,
  @InstrumentID int,
  @TradeTypeID int,
	@PaymentMethodID int = NULL,
  @Amount decimal(18, 10) = NULL,
	@Percentage As money,
	@NoOfUnits decimal(18,0) = NULL
)
AS

SET @PortfolioID = ISNULL((SELECT PortfolioID
							FROM Portfolios p
							--INNER JOIN Investors i ON i.InvestorID = p.InvestorID
							WHERE @InvestorID = InvestorID
								AND @PortfolioID = PortfolioID), 0)

IF ISNULL(@PortfolioID,0) = 0
BEGIN
	RAISERROR('CustomError: Portfolio does not match investor.', 11, 10) WITH NOWAIT
	RETURN
END
ELSE
BEGIN
	-- Insert statement
	INSERT INTO TradeRequests
	(
		RecordUID,
	  PortfolioID,
	  InstrumentID,
	  TradeTypeID,
		PaymentMethodID,
	  RequestDateTime,
	  Amount,
		Percentage,
		NoOfUnits
	)
	VALUES
	(
		@RecordUID,
	  @PortfolioID,
	  @InstrumentID,
	  @TradeTypeID,
		@PaymentMethodID,
	  GetDate(),
	  @Amount,
		@Percentage,
		@NoOfUnits
	)
	SET @TradeRequestID = SCOPE_IDENTITY()
END


RETURN