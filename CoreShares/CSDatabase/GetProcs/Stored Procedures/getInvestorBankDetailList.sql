
/*

EXEC [GetProcs].[getInvestorBankDetailList] 88

*/


CREATE PROCEDURE [GetProcs].[getInvestorBankDetailList]
(
	@InvestorID Int,
	@OldInd Bit = 0
)
AS

SET NOCOUNT ON

SELECT InvestorBankDetailID, ibd.InvestorID, BankID, AccountNo, BankAccountTypeID, 
		BranchCode, i.FirstName + ' ' + i.Surname AS AccountName, BankDetailAuthorisedDate, OldInd
FROM InvestorBankDetails ibd
INNER JOIN Investors i ON i.InvestorID = ibd.InvestorID
WHERE (@InvestorID = ibd.InvestorID)
	AND (@OldInd IS NULL OR OldInd = @OldInd)



RETURN