' Generated 05 Jan 2022 11:08 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors.ReadOnly

  <Serializable()>
  Public Class ROPortfolioList
    Inherits ETReadOnlyListBase(Of ROPortfolioList, ROPortfolio)

#Region " Business Methods "

    Public Function GetItem(PortfolioID As Integer) As ROPortfolio

      For Each child As ROPortfolio In Me
        If child.PortfolioID = PortfolioID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Portfolios"

    End Function

#End Region

#Region " Data Access "

    <Serializable()>
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public InvestorID As Integer? = Nothing

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewROPortfolioList() As ROPortfolioList

      Return New ROPortfolioList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetROPortfolioList(Optional InvestorID As Integer = Nothing) As ROPortfolioList

      Return DataPortal.Fetch(Of ROPortfolioList)(New Criteria() With {.InvestorID = InvestorID})

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(ROPortfolio.GetROPortfolio(sdr))
      End While
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getROPortfolioList"
            cm.Parameters.AddWithValue("@InvestorID", Singular.Misc.ZeroDBNull(crit.InvestorID))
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