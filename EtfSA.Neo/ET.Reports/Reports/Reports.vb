Imports Singular.Reporting

Public Class ReportCriteria
  Inherits DefaultCriteria

  <ComponentModel.DataAnnotations.Display(Name:="Start Date"), ComponentModel.DataAnnotations.Required(ErrorMessage:="Start Date Required"),
     Singular.DataAnnotations.DateField(AlwaysShow:=True, MaxDateProperty:="EndDate", FormatString:="dd MMM yyyy")>
  Public Property StartDate As Date = Singular.Dates.DateMonthStart(Now.Date)

  <ComponentModel.DataAnnotations.Display(Name:="End Date"), ComponentModel.DataAnnotations.Required(ErrorMessage:="End Date Required"),
  Singular.DataAnnotations.DateField(AlwaysShow:=True, MinDateProperty:="StartDate", FormatString:="dd MMM yyyy")>
  Public Property EndDate As Date = Singular.Dates.DateMonthEnd(Now.Date)

End Class

Public Class DebitOrderMandateCriteria
  Inherits DefaultCriteria

  Public Property ContractNo As String
  Public Property SelfLink As String
  Public Property IDNo As String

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

  End Sub
End Class

Public Class InvestorCriteria
  Inherits DefaultCriteria

  <ComponentModel.DataAnnotations.Display(Name:="Investor Status"), Singular.DataAnnotations.DropDownWeb(GetType(ET.Lib.Investors.ROInvestorStatusList),
    DisplayMember:="Status", ValueMember:="InvestorStatusID", ComboDeselectText:="(ALL)", UnselectedText:="(All)")>
  Public Property InvestorStatusID As Integer?

End Class

Public Class InvestorsReport
  Inherits ReportBase(Of InvestorCriteria)

  Public Overrides ReadOnly Property ReportName As String
    Get
      Return "Investors Report"
    End Get
  End Property

  Public Overrides ReadOnly Property GridInfo As GridInfo
    Get
      Return New GridInfo(Me)
    End Get
  End Property

  Protected Overrides Sub SetupCommandProc(cmd As Singular.CommandProc)
    cmd.CommandText = "RptProcs.rptInvestorReport"
  End Sub
End Class

Public Class TradeCriteria
  Inherits ReportCriteria

  <ComponentModel.DataAnnotations.Display(Name:="Trade Type"), Singular.DataAnnotations.DropDownWeb(GetType(ET.Lib.Trades.ROTradeTypeList),
  DisplayMember:="TradeType", ValueMember:="TradeTypeID")>
  Public Property TradeTypeID As Integer?

  <ComponentModel.DataAnnotations.Display(Name:="Instrument"), Singular.DataAnnotations.DropDownWeb(GetType(ET.Lib.Maintenance.ROInstrumentList),
    DisplayMember:="Instrument", ValueMember:="InstrumentID")>
  Public Property InstrumentID As Integer?

End Class


Public Class TradesReport
  Inherits ReportBase(Of TradeCriteria)

  Public Overrides ReadOnly Property ReportName As String
    Get
      Return "Trades Report"
    End Get
  End Property

  Public Overrides ReadOnly Property GridInfo As GridInfo
    Get
      Return New GridInfo(Me)
    End Get
  End Property

  Protected Overrides Sub SetupCommandProc(cmd As Singular.CommandProc)
    cmd.CommandText = "RptProcs.rptTradeReport"
  End Sub
End Class

Public Class PortfolioReinvestDivHistoryReport
  Inherits ReportBase(Of ReportCriteria)
  Public Overrides ReadOnly Property ReportName As String
    Get
      Return "Reinvest dividends history Report"
    End Get
  End Property

  Public Overrides ReadOnly Property GridInfo As GridInfo
    Get
      Return New GridInfo(Me)
    End Get
  End Property

  Protected Overrides Sub SetupCommandProc(cmd As Singular.CommandProc)
    cmd.CommandText = "RptProcs.rptPortfolioReinvestDivHistoryReport"
  End Sub

End Class

