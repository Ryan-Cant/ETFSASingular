

CREATE PROCEDURE DelProcs.delEmailVerification
(
  @EmailVerificationID int
)
AS

DELETE FROM EmailVerifications WHERE EmailVerificationID = @EmailVerificationID


RETURN