' Generated 12 Oct 2018 16:49 - Singular Systems Object Generator Version 2.2.687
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

Namespace Investors

  <Serializable()> _
  Public Class ROInvestorBankDetailDocumentList
    Inherits CSReadOnlyListBase(Of ROInvestorBankDetailDocumentList, ROInvestorBankDetailDocument)

#Region " Business Methods "

    Public Function GetItem(InvestorBankDetailDocumentID As Integer) As ROInvestorBankDetailDocument

      For Each child As ROInvestorBankDetailDocument In Me
        If child.InvestorBankDetailDocumentID = InvestorBankDetailDocumentID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Investor Bank Detail Documents"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewROInvestorBankDetailDocumentList() As ROInvestorBankDetailDocumentList

      Return New ROInvestorBankDetailDocumentList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetROInvestorBankDetailDocumentList() As ROInvestorBankDetailDocumentList

      Return DataPortal.Fetch(Of ROInvestorBankDetailDocumentList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROInvestorBankDetailDocument.GetROInvestorBankDetailDocument(sdr))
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
            cm.CommandText = "GetProcs.getROInvestorBankDetailDocumentList"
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