

CREATE PROCEDURE UpdProcs.updBankAccountType
(
  @BankAccountTypeID int,
  @BankAccountType varchar(30)
)
AS

-- Update statement
UPDATE BankAccountTypes
SET
  BankAccountType = @BankAccountType
WHERE BankAccountTypeID = @BankAccountTypeID


RETURN