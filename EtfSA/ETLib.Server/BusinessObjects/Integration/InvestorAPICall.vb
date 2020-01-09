Namespace Integration

  <Serializable()>
  Public Class InvestorAPICall
    Inherits SingularBusinessBase(Of InvestorAPICall)

    Private Function SubmitPurchases(InvestorID) As String
      Dim result As String = ""

      Try

        Dim investor As Investors.Investor = Investors.Investor.GetInvestor(InvestorID)
        Dim WasAdded = False
        Dim contract As ETLib.API.GlobalAPI.Contract.Get_ContractSummary = Nothing
        Dim InvestorPortfolioList As ETLib.Investors.PortfolioList = ETLib.Investors.PortfolioList.GetPortfolioList(InvestorID)

        For Each portfolio As ETLib.Investors.Portfolio In InvestorPortfolioList
          ETLib.API.GlobalAPI.Contract.CheckContract(investor, portfolio, True, WasAdded, contract)
          Dim PortfolioType As Maintenance.PortfolioType = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
          If WasAdded Then
            result += $"Portfolio: {PortfolioType.PortfolioType} has been added for {investor.FirstName} {investor.Surname}." & vbCrLf
          Else
            result += $"Portfolio: {PortfolioType.PortfolioType} has not been added for {investor.FirstName} {investor.Surname}." & vbCrLf
          End If
        Next

      Catch ex As Exception
        Singular.Web.WebError.LogError(ex)
      End Try

      Return result

    End Function
  End Class

End Namespace

