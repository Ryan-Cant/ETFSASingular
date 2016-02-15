Imports Singular.Reporting
Imports System.ComponentModel.DataAnnotations

Public Class ReportCriteria
  Inherits DefaultCriteria

  <ComponentModel.DataAnnotations.Display(Name:="Start Date"), ComponentModel.DataAnnotations.Required(ErrorMessage:="Start Date Required"),
     Singular.DataAnnotations.DateField(AlwaysShow:=True, MaxDateProperty:="EndDate", FormatString:="dd MMM yyyy")>
  Public Property StartDate As Date = Singular.Dates.DateMonthStart(Now.Date)

  <ComponentModel.DataAnnotations.Display(Name:="End Date"), ComponentModel.DataAnnotations.Required(ErrorMessage:="End Date Required"),
  Singular.DataAnnotations.DateField(AlwaysShow:=True, MinDateProperty:="StartDate", FormatString:="dd MMM yyyy")>
  Public Property EndDate As Date = Singular.Dates.DateMonthEnd(Now.Date)

End Class

Public Class UserCommentList
  Inherits ReportBase(Of ReportCriteria)

  Public Overrides ReadOnly Property ReportName As String
    Get
      Return "User Comment Report"
    End Get
  End Property



  Protected Overrides Sub SetupCommandProc(cmd As Singular.CommandProc)
    cmd.CommandText = "RptProcs.rptUserCommentList"
    'cmd.Parameters("@StartDate").Value = ReportCriteria.EndDate
    'cmd.Parameters("@EndDate").Value = ReportCriteria.EndDate
  End Sub
End Class

