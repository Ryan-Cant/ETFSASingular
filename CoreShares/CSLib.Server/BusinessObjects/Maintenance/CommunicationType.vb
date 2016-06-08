' Generated 14 Apr 2016 18:38 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()> _
  Public Class CommunicationType
    Inherits CSBusinessBase(Of CommunicationType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared CommunicationTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.CommunicationTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property CommunicationTypeID() As Integer
      Get
        Return GetProperty(CommunicationTypeIDProperty)
      End Get
    End Property

    Public Shared CommunicationTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CommunicationType, "Communication Type", "")
    ''' <summary>
    ''' Gets and sets the Communication Type value
    ''' </summary>
    <Display(Name:="Communication Type", Description:="Description of the type of communication"),
    StringLength(50, ErrorMessage:="Communication Type cannot be more than 50 characters")>
  Public Property CommunicationType() As String
      Get
        Return GetProperty(CommunicationTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CommunicationTypeProperty, Value)
      End Set
    End Property

    Public Shared EmailTemplateProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailTemplate, "Email Template", "")
    ''' <summary>
    ''' Gets and sets the Email Template value
    ''' </summary>
    <Display(Name:="Email Template", Description:="Template Email body text for this type of communication"), Singular.DataAnnotations.TextField(True, True, 3)>
    Public Property EmailTemplate() As String
      Get
        Return GetProperty(EmailTemplateProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(EmailTemplateProperty, Value)
      End Set
    End Property

    Public Shared SMSTemplateProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.SMSTemplate, "SMS Template", "")
    ''' <summary>
    ''' Gets and sets the SMS Template value
    ''' </summary>
    <Display(Name:="SMS Template", Description:="Template SMS text for this type of communication"), Singular.DataAnnotations.TextField(True, True, 3)>
    Public Property SMSTemplate() As String
      Get
        Return GetProperty(SMSTemplateProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SMSTemplateProperty, Value)
      End Set
    End Property

#End Region

#Region " Child Lists "

    Public Shared ROAllowedCommunicationPreferenceTypeListProperty As PropertyInfo(Of ROAllowedCommunicationPreferenceTypeList) = RegisterProperty(Of ROAllowedCommunicationPreferenceTypeList)(Function(c) c.ROAllowedCommunicationPreferenceTypeList, "RO Allowed Communication Preference Type List")

    <Display(AutoGenerateField:=False)> _
    Public ReadOnly Property ROAllowedCommunicationPreferenceTypeList() As ROAllowedCommunicationPreferenceTypeList
      Get
        If GetProperty(ROAllowedCommunicationPreferenceTypeListProperty) Is Nothing Then
          LoadProperty(ROAllowedCommunicationPreferenceTypeListProperty, Maintenance.ROAllowedCommunicationPreferenceTypeList.NewROAllowedCommunicationPreferenceTypeList())
        End If
        Return GetProperty(ROAllowedCommunicationPreferenceTypeListProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Public Function GetMessageFromTemplate(ByVal Preference As CommonData.Enums.CommunicationPreferenceType, ByVal PlaceHolders As String(), ByVal Values As String())

      Dim MessageText As String
      Select Case Preference
        Case CommonData.Enums.CommunicationPreferenceType.Email
          MessageText = EmailTemplate
        Case CommonData.Enums.CommunicationPreferenceType.SMS
          MessageText = SMSTemplate
        Case Else
          Throw New Exception("Error generating correspondence message: must specify email or sms for template")
      End Select

      If MessageText.Trim(" ") = "" Then
        Throw New Exception("Error generating correspondence message: " & Preference.ToString & " template not setup")
      End If

      If PlaceHolders IsNot Nothing AndAlso PlaceHolders.Count > 0 Then

        If Values Is Nothing OrElse PlaceHolders.Count > Values.Count Then
          Throw New Exception("Error generating correspondence message: insufficient values")
        End If

        For i As Integer = 0 To PlaceHolders.Count - 1
          MessageText = MessageText.Replace("<" & PlaceHolders(i) & ">", Values(i))
        Next

      End If

      Return MessageText

    End Function

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(CommunicationTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.CommunicationType.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Communication Type")
        Else
          Return String.Format("Blank {0}", "Communication Type")
        End If
      Else
        Return Me.CommunicationType
      End If

    End Function

    Protected Overrides ReadOnly Property TableReferencesToIgnore() As String()
      Get
        Return New String() {"AllowedCommunicationPreferenceTypes"}
      End Get
    End Property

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
      'Set any variables here, not in the constructor or NewCommunicationType() method.

    End Sub

    Public Shared Function NewCommunicationType() As CommunicationType

      Return DataPortal.CreateChild(Of CommunicationType)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetCommunicationType(dr As SafeDataReader) As CommunicationType

      Dim c As New CommunicationType()
      c.Fetch(dr)
      Return c

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(CommunicationTypeIDProperty, .GetInt32(0))
          LoadProperty(CommunicationTypeProperty, .GetString(1))
          LoadProperty(EmailTemplateProperty, .GetString(2))
          LoadProperty(SMSTemplateProperty, .GetString(3))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, CommunicationTypeIDProperty)

      cm.Parameters.AddWithValue("@CommunicationType", GetProperty(CommunicationTypeProperty))
      cm.Parameters.AddWithValue("@EmailTemplate", GetProperty(EmailTemplateProperty))
      cm.Parameters.AddWithValue("@SMSTemplate", GetProperty(SMSTemplateProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(CommunicationTypeIDProperty, cm.Parameters("@CommunicationTypeID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()


    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@CommunicationTypeID", GetProperty(CommunicationTypeIDProperty))
    End Sub

#End Region

  End Class

End Namespace