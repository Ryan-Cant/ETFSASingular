
CREATE PROCEDURE [InsProcs].[insUser]
(
  @UserID int OUTPUT,
  @FirstName varchar(50),
  @LastName varchar(50),
  @UserName varchar(50),
  @Password varchar(200),
  @EmailAddress varchar(100),
  @CreatedBy Int
)
AS

DECLARE @NewSalt Binary(16) = CONVERT(Binary(16), NEWID())

-- Insert statement
INSERT INTO Users
(
  FirstName,
  LastName,
  UserName,
	Salt,
  Password,
  PasswordChangeDate,
  CreatedBy,
  CreatedDate,
  FirstTimeLogin
)
VALUES
(
  @FirstName,
  @LastName,
  @UserName,
	@NewSalt,
  HASHBYTES ('SHA1', @Password + CONVERT(Char(16), @NewSalt)),
  GETDATE(),
  @CreatedBy,
  GETDATE(),
  1
)
SET @UserID = SCOPE_IDENTITY()


RETURN