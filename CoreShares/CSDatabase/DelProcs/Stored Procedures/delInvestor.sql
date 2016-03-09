

CREATE PROCEDURE DelProcs.delInvestor
(
  @InvestorID int
)
AS

DELETE FROM Investors WHERE InvestorID = @InvestorID


RETURN