

CREATE PROCEDURE [UpdProcs].[updInvestorBankDetail]
(
  @InvestorBankDetailID int,
  --@InvestorID int,
  --@BankID int,
  --@AccountNo varchar(30),
  --@BankAccountTypeID int,
  --@BranchCode varchar(30),
  --@AccountName varchar(100),
  @BankDetailAuthorisedDate date

)
AS

-- Update statement
UPDATE InvestorBankDetails
SET
  --InvestorID = @InvestorID,
  --BankID = @BankID,
  --AccountNo = @AccountNo,
  --BankAccountTypeID = @BankAccountTypeID,
  --BranchCode = @BranchCode,
  --AccountName = @AccountName,
  BankDetailAuthorisedDate = @BankDetailAuthorisedDate
WHERE InvestorBankDetailID = @InvestorBankDetailID


RETURN