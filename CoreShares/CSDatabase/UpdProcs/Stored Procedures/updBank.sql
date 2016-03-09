

CREATE PROCEDURE [UpdProcs].[updBank]
(
  @BankID int,
  @BankName varchar(50),
  @DefaultBranchCode varchar(30),
  @ImportDate datetime
)
AS

-- Update statement
UPDATE Banks
SET
  BankName = @BankName,
  DefaultBranchCode = @DefaultBranchCode,
  ImportDate = @ImportDate
WHERE BankID = @BankID


RETURN