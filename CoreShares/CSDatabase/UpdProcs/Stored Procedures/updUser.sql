

CREATE PROCEDURE [UpdProcs].[updUser]
(
  @UserID int,
  @FirstName varchar(50),
  @LastName varchar(50),
  @UserName varchar(50) = NULL,
  @Password varchar(200),
  @EmailAddress varchar(100),
  @CreatedBy Int = NULL
)
AS

IF ISNULL(@Password, '') <> ''
BEGIN
	--Password has changed
	EXEC CmdProcs.cmdChangePassword @UserID, '', @Password, 0
END


-- Insert statement
UPDATE Users
SET 
  FirstName = @FirstName,
  LastName = @LastName,
	UserName = @UserName,
  EmailAddress = @EmailAddress
WHERE UserID = @UserID


RETURN