

CREATE PROCEDURE InsProcs.insBankAccountType
(
  @BankAccountTypeID int OUTPUT,
  @BankAccountType varchar(30)
)
AS

-- Insert statement
INSERT INTO BankAccountTypes
(
  BankAccountType
)
VALUES
(
  @BankAccountType
)
SET @BankAccountTypeID = SCOPE_IDENTITY()


RETURN