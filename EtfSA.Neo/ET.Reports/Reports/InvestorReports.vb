
'Imports ET.[Lib].Integration

Imports Singular.Reporting

Namespace InvestorReports

  Public Class DebitOrderMandate
    Inherits ETReportBase(Of DebitOrderMandateCriteria)
    Implements IStandAloneReport

    Public Sub New()

    End Sub
    Public Overrides ReadOnly Property ReportName As String
      Get
        Return "Debit Order Mandate On Trades"
      End Get
    End Property

    'Protected Overrides ReadOnly Property ExportFileName As String
    '  Get
    '    Return ReportName + " " + Me.ReportCriteria.InstructionNumber
    '  End Get
    'End Property

    Public Overrides Function GetDataSource() As DataSet
      Dim Dataset = New DataSet()
      'Dim TAURecurringTradeRequestList = ET.Lib..InvestorIntegration.GetTAURecurringTradeRequest(ReportCriteria.InstructionNumber)

      With Dataset
        .Tables.Add(New DataTable("DebitOrderTrades"))
        With .Tables("DebitOrderTrades")
          .NewRow()
          .Columns.Add("InvestorFullName", GetType(String))
          .Columns.Add("InvestorAddress", GetType(String))
          .Columns.Add("DebitOrderDate", GetType(Date))
          .Columns.Add("CollectionFrequency", GetType(String))
          .Columns.Add("TotalAmount", GetType(Decimal))
          .Columns.Add("InstrumentCode", GetType(String))
          .Columns.Add("Instrument", GetType(String))
          .Columns.Add("Bank Details", GetType(String))
          .Columns.Add("ContractNo", GetType(String))
          .Columns.Add("OTPTimestamp", GetType(String))
        End With
      End With

      Dim row = Dataset.Tables(0).NewRow

      row("InvestorFullName") = "Douglas Mabasa"
      row("InvestorAddress") = "327 Takalani Street, Johannesburg, Soweto, 1818"
      row("DebitOrderDate") = Now
      row("CollectionFrequency") = "Monthly"
      row("TotalAmount") = 2000
      row("InstrumentCode") = "CTOP50"
      row("Instrument") = "CTOP50"
      row("Bank Details") = "012345678, Nedbank, 198765"
      row("ContractNo") = "2023012220"
      row("OTPTimestamp") = Now

      Dataset.Tables(0).Rows.Add(row)

      Return Dataset

    End Function

    Public Function HasAccess() As Boolean Implements IStandAloneReport.HasAccess
      Return True
    End Function

    Public Overrides ReadOnly Property CrystalReportType As Type
      Get
        Return GetType(rptDebitOrderMandateOnTrades)
      End Get
    End Property
  End Class

End Namespace
