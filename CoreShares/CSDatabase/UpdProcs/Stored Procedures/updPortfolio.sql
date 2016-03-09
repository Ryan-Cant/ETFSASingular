

CREATE PROCEDURE [UpdProcs].[updPortfolio]
(
  @PortfolioID int,
	--@RecordUID uniqueidentifier,
  --@InvestorID int,
  --@PortfolioTypeID int,
  --@PrimaryInd bit,
  @TermsAcceptedDate datetime
)
AS

-- Update statement
UPDATE Portfolios
SET
  --InvestorID = @InvestorID,
  --PortfolioTypeID = @PortfolioTypeID,
  --PrimaryInd = @PrimaryInd,
  TermsAcceptedDate = @TermsAcceptedDate
WHERE PortfolioID = @PortfolioID


RETURN