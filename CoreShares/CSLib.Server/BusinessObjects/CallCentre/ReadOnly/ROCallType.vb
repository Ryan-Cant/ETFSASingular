' Generated 12 Feb 2016 14:02 - Singular Systems Object Generator Version 2.1.676
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace CallCentre

  <Serializable()> _
  Public Class ROCallType
    Inherits CSReadOnlyBase(Of ROCallType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared CallTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.CallTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property CallTypeID() As Integer
      Get
        Return GetProperty(CallTypeIDProperty)
      End Get
    End Property

    Public Shared CallTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CallType, "Call Type", "")
    ''' <summary>
    ''' Gets the Call Type value
    ''' </summary>
    <Display(Name:="Call Type", Description:="Call Type that the user has answered")>
    Public ReadOnly Property CallType() As String
      Get
        Return GetProperty(CallTypeProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(CallTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.CallType

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Friend Shared Function GetROCallType(dr As SafeDataReader) As ROCallType

      Dim r As New ROCallType()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(CallTypeIDProperty, .GetInt32(0))
        LoadProperty(CallTypeProperty, .GetString(1))
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace