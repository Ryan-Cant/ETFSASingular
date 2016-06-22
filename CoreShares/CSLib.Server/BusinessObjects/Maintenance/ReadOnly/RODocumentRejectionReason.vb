' Generated 17 Jun 2016 10:46 - Singular Systems Object Generator Version 2.1.676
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
  Public Class RODocumentRejectionReason
    Inherits CSReadOnlyBase(Of RODocumentRejectionReason)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared DocumentRejectionReasonIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.DocumentRejectionReasonID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property DocumentRejectionReasonID() As Integer
      Get
        Return GetProperty(DocumentRejectionReasonIDProperty)
      End Get
    End Property

    Public Shared DocumentRejectionReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentRejectionReason, "Document Rejection Reason", "")
    ''' <summary>
    ''' Gets the Document Rejection Reason value
    ''' </summary>
    <Display(Name:="Document Rejection Reason", Description:="")>
  Public ReadOnly Property DocumentRejectionReason() As String
      Get
        Return GetProperty(DocumentRejectionReasonProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(DocumentRejectionReasonIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.DocumentRejectionReason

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

    Friend Shared Function GetRODocumentRejectionReason(dr As SafeDataReader) As RODocumentRejectionReason

      Dim r As New RODocumentRejectionReason()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(DocumentRejectionReasonIDProperty, .GetInt32(0))
        LoadProperty(DocumentRejectionReasonProperty, .GetString(1))
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace