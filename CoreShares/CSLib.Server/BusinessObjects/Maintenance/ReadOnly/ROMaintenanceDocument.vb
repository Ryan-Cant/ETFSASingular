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
  Public Class ROMaintenanceDocument
    Inherits CSReadOnlyBase(Of ROMaintenanceDocument)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared MaintenanceDocumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.MaintenanceDocumentID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property MaintenanceDocumentID() As Integer
      Get
        Return GetProperty(MaintenanceDocumentIDProperty)
      End Get
    End Property

    Public Shared DocumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.DocumentID, "Document", Nothing)
    ''' <summary>
    ''' Gets the Document value
    ''' </summary>
    <Display(Name:="Document", Description:="")>
  Public ReadOnly Property DocumentID() As Integer?
      Get
        Return GetProperty(DocumentIDProperty)
      End Get
    End Property

    Public Shared MaintenanceDocTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.MaintenanceDocTypeID, "Maintenance Doc Type", Nothing)
    ''' <summary>
    ''' Gets the Maintenance Doc Type value
    ''' </summary>
    <Display(Name:="Maintenance Doc Type", Description:="")>
  Public ReadOnly Property MaintenanceDocTypeID() As Integer?
      Get
        Return GetProperty(MaintenanceDocTypeIDProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(MaintenanceDocumentIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.DocumentID.ToString()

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

    Friend Shared Function GetROMaintenanceDocument(dr As SafeDataReader) As ROMaintenanceDocument

      Dim r As New ROMaintenanceDocument()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(MaintenanceDocumentIDProperty, .GetInt32(0))
        LoadProperty(DocumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
        LoadProperty(MaintenanceDocTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace