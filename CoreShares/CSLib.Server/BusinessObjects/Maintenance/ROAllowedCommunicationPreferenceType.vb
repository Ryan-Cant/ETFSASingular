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
  Public Class ROAllowedCommunicationPreferenceType
    Inherits CSReadOnlyBase(Of ROAllowedCommunicationPreferenceType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared AllowedCommunicationPreferenceTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.AllowedCommunicationPreferenceTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property AllowedCommunicationPreferenceTypeID() As Integer
      Get
        Return GetProperty(AllowedCommunicationPreferenceTypeIDProperty)
      End Get
    End Property

    Public Shared CommunicationTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.CommunicationTypeID, "Communication Type", Nothing)
    ''' <summary>
    ''' Gets the Communication Type value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
  Public ReadOnly Property CommunicationTypeID() As Integer?
      Get
        Return GetProperty(CommunicationTypeIDProperty)
      End Get
    End Property

    Public Shared CommunicationPreferenceTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.CommunicationPreferenceTypeID, "Communication Preference Type", Nothing)
    ''' <summary>
    ''' Gets the Communication Preference Type value
    ''' </summary>
    <Display(Name:="Communication Preference Type", Description:="References the Communication Preference Type that is allowed for the associated Communication Type")>
  Public ReadOnly Property CommunicationPreferenceTypeID() As Integer?
      Get
        Return GetProperty(CommunicationPreferenceTypeIDProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(AllowedCommunicationPreferenceTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.AllowedCommunicationPreferenceTypeID.ToString()

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROAllowedCommunicationPreferenceType(dr As SafeDataReader) As ROAllowedCommunicationPreferenceType

      Dim r As New ROAllowedCommunicationPreferenceType()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(AllowedCommunicationPreferenceTypeIDProperty, .GetInt32(0))
        LoadProperty(CommunicationTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
        LoadProperty(CommunicationPreferenceTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
      End With

    End Sub

#End Region

  End Class

End Namespace