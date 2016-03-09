

CREATE PROCEDURE DelProcs.delInvestorType
(
  @InvestorTypeID int
)
AS

DELETE FROM InvestorTypes WHERE InvestorTypeID = @InvestorTypeID


RETURN