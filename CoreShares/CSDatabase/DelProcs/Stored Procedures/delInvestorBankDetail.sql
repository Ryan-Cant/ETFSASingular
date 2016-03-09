

CREATE PROCEDURE DelProcs.delInvestorBankDetail
(
  @InvestorBankDetailID int
)
AS

DELETE FROM InvestorBankDetails WHERE InvestorBankDetailID = @InvestorBankDetailID


RETURN