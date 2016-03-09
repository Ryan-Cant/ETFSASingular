

CREATE PROCEDURE DelProcs.delBankAccountType
(
  @BankAccountTypeID int
)
AS

DELETE FROM BankAccountTypes WHERE BankAccountTypeID = @BankAccountTypeID


RETURN