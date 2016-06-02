
Public Class Investor
  Inherits APIModelBase
  ''' <summary>
  ''' Investor GUID returned from the DB.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Guid As Guid
  Public Property FirstName As String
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
  Public Property IDNo As String
  Public Property BirthDate As Date?
  Public Property InvestorTypeID As Integer
  Public Property TaxNumber As String
	Public Property CountryID As Integer

	''' <summary>
	''' Unique identifier that identify a Province from the province table
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Property ProvinceID As Integer
  Public Property AddressLine1 As String
  Public Property AddressLine2 As String
  Public Property City As String
  Public Property Suburb As String
	Public Property PostalCode As String


	''' <summary>
	''' 	Reason for the FICA information being rejected by external party.
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>

	Public Property InvestorStatusID As Integer
	''' <summary>
	''' 		FICA Status Identity
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Property InvestorFICAStatusIdentity As Integer
  Public Property IdentityStatusReason As String
  Public Property InvestorFICAStatusAddress As Integer
  Public Property AddressStatusReason As String
  Public Property InvestorBankDetailStatus As Integer
  Public Property BankDetailStatusReason As String
  ' InvestorBankeDetails
  Public Property BankID As Integer
  Public Property AccountNo As String
  Public Property BankAccountTypeID As Integer
  Public Property BranchCode As String
  'Comment: AccountName not required in the front end API, only needed by Global so will just use the Investor's name
  'Public Property AccountName As String
  Public Property BankDetailAuthorisedDate As Date?


End Class

Public Class InvestorSign
  Inherits Investor

  Public Property Password As String

End Class
