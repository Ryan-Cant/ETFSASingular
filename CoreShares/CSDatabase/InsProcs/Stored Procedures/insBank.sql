

CREATE PROCEDURE [InsProcs].[insBank]
(
  @BankID int OUTPUT,
  @BankName varchar(50),
  @DefaultBranchCode varchar(30),
  @ImportDate datetime
)
AS

-- Insert statement
INSERT INTO Banks
(
  BankName,
  DefaultBranchCode,
  ImportDate
)
VALUES
(
  @BankName,
  @DefaultBranchCode,
  @ImportDate
)
SET @BankID = SCOPE_IDENTITY()


RETURN