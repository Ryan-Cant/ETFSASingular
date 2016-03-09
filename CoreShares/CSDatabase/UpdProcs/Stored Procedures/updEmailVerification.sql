

CREATE PROCEDURE [UpdProcs].[updEmailVerification]
(
  @EmailVerificationID int,
  @EmailAddress varchar(255),
	@EmailVerificationTypeID Int = NULL,
  @PrimaryKeyID Int = NULL,
  @Salt varchar(255)
)
AS

-- Update statement
UPDATE EmailVerifications
SET
  EmailAddress = @EmailAddress,
	EmailVerificationTypeID = @EmailVerificationTypeID,
  PrimaryKeyID = @PrimaryKeyID,
  Salt = @Salt
WHERE EmailVerificationID = @EmailVerificationID


RETURN