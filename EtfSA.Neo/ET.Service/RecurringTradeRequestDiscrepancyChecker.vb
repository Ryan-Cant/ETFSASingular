Imports System.Text.RegularExpressions
Imports ET.[Lib]
Imports ET.Lib.API.GlobalAPI
Imports ET.Lib.CommonData.Enums
Imports ET.Lib.Investors
Imports ET.Lib.Maintenance
Imports ET.Lib.Maintenance.Investor.Readonly
Imports ET.Lib.Reporting
Imports ET.Lib.Trades
Imports Infragistics.Documents.Excel
Imports Singular
Imports Singular.Service

Public Class RecurringTradeRequestDiscrepancyChecker
  Inherits ScheduleProgramBase

  Private Enum RecurringTradeRequestDiscrepancyCheckerJob
    RecurringTradeRequestSync = 1
  End Enum

  Private Property InvestorsToReport As New List(Of ContractLookup)

  Public Sub New()
    MyBase.New(11, "Recurring Trade Request Discrepancy Checker")
  End Sub

  Protected Overrides Sub TimeUp()
    Dim LastRunDate As Date = JobManager.GetLastRunTime(RecurringTradeRequestDiscrepancyCheckerJob.RecurringTradeRequestSync).JobDate.Date

    Try
      WriteProgress("Checking for recurring trade request discrepancies...")

      If LastRunDate = Date.MinValue Then
        LastRunDate = New Date(1900, 1, 1)
      End If

      If Now.Date > LastRunDate Then
        CheckRecurringTradeRequestDiscrepencies()
        JobManager.MarkJobComplete(RecurringTradeRequestDiscrepancyCheckerJob.RecurringTradeRequestSync, Now)
        WriteProgress("Discrepancy check complete.")
      End If

    Catch ex As Exception
      WriteProgress("Error while checking for recurring trade requests discrepancies." & Singular.Debug.RecurseExceptionMessage(ex))
    End Try

  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("Recurring Trade Request Discrepancy Checker Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Recurring Trade Request Discrepancy Checker Started")
    Return True
  End Function

  Private Sub CheckRecurringTradeRequestDiscrepencies()
    Dim Investors = New InvestorIdNoLookup().GetInvestorList().ToDictionary(Function(c) c.IDNo)
    Dim ActiveRecurringTradeRequestList = RecurringTradeRequestList.GetRecurringTradeRequestList(Nothing, True)
    Dim ContractLookupList As New List(Of ContractLookup)
    Dim InvestorsNotFoundInTheHub As New List(Of String)

    With New CommandProc("GetProcs.getInvestorContractList")
      .ConnectionString = SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).TauDatabaseConnectionString
      .ExecuteReaderLocal(
        Sub(sdr)
          While sdr.Read
            Try
              Dim Investor = Investors(sdr.GetString(0))
              Dim PortfolioType = CommonData.Lists.PortFolioTypeList.FirstOrDefault(Function(c) c.PortfolioTypeID = sdr.GetInt32(2))

              If PortfolioType IsNot Nothing Then
                ContractLookupList.Add(New ContractLookup With {
                                     .InvestorID = Investor.InvestorID,
                                     .ContractNo = sdr.GetString(1),
                                     .PortfolioType = PortfolioType.PortfolioTypeName,
                                     .Investor = Investor
                                    })
              End If
            Catch ex As KeyNotFoundException
              InvestorsNotFoundInTheHub.Add(sdr.GetString(0))
            End Try
          End While
        End Sub)
    End With

    WriteProgress(String.Format("Checking against {0} active recurring purchases", ActiveRecurringTradeRequestList.Count))

    For Each ContractLookup In ContractLookupList

      Try
        Dim ActiveRecurringTradeRequest = ActiveRecurringTradeRequestList.FirstOrDefault(Function(c) c.InvestorID = ContractLookup.InvestorID)
        Dim TAUActiveRecurringTradeRequest = Integration.InvestorIntegration.GetTAUActiveRecurringTradeRequest(ContractLookup.ContractNo)

        If ActiveRecurringTradeRequest IsNot Nothing Then
          If ActiveRecurringTradeRequest.SubmittedDateTime IsNot Nothing AndAlso TAUActiveRecurringTradeRequest Is Nothing Then
            ' does not exist at TAU
            Dim InvestorBankDetails = ROInvestorBankDetailList.GetROInvestorBankDetailList(ContractLookup.InvestorID).FirstOrDefault()
            Dim Bank = CommonData.Lists.BankList.FirstOrDefault(Function(c) c.BankID = InvestorBankDetails.BankID)

            For Each RecurringTradeRequestDetail In ActiveRecurringTradeRequest.RecurringTradeRequestDetailList
              Dim Instrument = CommonData.Lists.InstrumentList.FirstOrDefault(Function(c) c.InstrumentID = RecurringTradeRequestDetail.InstrumentID)
              Dim DebitOrderDate = New Date(ActiveRecurringTradeRequest.StartDate.Value.Date.Year,
                                            ActiveRecurringTradeRequest.StartDate.Value.Date.Month,
                                            ActiveRecurringTradeRequest.DebitOrderDay)

              With ContractLookup
                .HubDebitOrderDate = DebitOrderDate
                .HubStartDate = ActiveRecurringTradeRequest.StartDate
                .HubInvestmentAmount = RecurringTradeRequestDetail.Amount
                .HubBankName = Bank.BankName
                .HubAccountNumber = InvestorBankDetails.AccountNo
                .HubBranchCode = InvestorBankDetails.BranchCode
                .HubInstrumentCode = Instrument.InstrumentCode
                .IsThirdPartyBankDetails = InvestorBankDetails.IsThirdPartyBankDetails
              End With

              InvestorsToReport.Add(ContractLookup)
            Next

          End If
        Else
          ' does not exist at the Hub
          If TAUActiveRecurringTradeRequest IsNot Nothing Then
            Dim BankDetails = Integration.InvestorIntegration.GetTAUBankAccount(TAUActiveRecurringTradeRequest.bank_account)

            For Each RecurringTradeRequest In TAUActiveRecurringTradeRequest.elements
              Dim InstrumentName As String = RecurringTradeRequest.investable.text

              With ContractLookup
                .TAUDebitOrderDate = Date.Parse(TAUActiveRecurringTradeRequest.next_collection_date)
                .TAUInstrumentCode = New Regex("\((.*?)\)").Match(InstrumentName).Groups(1).Value
                .TAUInvestmentAmount = Decimal.Parse(TAUActiveRecurringTradeRequest.number)
                .TAUBankName = BankDetails.BankName
                .TAUBankAccountNumber = BankDetails.AccountNumber
                .TAUBranchCode = New Regex("\((.*?)\)").Match(BankDetails.BranchCode).Groups(1).Value
                .TAUCommencementDate = Date.Parse(TAUActiveRecurringTradeRequest.start_date)
              End With
            Next

            InvestorsToReport.Add(ContractLookup)
          End If
        End If
      Catch ex As Exception
        WriteProgress($"Error running recurring trade request sync for contract: {ContractLookup.ContractNo}. Message: {ex.Message}")
      End Try

    Next

    If InvestorsNotFoundInTheHub.Count > 0 Then
      WriteProgress($"The following investors do not exist in the hub: {String.Join(",", InvestorsNotFoundInTheHub)}")
    End If

    NotifyAdminTeam()

  End Sub

  Private Sub NotifyAdminTeam()
    Dim EmailAddress As String = SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).EmailAddress

    If InvestorsToReport.Count > 0 AndAlso Not Misc.IsNullNothingOrEmpty(EmailAddress) Then

      With Emails.Email.NewEmail
        .ToEmailAddress = EmailAddress
        .EmailAttachmentList.Add(CreateAttachment())
        .Subject = "Out-Of-sync Recurring Trade Requests"
        .Body = "Good day, <br/> <br/> Please see attached the list of out-of-sync recurring trade requests."
        .TrySave(GetType(Emails.EmailList))
      End With

    End If
  End Sub

  Private Function CreateAttachment()
    Dim Workbook As New Workbook(WorkbookFormat.Excel2007)
    Dim Worksheet = Workbook.Worksheets.Add("Investor Data")

    ' set format strings
    Worksheet.Columns(3).CellFormat.FormatString = "dd MMM yyyy hh:mm"
    Worksheet.Columns(10).CellFormat.FormatString = "dd MMM yyyy hh:mm"
    Worksheet.Columns(16).CellFormat.FormatString = "dd MMM yyyy hh:mm"
    Worksheet.Columns(5).CellFormat.FormatString = "#,###,##0;(#,###,##0)"
    Worksheet.Columns(12).CellFormat.FormatString = "#,###,##0;(#,###,##0)"

    With Worksheet.Rows(0)
      .Cells(0).Value = "Contract Number"
      .Cells(1).Value = "InvestorID"
      .Cells(2).Value = "Portfolio Type"
      .Cells(3).Value = "Hub Debit Order Date"
      .Cells(4).Value = "Hub Instrument Code"
      .Cells(5).Value = "Hub Investment Amount"
      .Cells(6).Value = "Hub Bank Name"
      .Cells(7).Value = "Hub Account Number"
      .Cells(8).Value = "Hub Branch Code"
      .Cells(9).Value = "Is Third Party Bank Details?"
      .Cells(10).Value = "Hub Start Date"
      .Cells(11).Value = "TAU Debit Order Date"
      .Cells(12).Value = "TAU Instrument Code"
      .Cells(13).Value = "TAU Investment Amount"
      .Cells(14).Value = "TAU Bank Name"
      .Cells(15).Value = "TAU Bank Account Number"
      .Cells(16).Value = "TAU Branch Code"
      .Cells(17).Value = "TAU Commencement Date"
      .CellFormat.Font.Bold = ExcelDefaultableBoolean.True
    End With

    Dim RowIndex As Integer = 1

    For Each ir In InvestorsToReport

      With Worksheet.Rows(RowIndex)
        .Cells(0).Value = ir.ContractNo
        .Cells(1).Value = ir.InvestorID
        .Cells(2).Value = ir.PortfolioType
        .Cells(3).Value = ir.HubDebitOrderDate
        .Cells(4).Value = ir.HubInstrumentCode
        .Cells(5).Value = ir.HubInvestmentAmount
        .Cells(6).Value = ir.HubBankName
        .Cells(7).Value = ir.HubAccountNumber
        .Cells(8).Value = ir.HubBranchCode
        .Cells(9).Value = ir.IsThirdPartyBankDetails
        .Cells(10).Value = ir.HubStartDate
        .Cells(11).Value = ir.TAUDebitOrderDate
        .Cells(12).Value = ir.TAUInstrumentCode
        .Cells(13).Value = ir.TAUInvestmentAmount
        .Cells(14).Value = ir.TAUBankName
        .Cells(15).Value = ir.TAUBankAccountNumber
        .Cells(16).Value = ir.TAUBranchCode
        .Cells(17).Value = ir.TAUCommencementDate
      End With

      RowIndex += 1
    Next

    Using ms As New IO.MemoryStream()
      Workbook.Save(ms)

      Dim Document = New Documents.Document($"Out-of-sync Recurring Trade Requests{Now.ToString("yyyyMMdd_HHmm")}.xlsx", ms.ToArray)

      Return Emails.EmailAttachment.NewEmailAttachment(Document.DocumentName, Document.Document)
    End Using
  End Function

End Class
