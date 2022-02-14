' Generated 10 May 2016 13:50 - Singular Systems Object Generator Version 2.1.676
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
  Public Class ROMaintenanceDocType
    Inherits ETReadOnlyBase(Of ROMaintenanceDocType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared MaintenanceDocTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.MaintenanceDocTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property MaintenanceDocTypeID() As Integer
      Get
        Return GetProperty(MaintenanceDocTypeIDProperty)
      End Get
    End Property

    Public Shared MaintenanceDocTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.MaintenanceDocType, "Maintenance Doc Type", "")
    ''' <summary>
    ''' Gets the Maintenance Doc Type value
    ''' </summary>
    <Display(Name:="Maintenance Doc Type", Description:="")>
    Public ReadOnly Property MaintenanceDocType() As String
      Get
        Return GetProperty(MaintenanceDocTypeProperty)
      End Get
    End Property

    Public Shared PublicIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.PublicInd, "Public")
    ''' <summary>
    ''' Gets the Maintenance Doc Type value
    ''' </summary>
    <Display(Name:="Public", Description:="Indicates whether this document is visible without being logged in")>
    Public ReadOnly Property PublicInd() As Boolean
      Get
        Return GetProperty(PublicIndProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(MaintenanceDocTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.MaintenanceDocType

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

    Friend Shared Function GetROMaintenanceDocType(dr As SafeDataReader) As ROMaintenanceDocType

      Dim r As New ROMaintenanceDocType()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(MaintenanceDocTypeIDProperty, .GetInt32(0))
        LoadProperty(MaintenanceDocTypeProperty, .GetString(1))
        LoadProperty(PublicIndProperty, .GetBoolean(2))
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace