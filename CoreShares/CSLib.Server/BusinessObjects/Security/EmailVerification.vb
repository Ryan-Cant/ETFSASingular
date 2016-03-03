' Generated 24 Feb 2016 16:29 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Security

  <Serializable()> _
  Public Class EmailVerification
    Inherits CSBusinessBase(Of EmailVerification)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared EmailVerificationIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.EmailVerificationID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property EmailVerificationID() As Integer
      Get
        Return GetProperty(EmailVerificationIDProperty)
      End Get
    End Property

    Public Shared EmailAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "Email Address", "")
    ''' <summary>
    ''' Gets and sets the Email Address value
    ''' </summary>
    <Display(Name:="Email Address", Description:="Email address the email was sent to."),
    StringLength(255, ErrorMessage:="Email Address cannot be more than 255 characters")>
  Public Property EmailAddress() As String
      Get
        Return GetProperty(EmailAddressProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(EmailAddressProperty, Value)
      End Set
    End Property

    Public Shared EmailVerificationTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.EmailVerificationTypeID, "Primary Key ID", 0)
    ''' <summary>
    ''' Gets and sets the EmailVerificationTypeID
    ''' </summary>
    <Display(Name:="Email Verification Type", Description:="Defines the verification process")>
    Public Property EmailVerificationTypeID() As Integer
      Get
        Return GetProperty(EmailVerificationTypeIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(EmailVerificationTypeIDProperty, Value)
      End Set
    End Property

    Public Shared PrimaryKeyIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.PrimaryKeyID, "Primary Key ID", 0)
    ''' <summary>
    ''' Gets and sets the PrimaryKeyID
    ''' </summary>
    <Display(Name:="Primary Key ID", Description:="This will link back to the line item from the relevant table that the verification has been created for.")>
    Public Property PrimaryKeyID() As Integer
      Get
        Return GetProperty(PrimaryKeyIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(PrimaryKeyIDProperty, Value)
      End Set
    End Property

    Public Shared SaltProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Salt, "Salt")
    ''' <summary>
    ''' Gets and sets the Salt value
    ''' </summary>
    <Display(Name:="Salt", Description:="This is the random identifier used when sending an email verification message."),
    Required(ErrorMessage:="Salt required")>
    Public Property Salt() As String
      Get
        Return GetProperty(SaltProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SaltProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(EmailVerificationIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.EmailAddress.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Email Verification")
        Else
          Return String.Format("Blank {0}", "Email Verification")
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

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewEmailVerification() method.

    End Sub

    Public Shared Function NewEmailVerification() As EmailVerification

      Return DataPortal.CreateChild(Of EmailVerification)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetEmailVerification(dr As SafeDataReader) As EmailVerification

      Dim e As New EmailVerification()
      e.Fetch(dr)
      Return e

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(EmailVerificationIDProperty, .GetInt32(0))
          LoadProperty(EmailAddressProperty, .GetString(1))
          LoadProperty(EmailVerificationTypeIDProperty, .GetInt32(2))
          LoadProperty(PrimaryKeyIDProperty, .GetInt32(3))
          LoadProperty(SaltProperty, .GetString(4))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, EmailVerificationIDProperty)

      cm.Parameters.AddWithValue("@EmailAddress", GetProperty(EmailAddressProperty))
      cm.Parameters.AddWithValue("@EmailVerificationTypeID", Singular.Misc.ZeroNothingDBNull(EmailVerificationTypeID))
      cm.Parameters.AddWithValue("@PrimaryKeyID", Singular.Misc.ZeroNothingDBNull(PrimaryKeyID))
      cm.Parameters.AddWithValue("@Salt", GetProperty(SaltProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(EmailVerificationIDProperty, cm.Parameters("@EmailVerificationID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@EmailVerificationID", GetProperty(EmailVerificationIDProperty))
    End Sub

#End Region

  End Class

End Namespace