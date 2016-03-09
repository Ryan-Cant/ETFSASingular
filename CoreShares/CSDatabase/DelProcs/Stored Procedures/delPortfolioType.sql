

CREATE PROCEDURE DelProcs.delPortfolioType
(
  @PortfolioTypeID int
)
AS

DELETE FROM PortfolioTypes WHERE PortfolioTypeID = @PortfolioTypeID


RETURN