/*

DECLARE @p1 int
DECLARE @Guid1 uniqueidentifier
SET @Guid1 = NEWID()
EXEC [InsProcs].[insInvestor] @p1, @Guid1, 1, 'Test', 'User1', 'tu@tu.com'


*/

CREATE PROCEDURE [InsProcs].[insInvestor]
(
	@InvestorID int OUTPUT,
	@RecordUID uniqueidentifier,
	@UserID Int,
	@FirstName varchar(200),
	@Surname varchar(200),
	@EmailAddress varchar(255) = '',
	@OTPMethod int = NULL,
	@CellNo varchar(20) = '',
	@IDNo varchar(13) = '',
	@BirthDate date = NULL,
	@InvestorTypeID int = NULL,
	@TaxNumber varchar(50) = '',
	@CountryID int = NULL,
	@ProvinceID int = NULL,
	@AddressLine1 varchar(50) = '',
	@AddressLine2 varchar(50) = '',
	@City varchar(100) = '',
	@Suburb varchar(100) = '',
	@PostalCode varchar(10) = '',
	@tim_id varchar(50) = ''
)
AS

-- Insert statement
INSERT INTO Investors
(
	RecordUID, 
	UserID, 
	FirstName, 
	Surname, 
	EmailAddress, 
	OTPMethod, 
	CellNo, 
	IDNo, 
	BirthDate, 
	InvestorTypeID, 
	TaxNumber, 
	CountryID, 
	ProvinceID,
	AddressLine1, 
	AddressLine2, 
	City,
	Suburb,
	PostalCode,
	tim_id
)
VALUES
(
	@RecordUID, 
	@UserID, 
	@FirstName, 
	@Surname, 
	@EmailAddress, 
	@OTPMethod, 
	@CellNo, 
	@IDNo, 
	@BirthDate, 
	@InvestorTypeID, 
	@TaxNumber, 
	@CountryID, 
	@ProvinceID,
	@AddressLine1, 
	@AddressLine2, 
	@City,
	@Suburb,
	@PostalCode,
	@tim_id
)
SET @InvestorID = SCOPE_IDENTITY()

RETURN