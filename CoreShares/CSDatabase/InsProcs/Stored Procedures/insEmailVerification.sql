

CREATE PROCEDURE [InsProcs].[insEmailVerification]
(
  @EmailVerificationID int OUTPUT,
  @EmailAddress varchar(255),
	@EmailVerificationTypeID Int = NULL,
  @PrimaryKeyID Int = NULL,
  @Salt varchar(255)
)
AS

-- Insert statement
INSERT INTO EmailVerifications
(
  EmailAddress,
	EmailVerificationTypeID,
  PrimaryKeyID,
  Salt
)
VALUES
(
  @EmailAddress,
	@EmailVerificationTypeID,
  @PrimaryKeyID,
  @Salt
)
SET @EmailVerificationID = SCOPE_IDENTITY()


RETURN