Public Class CSReportHierarchy
  Inherits Singular.Reporting.ReportHierarchy


  Protected Overrides Sub SetupHeirarchy()
    With MainSection("Operator Reports")

      .Report(New CSReports.UserCommentList)
    End With

  End Sub
End Class
