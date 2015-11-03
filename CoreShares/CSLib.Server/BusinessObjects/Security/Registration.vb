' Generated 03 Nov 2015 11:10 - Singular Systems Object Generator Version 2.2.677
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
    Public Class Registration
        Inherits CSBusinessBase(Of Registration)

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

        Public Shared EmailAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "Email Address", "")
        ''' <summary>
        ''' Gets and sets the Email Address value
        ''' </summary>
        <Display(Name:="Email Address", Description:=""),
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

        End Sub

#End Region

#Region " Data Access & Factory Methods "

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
                    LoadProperty(FirstNameProperty, .GetString(1))
                    LoadProperty(SurnameProperty, .GetString(2))
                    LoadProperty(EmailAddressProperty, .GetString(3))
                    LoadProperty(CellNoProperty, .GetString(4))
                End With
            End Using

            MarkAsChild()
            MarkOld()
            BusinessRules.CheckRules()

        End Sub

        Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

            AddPrimaryKeyParam(cm, RegistrationIDProperty)

            cm.Parameters.AddWithValue("@FirstName", GetProperty(FirstNameProperty))
            cm.Parameters.AddWithValue("@Surname", GetProperty(SurnameProperty))
            cm.Parameters.AddWithValue("@EmailAddress", GetProperty(EmailAddressProperty))
            cm.Parameters.AddWithValue("@CellNo", GetProperty(CellNoProperty))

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
            cm.Parameters.AddWithValue("@RegistrationID", GetProperty(RegistrationIDProperty))
        End Sub

#End Region

    End Class

End Namespace