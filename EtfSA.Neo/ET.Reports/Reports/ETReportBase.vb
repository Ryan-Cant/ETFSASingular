Imports Singular

Public MustInherit Class ETReportBase(Of RC As Reporting.ReportCriteria)
  Inherits Reporting.ReportBase(Of RC)

  Public Overrides ReadOnly Property ReportName As String

  Protected Overrides Sub ModifyDataSet(DataSet As DataSet)

  End Sub

End Class
