' Generated 17 May 2016 12:26 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports MySql.Data.MySqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class ROTransactionSummaryList
    Inherits SingularReadOnlyListBase(Of ROTransactionSummaryList, ROTransactionSummary)

#Region " Business Methods "

    Public Function GetNetAmount() As Decimal

      If Me.Count = 0 Then
        Return 0
      Else
        Return Me.Sum(Function(f) f.total_amount)
      End If

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Property IDNo As String = ""
      Public Property TaxFree As Boolean = False

      Public Sub New()

      End Sub

    End Class

    Public Shared Function NewROTransactionSummaryList() As ROTransactionSummaryList

      Return New ROTransactionSummaryList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetROTransactionSummaryList(IDNo As String, TaxFree As Boolean) As ROTransactionSummaryList

      Return DataPortal.Fetch(Of ROTransactionSummaryList)(New Criteria() With {.IDNo = IDNo, .TaxFree = TaxFree})

    End Function

    Private Sub Fetch(sdr As SafeDataReader, TaxFree As Boolean)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROTransactionSummary.GetROTransactionSummary(sdr, TaxFree))
      End While
      Me.IsReadOnly = True
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New MySqlConnection(Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).MySQLReplicationDatabaseConnectionString)
        cn.Open()
        Try
          Using cm As MySqlCommand = cn.CreateCommand
            'cm.CommandType = CommandType.Text
            'cm.CommandText = MySqlEmbeddedResource.DefaultMySqlEmbeddedResource.GetString("ROTransactionSummaryList_Select.mysql")
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetROTransactionReportList"
            cm.Parameters.AddWithValue("IDNo", crit.IDNo)
            If crit.TaxFree Then
              cm.Parameters.AddWithValue("product", Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.APISettings).TaxFreeSavingsPlanName)
            Else
              cm.Parameters.AddWithValue("product", Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.APISettings).NormalInvestmentPlanName)
            End If
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr, crit.TaxFree)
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