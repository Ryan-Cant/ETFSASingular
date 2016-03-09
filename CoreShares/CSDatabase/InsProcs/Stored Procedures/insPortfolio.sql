

CREATE PROCEDURE [InsProcs].[insPortfolio]
(
  @PortfolioID int OUTPUT,
	@RecordUID uniqueidentifier,
	@investorID Int,
  @PortfolioTypeID int,
  @PrimaryInd bit = 0
)
AS



-- Insert statement
INSERT INTO Portfolios
(
	RecordUID,
  InvestorID,
  PortfolioTypeID,
  PrimaryInd
)
VALUES
(
	@RecordUID,
  @InvestorID,
  @PortfolioTypeID,
  @PrimaryInd
)
SET @PortfolioID = SCOPE_IDENTITY()


RETURN