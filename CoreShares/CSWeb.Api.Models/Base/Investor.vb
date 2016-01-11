Public Class Investor
  Inherits APIModelBase

  Public Property UserID As Integer
  Public Property FirstName As String
  Public Property Surname As String
  Public Property EmailAddress As String
  Public Property OTPMethod As Integer
  Public Property CellNo As String
  Public Property IDNo As String
  Public Property BirthDate As Date?
  Public Property InvestorTypeID As Integer
  Public Property TaxNumber As String
  Public Property AddressLine1 As String
  Public Property AddressLine2 As String
  Public Property CountryID As Integer
  Public Property PostalCode As String
  Public Property FicaVerified As Boolean
  ' Below properties given default values as CodeFunc needed the completed model
  ' ToDo: Remove Default values once the respective properties have been implemented properly in Invesor business object

  Public Property BankID As Integer ' = 1
  Public Property AccountNo As String ' = "987654321"
  Public Property BankAccountTypeID As Integer
  Public Property BranchCode As String ' = "000000"
  'Public Property AccountName As String ' Don't need this in the API, will just use the Investor's name
  Public Property BankDetailAuthorisedDate As Date?

  Public Property InvestorStatusID As Integer

End Class
