Namespace Integration

  <Serializable()>
  Public Class InvestorAPICall
    Inherits SingularBusinessBase(Of InvestorAPICall)

    Public Shared Function CreateInvestor(Investor As ETLib.Investors.Investor, Success As Boolean) As String
      Dim result As String = ""

      Try

        Dim WasAdded = False
        Dim contract As ETLib.API.GlobalAPI.Contract.Get_ContractSummary = Nothing
        Dim InvestorPortfolioList As ETLib.Investors.PortfolioList = ETLib.Investors.PortfolioList.GetPortfolioList(Investor.InvestorID)

        For Each portfolio As ETLib.Investors.Portfolio In InvestorPortfolioList
          WasAdded = False
          ETLib.API.GlobalAPI.Contract.CheckContract(Investor, portfolio, True, WasAdded, Nothing)
          Dim PortfolioType As Maintenance.PortfolioType = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
          If WasAdded Then
            result += $"Portfolio: {PortfolioType.PortfolioType} has been added for {Investor.FirstName} {Investor.Surname}." & vbCrLf
          Else
            result += $"Portfolio: {PortfolioType.PortfolioType} has not been added for {Investor.FirstName} {Investor.Surname}." & vbCrLf
          End If
        Next

      Catch ex As Exception
        Singular.Web.WebError.LogError(ex)
      End Try

      Return result

    End Function
  End Class

End Namespace

