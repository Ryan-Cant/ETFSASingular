/*

SELECT *
FROM Registrations
EXEC [UpdProcs].[updRegistration] 'cgunther@singular.co.za'

SELECT * FROM Investors
SELECT * FROM Users

*/

CREATE PROCEDURE [UpdProcs].[updRegistration]
(
	@EmailAddress As varchar(255) = NULL,
	@QueryString as varchar(255) = NULL
)
AS

DECLARE @RegistrationID Int, @Activated Bit = 0, @EmailVerificationID Int = 0

IF @QueryString IS NULL
BEGIN

	SELECT TOP 1 @RegistrationID = RegistrationID, @Activated = Activated FROM Registrations WHERE EmailAddress = @EmailAddress

END
ELSE
BEGIN

SELECT TOP 1 @RegistrationID = RegistrationID, @Activated = Activated, @EmailAddress = r.EmailAddress,
	@EmailVerificationID = EmailVerificationID
FROM Registrations r
INNER JOIN EmailVerifications ev ON ev.PrimaryKeyID = r.RegistrationID
WHERE ev.Salt = @QueryString
	AND VerifiedDate IS NULL
	AND ev.EmailVerificationTypeID = 1 -- Registration


END

	IF ISNULL(@RegistrationID,0) <> 0
	BEGIN
		IF @Activated = 0
		BEGIN

			-- Update Registration to Active
			UPDATE Registrations SET Activated = 1
			WHERE RegistrationID = @RegistrationID

			DECLARE @UserID Int,
				@InvestorID int,
				@FirstName varchar(200),
				@Surname varchar(200),
				--@EmailAddress varchar(255),
				@Password varbinary(500),
				@Salt binary(16),
				@NewGuid uniqueidentifier = NEWID()
			SELECT @FirstName = FirstName,
				@Surname = Surname,
				--@EmailAddress = EmailAddress,
				@Password = Password, @Salt = Salt
			FROM Registrations
			WHERE RegistrationID = @RegistrationID

			-- Create the User
			SELECT @UserID = UserID FROM Users WHERE EmailAddress = @EmailAddress
			IF ISNULL(@UserID,0) = 0
			BEGIN
				INSERT INTO Users
				SELECT @FirstName, @Surname, @EmailAddress, @Password, @Salt, Getdate(), GETDATE(), NULL, 1, @EmailAddress
				SET @UserID = SCOPE_IDENTITY()
			END


			EXEC [InsProcs].[insInvestor] @InvestorID, @NewGuid, @UserID, @FirstName, @Surname, @EmailAddress

			SELECT 1, ''
		END
		ELSE
		BEGIN
			SELECT 0, 'User already registered with this Email Address'
		END
	END
	ELSE
	BEGIN
		SELECT 0, 'Registration Not Found'
	END

	IF ISNULL(@EmailVerificationID,0) <> 0
	BEGIN
	Update EmailVerifications SET VerifiedDate = GetDate() WHERE EmailVerificationID = @EmailVerificationID
	END

RETURN