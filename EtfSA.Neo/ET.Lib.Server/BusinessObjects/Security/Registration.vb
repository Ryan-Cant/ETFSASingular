' Generated 03 Nov 2015 11:10 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Csla.Core
Imports Singular.Localisation




#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Security

  <Serializable()>
  Public Class Registration
    Inherits ETBusinessBase(Of Registration)

    Protected Const Password_Mask As String = "********"

#Region " Properties and Methods "

#Region " Properties "

    Public Shared RegistrationIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.RegistrationID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property RegistrationID() As Integer
      Get
        Return GetProperty(RegistrationIDProperty)
      End Get
    End Property

    Public Shared FirstNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", " ")
    ''' <summary>
    ''' Gets and sets the First Name value
    ''' </summary>
    <Display(Name:="First Name", Description:=""),
    StringLength(200, ErrorMessage:="First Name cannot be more than 200 characters"), Required(AllowEmptyStrings:=False, ErrorMessage:="First Name is required")>
    Public Property FirstName() As String
      Get
        Return GetProperty(FirstNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(FirstNameProperty, Value)
      End Set
    End Property

    Public Shared SurnameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Surname, "Surname", " ")
    ''' <summary>
    ''' Gets and sets the Surname value
    ''' </summary>
    <Display(Name:="Surname", Description:=""),
    StringLength(200, ErrorMessage:="Surname cannot be more than 200 characters"), Required(AllowEmptyStrings:=False, ErrorMessage:="Surname is required")>
    Public Property Surname() As String
      Get
        Return GetProperty(SurnameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SurnameProperty, Value)
      End Set
    End Property

    Public Shared EmailAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "Email Address", " ")
    ''' <summary>
    ''' Gets and sets the Email Address value
    ''' </summary>
    <Display(Name:="Email Address", Description:=""),
    StringLength(255, ErrorMessage:="Email Address cannot be more than 255 characters"), Required(AllowEmptyStrings:=False, ErrorMessage:="Email Address is required")>
    Public Property EmailAddress() As String
      Get
        Return GetProperty(EmailAddressProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(EmailAddressProperty, Value)
      End Set
    End Property


    Public Shared PasswordProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Password, "Password")
    <Display(Name:="Password"),
    StringLength(100, ErrorMessage:="Password cannot be more than 100 characters"),
    PasswordPropertyText(),
    Singular.DataAnnotations.LocalisedDisplay(GetType(SingularObservableResources), "Password"),
    Singular.DataAnnotations.DropDownColumn(ShowColumn:=False)>
    Public Property Password() As String
      Get
        Return Password_Mask
      End Get
      Set(ByVal Value As String)
        'Dim NewVal As String = ""
        '#If Silverlight Then
        '        NewVal = Singular.Encryption.GetSilverlightStringHash(Value, True)
        '#End If
        If Value <> Password_Mask Then
          If Settings.CurrentPlatform = CommonDataPlatform.Windows Then
            SetProperty(PasswordProperty, Singular.Encryption.GetStringHash(Value, Encryption.HashType.Sha256))
          Else
            SetProperty(PasswordProperty, Value)
          End If
        End If

      End Set
    End Property

    Public Shared InvestorTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorTypeID, "Investor Type ID", 1)
    ''' <summary>
    ''' Gets and sets the Investor Type value
    ''' </summary>
    <Display(Name:="Investor Type", Description:=""), Required(ErrorMessage:="An Investor Type is required")>
    Public Property InvestorTypeID() As Integer
      Get
        Return GetProperty(InvestorTypeIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(InvestorTypeIDProperty, Value)
      End Set
    End Property


    Public Shared CreatedDateProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.CreatedDate, "Created Date", New SmartDate(DateTime.Now()))
    ''' <summary>
    ''' Gets the Created Date value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property CreatedDate() As SmartDate
      Get
        Return GetProperty(CreatedDateProperty)
      End Get
    End Property

    Public Shared OTPTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.OTPTypeId, "OTP Type ID", 0)
    ''' <summary>
    ''' Gets and sets the Email Address value
    ''' </summary>
    <Display(Name:="OTP Type", Description:=""), Required(ErrorMessage:="An OTP Type is required")>
    Public Property OTPTypeId() As Integer
      Get
        Return GetProperty(OTPTypeIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(OTPTypeIDProperty, Value)
      End Set
    End Property

    Public Shared CellNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CellNo, "Cell No", "")
    ''' <summary>
    ''' Gets and sets the Email Address value
    ''' </summary>
    <Display(Name:="Cell Phone", Description:="")>
    Public Property CellNo() As String
      Get
        Return GetProperty(CellNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CellNoProperty, Value)
      End Set
    End Property

    Public Shared SendEmailOnlyProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.SendEmailOnly)
    ''' <summary>
    ''' Gets and sets the Email Address value
    ''' </summary>
    <Display(Name:="Send Email Only", Description:="")>
    Public Property SendEmailOnly() As Boolean
      Get
        Return GetProperty(SendEmailOnlyProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(SendEmailOnlyProperty, Value)
      End Set
    End Property

    Public Shared OTPProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.OTP, "OTP", "")
    ''' <summary>
    ''' Gets and sets the OTP
    ''' </summary>
    <Display(Name:="OTP", Description:="")>
    Public Property OTP() As String
      Get
        Return GetProperty(OTPProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(OTPProperty, Value)
      End Set
    End Property
#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(RegistrationIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.EmailAddress.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Registration")
        Else
          Return String.Format("Blank {0}", "Registration")
        End If
      Else
        Return Me.EmailAddress
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      Me.BusinessRules.AddRule(New CheckEmailAddressRule(EmailAddressProperty))

      With AddWebRule(PasswordProperty)
        .ServerRuleFunction =
          Function(r)
            Dim Message As String = ""
            Dim NewPassword = r.GetProperty(PasswordProperty)
            If Not Singular.Misc.IsNullNothingOrEmpty(NewPassword) AndAlso NewPassword <> Password_Mask Then
              If Singular.Security.PasswordPolicy.EnforcePasswordPolicy AndAlso Not Singular.Security.PasswordPolicy.ValidatePassword(NewPassword, Message) Then
                Return Message
              End If
            End If

            Return ""
          End Function

      End With



    End Sub

#Region "Check Email Address Rule"

    <Serializable()>
    Protected Class CheckEmailAddressRule
      Inherits Csla.Rules.BusinessRule

      Public Sub New(ByVal EmailAddressProperty As IPropertyInfo)

        MyBase.New(EmailAddressProperty)
        Me.PrimaryProperty = EmailAddressProperty
        Me.InputProperties = New List(Of IPropertyInfo) From {EmailAddressProperty}

      End Sub

      Protected Overrides Sub Execute(ByVal context As Rules.IRuleContext)

        Dim EmailAddress As String = context.InputPropertyValues(Me.PrimaryProperty)

        If Not EmailAddress Like "*@*.*" Then
          context.AddErrorResult("Invalid Email Address.")
          context.Complete()
        End If

      End Sub

    End Class



#End Region

    '#Region "Check Cellphone No. Rule"

    '    <Serializable()>
    '    Protected Class CheckCellNoRule
    '      Inherits Csla.Rules.BusinessRule

    '      Public Sub New(ByVal CellNoProperty As IPropertyInfo)

    '        MyBase.New(CellNoProperty)
    '        Me.PrimaryProperty = CellNoProperty
    '        Me.InputProperties = New List(Of IPropertyInfo) From {CellNoProperty}

    '      End Sub

    '      Protected Overrides Sub Execute(ByVal context As Csla.Rules.RuleContext)

    '        Dim CellNo As String = context.InputPropertyValues(Me.PrimaryProperty)

    '        Dim x = System.Text.RegularExpressions.Regex.Replace(CellNo, "[+1234567890]", "")

    '        If System.Text.RegularExpressions.Regex.Replace(CellNo, "[+1234567890]", "") <> "" OrElse CellNo.Length <> 10 Then
    '          context.AddErrorResult("Invalid Cellphone No.")
    '          context.Complete()
    '        End If

    '      End Sub

    '    End Class

    '#End Region

#End Region

#Region " Data Access & Factory Methods "

    Public Shared Function GetRegistration(InvestorID As Integer) As Registration

      Dim list As RegistrationList = RegistrationList.GetRegistrationList(InvestorID)
      If list.Count = 1 Then
        Return list(0)
      Else
        Return Nothing
      End If

    End Function

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewRegistration() method.

    End Sub

    Public Shared Function NewRegistration() As Registration

      Return DataPortal.CreateChild(Of Registration)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetRegistration(dr As SafeDataReader) As Registration

      Dim r As New Registration()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(RegistrationIDProperty, .GetInt32(0))
          LoadProperty(GuidProperty, .GetGuid(1))
          LoadProperty(FirstNameProperty, .GetString(2))
          LoadProperty(SurnameProperty, .GetString(3))
          LoadProperty(EmailAddressProperty, .GetString(4))
          LoadProperty(PasswordProperty, Password_Mask)
          LoadProperty(CreatedDateProperty, .GetSmartDate(6))
          LoadProperty(OTPTypeIDProperty, .GetInt32(7))
          LoadProperty(CellNoProperty, .GetString(8))
          LoadProperty(OTPProperty, .GetString(9))
          LoadProperty(InvestorTypeIDProperty, .GetInt32(10))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, RegistrationIDProperty)

      cm.Parameters.AddWithValue("@RecordUID", Guid)
      cm.Parameters.AddWithValue("@FirstName", GetProperty(FirstNameProperty))
      cm.Parameters.AddWithValue("@Surname", GetProperty(SurnameProperty))
      cm.Parameters.AddWithValue("@EmailAddress", GetProperty(EmailAddressProperty))
      cm.Parameters.AddWithValue("@OTPTypeID", GetProperty(OTPTypeIDProperty))
      cm.Parameters.AddWithValue("@CellNo", GetProperty(CellNoProperty))
      cm.Parameters.AddWithValue("@OTP", GetProperty(OTPProperty))
      cm.Parameters.AddWithValue("@SendEmailOnly", GetProperty(SendEmailOnlyProperty))

      If GetProperty(PasswordProperty) = Password_Mask Then
        'Password hasn't changed, the stored proc will ignore nulls.
        cm.Parameters.AddWithValue("@Password", DBNull.Value)
      Else
        cm.Parameters.AddWithValue("@Password", GetProperty(PasswordProperty))
      End If

      cm.Parameters.AddWithValue("@InvestorTypeID", GetProperty(InvestorTypeIDProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(RegistrationIDProperty, cm.Parameters("@RegistrationID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@RegistrationGuid", GetProperty(RegistrationIDProperty))
    End Sub

#End Region

  End Class

End Namespace