

CREATE PROCEDURE DelProcs.delBank
(
  @BankID int
)
AS

DELETE FROM Banks WHERE BankID = @BankID


RETURN