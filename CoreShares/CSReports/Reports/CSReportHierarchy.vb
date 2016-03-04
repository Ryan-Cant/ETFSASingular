Public Class CSReportHierarchy
  Inherits Singular.Reporting.ReportHierarchy


  Protected Overrides Sub SetupHeirarchy()
    With MainSection("Operator Reports")

      .Report(New CSReports.UserCommentList)
    End With

    With MainSection("Investor Reports")
      .Report(New CSReports.InvestorsReport)
      .Report(New CSReports.TradesReport)
    End With

  End Sub
End Class
