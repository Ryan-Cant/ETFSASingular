

CREATE PROCEDURE DelProcs.delPortfolio
(
  @PortfolioID int
)
AS

DELETE FROM Portfolios WHERE PortfolioID = @PortfolioID


RETURN