' Generated 17 May 2016 12:26 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()>
  Public Class ROPortfolioDistributionList
    Inherits SingularReadOnlyListBase(Of ROPortfolioDistributionList, ROPortfolioDistribution)

#Region " Business Methods "

    Public Function GetNetAmount() As Decimal

      Return Me.Sum(Function(f) f.reinvested_value)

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

    Public Shared Function NewROPortfolioDistributionList() As ROPortfolioDistributionList

      Return New ROPortfolioDistributionList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetROPortfolioDistributionList(IDNo As String, PortfolioTypeID As Integer) As ROPortfolioDistributionList

      Return DataPortal.Fetch(Of ROPortfolioDistributionList)(New Criteria() With {.IDNo = IDNo, .PortfolioTypeID = PortfolioTypeID})

    End Function

    Private Sub Fetch(sdr As SafeDataReader, TaxFree As Boolean)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROPortfolioDistribution.GetROPortfolioDistribution(sdr, TaxFree))
      End While
      Me.IsReadOnly = True
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Dim taxFree As Boolean = False
      Using cn As New SqlConnection(Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.GeneralSettings).TauDatabaseConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            'cm.CommandType = CommandType.Text
            'cm.CommandText = MySqlEmbeddedResource.DefaultMySqlEmbeddedResource.GetString("ROPortfolioDistributionList_Select.mysql")
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.GetROPortfolioDistributionList"
            cm.Parameters.AddWithValue("@IDNo", crit.IDNo)
            Select Case crit.PortfolioTypeID
              Case CommonData.Enums.PortfolioTypeID.Normal
                cm.Parameters.AddWithValue("@product", Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.APISettings).NormalInvestmentPlanName)
              Case CommonData.Enums.PortfolioTypeID.TaxFree
                taxFree = True
                cm.Parameters.AddWithValue("@product", Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.APISettings).TaxFreeSavingsPlanName)
              Case CommonData.Enums.PortfolioTypeID.RetirementAnnuity
                cm.Parameters.AddWithValue("@product", Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.APISettings).RetirementAnnuityPlanName)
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