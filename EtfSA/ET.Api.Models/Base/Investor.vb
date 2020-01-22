
Public Class Investor
  Inherits APIModelBase
  ''' <summary>
  ''' Investor GUID returned from the DB.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Guid As Guid

  ''' <summary>
  ''' First Name of the Investor
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property FirstName As String

  ''' <summary>
  ''' Surname of the Investor.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
	Public Property Surname As String


	''' <summary>
	''' "The email address for this particular user"
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Property EmailAddress As String

  ''' <summary>
  ''' One Time Pin Method (1 - Email ; 2 - SMS)
  ''' (Updated Via ChangeCommunicationPreference Method.)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property OTPMethod As Integer

  ''' <summary>
  ''' Read only Investor Cell Phone number. (Updated Via ChangeCommunicationPreference Method.)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property CellNo As String

  ''' <summary>
  ''' Investor's Identity Number.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property IDNo As String

  ''' <summary>
  ''' Date of Birth of the investor.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property BirthDate As Date?

  ''' <summary>
  ''' Investor Type. (Currently we only cater for Individulas.)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InvestorTypeID As Integer

  ''' <summary>
  ''' SARS Tax Number
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property TaxNumber As String

  ''' <summary>
  ''' Unique identifier defining the Country of Residence of the investor. 
  ''' Currently only allowing South African investors. (CountryID = 1)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
	Public Property CountryID As Integer

	''' <summary>
	''' Unique identifier that identify a Province from the province table
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Property ProvinceID As Integer

  ''' <summary>
  ''' First Address line.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property AddressLine1 As String

  ''' <summary>
  ''' Second Address Line.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property AddressLine2 As String

  ''' <summary>
  ''' City of Residence.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property City As String

  ''' <summary>
  ''' Suburb of Residence.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Suburb As String

  ''' <summary>
  ''' Postal Code
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
	Public Property PostalCode As String


	''' <summary>
  ''' Current Sign on Status of the investor.
  ''' Used to identify what steps the Investor still needs to complete before they are ready to invest.
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Property InvestorStatusID As Integer

	''' <summary>
  ''' Current Status of Identity Document FICA approval.
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Property InvestorFICAStatusIdentity As Integer

  ''' <summary>
  ''' Reason document was rejected if applicable.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property IdentityStatusReason As String

  ''' <summary>
  ''' Current Status of Proof or Resiidence Document FICA approval.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InvestorFICAStatusAddress As Integer

  ''' <summary>
  ''' Reason document was rejected if applicable.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property AddressStatusReason As String

  ''' <summary>
  ''' Current Status of Bank Detail approval.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InvestorBankDetailStatus As Integer

  ''' <summary>
  ''' Reason bank details were rejected if applicable.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property BankDetailStatusReason As String

  ''' <summary>
  ''' Related Bank ID from the Banks Object.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property BankID As Integer

  ''' <summary>
  ''' Investors Bank Account NUmber.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property AccountNo As String

  ''' <summary>
  ''' Bank Account Type from the BankAccountTypes object.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property BankAccountTypeID As Integer

  ''' <summary>
  ''' Bank Branch Code.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property BranchCode As String

  ''' <summary>
  ''' Date and Time the Bank details were athorised by Hyphen. (If this is populated the bank details are valid.)
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property BankDetailAuthorisedDate As Date?

  ''' <summary>
  ''' Hides the "Take a Tour" info if this is selected. 
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property HideTour As Boolean


  ''' <summary>
  ''' Investor Tax Number Verification stage
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InvestorFICAStatusTaxNumber As Integer

  ''' <summary>
  ''' Reason document was rejected if applicable.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property TaxStatusReason As String
  'Comment: AccountName not required in the front end API, only needed by Global so will just use the Investor's name
  'Public Property AccountName As String

End Class

Public Class InvestorSign
  Inherits Investor

  ''' <summary>
  ''' Password required when the investor makes an update to his profile after the status has reached FICA Approved.
  ''' The status will go back to FICA pending and the Proof Of Address will need to be resubmitted if the user changes their details at this stage.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Password As String

End Class
