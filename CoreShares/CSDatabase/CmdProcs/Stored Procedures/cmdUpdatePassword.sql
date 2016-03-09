
/*

EXEC [CmdProcs].[cmdUpdatePassword] 'K8jQ6pR96IJ2%2FUKpQFeimynSnoarUWGi1hXkdX1hsz8%3D', 'p'

	
*/
CREATE PROCEDURE [CmdProcs].[cmdUpdatePassword]
(
	@QueryString As varchar(255) = NULL,
	@NewPassword as varchar(255) = NULL
)
As

DECLARE @UserID Integer, @EmailVerificationID Integer

SELECT TOP 1 @UserID = u.UserID, @EmailVerificationID = EmailVerificationID
FROM Users u
INNER JOIN EmailVerifications ev ON ev.EmailAddress COLLATE DATABASE_DEFAULT = u.EmailAddress COLLATE DATABASE_DEFAULT
WHERE ev.Salt = @QueryString
	AND VerifiedDate IS NULL
	AND ev.EmailVerificationTypeID = 2 -- Forgot Password

	IF ISNULL(@EmailVerificationID,0) <> 0
	BEGIN
	Update EmailVerifications SET VerifiedDate = GetDate() WHERE EmailVerificationID = @EmailVerificationID
	End

IF NOT ISNULL(@UserID,0) = 0
BEGIN

EXEC [CmdProcs].[cmdChangePassword] @UserID, '' ,@NewPassword, 0

	SELECT 1, ''
END
ELSE
BEGIN
	SELECT 0, 'Password Not Updated'
END