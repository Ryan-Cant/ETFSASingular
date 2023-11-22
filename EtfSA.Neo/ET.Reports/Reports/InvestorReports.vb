
'Imports ET.[Lib].Integration

Imports ET.[Lib].Security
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

    Protected Overrides ReadOnly Property ExportFileName As String
      Get
        Return "DebitOrderMandate_" + ReportCriteria.ContractNo + "_" + Now 'Me.ReportCriteria.InstructionNumber
      End Get
    End Property

    Public Overrides Function GetDataSource() As DataSet
      Dim Dataset = New DataSet()
      Dim Identity = ETWebSecurity.CurrentIdentity()
      Dim TAURecurringTradeRequest = Nothing
      Identity.InstructionsMapping.TryGetValue(ReportCriteria.ContractNo, TAURecurringTradeRequest)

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

      If TAURecurringTradeRequest IsNot Nothing Then

        Dim row = Dataset.Tables(0).NewRow

        row("InvestorFullName") = TAURecurringTradeRequest.InvestorFullName
        row("InvestorAddress") = TAURecurringTradeRequest.InvestorAddress
        row("DebitOrderDate") = TAURecurringTradeRequest.DebitOrderDate
        row("CollectionFrequency") = TAURecurringTradeRequest.CollectionFrequency
        row("TotalAmount") = TAURecurringTradeRequest.TotalAmount
        row("InstrumentCode") = TAURecurringTradeRequest.InstrumentCode
        row("Instrument") = TAURecurringTradeRequest.Instrument
        row("Bank Details") = TAURecurringTradeRequest.BankDetails
        row("ContractNo") = TAURecurringTradeRequest.ContractNo
        row("OTPTimestamp") = TAURecurringTradeRequest.OTPTimestamp

        Dataset.Tables(0).Rows.Add(row)
      End If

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
