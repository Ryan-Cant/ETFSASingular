' Generated 14 Apr 2016 16:11 - Singular Systems Object Generator Version 2.2.677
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
  Public Class InvestorCommunicationPreference
    Inherits CSBusinessBase(Of InvestorCommunicationPreference)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InvestorCommunicationPreferenceIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorCommunicationPreferenceID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property InvestorCommunicationPreferenceID() As Integer
      Get
        Return GetProperty(InvestorCommunicationPreferenceIDProperty)
      End Get
    End Property

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorID, "Investor", Nothing)
    ''' <summary>
    ''' Gets and sets the Investor value
    ''' </summary>
    <Display(Name:="Investor", Description:="References the Investor in the Investor table to whom this preference applies to"),
    Required(ErrorMessage:="Investor required")>
  Public Property InvestorID() As Integer?
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InvestorIDProperty, Value)
      End Set
    End Property

    Public Shared CommunicationTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.CommunicationTypeID, "Communication Type", Nothing)
    ''' <summary>
    ''' Gets and sets the Communication Type value
    ''' </summary>
    <Display(Name:="Communication Type", Description:="References the CommunicationTypes table which indicates the type of communication that this communication preference applies to"),
    Required(ErrorMessage:="Communication Type required")>
  Public Property CommunicationTypeID() As Integer?
      Get
        Return GetProperty(CommunicationTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(CommunicationTypeIDProperty, Value)
      End Set
    End Property

    Public Shared SMSIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.SMSInd, "SMS", False)
    ''' <summary>
    ''' Gets and sets the SMS value
    ''' </summary>
    <Display(Name:="SMS", Description:="True (1) if investor prefers an SMS for this type of communication. Investor prefers an email if SMSInd is False (0)."),
    Required(ErrorMessage:="SMS required")>
  Public Property SMSInd() As Boolean
      Get
        Return GetProperty(SMSIndProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(SMSIndProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorCommunicationPreferenceIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.InvestorCommunicationPreferenceID.ToString().Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Investor Communication Preference")
        Else
          Return String.Format("Blank {0}", "Investor Communication Preference")
        End If
      Else
        Return Me.InvestorCommunicationPreferenceID.ToString()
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
      'Set any variables here, not in the constructor or NewInvestorCommunicationPreference() method.

    End Sub

    Public Shared Function NewInvestorCommunicationPreference() As InvestorCommunicationPreference

      Return DataPortal.CreateChild(Of InvestorCommunicationPreference)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetInvestorCommunicationPreference(dr As SafeDataReader) As InvestorCommunicationPreference

      Dim i As New InvestorCommunicationPreference()
      i.Fetch(dr)
      Return i

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(InvestorCommunicationPreferenceIDProperty, .GetInt32(0))
          LoadProperty(InvestorIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
          LoadProperty(CommunicationTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(SMSIndProperty, .GetBoolean(3))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InvestorCommunicationPreferenceIDProperty)

      cm.Parameters.AddWithValue("@InvestorID", GetProperty(InvestorIDProperty))
      cm.Parameters.AddWithValue("@CommunicationTypeID", GetProperty(CommunicationTypeIDProperty))
      cm.Parameters.AddWithValue("@SMSInd", GetProperty(SMSIndProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InvestorCommunicationPreferenceIDProperty, cm.Parameters("@InvestorCommunicationPreferenceID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InvestorCommunicationPreferenceID", GetProperty(InvestorCommunicationPreferenceIDProperty))
    End Sub

#End Region

  End Class

End Namespace