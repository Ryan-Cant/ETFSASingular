' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class Investor
    Inherits CSBusinessBase(Of Investor)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property InvestorID() As Integer
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

    Public Shared FirstNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", "")
    ''' <summary>
    ''' Gets and sets the First Name value
    ''' </summary>
    <Display(Name:="First Name", Description:=""),
    StringLength(200, ErrorMessage:="First Name cannot be more than 200 characters")>
  Public Property FirstName() As String
      Get
        Return GetProperty(FirstNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(FirstNameProperty, Value)
      End Set
    End Property

    Public Shared SecondNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.SecondName, "Second Name", "")
    ''' <summary>
    ''' Gets and sets the Second Name value
    ''' </summary>
    <Display(Name:="Second Name", Description:=""),
    StringLength(200, ErrorMessage:="Second Name cannot be more than 200 characters")>
  Public Property SecondName() As String
      Get
        Return GetProperty(SecondNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SecondNameProperty, Value)
      End Set
    End Property

    Public Shared SurnameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Surname, "Surname", "")
    ''' <summary>
    ''' Gets and sets the Surname value
    ''' </summary>
    <Display(Name:="Surname", Description:=""),
    StringLength(200, ErrorMessage:="Surname cannot be more than 200 characters")>
  Public Property Surname() As String
      Get
        Return GetProperty(SurnameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SurnameProperty, Value)
      End Set
    End Property

    Public Shared IDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID No", "")
    ''' <summary>
    ''' Gets and sets the ID No value
    ''' </summary>
    <Display(Name:="ID No", Description:=""),
    Required(ErrorMessage:="ID No required"),
    StringLength(13, ErrorMessage:="ID No cannot be more than 13 characters")>
  Public Property IDNo() As String
      Get
        Return GetProperty(IDNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(IDNoProperty, Value)
      End Set
    End Property

    Public Shared EmailAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "Email Address", "")
    ''' <summary>
    ''' Gets and sets the Email Address value
    ''' </summary>
    <Display(Name:="Email Address", Description:="The email address for this particular user"),
    Required(ErrorMessage:="Email Address required"),
    StringLength(255, ErrorMessage:="Email Address cannot be more than 255 characters")>
  Public Property EmailAddress() As String
      Get
        Return GetProperty(EmailAddressProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(EmailAddressProperty, Value)
      End Set
    End Property

    Public Shared CellNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CellNo, "Cell No", "")
    ''' <summary>
    ''' Gets and sets the Cell No value
    ''' </summary>
    <Display(Name:="Cell No", Description:=""),
    StringLength(20, ErrorMessage:="Cell No cannot be more than 20 characters")>
  Public Property CellNo() As String
      Get
        Return GetProperty(CellNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CellNoProperty, Value)
      End Set
    End Property

    Public Shared BirthDateProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.BirthDate, "Birth Date")
    ''' <summary>
    ''' Gets and sets the Birth Date value
    ''' </summary>
    <Display(Name:="Birth Date", Description:="")>
  Public Property BirthDate As Object
      Get
        If GetProperty(BirthDateProperty).IsEmpty Then
          Return Nothing
        Else
          Return GetProperty(BirthDateProperty).Date
        End If
      End Get
      Set(ByVal Value As Object)
        If Not Singular.Misc.SmartDateEqualsValue(GetProperty(BirthDateProperty), Value) Then
          If IsDBNull(Value) Then
            SetProperty(BirthDateProperty, Nothing)
          Else
            SetProperty(BirthDateProperty, Value)
          End If
        End If
      End Set
    End Property

    Public Shared UserIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.UserID, "User", 0)
    ''' <summary>
    ''' Gets and sets the User value
    ''' </summary>
    <Display(Name:="User", Description:=""),
    Required(ErrorMessage:="User required")>
  Public Property UserID() As Integer?
      Get
        Return GetProperty(UserIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(UserIDProperty, Value)
      End Set
    End Property

    Public Shared InvestorTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorTypeID, "Investor Type", 0)
    ''' <summary>
    ''' Gets and sets the Investor Type value
    ''' </summary>
    <Display(Name:="Investor Type", Description:=""),
    Required(ErrorMessage:="Investor Type required")>
  Public Property InvestorTypeID() As Integer?
      Get
        Return GetProperty(InvestorTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InvestorTypeIDProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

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
      'Set any variables here, not in the constructor or NewInvestor() method.

    End Sub

    Public Shared Function NewInvestor() As Investor

      Return DataPortal.CreateChild(Of Investor)()

    End Function

    Public Sub New()

      MarkAsChild()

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
          LoadProperty(FirstNameProperty, .GetString(2))
          LoadProperty(SecondNameProperty, .GetString(3))
          LoadProperty(SurnameProperty, .GetString(4))
          LoadProperty(IDNoProperty, .GetString(5))
          LoadProperty(EmailAddressProperty, .GetString(6))
          LoadProperty(CellNoProperty, .GetString(7))
          LoadProperty(BirthDateProperty, .GetValue(8))
          LoadProperty(UserIDProperty, Singular.Misc.ZeroNothing(.GetInt32(9)))
          LoadProperty(InvestorTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(10)))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InvestorIDProperty)

      cm.Parameters.AddWithValue("@RecordUID", GetProperty(GuidProperty))
      cm.Parameters.AddWithValue("@FirstName", GetProperty(FirstNameProperty))
      cm.Parameters.AddWithValue("@SecondName", GetProperty(SecondNameProperty))
      cm.Parameters.AddWithValue("@Surname", GetProperty(SurnameProperty))
      cm.Parameters.AddWithValue("@IDNo", GetProperty(IDNoProperty))
      cm.Parameters.AddWithValue("@EmailAddress", GetProperty(EmailAddressProperty))
      cm.Parameters.AddWithValue("@CellNo", GetProperty(CellNoProperty))
      cm.Parameters.AddWithValue("@BirthDate", Singular.Misc.NothingDBNull(BirthDate))
      cm.Parameters.AddWithValue("@UserID", CSLib.Security.CSWebSecurity.CurrentIdentity.UserID)
      cm.Parameters.AddWithValue("@InvestorTypeID", GetProperty(InvestorTypeIDProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InvestorIDProperty, cm.Parameters("@InvestorID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InvestorID", GetProperty(InvestorIDProperty))
    End Sub

#End Region

  End Class

End Namespace