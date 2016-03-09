

CREATE PROCEDURE [InsProcs].[insInvestorBankDetail]
(
  @InvestorBankDetailID int OUTPUT,
  @InvestorID int,
  @BankID int,
  @AccountNo varchar(30),
  @BankAccountTypeID int,
  @BranchCode varchar(30)
  --@AccountName varchar(100) -- AccountName will just be the Investor's name, see getInvestorBankDetailList
)
AS

-- Insert statement
INSERT INTO InvestorBankDetails
(
  InvestorID,
  BankID,
  AccountNo,
  BankAccountTypeID,
  BranchCode,
  AccountName
)
VALUES
(
  @InvestorID,
  @BankID,
  @AccountNo,
  @BankAccountTypeID,
  @BranchCode,
  ''
)
SET @InvestorBankDetailID = SCOPE_IDENTITY()

-- Mark all existing accounts as old if we insert a new one.
UPDATE InvestorBankDetails SET OldInd = 1 WHERE InvestorID = @InvestorID AND InvestorBankDetailID <> @InvestorBankDetailID



RETURN