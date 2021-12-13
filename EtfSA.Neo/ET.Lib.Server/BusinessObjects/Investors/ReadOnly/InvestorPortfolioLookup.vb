Namespace Investors

  Public Class InvestorPortfolioLookup

    Public Property InvestorID As Integer

    Public Property IDNo As String

    Public Property PortfolioID As Integer

    Public Property PortfolioTypeID As Integer

    Public Shared Function Fetch(InvestorID As Integer, Optional PortfolioTypeID As Integer? = Nothing, Optional PortfolioID As Integer? = Nothing) As InvestorPortfolioLookup

      Return CommandProc.GetObject(Of InvestorPortfolioLookup)("GetProcs.getInvestorPortfolioLookup",
                                                                 New With {InvestorID, PortfolioTypeID, PortfolioID})

    End Function

  End Class

End Namespace