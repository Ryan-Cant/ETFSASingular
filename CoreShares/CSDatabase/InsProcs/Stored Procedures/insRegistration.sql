/*

DECLARE @p1 int
DECLARE @Guid1 uniqueidentifier
SET @Guid1 = NEWID()
EXEC [InsProcs].[insRegistration] @p1, @Guid1, 'Test', 'User1', 'tu@tu.com', 'password'


declare @p1 int
set @p1=22
exec InsProcs.insRegistration @RegistrationID=@p1 output,@RecordUID='DBDE3495-CF53-4FD5-B456-AE88346C747A',
	@FirstName=N'Chase1',@Surname=N'Gunther',
	@EmailAddress=N'cgunther@singular.co.za',@Password=N'p'
select @p1

*/

CREATE PROCEDURE [InsProcs].[insRegistration]
(
  @RegistrationID int OUTPUT,
  @RecordUID uniqueidentifier,
  @FirstName varchar(200),
  @Surname varchar(200),
  @EmailAddress varchar(255),
  @Password varchar(200)
)
AS

DECLARE @NewSalt Binary(16) = CONVERT(Binary(16), NEWID())
DECLARE @Activated Bit

--DECLARE @EmailAddress varchar(255)
--SET @EmailAddress = N'cgunther@singular.co.za'
SELECT TOP 1 @RegistrationID = RegistrationID, @RecordUID = RecordUID, @Activated = Activated	FROM Registrations WHERE EmailAddress = @EmailAddress

IF @RegistrationID IS NULL
BEGIN
	-- Insert statement
	INSERT INTO Registrations
	(
		RecordUID,
		FirstName,
		Surname,
		EmailAddress,
		Salt,
		Password,
		CreatedDate
	)
	VALUES
	(
		@RecordUID,
		@FirstName,
		@Surname,
		@EmailAddress,
		@NewSalt,
		HASHBYTES ('SHA1', @Password + CONVERT(Char(16), @NewSalt)),
		GETDATE()
	)
	SET @RegistrationID = SCOPE_IDENTITY()


END
ELSE
BEGIN
-- Else update existing registration if not yet activated
	IF @Activated = 1
	BEGIN

		RAISERROR('CustomError: User already registered', 11, 10) WITH NOWAIT
		RETURN

	END
	ELSE
	Begin

		UPDATE Registrations SET 
			FirstName = @FirstName,
			Surname = @Surname, 
			Salt = @NewSalt,
			[Password] = HASHBYTES ('SHA1', @Password + CONVERT(Char(16), @NewSalt)),
			CreatedDate = GETDATE()
		WHERE RegistrationID = @RegistrationID
			AND EmailAddress = @EmailAddress
	END
END

RETURN