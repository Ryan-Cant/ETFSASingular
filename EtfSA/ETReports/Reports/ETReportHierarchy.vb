Public Class ETReportHierarchy
  Inherits Singular.Reporting.ReportHierarchy


  Protected Overrides Sub SetupHeirarchy()
    With MainSection("Operator Reports")
      .Report(New UserCommentList)
    End With

    With MainSection("Investor Reports")
      .Report(New InvestorsReport)
      .Report(New TradesReport)
      .Report(New PortfolioReinvestDivHistoryReport)
    End With

    AddDymanicReports = True

  End Sub
End Class
