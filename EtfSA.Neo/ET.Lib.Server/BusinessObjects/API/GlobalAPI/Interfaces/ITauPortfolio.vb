Public Interface ITauPortfolio
  ReadOnly Property PortfolioID() As Integer
  ReadOnly Property InvestorID() As Integer?
  Property PortfolioTypeID() As Integer?
  Property PrimaryInd() As Boolean
  Property TermsAcceptedDate As DateTime?
  Property ClosedDate As DateTime?
  Property ReinvestDividends As Boolean
  ReadOnly Property CurrentTaxYearContributions As Decimal
  ReadOnly Property TotalContributions As Decimal
  ReadOnly Property ContractCreatedDate As DateTime?

End Interface
