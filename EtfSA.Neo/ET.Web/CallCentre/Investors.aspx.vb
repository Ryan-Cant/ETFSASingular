Public Class InvestorEdit
  Inherits ETPageBase(Of InvestorsVM)

  Public Class InvestorsVM
    Inherits ETViewModel(Of InvestorsVM)

    <System.ComponentModel.DisplayName("ID No")>
    Public Property FindIDNo As String
    Public Property InvestorList As [Lib].Investors.InvestorList
    Public Property SelectedInvestor As [Lib].Investors.Investor

    Public Shared TabIndexProperty As Csla.PropertyInfo(Of Integer) = RegisterSProperty(Of Integer)(Function(c) c.TabIndex)
    Public Property TabIndex As Integer

    Protected Overrides Sub Setup()
      MyBase.Setup()

      ClientDataProvider.AddDataSource(Of ET.Lib.Maintenance.PortfolioTypeList)(Singular.DataAnnotations.DropDownWeb.SourceType.CommonData)

    End Sub

    <Singular.Web.WebCallable()>
    Public Shared Function FindInvestor(IDNo As String)
      Return [Lib].Investors.InvestorList.GetInvestorList(IDNo)
    End Function

    <Singular.Web.WebCallable()>
    Public Shared Function SaveInvestor(SelectedInvestor As [Lib].Investors.Investor)
      Return SelectedInvestor.TrySave(GetType([Lib].Investors.InvestorList))
    End Function

  End Class
End Class