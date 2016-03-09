CREATE PROCEDURE [UpdProcs].[updInvestor]
(
	@InvestorID int,
	--@RecordUID uniqueidentifier,
	@FirstName varchar(200),
	@Surname varchar(200),
	@EmailAddress varchar(255),
	@OTPMethod int,
	@CellNo varchar(20),
	@IDNo varchar(13),
	@BirthDate date,
	@InvestorTypeID int,
	@TaxNumber varchar(50),
	@CountryID int,
	@ProvinceID int,
	@AddressLine1 varchar(50),
	@AddressLine2 varchar(50),
	@City varchar(100),
	@Suburb varchar(100),
	@PostalCode varchar(10),
	@tim_id varchar(50)
)
AS
DECLARE @UserID int

--SET @InvestorID = (SELECT TOP 1 RegistrationID FROM Registrations WHERE RecordUID = @RecordUID) 

-- Update statement
UPDATE Investors
SET
	FirstName = @FirstName,
	Surname = @Surname,  
	EmailAddress = @EmailAddress,
	OTPMethod = @OTPMethod,  
	CellNo = @CellNo,
	IDNo = @IDNo,
	BirthDate = @BirthDate,  
	InvestorTypeID = @InvestorTypeID,
	TaxNumber = @TaxNumber,
	CountryID = @CountryID,
	ProvinceID = @ProvinceID,
	AddressLine1 = @AddressLine1,
	AddressLine2 = @AddressLine2,
	City = @City,
	Suburb = @Suburb,
	PostalCode = @PostalCode,
	@UserID = UserID, -- Yes! This is Supposed to be like this. (The user id is then used to update the user details),
	tim_id = @tim_id
WHERE InvestorID = @InvestorID


-- Also update the User details, as they are linked
UPDATE Users
SET FirstName = @FirstName, LastName = @Surname, EmailAddress = @EmailAddress
WHERE UserID = @UserID






RETURN