

CREATE PROCEDURE [InsProcs].[insPortfolioType]
(
  @PortfolioTypeID int OUTPUT,
  @PortfolioType varchar(50),
	@TaxFree bit
)
AS

-- Insert statement
INSERT INTO PortfolioTypes
(
  PortfolioType,
	TaxFree
)
VALUES
(
  @PortfolioType,
	@TaxFree
)
SET @PortfolioTypeID = SCOPE_IDENTITY()


RETURN