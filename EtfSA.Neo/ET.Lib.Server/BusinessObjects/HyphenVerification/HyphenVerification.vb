' Generated 06 Apr 2016 09:28 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.Net
Imports System.ComponentModel.DataAnnotations
Imports System.IO
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace HyphenVerification

  <Serializable()>
  Public Class HyphenVerification
    Inherits SingularBusinessBase(Of HyphenVerification)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared HyphenVerificationIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.HyphenVerificationID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property HyphenVerificationID() As Integer
      Get
        Return GetProperty(HyphenVerificationIDProperty)
      End Get
    End Property

    Public Shared InvestorBankDetailIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorBankDetailID, "Investor Bank Detail", Nothing)
    ''' <summary>
    ''' Gets and sets the Investor Bank Detail value
    ''' </summary>
    <Display(Name:="Investor Bank Detail", Description:=""),
    Required(ErrorMessage:="Investor Bank Detail required")>
    Public Property InvestorBankDetailID() As Integer?
      Get
        Return GetProperty(InvestorBankDetailIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InvestorBankDetailIDProperty, Value)
      End Set
    End Property

    Public Shared AccountHolderRelationshipProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountHolderRelationship, "Account Holder Relationship", "")
    ''' <summary>
    ''' Gets and sets the Account Holder Relationship value
    ''' </summary>
    <Display(Name:="Account Holder Relationship", Description:=""),
    StringLength(20, ErrorMessage:="Account Holder Relationship cannot be more than 20 characters")>
    Public Property AccountHolderRelationship() As String
      Get
        Return GetProperty(AccountHolderRelationshipProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AccountHolderRelationshipProperty, Value)
      End Set
    End Property

    Public Shared BankProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Bank, "Bank", "")
    ''' <summary>
    ''' Gets and sets the Bank value
    ''' </summary>
    <Display(Name:="Bank", Description:=""),
    StringLength(50, ErrorMessage:="Bank cannot be more than 50 characters")>
    Public Property Bank() As String
      Get
        Return GetProperty(BankProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(BankProperty, Value)
      End Set
    End Property

    Public Shared BranchCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BranchCode, "Branch Code", "")
    ''' <summary>
    ''' Gets and sets the Branch Code value
    ''' </summary>
    <Display(Name:="Branch Code", Description:=""),
    StringLength(50, ErrorMessage:="Branch Code cannot be more than 50 characters")>
    Public Property BranchCode() As String
      Get
        Return GetProperty(BranchCodeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(BranchCodeProperty, Value)
      End Set
    End Property

    Public Shared AccountTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountType, "Account Type", "")
    ''' <summary>
    ''' Gets and sets the Account Type value
    ''' </summary>
    <Display(Name:="Account Type", Description:=""),
    StringLength(50, ErrorMessage:="Account Type cannot be more than 50 characters")>
    Public Property AccountType() As String
      Get
        Return GetProperty(AccountTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AccountTypeProperty, Value)
      End Set
    End Property

    Public Shared AccountNumberProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountNumber, "Account Number", "")
    ''' <summary>
    ''' Gets and sets the Account Number value
    ''' </summary>
    <Display(Name:="Account Number", Description:=""),
    StringLength(30, ErrorMessage:="Account Number cannot be more than 30 characters")>
    Public Property AccountNumber() As String
      Get
        Return GetProperty(AccountNumberProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AccountNumberProperty, Value)
      End Set
    End Property

    Public Shared BankAccountNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BankAccountName, "Bank Account Name", "")
    ''' <summary>
    ''' Gets and sets the Bank Account Name value
    ''' </summary>
    <Display(Name:="Bank Account Name", Description:=""),
    StringLength(100, ErrorMessage:="Bank Account Name cannot be more than 100 characters")>
    Public Property BankAccountName() As String
      Get
        Return GetProperty(BankAccountNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(BankAccountNameProperty, Value)
      End Set
    End Property

    Public Shared FirstNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", "")
    ''' <summary>
    ''' Gets and sets the First Name value
    ''' </summary>
    <Display(Name:="First Name", Description:=""),
    StringLength(15, ErrorMessage:="First Name cannot be more than 15 characters")>
    Public Property FirstName() As String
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
    StringLength(30, ErrorMessage:="Surname cannot be more than 30 characters")>
    Public Property Surname() As String
      Get
        Return GetProperty(SurnameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SurnameProperty, Value)
      End Set
    End Property

    Public Shared MaidenSurnameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.MaidenSurname, "Maiden Surname", "")
    ''' <summary>
    ''' Gets and sets the Maiden Surname value
    ''' </summary>
    <Display(Name:="Maiden Surname", Description:=""),
    StringLength(30, ErrorMessage:="Maiden Surname cannot be more than 30 characters")>
    Public Property MaidenSurname() As String
      Get
        Return GetProperty(MaidenSurnameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(MaidenSurnameProperty, Value)
      End Set
    End Property

    Public Shared IDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID No", "")
    ''' <summary>
    ''' Gets and sets the ID No value
    ''' </summary>
    <Display(Name:="ID No", Description:=""),
    StringLength(15, ErrorMessage:="ID No cannot be more than 15 characters")>
    Public Property IDNo() As String
      Get
        Return GetProperty(IDNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(IDNoProperty, Value)
      End Set
    End Property

    Public Shared RequestSentDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.RequestSentDateTime, "Request Sent Date Time")
    ''' <summary>
    ''' Gets and sets the Request Sent Date Time value
    ''' </summary>
    <Display(Name:="Request Sent Date Time", Description:=""),
    Required(ErrorMessage:="Request Sent Date Time required")>
    Public Property RequestSentDateTime As DateTime?
      Get
        Return GetProperty(RequestSentDateTimeProperty)
      End Get
      Set(ByVal Value As DateTime?)
        SetProperty(RequestSentDateTimeProperty, Value)
      End Set
    End Property

    Public Shared HyphenReferenceProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.HyphenReference, "Hyphen Reference", "")
    ''' <summary>
    ''' Gets and sets the Hyphen Reference value
    ''' </summary>
    <Display(Name:="Hyphen Reference", Description:=""),
    StringLength(20, ErrorMessage:="Hyphen Reference cannot be more than 20 characters")>
    Public Property HyphenReference() As String
      Get
        Return GetProperty(HyphenReferenceProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(HyphenReferenceProperty, Value)
      End Set
    End Property

    Public Shared ResponseDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.ResponseDateTime, "Response Date Time")
    ''' <summary>
    ''' Gets and sets the Response Date Time value
    ''' </summary>
    <Display(Name:="Response Date Time", Description:="")>
    Public Property ResponseDateTime As DateTime?
      Get
        Return GetProperty(ResponseDateTimeProperty)
      End Get
      Set(ByVal Value As DateTime?)
        SetProperty(ResponseDateTimeProperty, Value)
      End Set
    End Property

    Public Shared AccountExistsProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.AccountExists, "Account Exists", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Account Exists value
    ''' </summary>
    <Display(Name:="Account Exists", Description:="")>
    Public Property AccountExists() As Boolean?
      Get
        Return GetProperty(AccountExistsProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(AccountExistsProperty, Value)
      End Set
    End Property

    Public Shared AccountIDMatchProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.AccountIDMatch, "Account ID Match", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Account ID Match value
    ''' </summary>
    <Display(Name:="Account ID Match", Description:="")>
    Public Property AccountIDMatch() As Boolean?
      Get
        Return GetProperty(AccountIDMatchProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(AccountIDMatchProperty, Value)
      End Set
    End Property

    Public Shared InitialsMatchProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.InitialsMatch, "Initials Match", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Initials Match value
    ''' </summary>
    <Display(Name:="Initials Match", Description:="")>
    Public Property InitialsMatch() As Boolean?
      Get
        Return GetProperty(InitialsMatchProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(InitialsMatchProperty, Value)
      End Set
    End Property

    Public Shared SurnameNameMatchProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.SurnameNameMatch, "Surname Name Match", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Surname Name Match value
    ''' </summary>
    <Display(Name:="Surname Name Match", Description:="")>
    Public Property SurnameNameMatch() As Boolean?
      Get
        Return GetProperty(SurnameNameMatchProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(SurnameNameMatchProperty, Value)
      End Set
    End Property

    Public Shared AccountOpenProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.AccountOpen, "Account Open", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Account Open value
    ''' </summary>
    <Display(Name:="Account Open", Description:="")>
    Public Property AccountOpen() As Boolean?
      Get
        Return GetProperty(AccountOpenProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(AccountOpenProperty, Value)
      End Set
    End Property

    Public Shared AccountAcceptsCreditsProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.AccountAcceptsCredits, "Account Accepts Credits", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Account Accepts Credits value
    ''' </summary>
    <Display(Name:="Account Accepts Credits", Description:="")>
    Public Property AccountAcceptsCredits() As Boolean?
      Get
        Return GetProperty(AccountAcceptsCreditsProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(AccountAcceptsCreditsProperty, Value)
      End Set
    End Property

    Public Shared AccountAcceptsDebitsProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.AccountAcceptsDebits, "Account Accepts Debits", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Account Accepts Debits value
    ''' </summary>
    <Display(Name:="Account Accepts Debits", Description:="")>
    Public Property AccountAcceptsDebits() As Boolean?
      Get
        Return GetProperty(AccountAcceptsDebitsProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(AccountAcceptsDebitsProperty, Value)
      End Set
    End Property

    Public Shared AccountOpenGreaterThreeMonthsProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.AccountOpenGreaterThreeMonths, "Account Open Greater Three Months", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Account Open Greater Three Months value
    ''' </summary>
    <Display(Name:="Account Open Greater Three Months", Description:="")>
    Public Property AccountOpenGreaterThreeMonths() As Boolean?
      Get
        Return GetProperty(AccountOpenGreaterThreeMonthsProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(AccountOpenGreaterThreeMonthsProperty, Value)
      End Set
    End Property

    Public Shared ResultCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ResultCode, "Result Code", "")
    ''' <summary>
    ''' Gets and sets the Recult Code value
    ''' </summary>
    <Display(Name:="Result Code", Description:=""),
    StringLength(10, ErrorMessage:="Result Code cannot be more than 10 characters")>
    Public Property ResultCode() As String
      Get
        Return GetProperty(ResultCodeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(ResultCodeProperty, Value)
      End Set
    End Property

    Public Shared ResultMessageProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ResultMessage, "Result Message", "")
    ''' <summary>
    ''' Gets and sets the Result Message value
    ''' </summary>
    <Display(Name:="Result Message", Description:=""),
    StringLength(200, ErrorMessage:="Result Message cannot be more than 200 characters")>
    Public Property ResultMessage() As String
      Get
        Return GetProperty(ResultMessageProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(ResultMessageProperty, Value)
      End Set
    End Property

    Public Shared CellphoneNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CellphoneNo, "Cellphone", String.Empty)
    ''' <summary>
    ''' Gets and sets the Cellphone No value
    ''' </summary>
    <Display(Name:="Cellphone No", Description:="The cellphone no to verify along with the bank details.")>
    Public Property CellphoneNo() As String
      Get
        Return GetProperty(CellphoneNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CellphoneNoProperty, Value)
      End Set
    End Property

    Public Shared EmailAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "Email Address", String.Empty)
    ''' <summary>
    ''' Gets and sets the Email Address value
    ''' </summary>
    <Display(Name:="Email Address", Description:="The email address to verify along with the bank details.")>
    Public Property EmailAddress() As String
      Get
        Return GetProperty(EmailAddressProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(EmailAddressProperty, Value)
      End Set
    End Property

    Public Shared IsCellphoneNoValidProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.IsCellphoneNoValid, "Is Cellphone No Valid?", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Is Cellphone No Valid value
    ''' </summary>
    <Display(Name:="Is Cellphone No Valid?", Description:="Indicates whether the submitted cellphone number is valid or not. Null means it has not been submitted.")>
    Public Property IsCellphoneNoValid() As Boolean?
      Get
        Return GetProperty(IsCellphoneNoValidProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(IsCellphoneNoValidProperty, Value)
      End Set
    End Property

    Public Shared IsEmailAddressValidProperty As PropertyInfo(Of Boolean?) = RegisterProperty(Of Boolean?)(Function(c) c.IsEmailAddressValid, "Is Emaild Address Valid?", CType(Nothing, Boolean?))
    ''' <summary>
    ''' Gets and sets the Is Email Address Valid value
    ''' </summary>
    <Display(Name:="Is Email Address Valid?", Description:="Indicates whether the submitted email address is valid or not. Null means it has not been submitted.")>
    Public Property IsEmailAddressValid() As Boolean?
      Get
        Return GetProperty(IsEmailAddressValidProperty)
      End Get
      Set(ByVal Value As Boolean?)
        SetProperty(IsEmailAddressValidProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(HyphenVerificationIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.AccountHolderRelationship.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Hyphen Verification")
        Else
          Return String.Format("Blank {0}", "Hyphen Verification")
        End If
      Else
        Return Me.AccountHolderRelationship
      End If

    End Function

#Region " Rest "

    Public Sub SendNewRequestREST()

      Dim httpWebRequest = DirectCast(WebRequest.Create("https://api.hyphen.co.za/webservice/avs/avsRequest"), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"
      httpWebRequest.Method = "POST"

      Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

        Dim rqst As REST.AvsRequest = GetRESTAvsRequestBody()
        Dim Serialiser As New Singular.Web.Data.JS.StatelessJSSerialiser(rqst)
        Serialiser.SortProperties = True
        Serialiser.RenderGuid = False
        Dim rqstJSON = Serialiser.GetJSon(Singular.Web.Data.OutputType.JSon)

        streamWriter.Write(rqstJSON)
        streamWriter.Flush()
        streamWriter.Close()

      End Using

      Dim Response As New REST.AvsRequstResponse

      Try
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Using streamReader = New StreamReader(httpResponse.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          Response = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(Of REST.AvsRequstResponse)(result)
        End Using
      Catch ex As System.Net.WebException
        Using streamReader = New StreamReader(ex.Response.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          'Throw New Exception("Bank verification error, BankVerificationDetailID " & BankVerificationDetailID & " Hyphen Response: " & result)
          Response = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(Of REST.AvsRequstResponse)(result)
        End Using
      End Try

      If Response.Response.messageCode.Trim = "00000" Then
        'Success
        ReadAvsResponse(Response)
      ElseIf Response.Response.messageCode.Trim = "00001" Then
        'TimeOut
        ProcessHyphenTimeout(Response)
      Else
        'Error
        ProcessHyphenFailure(Response)
      End If

    End Sub

    'NEW REST Query
    Public Sub QueryRequestRest()

      Dim httpWebRequest = DirectCast(WebRequest.Create("https://api.hyphen.co.za/webservice/avs/avsSearch"), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"
      httpWebRequest.Method = "POST"

      Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

        Dim rqst As REST.AvsSearch = GetRESTAvsSearchBody()
        Dim Serialiser As New Singular.Web.Data.JS.StatelessJSSerialiser(rqst)
        Serialiser.SortProperties = True
        Serialiser.RenderGuid = False
        Dim rqstJSON = Serialiser.GetJSon(Singular.Web.Data.OutputType.JSon)

        streamWriter.Write(rqstJSON)
        streamWriter.Flush()
        streamWriter.Close()

      End Using

      Dim QResponse As New REST.AvsSearchResponse

      Try
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Using streamReader = New StreamReader(httpResponse.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          QResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(Of REST.AvsSearchResponse)(result)
        End Using
      Catch ex As System.Net.WebException
        Using streamReader = New StreamReader(ex.Response.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          'Throw New Exception("Bank verification error, BankVerificationDetailID " & BankVerificationDetailID & " Hyphen Response: " & result)
          QResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(Of REST.AvsSearchResponse)(result)
        End Using
      End Try

      If QResponse.success AndAlso QResponse.item.Count > 0 Then

        If QResponse.item(0).accountExists.Trim = "" Then
          'TimeOut
          ProcessHyphenTimeout(QResponse)
        Else
          'Success
          ReadSearchResponse(QResponse)
        End If

      Else
        'Error
        ProcessHyphenFailure(QResponse)
      End If

    End Sub

    Public Function GetRESTAvsSearchBody() As REST.AvsSearch

      Dim QRequest As New REST.AvsSearch

      QRequest.RequestData.transactionReference = Me.HyphenReference

      SetRequestAuthorisation(QRequest)

      Return QRequest

    End Function

    Public Sub ReadSearchResponse(ByVal Response As REST.AvsSearchResponse)

      With Response

        If .success AndAlso .item.Count > 0 Then
          ProcessHyphenSuccess(.item(0))
          Me.ResultMessage = IIf(.errmsg.Trim = "", "Successful", .errmsg.Trim)
          Me.ResponseDateTime = Now
        End If

      End With

      MarkDirty()
    End Sub

    Public Sub ReadAvsResponse(ByVal Response As REST.AvsRequstResponse)

      With Response

        If .Response.messageCode.Trim = "00000" Then
          ReadResponseData(.Response)
          Me.ResultCode = .Response.messageCode
          Me.ResultMessage = .Response.messageDescription
          Me.ResponseDateTime = Now
        End If

      End With

      MarkDirty()
    End Sub

    Private Sub ReadResponseData(ByVal ResponseData As REST.AvsResponseData)

      Me.AccountAcceptsCredits = HyphenResponse(ResponseData.accountAcceptsCredits)
      Me.AccountAcceptsDebits = HyphenResponse(ResponseData.accountAcceptsDebits)
      Me.AccountIDMatch = HyphenResponse(ResponseData.accountIdMatch)
      Me.AccountExists = HyphenResponse(ResponseData.accountExists)
      Me.AccountOpen = HyphenResponse(ResponseData.accountOpen)
      Me.AccountOpenGreaterThreeMonths = HyphenResponse(ResponseData.accountOpenGtThreeMonths)
      Me.HyphenReference = ResponseData.transactionReference
      Me.InitialsMatch = HyphenResponse(ResponseData.initialMatch)
      Me.SurnameNameMatch = HyphenResponse(ResponseData.lastNameMatch)
      Me.ResultCode = ResponseData.messageCode
      Me.IsCellphoneNoValid = HyphenResponse(ResponseData.phoneValid)
      Me.IsEmailAddressValid = HyphenResponse(ResponseData.emailValid)

    End Sub

    Public Function GetRESTAvsRequestBody() As REST.AvsRequest

      Dim Request As New REST.AvsRequest

      Request.RequestData.accountNumber = Me.AccountNumber
      Request.RequestData.branchCode = Me.BranchCode
      Request.RequestData.idNumber = Me.IDNo.Replace("/", "")
      Request.RequestData.initials = ""
      Request.RequestData.lastName = Me.Surname.ToUpper()
      Request.RequestData.phoneNumber = Me.CellphoneNo
      Request.RequestData.emailAddress = Me.EmailAddress

      SetRequestAuthorisation(Request)

      Return Request

    End Function

    Private Sub SetRequestAuthorisation(ByRef Request As REST.AvsRequestBase)

      Request.Authorisation.AccessKey = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).HyphenAccessKey
      Request.Authorisation.RequestDateTime = Now.ToString("yyyy-MM-dd HH:mm:ss.FFF")

      Dim RequestDataStr = ""

      If TypeOf Request Is REST.AvsRequest Then
        RequestDataStr = Singular.Web.Data.JSonWriter.SerialiseObject(CType(Request, REST.AvsRequest).RequestData, , False, Singular.Web.Data.OutputType.JSon, False)
      ElseIf TypeOf Request Is REST.AvsSearch Then
        RequestDataStr = Singular.Web.Data.JSonWriter.SerialiseObject(CType(Request, REST.AvsSearch).RequestData, , False, Singular.Web.Data.OutputType.JSon, False)
      End If

      Dim RequestTokenString As String = Request.Authorisation.AccessKey & " " & Request.Authorisation.RequestDateTime & " ""RequestData"":" & RequestDataStr
      Request.Authorisation.RequestToken = Singular.Encryption.GetStringHash(RequestTokenString, Singular.Encryption.HashType.HmacSha256, False, Singular.Encryption.ASCIIEncoding.UTF8,, Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).HyphenSecretKey.Trim)

    End Sub

#End Region

#Region " Hyphen "

    Public Sub ProcessHyphenSuccess(ByVal Response)
      If Response.MessageCode.Trim = "" Then
        Me.AccountAcceptsCredits = HyphenResponse(Response.accountAcceptsCredits)
        Me.AccountAcceptsDebits = HyphenResponse(Response.accountAcceptsDebits)
        Me.AccountIDMatch = HyphenResponse(Response.accountIdMatch)
        Me.AccountExists = HyphenResponse(Response.accountExists)
        Me.AccountOpen = HyphenResponse(Response.accountOpen)
        Me.AccountOpenGreaterThreeMonths = HyphenResponse(Response.accountOpenGtThreeMonths)
        Me.HyphenReference = Response.transactionReference
        Me.InitialsMatch = HyphenResponse(Response.initialMatch)
        Me.SurnameNameMatch = HyphenResponse(Response.lastNameMatch)
        Me.IsCellphoneNoValid = HyphenResponse(Response.phoneValid)
        Me.IsEmailAddressValid = HyphenResponse(Response.emailValid)
        Me.ResultMessage = Response.messageDescription
        Me.ResponseDateTime = Now
      End If

    End Sub

    Public Sub ProcessHyphenTimeout(ByVal Response As REST.AvsResponseBase)

      If TypeOf Response Is REST.AvsRequstResponse Then
        With CType(Response, REST.AvsRequstResponse)
          Me.RequestSentDateTime = Now
          Me.ResultCode = .Response.messageCode
          Me.ResultMessage = .Response.messageDescription
          Me.HyphenReference = .Response.transactionReference
        End With
      ElseIf TypeOf Response Is REST.AvsSearchResponse Then
        With CType(Response, REST.AvsSearchResponse)
          If .item.Count > 0 Then
            Me.ResultMessage = .errmsg
            Me.RequestSentDateTime = Now
            Me.HyphenReference = .item(0).transactionReference
          End If
        End With
      End If

      MarkDirty()
    End Sub

    Public Sub ProcessHyphenFailure(ByVal Response As REST.AvsResponseBase)

      If TypeOf Response Is REST.AvsRequstResponse Then
        With CType(Response, REST.AvsRequstResponse)
          Me.ResultCode = .Response.messageCode
          Me.ResultMessage = .Response.messageDescription
          Me.HyphenReference = .Response.transactionReference
        End With
      ElseIf TypeOf Response Is REST.AvsSearchResponse Then
        With CType(Response, REST.AvsSearchResponse)
          If .item.Count > 0 Then
            Me.ResultMessage = .errmsg
            Me.HyphenReference = .item(0).transactionReference
          End If
        End With
      End If
      Me.ResponseDateTime = Now

      MarkDirty()
    End Sub

    Public Function HyphenResponse(response As String) As Boolean?
      '00 = yes
      '01 = no
      '99 = n/a
      If response = "00" Then
        Return True
      End If
      Return False
    End Function

#End Region

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewHyphenVerification() method.

    End Sub

    Public Shared Function NewHyphenVerification() As HyphenVerification

      Return DataPortal.CreateChild(Of HyphenVerification)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetHyphenVerification(dr As SafeDataReader) As HyphenVerification

      Dim h As New HyphenVerification()
      h.Fetch(dr)
      Return h

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(HyphenVerificationIDProperty, .GetInt32(0))
          LoadProperty(InvestorBankDetailIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
          LoadProperty(AccountHolderRelationshipProperty, .GetString(2))
          LoadProperty(BankProperty, .GetString(3))
          LoadProperty(BranchCodeProperty, .GetString(4))
          LoadProperty(AccountTypeProperty, .GetString(5))
          LoadProperty(AccountNumberProperty, .GetString(6))
          LoadProperty(BankAccountNameProperty, .GetString(7))
          LoadProperty(FirstNameProperty, .GetString(8))
          LoadProperty(SurnameProperty, .GetString(9))
          LoadProperty(MaidenSurnameProperty, .GetString(10))
          LoadProperty(IDNoProperty, .GetString(11))
          LoadProperty(RequestSentDateTimeProperty, .GetValue(12))
          LoadProperty(HyphenReferenceProperty, .GetString(13))
          LoadProperty(ResponseDateTimeProperty, .GetValue(14))
          Dim tmpAccountExists = .GetValue(15)
          If IsDBNull(tmpAccountExists) Then
            LoadProperty(AccountExistsProperty, Nothing)
          Else
            LoadProperty(AccountExistsProperty, tmpAccountExists)
          End If
          Dim tmpAccountIDMatch = .GetValue(16)
          If IsDBNull(tmpAccountIDMatch) Then
            LoadProperty(AccountIDMatchProperty, Nothing)
          Else
            LoadProperty(AccountIDMatchProperty, tmpAccountIDMatch)
          End If
          Dim tmpInitialsMatch = .GetValue(17)
          If IsDBNull(tmpInitialsMatch) Then
            LoadProperty(InitialsMatchProperty, Nothing)
          Else
            LoadProperty(InitialsMatchProperty, tmpInitialsMatch)
          End If
          Dim tmpSurnameNameMatch = .GetValue(18)
          If IsDBNull(tmpSurnameNameMatch) Then
            LoadProperty(SurnameNameMatchProperty, Nothing)
          Else
            LoadProperty(SurnameNameMatchProperty, tmpSurnameNameMatch)
          End If
          Dim tmpAccountOpen = .GetValue(19)
          If IsDBNull(tmpAccountOpen) Then
            LoadProperty(AccountOpenProperty, Nothing)
          Else
            LoadProperty(AccountOpenProperty, tmpAccountOpen)
          End If
          Dim tmpAccountAcceptsCredits = .GetValue(20)
          If IsDBNull(tmpAccountAcceptsCredits) Then
            LoadProperty(AccountAcceptsCreditsProperty, Nothing)
          Else
            LoadProperty(AccountAcceptsCreditsProperty, tmpAccountAcceptsCredits)
          End If
          Dim tmpAccountAcceptsDebits = .GetValue(21)
          If IsDBNull(tmpAccountAcceptsDebits) Then
            LoadProperty(AccountAcceptsDebitsProperty, Nothing)
          Else
            LoadProperty(AccountAcceptsDebitsProperty, tmpAccountAcceptsDebits)
          End If
          Dim tmpAccountOpenGreaterThreeMonths = .GetValue(22)
          If IsDBNull(tmpAccountOpenGreaterThreeMonths) Then
            LoadProperty(AccountOpenGreaterThreeMonthsProperty, Nothing)
          Else
            LoadProperty(AccountOpenGreaterThreeMonthsProperty, tmpAccountOpenGreaterThreeMonths)
          End If
          LoadProperty(ResultCodeProperty, .GetString(23))
          LoadProperty(ResultMessageProperty, .GetString(24))
          LoadProperty(CellphoneNoProperty, .GetString(25))
          LoadProperty(EmailAddressProperty, .GetString(26))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, HyphenVerificationIDProperty)

      cm.Parameters.AddWithValue("@InvestorBankDetailID", GetProperty(InvestorBankDetailIDProperty))
      cm.Parameters.AddWithValue("@AccountHolderRelationship", GetProperty(AccountHolderRelationshipProperty))
      cm.Parameters.AddWithValue("@Bank", GetProperty(BankProperty))
      cm.Parameters.AddWithValue("@BranchCode", GetProperty(BranchCodeProperty))
      cm.Parameters.AddWithValue("@AccountType", GetProperty(AccountTypeProperty))
      cm.Parameters.AddWithValue("@AccountNumber", GetProperty(AccountNumberProperty))
      cm.Parameters.AddWithValue("@BankAccountName", GetProperty(BankAccountNameProperty))
      cm.Parameters.AddWithValue("@FirstName", GetProperty(FirstNameProperty))
      cm.Parameters.AddWithValue("@Surname", GetProperty(SurnameProperty))
      cm.Parameters.AddWithValue("@MaidenSurname", GetProperty(MaidenSurnameProperty))
      cm.Parameters.AddWithValue("@IDNo", GetProperty(IDNoProperty))
      cm.Parameters.AddWithValue("@RequestSentDateTime", Singular.Misc.NothingDBNull(RequestSentDateTime))
      cm.Parameters.AddWithValue("@HyphenReference", GetProperty(HyphenReferenceProperty))
      cm.Parameters.AddWithValue("@ResponseDateTime", Singular.Misc.NothingDBNull(ResponseDateTime))
      cm.Parameters.AddWithValue("@AccountExists", Singular.Misc.NothingDBNull(GetProperty(AccountExistsProperty)))
      cm.Parameters.AddWithValue("@AccountIDMatch", Singular.Misc.NothingDBNull(GetProperty(AccountIDMatchProperty)))
      cm.Parameters.AddWithValue("@InitialsMatch", Singular.Misc.NothingDBNull(GetProperty(InitialsMatchProperty)))
      cm.Parameters.AddWithValue("@SurnameNameMatch", Singular.Misc.NothingDBNull(GetProperty(SurnameNameMatchProperty)))
      cm.Parameters.AddWithValue("@AccountOpen", Singular.Misc.NothingDBNull(GetProperty(AccountOpenProperty)))
      cm.Parameters.AddWithValue("@AccountAcceptsCredits", Singular.Misc.NothingDBNull(GetProperty(AccountAcceptsCreditsProperty)))
      cm.Parameters.AddWithValue("@AccountAcceptsDebits", Singular.Misc.NothingDBNull(GetProperty(AccountAcceptsDebitsProperty)))
      cm.Parameters.AddWithValue("@AccountOpenGreaterThreeMonths", Singular.Misc.NothingDBNull(GetProperty(AccountOpenGreaterThreeMonthsProperty)))
      cm.Parameters.AddWithValue("@ResultCode", GetProperty(ResultCodeProperty))
      cm.Parameters.AddWithValue("@ResultMessage", GetProperty(ResultMessageProperty))
      cm.Parameters.AddWithValue("@CellphoneNo", GetProperty(CellphoneNoProperty))
      cm.Parameters.AddWithValue("@EmailAddress", GetProperty(EmailAddressProperty))
      cm.Parameters.AddWithValue("@IsCellphoneNoValid", Misc.NothingDBNull(GetProperty(IsCellphoneNoValidProperty)))
      cm.Parameters.AddWithValue("@IsEmailAddressValid", Misc.NothingDBNull(GetProperty(IsEmailAddressValidProperty)))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(HyphenVerificationIDProperty, cm.Parameters("@HyphenVerificationID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@HyphenVerificationID", GetProperty(HyphenVerificationIDProperty))
    End Sub

#End Region

  End Class

End Namespace