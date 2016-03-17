' Generated 17 Dec 2015 12:21 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class PortfolioList
    Inherits CSBusinessListBase(Of PortfolioList, Portfolio)

#Region " Business Methods "

    Public Function GetItem(PortfolioID As Integer) As Portfolio

      For Each child As Portfolio In Me
        If child.PortfolioID = PortfolioID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItem(guid As Guid) As Portfolio

      For Each child As Portfolio In Me
        If child.Guid = guid Then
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

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public GUID As Guid
      Public InvestorID As Object = Nothing
      Public PortfolioID As Object = Nothing

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewPortfolioList() As PortfolioList

      Return New PortfolioList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetPortfolioList() As PortfolioList

      Return DataPortal.Fetch(Of PortfolioList)(New Criteria())

    End Function

    Public Shared Function GetPortfolioList(ByVal InvestorID As Integer, Optional PortfolioID As Integer = Nothing) As PortfolioList

      Return DataPortal.Fetch(Of PortfolioList)(New Criteria() With {.InvestorID = InvestorID, .PortfolioID = PortfolioID})

    End Function

    Public Shared Function GetPortfolioList(ByVal guid As Guid) As PortfolioList

      Return DataPortal.Fetch(Of PortfolioList)(New Criteria() With {.GUID = guid})

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(Portfolio.GetPortfolio(sdr))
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
            cm.CommandText = "GetProcs.getPortfolioList"

              If Singular.Misc.IsNullNothing(crit.InvestorID, True) Then
                cm.Parameters.AddWithValue("@InvestorID", CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
              Else
                cm.Parameters.AddWithValue("@InvestorID", crit.InvestorID)
              End If
            If Not crit.GUID = Guid.Empty Then cm.Parameters.AddWithValue("@RecordUID", Singular.Misc.NothingDBNull(crit.GUID))
            cm.Parameters.AddWithValue("@PortfolioID", Singular.Misc.ZeroNothingDBNull(crit.PortfolioID))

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