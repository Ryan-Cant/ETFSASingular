Public Interface ITauInvestor
  ReadOnly Property InvestorID() As Integer
  Property FirstName() As String
  Property Surname() As String
  Property EmailAddress() As String
  Property CellNo() As String
  Property IDNo() As String
  Property Title() As String
  Property Gender() As String
  Property BirthDate As DateTime?
  Property TaxNumber() As String
  Property CountryID() As Integer?
  Property ProvinceID() As Integer?
  Property AddressLine1() As String
  Property AddressLine2() As String
  Property AddressLine3() As String
  Property City() As String
  Property Suburb() As String
  Property PostalCode() As String
  Property IDTypeID() As Integer
  Property RequiresInvestmentAdvice() As Boolean
  ReadOnly Property IsInvestmentAdviceDocumentAuthorised As Boolean
  ReadOnly Property ROPortfolioList As Investors.ReadOnly.ROPortfolioList
  ReadOnly Property InvestorForeignTaxList As Investors.InvestorForeignTaxList
  Property PassportCountryOfIssueID() As Integer?

End Interface
