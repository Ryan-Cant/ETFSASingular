' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
Imports System.ComponentModel.DataAnnotations
Imports ET.Lib.Investors.ReadOnly
Imports ET.Lib.CommonData.Enums
Imports ET.Api.Models
Imports ET.Lib.Integration

#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()>
  Public Class Investor
    Inherits ETBusinessBase(Of Investor)
    Implements ITauInvestor

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property InvestorID() As Integer Implements ITauInvestor.InvestorID
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

    Public Shared UserIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.UserID, "User", 0)
    ''' <summary>
    ''' Gets the User value
    ''' </summary>
    <Display(Name:="User", Description:="")>
    Public ReadOnly Property UserID() As Integer?
      Get
        Return GetProperty(UserIDProperty)
      End Get

    End Property

    Public Shared FirstNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", "")
    ''' <summary>
    ''' Gets and sets the First Name value
    ''' </summary>
    <Display(Name:="First Name", Description:=""),
    StringLength(50, ErrorMessage:="First Name cannot be more than 50 characters"),
    Required(ErrorMessage:="First Name required")>
    Public Property FirstName() As String Implements ITauInvestor.FirstName
      Get
        Return GetProperty(FirstNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(FirstNameProperty, Value)
      End Set
    End Property

    Public Shared SurnameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Surname, "Surname", "")
    ''' <summary>
    ''' Gets and sets the Surname value
    ''' </summary>
    <Display(Name:="Surname", Description:=""),
    StringLength(50, ErrorMessage:="Surname cannot be more than 50 characters"),
    Required(ErrorMessage:="Surname required")>
    Public Property Surname() As String Implements ITauInvestor.Surname
      Get
        Return GetProperty(SurnameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SurnameProperty, Value)
      End Set
    End Property

    Public Shared EmailAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "Email Address", "")
    ''' <summary>
    ''' Gets and sets the Email Address value
    ''' </summary>
    <Display(Name:="Email Address", Description:="The email address for this particular user"),
    Required(ErrorMessage:="Email Address required"),
    StringLength(255, ErrorMessage:="Email Address cannot be more than 255 characters")>
    Public Property EmailAddress() As String Implements ITauInvestor.EmailAddress
      Get
        Return GetProperty(EmailAddressProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(EmailAddressProperty, Value)
      End Set
    End Property

    'Public Shared OTPMethodProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.OTPMethod, "OTP Method", Nothing)
    ' ''' <summary>
    ' ''' Gets and sets the OTP Method value
    ' ''' </summary>
    '<Display(Name:="OTP Method", Description:="One Time Pin Method")>
    'Public Property OTPMethod() As Integer?
    '  Get
    '    Return GetProperty(OTPMethodProperty)
    '  End Get
    '  Set(ByVal Value As Integer?)
    '    SetProperty(OTPMethodProperty, Value)
    '  End Set
    'End Property

    Public Shared CellNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CellNo, "Cell No", "")
    ''' <summary>
    ''' Gets and sets the Cell No value
    ''' </summary>
    <Display(Name:="Cell No", Description:=""),
    StringLength(20, ErrorMessage:="Cell No cannot be more than 20 characters")>
    Public Property CellNo() As String Implements ITauInvestor.CellNo
      Get
        Return GetProperty(CellNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CellNoProperty, Value)
      End Set
    End Property

    Public Shared IDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID No", "")
    ''' <summary>
    ''' Gets and sets the ID No value
    ''' </summary>
    <Display(Name:="ID No", Description:=""),
    StringLength(13, ErrorMessage:="ID No cannot be more than 13 characters")>
    Public Property IDNo() As String Implements ITauInvestor.IDNo
      Get
        Return GetProperty(IDNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(IDNoProperty, Value)
        SetGenderTitle()
      End Set
    End Property

    Public Shared PassportCountryOfIssueIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PassportCountryOfIssueID, "Passport country of issue", Nothing)
    ''' <summary>
    ''' Gets and sets the Passport Country of Issue ID value
    ''' </summary>
    <Display(Name:="Country of issue", Description:=""), DataAnnotations.DropDownWeb(GetType(Maintenance.ROCountryList))>
    Public Property PassportCountryOfIssueID() As Integer? Implements ITauInvestor.PassportCountryOfIssueID
      Get
        Return GetProperty(PassportCountryOfIssueIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(PassportCountryOfIssueIDProperty, Value)
      End Set
    End Property

    Public Shared TitleProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Title, "Title", "")
    ''' <summary>
    ''' Gets and sets the Title value
    ''' </summary>
    <Display(Name:="Title", Description:=""),
    StringLength(20, ErrorMessage:="Title cannot be more than 20 characters")>
    Public Property Title() As String Implements ITauInvestor.Title
      Get
        Return GetProperty(TitleProperty)
      End Get
      Set(value As String)
        SetProperty(TitleProperty, value)
      End Set
    End Property

    Public Shared GenderProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Gender, "Gender", "")
    ''' <summary>
    ''' Gets and sets the Title value
    ''' </summary>
    <Display(Name:="Gender", Description:=""),
    StringLength(20, ErrorMessage:="Gender cannot be more than 20 characters")>
    Public Property Gender() As String Implements ITauInvestor.Gender
      Get
        Return GetProperty(GenderProperty)
      End Get
      Set(value As String)
        SetProperty(GenderProperty, value)
      End Set
    End Property

    Public Shared BirthDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.BirthDate, "Birth Date")
    ''' <summary>
    ''' Gets and sets the Birth Date value
    ''' </summary>
    <Display(Name:="Birth Date", Description:="")>
    Public Property BirthDate As DateTime? Implements ITauInvestor.BirthDate
      Get
        Return GetProperty(BirthDateProperty)
      End Get
      Set(ByVal Value As DateTime?)
        SetProperty(BirthDateProperty, Value)
      End Set
    End Property


    Public Shared InvestorTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorTypeID, "Investor Type", Nothing)
    ''' <summary>
    ''' Gets and sets the Investor Type value
    ''' </summary>
    <Display(Name:="Investor Type", Description:=""), DataAnnotations.DropDownWeb(GetType(Maintenance.InvestorTypeList))>
    Public Property InvestorTypeID() As Integer?
      Get
        Return GetProperty(InvestorTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InvestorTypeIDProperty, Value)
      End Set
    End Property


    Public Shared TaxNumberProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TaxNumber, "Tax Number", "")
    ''' <summary>
    ''' Gets and sets the Tax Number value
    ''' </summary>
    <Display(Name:="Tax Number", Description:=""),
    StringLength(10, ErrorMessage:="Tax Number cannot be more than 10 characters")>
    Public Property TaxNumber() As String Implements ITauInvestor.TaxNumber
      Get
        Return GetProperty(TaxNumberProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(TaxNumberProperty, Value)
      End Set
    End Property

    Public Shared CountryIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.CountryID, "Country", 0)
    ''' <summary>
    ''' Gets and sets the Country ID value
    ''' </summary>
    <Display(Name:="Country", Description:=""), DataAnnotations.DropDownWeb(GetType(Maintenance.ROCountryList))>
    Public Property CountryID() As Integer? Implements ITauInvestor.CountryID
      Get
        Return GetProperty(CountryIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(CountryIDProperty, Value)
      End Set
    End Property

    Public Shared ProvinceIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.ProvinceID, "Province", Nothing)
    ''' <summary>
    ''' Gets and sets the Province value
    ''' </summary>
    <Display(Name:="Province", Description:="South African Province from the Provinces table."), Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.ROProvinceList))>
    Public Property ProvinceID() As Integer? Implements ITauInvestor.ProvinceID
      Get
        Return GetProperty(ProvinceIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(ProvinceIDProperty, Value)
      End Set
    End Property

    Public Shared AddressLine1Property As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AddressLine1, "Building or complex", "")
    ''' <summary>
    ''' Gets and sets the Address line 1 value
    ''' </summary>
    <Display(Name:="Building or complex", Description:=""),
    StringLength(100, ErrorMessage:="Building or complex cannot be more than 100 characters")>
    Public Property AddressLine1() As String Implements ITauInvestor.AddressLine1
      Get
        Return GetProperty(AddressLine1Property)
      End Get
      Set(ByVal Value As String)
        SetProperty(AddressLine1Property, Value)
      End Set
    End Property

    Public Shared AddressLine2Property As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AddressLine2, "Street address 1", "")
    ''' <summary>
    ''' Gets and sets the Address line 2 value
    ''' </summary>
    <Display(Name:="Street address 1", Description:=""),
    StringLength(100, ErrorMessage:="Street address 1 cannot be more than 100 characters")>
    Public Property AddressLine2() As String Implements ITauInvestor.AddressLine2
      Get
        Return GetProperty(AddressLine2Property)
      End Get
      Set(ByVal Value As String)
        SetProperty(AddressLine2Property, Value)
      End Set
    End Property

    Public Shared AddressLine3Property As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AddressLine3, "Street address 2", "")
    ''' <summary>
    ''' Gets and sets the Address line 3
    ''' </summary>
    <Display(Name:="Street address 2", Description:=""),
    StringLength(100, ErrorMessage:="Street address 2 cannot be more than 100 characters")>
    Public Property AddressLine3() As String Implements ITauInvestor.AddressLine3
      Get
        Return GetProperty(AddressLine3Property)
      End Get
      Set(ByVal Value As String)
        SetProperty(AddressLine3Property, Value)
      End Set
    End Property

    Public Shared CityProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.City, "City", "")
    ''' <summary>
    ''' Gets and sets the City value
    ''' </summary>
    <Display(Name:="City", Description:=""),
    StringLength(100, ErrorMessage:="City cannot be more than 100 characters")>
    Public Property City() As String Implements ITauInvestor.City
      Get
        Return GetProperty(CityProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CityProperty, Value)
      End Set
    End Property

    Public Shared SuburbProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Suburb, "Suburb", "")
    ''' <summary>
    ''' Gets and sets the Suburb value
    ''' </summary>
    <Display(Name:="Suburb", Description:=""),
    StringLength(100, ErrorMessage:="Suburb cannot be more than 100 characters")>
    Public Property Suburb() As String Implements ITauInvestor.Suburb
      Get
        Return GetProperty(SuburbProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SuburbProperty, Value)
      End Set
    End Property

    Public Shared PostalCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.PostalCode, "Postal Code", "")
    ''' <summary>
    ''' Gets and sets the Postal Code value
    ''' </summary>
    <Display(Name:="Postal Code", Description:=""),
    StringLength(20, ErrorMessage:="Postal Code cannot be more than 20 characters")>
    Public Property PostalCode() As String Implements ITauInvestor.PostalCode
      Get
        Return GetProperty(PostalCodeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(PostalCodeProperty, Value)
      End Set
    End Property

    Public Shared FicaSubmittedDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.FicaSubmittedDate, "Fica Submitted Date")
    ''' <summary>
    ''' Gets and sets the Fica Submitted Date value
    ''' </summary>
    <Display(Name:="Fica Submitted Date", Description:="")>
    Public Property FicaSubmittedDate As DateTime?
      Get
        Return GetProperty(FicaSubmittedDateProperty)
      End Get
      Set(ByVal Value As DateTime?)
        SetProperty(FicaSubmittedDateProperty, Value)
      End Set
    End Property

    Public Shared InvestorFICAStatusIDIdentityProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorFICAStatusIDIdentity, "FICA Status Identity", 1)
    ''' <summary>
    ''' Gets and sets the Investor Status ID value
    ''' </summary>
    <Display(Name:="FICA Status Identity", Description:="FICA Status Identity"), DataAnnotations.DropDownWeb(GetType(CommonData.Enums.InvestorFICAStatus))>
    Public ReadOnly Property InvestorFICAStatusIDIdentity() As Integer
      Get
        Return GetProperty(InvestorFICAStatusIDIdentityProperty)
      End Get
    End Property

    Public Shared IdentityFailedReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IdentityFailedReason, "Identity Failed Reason", "")
    ''' <summary>
    ''' Gets and sets the Identity Failed Reason value
    ''' </summary>
    <Display(Name:="Identity Failed Reason", Description:="Reason for the FICA Identity information being rejected by external party."),
    StringLength(255, ErrorMessage:="Fica Identity Failed Reason cannot be more than 255 characters")>
    Public ReadOnly Property IdentityFailedReason() As String
      Get
        Return GetProperty(IdentityFailedReasonProperty)
      End Get
    End Property

    Public Shared InvestorFICAStatusIDAddressProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorFICAStatusIDAddress, "FICA Status Address", 1)
    ''' <summary>
    ''' Gets and sets the Investor Status ID value
    ''' </summary>
    <Display(Name:="FICA Status Address", Description:="FICA Status Address"), DataAnnotations.DropDownWeb(GetType(CommonData.Enums.InvestorFICAStatus))>
    Public ReadOnly Property InvestorFICAStatusIDAddress() As Integer
      Get
        Return GetProperty(InvestorFICAStatusIDAddressProperty)
      End Get
    End Property

    Public Shared AddressFailedReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AddressFailedReason, "Address Failed Reason", "")
    ''' <summary>
    ''' Gets and sets the Address Failed Reason value
    ''' </summary>
    <Display(Name:="Address Failed Reason", Description:="Reason for the FICA Address information being rejected by external party."),
    StringLength(255, ErrorMessage:="Fica Address Failed Reason cannot be more than 255 characters")>
    Public Property AddressFailedReason() As String
      Get
        Return GetProperty(AddressFailedReasonProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AddressFailedReasonProperty, Value)
      End Set
    End Property

    Public Shared FicaVerifiedProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.FicaVerified, "Fica Verified", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Fica Verified value
    ''' </summary>
    <Display(Name:="Fica Verified", Description:="Will be updated to true once Fica status has been validated.")>
    Public Property FicaVerified() As Boolean?
      Get
        Return GetProperty(FicaVerifiedProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(FicaVerifiedProperty, Value)
      End Set
    End Property

    Public Shared ReadyToInvestProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.ReadyToInvest, "Fica Verified")
    ''' <summary>
    ''' Gets and sets the Ready To Invest value
    ''' </summary>
    <Display(Name:="Ready To Invest", Description:=""),
    Required(ErrorMessage:="Ready To Invest required")>
    Public ReadOnly Property ReadyToInvest() As Boolean
      Get
        Return GetProperty(ReadyToInvestProperty)
      End Get
    End Property

    Public Shared InvestorStatusIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorStatusID, "Investor Status", Nothing)
    ''' <summary>
    ''' Gets and sets the Investor Status ID value
    ''' </summary>
    <Display(Name:="Investor Status", Description:="Investor Status"), DataAnnotations.DropDownWeb(GetType(CommonData.Enums.InvestorStatus))>
    Public ReadOnly Property InvestorStatusID() As Integer?
      Get
        Return GetProperty(InvestorStatusIDProperty)
      End Get
    End Property

    Public Shared tim_idProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.tim_id, "ThisIsMe ID", "")
    ''' <summary>
    ''' Gets and sets the Fica Failed Reason value
    ''' </summary>
    <Display(Name:="ThisIsMe ID", Description:="Unique identifier for the ThisIsMe API."),
    StringLength(50, ErrorMessage:="ThisIsMe ID cannot be more than 50 characters")>
    Public Property tim_id() As String
      Get
        Return GetProperty(tim_idProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(tim_idProperty, Value)
      End Set
    End Property

    Public Shared OriginalIDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.OriginalIDNo, "ID No", "")
    ''' <summary>
    ''' Gets and sets the ID No value
    ''' </summary>
    <Display(Name:="ID No", Description:=""),
    StringLength(13, ErrorMessage:="ID No cannot be more than 13 characters")>
    Public ReadOnly Property OriginalIDNo() As String
      Get
        Return GetProperty(OriginalIDNoProperty)
      End Get

    End Property

    Public Shared HideTourProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.HideTour, "Hide Tour")
    ''' <summary>
    ''' Gets and sets the Hide Tour value
    ''' </summary>
    <Display(Name:="Hides the ""Take a Tour"" info if this is selected.", Description:="")>
    Public Property HideTour() As Boolean
      Get
        Return GetProperty(HideTourProperty)
      End Get
      Set(value As Boolean)
        SetProperty(HideTourProperty, value)
      End Set
    End Property

    Public Shared InvestorFICAStatusIDTaxNumberProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorFICAStatusIDTaxNumber, "Investor FICA Status ID Tax Number", 1)
    ''' <summary>
    ''' Gets and sets the InvestorFICAStatusIDTaxNumber value
    ''' </summary>
    <Display(Name:="FICA Status Tax Number", Description:="Hides the Investor FICA Status Tax Number info if this is selected."), DataAnnotations.DropDownWeb(GetType(CommonData.Enums.InvestorFICAStatus))>
    Public Property InvestorFICAStatusIDTaxNumber() As Integer
      Get
        Return GetProperty(InvestorFICAStatusIDTaxNumberProperty)
      End Get
      Set(value As Integer)
        SetProperty(InvestorFICAStatusIDTaxNumberProperty, value)
      End Set
    End Property

    Public Shared TaxFailedReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TaxFailedReason, "Tax Failed Reason", "")
    ''' <summary>
    ''' Gets and sets the Tax Document Failed Reason value
    ''' </summary>
    <Display(Name:="Tax Failed Reason", Description:="Reason for the tax information being rejected by external party."),
    StringLength(255, ErrorMessage:="Tax Failed Reason cannot be more than 255 characters")>
    Public Property TaxFailedReason() As String
      Get
        Return GetProperty(TaxFailedReasonProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(TaxFailedReasonProperty, Value)
      End Set
    End Property

    Public Shared ForeignInvestorProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.ForeignInvestor)
    ''' <summary>
    ''' Gets and sets the Foreign Investor value
    ''' </summary>
    <Display(Name:="Foreign Investor", Description:="Determines whether the investor is local or foreign")>
    Public Property ForeignInvestor() As Boolean
      Get
        Return GetProperty(ForeignInvestorProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(ForeignInvestorProperty, Value)
      End Set
    End Property


    Public Shared IDTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.IDTypeID, 0)
    ''' <summary>
    ''' Gets and sets the ID Type ID value
    ''' </summary>
    <Display(Name:="ID Type", Description:="Determines what type of ID the investor has"), DataAnnotations.DropDownWeb(GetType(ET.Api.Models.Enums.IDType))>
    Public Property IDTypeID() As Integer Implements ITauInvestor.IDTypeID
      Get
        Return GetProperty(IDTypeIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(IDTypeIDProperty, Value)
      End Set
    End Property

    Public Shared RequiresInvestmentAdviceProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.RequiresInvestmentAdvice)
    ''' <summary>
    ''' Gets and sets the Foreign Investor value
    ''' </summary>
    <Display(Name:="Requires investment advice", Description:="Determines if the investor requires investment advice")>
    Public Property RequiresInvestmentAdvice() As Boolean Implements ITauInvestor.RequiresInvestmentAdvice
      Get
        Return GetProperty(RequiresInvestmentAdviceProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(RequiresInvestmentAdviceProperty, Value)
      End Set
    End Property

    Public Shared TaxDocumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.TaxDocumentID)

    Public Property TaxDocumentID() As Integer?
      Get
        Return GetProperty(TaxDocumentIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(TaxDocumentIDProperty, Value)
      End Set
    End Property

    Public Shared AddressDocumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.AddressDocumentID)
    ''' <summary>
    ''' Gets the Address Document ID
    ''' </summary>
    Public ReadOnly Property AddressDocumentID() As Integer?
      Get
        Return GetProperty(AddressDocumentIDProperty)
      End Get
    End Property

    Public Shared MainCommunicationPreferenceTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.MainCommunicationPreferenceTypeID)
    <Display(Name:="Main Communication Preference Type"), Singular.DataAnnotations.DropDownWeb(GetType(CommunicationPreferenceType), OnItemSelectJSFunction:="ShowComTypeChangeDiag()")>
    Public Property MainCommunicationPreferenceTypeID() As Integer?
      Get
        Return GetProperty(MainCommunicationPreferenceTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(MainCommunicationPreferenceTypeIDProperty, Value)
      End Set
    End Property

    Public Shared ImportNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ImportName, "Import name", "")
    ''' <summary>
    ''' Gets the Import Name
    ''' </summary>
    Public ReadOnly Property ImportName() As String
      Get
        Return GetProperty(ImportNameProperty)
      End Get
    End Property

    Public Shared UserNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.UserName, "User Name", "")
    ''' <summary>
    ''' Gets and sets the UserName
    ''' </summary>
    <StringLength(100, ErrorMessage:="Username cannot be more than 100 characters")>
    Public Property UserName() As String
      Get
        Return GetProperty(UserNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(UserNameProperty, Value)
      End Set
    End Property

    Public Shared IsInvestmentAdviceDocumentAuthorisedProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.IsInvestmentAdviceDocumentAuthorised, "Is Investment Advice Document Authorised?")
    ''' <summary>
    ''' Gets the Is Investment Advice Document Authorised value
    ''' </summary>
    <ComponentModel.Browsable(False)>
    Public ReadOnly Property IsInvestmentAdviceDocumentAuthorised() As Boolean Implements ITauInvestor.IsInvestmentAdviceDocumentAuthorised
      Get
        Throw New NotImplementedException()
      End Get
    End Property

    Public Shared InactiveProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.Inactive)
    ''' <summary>
    ''' Gets and sets the Inactive value
    ''' </summary>
    <Display(Name:="Inactive")>
    Public Property Inactive() As Boolean
      Get
        Return GetProperty(InactiveProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(InactiveProperty, Value)
      End Set
    End Property

    Public Shared ExternalRegistrationIDProperty As PropertyInfo(Of Guid) = RegisterProperty(Function(c) c.ExternalRegistrationID, "External Registration ID", Guid.Empty)
    ''' <summary>
    ''' Gets and Sets the External Registration ID, currently used with KYCDD Registration
    ''' </summary>
    <Display(Name:="External Registration ID", Description:="")>
    Public Property ExternalRegistrationID() As Guid
      Get
        Return GetProperty(ExternalRegistrationIDProperty)
      End Get
      Set(ByVal Value As Guid)
        SetProperty(ExternalRegistrationIDProperty, Value)
      End Set
    End Property

    Public Shared ExternalRegistrationStepIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.ExternalRegistrationStepID)
    ''' <summary>
    ''' Gets and sets the External Registration Step ID value, currently used with KYCDD Registration
    ''' </summary>
    <Display(Name:="ExternalRegistrationStep")>
    Public Property ExternalRegistrationStepID() As Integer?
      Get
        Return GetProperty(ExternalRegistrationStepIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(ExternalRegistrationStepIDProperty, Value)
      End Set
    End Property

#End Region

#Region " Child Lists "

    Public Shared InvestorBankDetailListProperty As PropertyInfo(Of InvestorBankDetailList) = RegisterProperty(Of InvestorBankDetailList)(Function(c) c.InvestorBankDetailList, "Investor Bank Detail List")

    Public ReadOnly Property InvestorBankDetailList() As InvestorBankDetailList
      Get
        If GetProperty(InvestorBankDetailListProperty) Is Nothing Then
          LoadProperty(InvestorBankDetailListProperty, Investors.InvestorBankDetailList.NewInvestorBankDetailList())
        End If
        Return GetProperty(InvestorBankDetailListProperty)
      End Get
    End Property

    Public Shared InvestorCommunicationPreferenceListProperty As PropertyInfo(Of InvestorCommunicationPreferenceList) = RegisterProperty(Of InvestorCommunicationPreferenceList)(Function(c) c.InvestorCommunicationPreferenceList, "Investor Communication Preference List")

    Public ReadOnly Property InvestorCommunicationPreferenceList() As InvestorCommunicationPreferenceList
      Get
        If GetProperty(InvestorCommunicationPreferenceListProperty) Is Nothing Then
          LoadProperty(InvestorCommunicationPreferenceListProperty, Investors.InvestorCommunicationPreferenceList.NewInvestorCommunicationPreferenceList())
        End If
        Return GetProperty(InvestorCommunicationPreferenceListProperty)
      End Get
    End Property


    Public Shared InvestorDocumentListProperty As PropertyInfo(Of InvestorDocumentList) = RegisterProperty(Of InvestorDocumentList)(Function(c) c.InvestorDocumentList, "RO Document List")

    Public ReadOnly Property InvestorDocumentList() As InvestorDocumentList
      Get
        If GetProperty(InvestorDocumentListProperty) Is Nothing Then
          LoadProperty(InvestorDocumentListProperty, InvestorDocumentList.NewInvestorDocumentList())
        End If
        Return GetProperty(InvestorDocumentListProperty)
      End Get
    End Property

    Public Shared InvestorForeignTaxListProperty As PropertyInfo(Of InvestorForeignTaxList) = RegisterProperty(Of InvestorForeignTaxList)(Function(c) c.InvestorForeignTaxList, "Investor Foreign Tax List")

    Public ReadOnly Property InvestorForeignTaxList() As InvestorForeignTaxList Implements ITauInvestor.InvestorForeignTaxList
      Get
        If GetProperty(InvestorForeignTaxListProperty) Is Nothing Then
          LoadProperty(InvestorForeignTaxListProperty, InvestorForeignTaxList.NewInvestorForeignTaxList())
        End If
        Return GetProperty(InvestorForeignTaxListProperty)
      End Get
    End Property

    Public Shared PoliticalSensitivityListProperty As PropertyInfo(Of PoliticalSensitivityList) = RegisterProperty(Of PoliticalSensitivityList)(Function(c) c.PoliticalSensitivityList, "Political Sensitivity List")
    Public ReadOnly Property PoliticalSensitivityList() As PoliticalSensitivityList
      Get
        If GetProperty(PoliticalSensitivityListProperty) Is Nothing Then
          LoadProperty(PoliticalSensitivityListProperty, PoliticalSensitivityList.NewPoliticalSensitivityList())
        End If
        Return GetProperty(PoliticalSensitivityListProperty)
      End Get
    End Property

    Public Shared ROPortfolioListProperty As PropertyInfo(Of ROPortfolioList) = RegisterProperty(Of ROPortfolioList)(Function(c) c.ROPortfolioList, "RO Portfolio List")
    Public ReadOnly Property ROPortfolioList() As ROPortfolioList Implements ITauInvestor.ROPortfolioList
      Get
        If GetProperty(ROPortfolioListProperty) Is Nothing Then
          LoadProperty(ROPortfolioListProperty, ROPortfolioList.NewROPortfolioList())
        End If
        Return GetProperty(ROPortfolioListProperty)
      End Get
    End Property

    Public Shared InvestorLinkListProperty As PropertyInfo(Of InvestorLinkList) = RegisterProperty(Of InvestorLinkList)(Function(c) c.InvestorLinkList, "Investor Link List")
    Public Property InvestorLinkList() As InvestorLinkList
      Get
        If GetProperty(InvestorLinkListProperty) Is Nothing Then
          LoadProperty(InvestorLinkListProperty, InvestorLinkList.NewInvestorLinkList())
        End If
        Return GetProperty(InvestorLinkListProperty)
      End Get
      Set(value As InvestorLinkList)
        SetProperty(InvestorLinkListProperty, value)
      End Set
    End Property

    Public Shared ROInvestorLinkedToListProperty As PropertyInfo(Of ROInvestorLinkedToList) = RegisterProperty(Of ROInvestorLinkedToList)(Function(c) c.ROInvestorLinkedToList, "RO Investor Linked To List")
    Public Property ROInvestorLinkedToList() As ROInvestorLinkedToList
      Get
        If GetProperty(ROInvestorLinkedToListProperty) Is Nothing Then
          LoadProperty(ROInvestorLinkedToListProperty, ROInvestorLinkedToList.NewROInvestorLinkList())
        End If
        Return GetProperty(ROInvestorLinkedToListProperty)
      End Get
      Set(value As ROInvestorLinkedToList)
        SetProperty(ROInvestorLinkedToListProperty, value)
      End Set
    End Property

#End Region

#Region " Methods "


    Private Sub SetGenderTitle()
      If String.IsNullOrEmpty(Gender) Then
        Gender = Singular.Misc.IDNumber.GetGenderFromIDNumber(IDNo, "Male", "Female")
      End If
      If Gender = "Male" Then
        Title = "Mr"
      Else
        Title = "Ms"
      End If
    End Sub

    Sub SetInvestorStatusID(InvestorStatusID As Integer?)
      SetProperty(InvestorStatusIDProperty, InvestorStatusID)
    End Sub

    Public Shared Sub UpdateInvestorStatusHistory(InvestorID As Integer)

      Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdInsInvestorStatusHistory]")
      cProc.Parameters.AddWithValue("@InvestorID", InvestorID)
      cProc.Execute()

    End Sub

    Public Sub UpdateInvestorPersonalInformation(KYCDDInvestor As KYCDDInvestor)
      FirstName = KYCDDInvestor.GivenName
      Surname = KYCDDInvestor.FamilyName
      EmailAddress = KYCDDInvestor.Email
      CellNo = KYCDDInvestor.CellNumber
      ForeignInvestor = String.IsNullOrEmpty(KYCDDInvestor.NationalID)
      IDNo = If(ForeignInvestor, KYCDDInvestor.PassportNumber, KYCDDInvestor.NationalID)
      IDTypeID = If(ForeignInvestor, Enums.IDType.Passport, Enums.IDType.IDCard)
      Title = KYCDDInvestor.Title
      Gender = KYCDDInvestor.Sex
      BirthDate = KYCDDInvestor.Birthday
      TaxNumber = KYCDDInvestor.IncomeTaxNumber
      AddressLine1 = KYCDDInvestor.PhysicalAddressLine1
      AddressLine2 = KYCDDInvestor.PhysicalAddressLine2
      AddressLine3 = KYCDDInvestor.PhysicalAddressLine3
      PostalCode = KYCDDInvestor.PhysicalPostalCode
      PassportCountryOfIssueID = CommonData.Lists.ROCountryList.GetROCountryIDByISO(KYCDDInvestor.PlaceOfIssue)
      City = KYCDDInvestor.PhysicalCity
      ProvinceID = CommonData.Lists.ProvinceList _
      .FirstOrDefault(Function(c) c.ProvinceName.ToLower() = KYCDDInvestor.PhysicalProvince.ToLower())?.ProvinceID
      CountryID = CommonData.Lists.ROCountryList.GetROCountryIDByISO(KYCDDInvestor.PhysicalCountry)
      Suburb = KYCDDInvestor.PhysicalSuburb

      If ProvinceID Is Nothing OrElse CountryID Is Nothing Then
        Singular.Web.WebError.LogError("KYCDDController", "", "Province or Country not found", KYCDDInvestor.PhysicalProvince, KYCDDInvestor.PhysicalCountry)
      End If

    End Sub

    Public Sub CreateInvestorBankDetail(KYCDDInvestor As KYCDDInvestor)

      If Not String.IsNullOrEmpty(KYCDDInvestor.BankAccountNumber) Then

        Dim InvestorBankDetail As New InvestorBankDetail() With {
          .BankID = CommonData.Lists.BankList _
              .FirstOrDefault(Function(c) c.BankName.ToLower() = KYCDDInvestor.BankName.ToLower())?.BankID,
          .FirstName = KYCDDInvestor.BankAccountHolder,
          .BankAccountTypeID = CommonData.Lists.BankAccountTypeList _
              .FirstOrDefault(Function(c) c.BankAccountTypeName.ToLower() = KYCDDInvestor.AccountType.ToLower())?.BankAccountTypeID,
          .BranchCode = KYCDDInvestor.BankBranchCode.Replace(" ", ""),
          .AccountNo = KYCDDInvestor.BankAccountNumber.Replace(" ", ""),
          .BankDetailVerificationType = CommonData.Enums.BankDetailVerificationType.KYCDD
        }

        If InvestorBankDetail.BankID IsNot Nothing AndAlso
          Not String.IsNullOrEmpty(InvestorBankDetail.FirstName) AndAlso
          InvestorBankDetail.BankAccountTypeID IsNot Nothing AndAlso
          Not String.IsNullOrEmpty(InvestorBankDetail.BranchCode) Then


          Dim Exists As Boolean = InvestorBankDetailList.Any(Function(existing) _
            existing.BankID = InvestorBankDetail.BankID AndAlso
            existing.BankAccountTypeID = InvestorBankDetail.BankAccountTypeID AndAlso
            existing.BranchCode = InvestorBankDetail.BranchCode AndAlso
            existing.AccountNo = InvestorBankDetail.AccountNo)

          If Not Exists Then
            InvestorBankDetailList.Add(InvestorBankDetail)
          End If
        Else
          Singular.Web.WebError.LogError("KYCDDController", "", "Bank details not saved", KYCDDInvestor.BankName, KYCDDInvestor.AccountType)
        End If
      End If

    End Sub

    Public Sub UpdateInvestorThirdPartyBankDetails(KYCDDInvestor As KYCDDInvestor)
      If KYCDDInvestor.ThirdPartyBankDetails IsNot Nothing Then
        Dim kycddThirdPartyBank = KYCDDInvestor.ThirdPartyBankDetails.FirstOrDefault()

        Dim thirdpartyBankDetail As New InvestorBankDetail() With {
          .BankID = CommonData.Lists.BankList _
              .FirstOrDefault(Function(c) c.BankName.ToLower() = kycddThirdPartyBank.BankName?.ToLower())?.BankID,
          .FirstName = kycddThirdPartyBank.BankAccountHolder,
          .BankAccountTypeID = CommonData.Lists.BankAccountTypeList _
              .FirstOrDefault(Function(c) c.BankAccountTypeName.ToLower() = kycddThirdPartyBank.AccountType?.ToLower())?.BankAccountTypeID,
          .BranchCode = kycddThirdPartyBank.BankBranchCode?.Replace(" ", ""),
          .AccountNo = kycddThirdPartyBank.BankAccountNumber?.Replace(" ", ""),
          .ThirdPartyIDNo = kycddThirdPartyBank.NationalID,
          .BankDetailVerificationType = CommonData.Enums.BankDetailVerificationType.KYCDD
        }

        If thirdpartyBankDetail.BankID IsNot Nothing AndAlso
           Not String.IsNullOrEmpty(thirdpartyBankDetail.FirstName) AndAlso
           thirdpartyBankDetail.BankAccountTypeID IsNot Nothing AndAlso
           Not String.IsNullOrEmpty(thirdpartyBankDetail.BranchCode) AndAlso
           Not String.IsNullOrEmpty(thirdpartyBankDetail.ThirdPartyIDNo) Then

          Dim exists As Boolean = InvestorBankDetailList.Any(Function(existing) _
              existing.BankID = thirdpartyBankDetail.BankID AndAlso
              String.Equals(StringHelper.NormalizeSpaces(existing.AccountName), thirdpartyBankDetail.FirstName, StringComparison.OrdinalIgnoreCase) AndAlso
              existing.BankAccountTypeID = thirdpartyBankDetail.BankAccountTypeID AndAlso
              existing.BranchCode = thirdpartyBankDetail.BranchCode AndAlso
              existing.AccountNo = thirdpartyBankDetail.AccountNo AndAlso
              existing.ThirdPartyIDNo = thirdpartyBankDetail.ThirdPartyIDNo)

          If Not exists Then
            InvestorBankDetailList.Add(thirdpartyBankDetail)
          End If

          If kycddThirdPartyBank.ThirdPartyBankingDocument IsNot Nothing Then
            InvestorIntegration.DownloadAndSaveKYCDDDocument(
                kycddThirdPartyBank.ThirdPartyBankingDocument.Link,
                kycddThirdPartyBank.ThirdPartyBankingDocument.Name,
                Me,
                DocumentType.ThirdPartyDebitOrderAuthority,
                True)
          End If
        Else
          Singular.Web.WebError.LogError("KYCDDController", "Third Party Bank details not saved",
              $"ID no is null? {String.IsNullOrEmpty(kycddThirdPartyBank.NationalID)}",
              kycddThirdPartyBank.BankName,
              kycddThirdPartyBank.AccountType)
        End If
      End If
    End Sub

    Public Sub HandleInvestorForeignTax(KYCDDInvestor As KYCDDInvestor)
      If Not String.IsNullOrEmpty(KYCDDInvestor.RegisteredForTaxInAnotherCountry) Then
        If KYCDDInvestor.RegisteredForTaxInAnotherCountry.Equals("yes", StringComparison.OrdinalIgnoreCase) Then
          Dim investorTaxRegisteredCountry = CommonData.Lists.ROCountryList _
              .FirstOrDefault(Function(c) c.ISOCode.ToLower() = KYCDDInvestor.TaxRegisteredCountry.ToLower())

          If investorTaxRegisteredCountry Is Nothing Then
            Web.WebError.LogError("KYCDDController", "", "Foreign Tax details not saved", "Country not found", KYCDDInvestor.TaxRegisteredCountry)
            Throw New Exception("Foreign Tax details not saved, Country not found")
          Else
            Dim exists As Boolean = InvestorForeignTaxList.Any(Function(foreignTax) _
                foreignTax.CountryID = investorTaxRegisteredCountry.CountryID AndAlso
                foreignTax.TaxNumber = KYCDDInvestor.ForeignTaxNumber)

            If Not exists Then
              Dim investorForeignTax As New InvestorForeignTax() With {
                .CountryID = investorTaxRegisteredCountry.CountryID,
                .TaxNumber = KYCDDInvestor.ForeignTaxNumber
              }

              InvestorForeignTaxList.Add(investorForeignTax)
            End If
          End If
        Else
          InvestorForeignTaxList.Clear()
        End If
      End If
    End Sub

    Public Sub CreateInvestorPortfolios(KYCDDInvestor As KYCDDInvestor)
      If KYCDDInvestor.PortfolioTypesSelection IsNot Nothing Then

        Dim investorPortfolioList = PortfolioList.GetPortfolioList(InvestorID)

        Dim requiredPortfolioTypesIndividual = {
          CommonData.Enums.PortfolioType.TaxFree,
          CommonData.Enums.PortfolioType.Discretionary
        }

        For Each portfolioType In requiredPortfolioTypesIndividual
          ' Check if investor has selected the relevant portfolio and create it
          If Not investorPortfolioList.Any(Function(p) p.PortfolioTypeID = CInt(portfolioType)) AndAlso
             KYCDDInvestor.PortfolioTypesSelection.Any(Function(c) StringHelper.CompareIgnoreCaseAndSpaces(c.ToString(), portfolioType.ToString())) Then

            Dim newPortfolio As New Portfolio With {
              .InvestorID = InvestorID,
              .PortfolioTypeID = CInt(portfolioType)
            }

            newPortfolio.TrySave(GetType(PortfolioList))
          End If

        Next

      End If
    End Sub

    Public Sub HandleAuthorisedRepresentative(KYCDDInvestor As KYCDDInvestor)
      Web.WebError.LogError("KYCDDController", "", "Start HandleAuthorisedRepresentative", KYCDDInvestor.ClientID.ToString(), "")

      If KYCDDInvestor.ParentGuardianInformation IsNot Nothing Then
        ' This means that the registering investor is a minor
        ' The authorised representative needs to be the investor that can log in and trade on behalf of the minor
        ' Sets the external registration and User ID of Authorised Representative to that of the minor, to allow parent to log in
        ' There can only be one authorised representative for a minor

        Web.WebError.LogError("KYCDDController", "", "ParentGuardianInformation found", "", "")

        Dim KYCDDParentGuardian = KYCDDInvestor.ParentGuardianInformation.FirstOrDefault()

        ' check that we have a valid client ID and ID number for the Parent/Guardian - if we have this, we know the entire parent/guardian section was filled in on KYC DD's side 
        If KYCDDParentGuardian.ClientId <> Guid.Empty AndAlso KYCDDParentGuardian.IDNo IsNot Nothing Then
          Web.WebError.LogError("KYCDDController", "", "Parent/Guardian exist and has a valid ClientId", KYCDDParentGuardian.ClientId.ToString(), "")

          InvestorTypeID = CommonData.Enums.InvestorType.Minor
          ' check if an existing investor exists with the same ID, if so, don't create a new one. Investor link will be created after KYC verification
          Dim existingRegisteredInvestor = InvestorList.GetInvestorList(KYCDDParentGuardian.IDNo).FirstOrDefault()

          If existingRegisteredInvestor Is Nothing Then
            Web.WebError.LogError("KYCDDController", "", "No existing registered investor found", "", "")

            ' check for an existing linked authorised representative
            Dim existingAuthorisedRepresentative = InvestorIntegration.GetAuthorisedPersonForInvestor(InvestorID)

            If existingAuthorisedRepresentative Is Nothing Then
              Web.WebError.LogError("KYCDDController", "", "Creating new authorised representative", "", "")

              Dim authorisedRepresentative As New Investor With {
                .FirstName = KYCDDParentGuardian.GivenName,
                .Surname = KYCDDParentGuardian.FamilyName,
                .EmailAddress = KYCDDParentGuardian.EmailAddress,
                .CellNo = KYCDDParentGuardian.CellNumber,
                .IDNo = KYCDDParentGuardian.IDNo,
                .InvestorTypeID = CommonData.Enums.InvestorType.Individual,
                .Title = KYCDDParentGuardian.Title,
                .Gender = KYCDDParentGuardian.Sex,
                .BirthDate = KYCDDParentGuardian.Birthday,
                .TaxNumber = KYCDDParentGuardian.IncomeTaxNumber,
                .AddressLine1 = KYCDDParentGuardian.AddressLine1,
                .AddressLine2 = KYCDDParentGuardian.AddressLine2,
                .PostalCode = KYCDDParentGuardian.PostalCode,
                .City = KYCDDParentGuardian.AddressLevel2,
                .Suburb = KYCDDParentGuardian.AddressLevel4,
                .ProvinceID = CommonData.Lists.ProvinceList _
                  .FirstOrDefault(Function(c) c.ProvinceName.ToLower() = KYCDDParentGuardian.Province.ToLower())?.ProvinceID,
                .CountryID = CommonData.Lists.ROCountryList _
                  .FirstOrDefault(Function(c) c.ISOCode.ToLower() = KYCDDParentGuardian.Country.ToLower())?.CountryID,
                .ExternalRegistrationID = KYCDDParentGuardian.ClientId
              }

              ' Copy all communication preferences from the minor to the authorised representative
              For Each preference In Me.InvestorCommunicationPreferenceList
                authorisedRepresentative.InvestorCommunicationPreferenceList.Add(New InvestorCommunicationPreference With {
                  .CommunicationTypeID = preference.CommunicationTypeID,
                  .CommunicationPreferenceTypeID = preference.CommunicationPreferenceTypeID
                })
              Next

              If authorisedRepresentative.ProvinceID Is Nothing OrElse authorisedRepresentative.CountryID Is Nothing Then
                Singular.Web.WebError.LogError("KYCDDController", "", "Province or Country not found", KYCDDInvestor.PhysicalProvince, KYCDDInvestor.PhysicalCountry)
              End If

              Dim save = authorisedRepresentative.TrySave(GetType(InvestorList))
              Dim newAR As Investor = CType(save.SavedObject, Investor)

              Web.WebError.LogError("KYCDDController", "", "Fetching verified documents for new authorised representative", newAR.InvestorID, "")

              ' Fetch and save Authorised representative's documents
              InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(newAR, KYCDDParentGuardian.ClientId)

              Web.WebError.LogError("KYCDDController", "", "Fetched documents for the authorised representative", newAR.InvestorDocumentList.Count, "")

              HandleAuthorisedPersonPoliticalSensitivity(KYCDDParentGuardian, newAR)

              ' Persist the InvestorDocument and PoliticalSensitivity changes
              If newAR.IsDirty Then
                Web.WebError.LogError("KYCDDController", "", "New authorised representative is dirty, saving changes", "", "")
                newAR.TrySave(GetType(InvestorList))
              End If

              ' Create the Investor Link
              Dim InvestorLink As New InvestorLink With {
                .InvestorID = InvestorID,
                .LinkedInvestorID = newAR.InvestorID,
                .IsAuthorisedPerson = True,
                .Capacity = KYCDDParentGuardian.Capacity
              }

              InvestorLink.TrySave(GetType(InvestorLinkList))

            Else
              Web.WebError.LogError("KYCDDController", "", "Updating existing authorised representative", existingAuthorisedRepresentative.InvestorID, "")

              existingAuthorisedRepresentative.FirstName = KYCDDParentGuardian.GivenName
              existingAuthorisedRepresentative.Surname = KYCDDParentGuardian.FamilyName
              existingAuthorisedRepresentative.EmailAddress = KYCDDParentGuardian.EmailAddress
              existingAuthorisedRepresentative.CellNo = KYCDDParentGuardian.CellNumber
              existingAuthorisedRepresentative.IDNo = KYCDDParentGuardian.IDNo
              existingAuthorisedRepresentative.Title = KYCDDParentGuardian.Title
              existingAuthorisedRepresentative.Gender = KYCDDParentGuardian.Sex
              existingAuthorisedRepresentative.BirthDate = KYCDDParentGuardian.Birthday
              existingAuthorisedRepresentative.TaxNumber = KYCDDParentGuardian.IncomeTaxNumber
              existingAuthorisedRepresentative.AddressLine1 = KYCDDParentGuardian.AddressLine1
              existingAuthorisedRepresentative.AddressLine2 = KYCDDParentGuardian.AddressLine2
              existingAuthorisedRepresentative.PostalCode = KYCDDParentGuardian.PostalCode
              existingAuthorisedRepresentative.City = KYCDDParentGuardian.AddressLevel2
              existingAuthorisedRepresentative.ProvinceID = CommonData.Lists.ProvinceList _
              .FirstOrDefault(Function(c) c.ProvinceName.ToLower() = KYCDDParentGuardian.Province.ToLower()).ProvinceID
              existingAuthorisedRepresentative.CountryID = CommonData.Lists.ROCountryList _
              .FirstOrDefault(Function(c) c.ISOCode.ToLower() = KYCDDParentGuardian.Country.ToLower()).CountryID
              existingAuthorisedRepresentative.Suburb = KYCDDParentGuardian.AddressLevel4

              HandleAuthorisedPersonPoliticalSensitivity(KYCDDParentGuardian, existingAuthorisedRepresentative)

              If existingAuthorisedRepresentative.ProvinceID Is Nothing OrElse existingAuthorisedRepresentative.CountryID Is Nothing Then
                Web.WebError.LogError("KYCDDController", "", "Province or Country not found", KYCDDParentGuardian.Province, KYCDDParentGuardian.Country)
              End If

              existingAuthorisedRepresentative.TrySave(GetType(InvestorList))
              Web.WebError.LogError("KYCDDController", "", "Saved existing authorised representative", "", "")

              ' Fetch and save Authorised representative's documents
              InvestorIntegration.FetchAndSaveVerifiedDocumentsFromKYCDD(existingAuthorisedRepresentative, existingAuthorisedRepresentative.ExternalRegistrationID)

              Web.WebError.LogError("KYCDDController", "", "Fetched documents for the authorised representative", existingAuthorisedRepresentative.InvestorDocumentList.Count, "")

            End If
          Else
            Web.WebError.LogError("KYCDDController", "", "Existing registered investor found", existingRegisteredInvestor.InvestorID, "")
          End If
        End If
      End If

      Web.WebError.LogError("KYCDDController", "", "End HandleAuthorisedRepresentative", "", "")
    End Sub


    Public Sub HandleRegistrationStep(KYCDDInvestor As KYCDDInvestor)
      Select Case KYCDDInvestor.Step.ToLower()
        Case "incomplete"
          ExternalRegistrationStepID = ExternalRegistrationStep.Incomplete

        Case "awaiting_review"
          ExternalRegistrationStepID = ExternalRegistrationStep.AwaitingReview

        Case "passed"
          ExternalRegistrationStepID = ExternalRegistrationStep.Passed

          ' Mark all portfolios as accepted
          Dim investorPortfolioList = PortfolioList.GetPortfolioList(InvestorID)
          For Each portfolio In investorPortfolioList
            portfolio.TermsAcceptedDate = DateTime.Now
          Next
          investorPortfolioList.TrySave()

          Dim ExistingInvestorPoliticalSensitivity = PoliticalSensitivityList.FirstOrDefault(Function(c) c.InvestorID = InvestorID)

          If ExistingInvestorPoliticalSensitivity Is Nothing Then
            Dim PoliticalSensitivity As New PoliticalSensitivity With {
              .InvestorID = InvestorID,
              .AssociatedInd = KYCDDInvestor.IsPoliticallySensitive <> "No",
              .Jurisdiction = KYCDDInvestor.PoliticallySensitiveJurisdiction,
              .Duration = KYCDDInvestor.PoliticallySensitiveDuration,
              .Year = KYCDDInvestor.PoliticallySensitiveYear,
              .Position = KYCDDInvestor.PoliticallySensitivePosition,
              .IsFromKYCDD = True
            }
            PoliticalSensitivityList.Add(PoliticalSensitivity)
          End If

          ' Mark Tax number as verified
          InvestorFICAStatusIDTaxNumber = InvestorFICAStatus.Approved
          FicaVerified = True

          ' Mark bank details as verified
          Dim BankDetails = InvestorBankDetailList.FirstOrDefault(Function(c) Not c.OldInd)
          If BankDetails IsNot Nothing Then
            BankDetails.BankDetailAuthorisedDate = DateTime.Now
            BankDetails.BankDetailVerificationType = BankDetailVerificationType.KYCDD
          End If

          Dim InvestorBankDocs = InvestorBankDetailDocumentList.GetInvestorBankDetailDocumentList(Me.IDNo, Nothing)

          For Each bankDoc In InvestorBankDocs
            InvestorBankDetailDocument.AuthoriseRejectBankingDetailDocument(
              bankDoc.InvestorBankDetailDocumentID,
              CallCentre.Documents.AuthTypes.Authorised,
              Integer.Parse(System.Configuration.ConfigurationManager.AppSettings("KYCDDUserID")))
          Next

          ' Handling of a minor and an authorised representative:
          ' If the investor is a Minor, an Authorised Representative (AR) must be assigned a User record so the AR can trade on behalf of the minor.
          ' If the AR is already registered and ReadyToInvest
          '   - create an InvestorLink with InvestorID = minor's investorID and LinkedInvestorID = AR's investorID
          '   - deactivate the minor's User record
          ' If the authorised representative was created during the KYCDD registration process:
          '   - Set the authorised representative's external registration step to Passed
          '   - Move the UserID from the minor's investor record to the authorised representative's investor record
          '   - Authorise the AP's KYCDD documents
          '   - Move the AP's proof of address document to the minor if the minor doesn't have one already

          If InvestorTypeID = CommonData.Enums.InvestorType.Minor Then
            Dim authorisedRepresentative = InvestorIntegration.GetAuthorisedPersonForInvestor(InvestorID)

            If authorisedRepresentative Is Nothing Then
              Dim KYCDDParentGuardian = KYCDDInvestor.ParentGuardianInformation.FirstOrDefault()

              authorisedRepresentative = InvestorList.GetInvestorList(KYCDDParentGuardian.IDNo) _
                .Where(Function(c) c.InvestorStatusID = CommonData.Enums.InvestorStatus.ReadyToInvest).FirstOrDefault()

              If authorisedRepresentative IsNot Nothing Then
                Dim investorLink As New InvestorLink With {
                  .InvestorID = InvestorID,
                  .LinkedInvestorID = authorisedRepresentative.InvestorID,
                  .IsAuthorisedPerson = True,
                  .Capacity = KYCDDParentGuardian.Capacity
                }

                investorLink.TrySave(GetType(InvestorLinkList))

                If UserID IsNot Nothing Then
                  InvestorIntegration.DeactivateUser(CInt(UserID))
                End If
              End If

            Else
              'Authorised representative was created during KYCDD
              authorisedRepresentative.ExternalRegistrationStepID = ExternalRegistrationStep.Passed
              authorisedRepresentative.TrySave(GetType(InvestorList))

              ' Move the UserID from the minor to the authorised representative
              Dim cmd As New Singular.CommandProc("[CmdProcs].[cmdMoveInvestorUser]")
              cmd.Parameters.AddWithValue("@FromInvestorID", InvestorID)
              cmd.Parameters.AddWithValue("@ToInvestorID", authorisedRepresentative.InvestorID)
              cmd.CommandType = CommandType.StoredProcedure
              cmd.FetchType = Singular.CommandProc.FetchTypes.DataRow
              cmd.UseTransaction = True
              cmd.Execute()

              AuthoriseKYCDDDocuments(authorisedRepresentative.InvestorID)

              'Copy Proof of Address document if the minor does not have one.
              Dim minorHasProofOfAddress = InvestorDocumentList.Any(Function(doc) doc.DocumentTypeID = DocumentType.ProofOfAddress)

              If Not minorHasProofOfAddress Then
                Dim arProofOfAddressDoc = InvestorDocumentList.GetInvestorDocumentList(authorisedRepresentative.InvestorID).FirstOrDefault(Function(doc) doc.DocumentTypeID = DocumentType.ProofOfAddress)

                If arProofOfAddressDoc IsNot Nothing Then
                  Dim InvestorDocument As New Investors.InvestorDocument With {
                    .InvestorID = InvestorID,
                    .DocumentID = arProofOfAddressDoc.DocumentID,
                    .DocumentTypeID = arProofOfAddressDoc.DocumentTypeID,
                    .IsFromKYCDD = True
                  }

                  Me.InvestorDocumentList.Add(InvestorDocument)
                End If
              End If
            End If
          End If
      End Select
    End Sub

    Private Sub HandleAuthorisedPersonPoliticalSensitivity(KYCDDParentGuardian As ParentGuardian, authorisedPerson As Investor)
      If KYCDDParentGuardian Is Nothing Then Exit Sub

      ' Determine whether the person is politically sensitive
      Dim isAssociated As Boolean = KYCDDParentGuardian.IsPoliticallySensitive IsNot Nothing AndAlso
                                KYCDDParentGuardian.IsPoliticallySensitive.ToLower() <> "no"

      ' Check if an entry already exists for this investor
      Dim existing = authorisedPerson.PoliticalSensitivityList.FirstOrDefault()

      If existing Is Nothing Then
        Dim sensitivity As New PoliticalSensitivity With {
          .InvestorID = authorisedPerson.InvestorID,
          .AssociatedInd = isAssociated,
          .Jurisdiction = KYCDDParentGuardian.PoliticallySensitiveJurisdiction,
          .Duration = KYCDDParentGuardian.PoliticallySensitiveDuration,
          .Year = KYCDDParentGuardian.PoliticallySensitiveYear,
          .Position = KYCDDParentGuardian.PoliticallySensitivePosition,
          .IsFromKYCDD = True
        }
        authorisedPerson.PoliticalSensitivityList.Add(sensitivity)
      Else
        existing.AssociatedInd = isAssociated
        existing.Jurisdiction = KYCDDParentGuardian.PoliticallySensitiveJurisdiction
        existing.Duration = KYCDDParentGuardian.PoliticallySensitiveDuration
        existing.Year = KYCDDParentGuardian.PoliticallySensitiveYear
        existing.Position = KYCDDParentGuardian.PoliticallySensitivePosition
        existing.IsFromKYCDD = True
      End If
    End Sub

    Public Sub AuthoriseKYCDDDocuments(InvestorId As Integer)
      Dim InvestorDocs = InvestorDocumentList.GetInvestorDocumentList(InvestorId)

      If InvestorDocs Is Nothing Then Exit Sub

      For Each doc In InvestorDocs
        InvestorIntegration.AuthoriseDocumentFromKYCDD(
          doc.InvestorDocumentID,
          CallCentre.Documents.AuthTypes.Authorised,
          String.Empty,
          String.Empty,
          String.Empty,
          BankID:=1) ' BankID 1 is ABSA
      Next
    End Sub

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.FirstName.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Investor")
        Else
          Return String.Format("Blank {0}", "Investor")
        End If
      Else
        Return Me.FirstName
      End If

    End Function

    Protected Overrides ReadOnly Property TableReferencesToIgnore() As String()
      Get
        Return New String() {"InvestorBankDetails"}
      End Get
    End Property

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      With AddWebRule(TaxNumberProperty)
        .ServerRuleFunction = Function(c)
                                If Not Singular.Misc.IsNullNothingOrEmpty(c.TaxNumber) Then
                                  If c.TaxNumber.Length <> 10 Then
                                    Return "Tax  Number must be 10 characters."
                                  ElseIf Not IsNumeric(c.TaxNumber) Then
                                    Return "Tax  Number cannot contact non alpha-numeric characters."
                                  ElseIf Not (c.TaxNumber.StartsWith("0") Or c.TaxNumber.StartsWith("1") Or c.TaxNumber.StartsWith("2") Or c.TaxNumber.StartsWith("3") Or c.TaxNumber.StartsWith("9")) Then
                                    Return "Tax  Number must begin with 0, 1, 2, 3 or 9."
                                  End If
                                Else
                                  If c.InvestorStatusID >= 6 Then
                                    Return "" '"Tax Number is required."
                                  End If
                                End If
                                Return ""
                              End Function
      End With



      'Validates the ID Number regardless of the Investor Status
      With AddWebRule(IDNoProperty)
        .AddTriggerProperty(InvestorStatusIDProperty)
        .ServerRuleFunction = Function(c)
                                Dim errors As String = ""
                                If Not Singular.Misc.IsNullNothingOrEmpty(c.IDNo) Then
                                  If Not Singular.Misc.IDNumber.ValidIDNumber(c.IDNo, errors, c.ForeignInvestor) Then
                                    Return errors
                                  Else
                                    If c.InvestorStatusID >= 6 AndAlso c.IDNo <> c.OriginalIDNo Then

                                      Return "You are not allowed to change your ID Number once FICA documents have been submitted."
                                    End If
                                  End If
                                Else
                                  If c.InvestorStatusID >= 5 Then
                                    Return "ID Number is required"
                                  End If
                                End If
                                Return ""
                              End Function
      End With

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Public Shared Function GetInvestor(InvestorID As Integer, Optional FetchChildren As Boolean = True) As Investor

      Dim list As InvestorList = InvestorList.GetInvestorList(InvestorID, FetchChildren)
      If list.Count = 1 Then
        Return list(0)
      Else
        Return Nothing
      End If

    End Function

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewInvestor() method.

    End Sub

    Public Shared Function NewInvestor() As Investor

      Return DataPortal.CreateChild(Of Investor)()

    End Function

    Public Sub New()

    End Sub

    Friend Shared Function GetInvestor(dr As SafeDataReader) As Investor

      Dim i As New Investor()
      i.Fetch(dr)
      Return i

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(InvestorIDProperty, .GetInt32(0))
          LoadProperty(GuidProperty, .GetGuid(1))
          LoadProperty(UserIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(FirstNameProperty, .GetString(3))
          LoadProperty(SurnameProperty, .GetString(4))
          LoadProperty(EmailAddressProperty, .GetString(5))
          'LoadProperty(OTPMethodProperty, Singular.Misc.ZeroNothing(.GetInt32(6)))
          LoadProperty(CellNoProperty, .GetString(6))
          LoadProperty(IDNoProperty, .GetString(7))
          LoadProperty(TitleProperty, .GetString(8))
          LoadProperty(GenderProperty, .GetString(9))
          LoadProperty(BirthDateProperty, .GetValue(10))
          LoadProperty(InvestorTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(11)))
          LoadProperty(TaxNumberProperty, .GetString(12))
          LoadProperty(CountryIDProperty, Singular.Misc.ZeroNothing(.GetInt32(13)))
          LoadProperty(ProvinceIDProperty, .GetInt32(14))
          LoadProperty(AddressLine1Property, .GetString(15))
          LoadProperty(AddressLine2Property, .GetString(16))
          LoadProperty(CityProperty, .GetString(17))
          LoadProperty(SuburbProperty, .GetString(18))
          LoadProperty(PostalCodeProperty, .GetString(19))
          LoadProperty(FicaSubmittedDateProperty, .GetValue(20))

          LoadProperty(InvestorFICAStatusIDIdentityProperty, .GetInt32(21))
          LoadProperty(IdentityFailedReasonProperty, .GetString(22))

          LoadProperty(InvestorFICAStatusIDAddressProperty, .GetInt32(23))
          LoadProperty(AddressFailedReasonProperty, .GetString(24))

          Dim tmpFicaVerified = .GetValue(25)
          If IsDBNull(tmpFicaVerified) Then
            LoadProperty(FicaVerifiedProperty, Nothing)
          Else
            LoadProperty(FicaVerifiedProperty, tmpFicaVerified)
          End If
          LoadProperty(ReadyToInvestProperty, .GetBoolean(26))
          LoadProperty(InvestorStatusIDProperty, Singular.Misc.ZeroNothing(.GetInt32(27)))
          LoadProperty(tim_idProperty, .GetString(28))
          LoadProperty(OriginalIDNoProperty, .GetString(29))
          LoadProperty(HideTourProperty, .GetBoolean(30))
          LoadProperty(InvestorFICAStatusIDTaxNumberProperty, .GetInt32(31))
          LoadProperty(TaxFailedReasonProperty, .GetString(32))
          LoadProperty(IDTypeIDProperty, .GetInt32(33))
          LoadProperty(AddressLine3Property, .GetString(34))
          LoadProperty(RequiresInvestmentAdviceProperty, .GetBoolean(35))
          LoadProperty(ForeignInvestorProperty, .GetBoolean(36))
          LoadProperty(TaxDocumentIDProperty, .GetValue(37))
          LoadProperty(UserNameProperty, .GetString(38))
          LoadProperty(ImportNameProperty, .GetString(39))
          LoadProperty(AddressDocumentIDProperty, .GetValue(40))
          LoadProperty(MainCommunicationPreferenceTypeIDProperty, .GetValue(41))
          LoadProperty(InactiveProperty, .GetBoolean(42))
          LoadProperty(PassportCountryOfIssueIDProperty, Singular.Misc.ZeroNothing(.GetInt32(43)))
          LoadProperty(ExternalRegistrationIDProperty, .GetGuid(44))
          LoadProperty(ExternalRegistrationStepIDProperty, Singular.Misc.ZeroNothing(.GetInt32(45)))
        End With
      End Using

      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InvestorIDProperty)

      If Me.IsNew Then
        cm.Parameters.AddWithValue("@RecordUID", Guid)
        cm.Parameters.AddWithValue("@UserID", Singular.Misc.ZeroNothingDBNull(UserID))
      End If

      Dim birthDateFromIDNumber = Singular.Misc.IDNumber.GetBirthDateFromIDNumber(IDNo)
      If Not birthDateFromIDNumber.IsEmpty Then
        BirthDate = birthDateFromIDNumber.Date
      End If

      cm.Parameters.AddWithValue("@FirstName", GetProperty(FirstNameProperty))
      cm.Parameters.AddWithValue("@Surname", GetProperty(SurnameProperty))
      cm.Parameters.AddWithValue("@EmailAddress", GetProperty(EmailAddressProperty))
      'cm.Parameters.AddWithValue("@OTPMethod", Singular.Misc.ZeroNothingDBNull(OTPMethod))
      cm.Parameters.AddWithValue("@CellNo", GetProperty(CellNoProperty))
      cm.Parameters.AddWithValue("@IDNo", GetProperty(IDNoProperty))
      cm.Parameters.AddWithValue("@Title", GetProperty(TitleProperty))
      cm.Parameters.AddWithValue("@Gender", GetProperty(GenderProperty))
      cm.Parameters.AddWithValue("@BirthDate", Singular.Misc.NothingDBNull(BirthDate))
      cm.Parameters.AddWithValue("@InvestorTypeID", Singular.Misc.ZeroNothingDBNull(InvestorTypeID))
      cm.Parameters.AddWithValue("@TaxNumber", GetProperty(TaxNumberProperty))
      cm.Parameters.AddWithValue("@CountryID", Singular.Misc.ZeroNothingDBNull(CountryID))
      cm.Parameters.AddWithValue("@ProvinceID", Singular.Misc.ZeroNothingDBNull(ProvinceID))
      cm.Parameters.AddWithValue("@AddressLine1", GetProperty(AddressLine1Property))
      cm.Parameters.AddWithValue("@AddressLine2", GetProperty(AddressLine2Property))
      cm.Parameters.AddWithValue("@AddressLine3", GetProperty(AddressLine3Property))
      cm.Parameters.AddWithValue("@City", GetProperty(CityProperty))
      cm.Parameters.AddWithValue("@Suburb", GetProperty(SuburbProperty))
      cm.Parameters.AddWithValue("@PostalCode", GetProperty(PostalCodeProperty))
      cm.Parameters.AddWithValue("@tim_id", GetProperty(tim_idProperty))
      cm.Parameters.AddWithValue("@IDTypeID", GetProperty(IDTypeIDProperty))
      cm.Parameters.AddWithValue("@RequiresInvestmentAdvice", GetProperty(RequiresInvestmentAdviceProperty))
      cm.Parameters.AddWithValue("@PassportCountryOfIssueID", GetProperty(PassportCountryOfIssueIDProperty))
      If (Not Me.IsNew) Then
        cm.Parameters.AddWithValue("@UserName", GetProperty(UserNameProperty))
        cm.Parameters.AddWithValue("@MainCommunicationPreferenceTypeID", Singular.Misc.ZeroNothingDBNull(MainCommunicationPreferenceTypeID))
      End If
      cm.Parameters.AddWithValue("@ExternalRegistrationID", GetProperty(ExternalRegistrationIDProperty))
      cm.Parameters.AddWithValue("@ExternalRegistrationStepID", GetProperty(ExternalRegistrationStepIDProperty))
      cm.Parameters.AddWithValue("@Inactive", GetProperty(InactiveProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InvestorIDProperty, cm.Parameters("@InvestorID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)
      MyBase.InsertUpdate(cm)

      UpdateInvestorStatusHistory(Me.InvestorID)

    End Sub

    Protected Overrides Sub SaveChildren()

      ' TODO: Chase - Use Investor StatusID to determine when this is required and should be saved
      If Me.InvestorBankDetailList IsNot Nothing AndAlso Me.InvestorBankDetailList.IsDirty Then
        'Dim IBDList As InvestorBankDetailList = New InvestorBankDetailList()
        'Dim NewBD = IBDList.AddNew()
        'IBDList.Add(Me.BankDetails)
        'IBDList.Save()
        UpdateChild(GetProperty(InvestorBankDetailListProperty))
      End If

      If Me.InvestorCommunicationPreferenceList IsNot Nothing AndAlso Me.InvestorCommunicationPreferenceList.IsDirty Then
        UpdateChild(GetProperty(InvestorCommunicationPreferenceListProperty))
      End If

      If Me.InvestorForeignTaxList IsNot Nothing AndAlso Me.InvestorForeignTaxList.IsDirty Then
        UpdateChild(GetProperty(InvestorForeignTaxListProperty))
      End If

      UpdateChild(InvestorDocumentList)

      If Me.PoliticalSensitivityList IsNot Nothing AndAlso Me.PoliticalSensitivityList.IsDirty Then
        UpdateChild(GetProperty(PoliticalSensitivityListProperty))
      End If

      If Me.InvestorLinkList IsNot Nothing AndAlso Me.InvestorLinkList.IsDirty Then
        UpdateChild(GetProperty(InvestorLinkListProperty))
      End If

    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InvestorID", GetProperty(InvestorIDProperty))
    End Sub

#End Region

  End Class

End Namespace