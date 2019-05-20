' Generated 17 May 2016 12:26 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
#If SILVERLIGHT = False Then
Imports MySql.Data.MySqlClient
#End If

Namespace Investors

  <Serializable()>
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

    <Serializable()>
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Property IDNo As String = ""
      Public Property PortfolioTypeID As Integer

      Public Sub New()

      End Sub

    End Class

    Public Shared Function NewROTransactionSummaryList() As ROTransactionSummaryList

      Return New ROTransactionSummaryList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetROTransactionSummaryList(IDNo As String, PortfolioTypeID As Integer) As ROTransactionSummaryList

      Return DataPortal.Fetch(Of ROTransactionSummaryList)(New Criteria() With {.IDNo = IDNo, .PortfolioTypeID = PortfolioTypeID})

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
      Dim taxFree As Boolean = False
      Using cn As New MySqlConnection(Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).MySQLReplicationDatabaseConnectionString)
        cn.Open()
        Try
          Using cm As MySqlCommand = cn.CreateCommand
            'cm.CommandType = CommandType.Text
            'cm.CommandText = MySqlEmbeddedResource.DefaultMySqlEmbeddedResource.GetString("ROTransactionSummaryList_Select.mysql")
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetROTransactionSummaryList"
            cm.Parameters.AddWithValue("IDNo", crit.IDNo)

            Select Case crit.PortfolioTypeID
              Case CommonData.Enums.PortfolioTypeID.Normal
                cm.Parameters.AddWithValue("product", Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.APISettings).NormalInvestmentPlanName)
              Case CommonData.Enums.PortfolioTypeID.TaxFree
                taxFree = True
                cm.Parameters.AddWithValue("product", Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.APISettings).TaxFreeSavingsPlanName)
              Case CommonData.Enums.PortfolioTypeID.RetirementAnnuity
                cm.Parameters.AddWithValue("product", Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.APISettings).RetirementAnnuityPlanName)
            End Select

            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr, taxFree)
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