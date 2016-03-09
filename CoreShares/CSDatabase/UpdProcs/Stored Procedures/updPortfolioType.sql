

CREATE PROCEDURE [UpdProcs].[updPortfolioType]
(
  @PortfolioTypeID int,
  @PortfolioType varchar(50),
	@TaxFree bit
)
AS

-- Update statement
UPDATE PortfolioTypes
SET
  PortfolioType = @PortfolioType,
	TaxFree = 	@TaxFree
WHERE PortfolioTypeID = @PortfolioTypeID


RETURN