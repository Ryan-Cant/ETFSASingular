Namespace Reporting

  Public Class ContractLookup

    Public Property ContractNo As String
    Public Property InvestorID As Integer
    Public Property PortfolioType As String
    Public Property HubDebitOrderDate As Date?
    Public Property HubInstrumentCode As String
    Public Property HubInvestmentAmount As Decimal?
    Public Property HubBankName As String
    Public Property HubAccountNumber As String
    Public Property HubBranchCode As String
    Public Property IsThirdPartyBankDetails As Boolean?
    Public Property HubStartDate As Date?
    Public Property TAUDebitOrderDate As Date?
    Public Property TAUInstrumentCode As String
    Public Property TAUInvestmentAmount As Decimal?
    Public Property TAUBankName As String
    Public Property TAUBankAccountNumber As String
    Public Property TAUBranchCode As String
    Public Property TAUCommencementDate As Date?
    Public Property Investor As Investors.InvestorIdNoLookup

  End Class

End Namespace