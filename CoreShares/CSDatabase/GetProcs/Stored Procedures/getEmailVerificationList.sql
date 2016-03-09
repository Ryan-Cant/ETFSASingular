
CREATE PROCEDURE [GetProcs].[getEmailVerificationList]
AS

SET NOCOUNT ON

SELECT EmailVerificationID, EmailAddress, EmailVerificationTypeID, PrimaryKeyID, Salt
FROM EmailVerifications



RETURN