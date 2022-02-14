' Generated 23 Oct 2018 12:01 - Singular Systems Object Generator Version 2.2.687
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Singular
Imports Singular.Misc
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()> _
  Public Class RODocumentTypeList
    Inherits ETReadOnlyListBase(Of RODocumentTypeList, RODocumentType)

#Region " Business Methods "

    Public Function GetItem(DocumentTypeID As Integer) As RODocumentType

      For Each child As RODocumentType In Me
        If child.DocumentTypeID = DocumentTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Document Types"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public BankingDocumentInd As Boolean

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewRODocumentTypeList() As RODocumentTypeList

      Return New RODocumentTypeList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetRODocumentTypeList() As RODocumentTypeList

      Return DataPortal.Fetch(Of RODocumentTypeList)(New Criteria())

    End Function

    Public Shared Function GetRODocumentTypeBankingList() As RODocumentTypeList

      Return DataPortal.Fetch(Of RODocumentTypeList)(New Criteria() With {.BankingDocumentInd = True})

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(RODocumentType.GetRODocumentType(sdr))
      End While
      Me.IsReadOnly = True
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getRODocumentTypeList"
            cm.Parameters.AddWithValue("@BankingDocumentInd", crit.BankingDocumentInd)
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

#End Region

  End Class

End Namespace