Imports ET.Lib.Investors.ReadOnly

Public Class InvestorEdit
  Inherits ETPageBase(Of InvestorsVM)

  Public Class InvestorsVM
    Inherits ETViewModel(Of InvestorsVM)

    Public Property InvestorCriteria As New [Lib].Investors.InvestorList.Criteria()
    Public Property InvestorList As [Lib].Investors.InvestorList
    Public Property SelectedInvestor As [Lib].Investors.Investor

    Public Shared TabIndexProperty As Csla.PropertyInfo(Of Integer) = RegisterSProperty(Of Integer)(Function(c) c.TabIndex)
    Public Property TabIndex As Integer

    Protected Overrides Sub Setup()
      MyBase.Setup()

      ClientDataProvider.AddDataSource(Of ET.Lib.Maintenance.PortfolioTypeList)(Singular.DataAnnotations.DropDownWeb.SourceType.CommonData)
      ClientDataProvider.AddDataSource(Of ET.Lib.Maintenance.InvestorTypeList)(Singular.DataAnnotations.DropDownWeb.SourceType.CommonData)
      ClientDataProvider.AddDataSource(Of ET.Lib.CommonData.Enums.InvestorFICAStatus)(Singular.DataAnnotations.DropDownWeb.SourceType.None)
      ClientDataProvider.AddDataSource(Of ET.Lib.Maintenance.ROProvinceList)(Singular.DataAnnotations.DropDownWeb.SourceType.CommonData)
      ClientDataProvider.AddDataSource(Of ET.Lib.CommonData.Enums.InvestorStatus)(Singular.DataAnnotations.DropDownWeb.SourceType.None)
      ClientDataProvider.AddDataSource(Of ET.Api.Models.Enums.IDType)(Singular.DataAnnotations.DropDownWeb.SourceType.None)

    End Sub

    <Singular.Web.WebCallable()>
    Public Shared Function FindInvestor(IDNo As String, FirstName As String, Surname As String, CellNo As String, Email As String)
      Return [Lib].Investors.InvestorList.GetInvestorList(IDNo, FirstName, Surname, CellNo, Email)
    End Function

    <Singular.Web.WebCallable()>
    Public Shared Function SaveInvestor(SelectedInvestor As [Lib].Investors.Investor)
      Return SelectedInvestor.TrySave(GetType([Lib].Investors.InvestorList))
    End Function

    <Singular.Web.WebCallable>
    Public Shared Function FetchContributions(InvestorID As Integer, ROPortfolioList As List(Of ROPortfolio))
      Try
        For Each p As ROPortfolio In ROPortfolioList
          Dim ic As Tuple(Of Decimal, Decimal) = ET.Lib.Integration.InvestorIntegration.GetInvestorContributions(InvestorID, p.PortfolioTypeID)
          p.SetContributions(ic.Item1, ic.Item2)
        Next
        Return ROPortfolioList
      Catch ex As Exception
        Return New Singular.Web.Result(False, "Error fetching contributions")
      End Try
    End Function

  End Class
End Class