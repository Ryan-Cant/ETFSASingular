Imports Csla
Imports ET.[Lib]
Imports ET.Lib.API
Imports ET.Lib.API.GlobalAPI.Contributions
Imports ET.Lib.API.GlobalAPI.Models.Contract
Imports ET.Lib.CommonData.Enums
Imports ET.Lib.Trades
Imports Infragistics.Documents.Excel
Imports Singular
Imports Singular.Service
Imports System
Imports System.Net.Mail
Imports System.Security.Principal

Public Class TAURecurringTradeRequestScheduledProgram
  Inherits ScheduleProgramBase

  Private Property InvestorsToReport As Dictionary(Of Integer, Platform) = Nothing

  Public Sub New()
    MyBase.New(7, "TAU Recurring Trade Request Schedule Program")
  End Sub

  Protected Overrides Sub TimeUp()
    CheckRecurringTradeRequestDiscrepencies()
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("TAU Recurring Trade Request Schedule Program Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("TAU Recurring Trade Request Schedule Program Started")
    Return True
  End Function

  Private Sub CheckRecurringTradeRequestDiscrepencies()
    Dim ActiveRecurringTradeRequestList = RecurringTradeRequestList.GetRecurringTradeRequestList(Nothing, False)
    Dim ContractNumberList As New List(Of ContractLookup)

    With New Singular.CommandProc("GetProcs.getInvestorContractList")
      .ExecuteReaderLocal(
      Sub(sdr)
        While sdr.Read
          Singular.Data.DataFunctions.PopulateList(Of ContractLookup)(ContractNumberList, sdr)
        End While
      End Sub)
    End With

    'WriteProgress(String.Format("Checking against {0} active recurring purchases", ActiveRecurringTradeRequestList.Count))
    ' what if contracts no longer exist
    ' if we are going to batch the checks
    '   - how many call should we make it per run?
    '   - do we still need to have this scheduler? we could add it the TAU sync program.

    For Each ContractLookup In ContractNumberList
      Dim PlatformWithIssue As Platform = Platform.Hub
      Try
        Dim ActiveRecurringTradeRequest = ActiveRecurringTradeRequestList.FirstOrDefault(Function(c) c.InvestorID = ContractLookup.InvestorID)
        Dim TAUActiveRecurringTradeRequest = Integration.InvestorIntegration.GetTAUActiveRecurringTradeRequest(ContractLookup.ContractNo)

        If ActiveRecurringTradeRequest IsNot Nothing Then
          If ActiveRecurringTradeRequest.SubmittedDateTime IsNot Nothing AndAlso TAUActiveRecurringTradeRequest Is Nothing Then
            PlatformWithIssue = Platform.TAU
            ' do we need to verify the amount?
            ' does not exist at TAU
          End If
        Else
          If TAUActiveRecurringTradeRequest IsNot Nothing Then
            PlatformWithIssue = Platform.Hub
            ' does not exist at the Hub
          End If
        End If
      Catch ex As Exception
        ' Do we continue if this fails, or stop the operation
      End Try

      InvestorsToReport.Add(ContractLookup.InvestorID, PlatformWithIssue)
    Next

  End Sub

  Private Sub NofityAdminTeam()
    Dim EmailAddress As String = SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).EmailAddress

    If Not Misc.IsNullNothingOrEmpty(InvestorsToReport) AndAlso Not Misc.IsNullNothingOrEmpty(EmailAddress) Then

      With Emails.Email.NewEmail
        .ToEmailAddress = EmailAddress
        .EmailAttachmentList.Add(CreateAttachment())
        .Subject = "Out-of-sync Recurring Trade Requests"
        .Body = "Good day," & vbCrLf & "Please see attached the list of out-of-sync recurring trade requests. "
        .TrySave(GetType(Emails.EmailList))
      End With

    End If
  End Sub

  Private Function CreateAttachment()
    Dim Workbook As New Workbook(WorkbookFormat.Excel2007)
    Dim Worksheet = Workbook.Worksheets.Add("Investor Data")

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
      .Cells(11).Value = "TAU Instrument Code"
      .Cells(12).Value = "TAU Investment Amount"
      .Cells(13).Value = "TAU Bank Details"
      .Cells(14).Value = "TAU Bank Name"
      .Cells(15).Value = "TAU Bank Account Number"
      .Cells(16).Value = "TAU Branch Code"
      .Cells(16).Value = "TAU Commencement Date"
      .CellFormat.Font.Bold = ExcelDefaultableBoolean.True
    End With

    Dim RowIndex As Integer = 1
    For Each ir In InvestorsToReport
      With Worksheet.Rows(RowIndex)
        .Cells(0).Value = ir.Key
        .Cells(0).Value = ir.Value
      End With
    Next

    Using ms As New IO.MemoryStream()
      Workbook.Save(ms)

      Return New Documents.Document($"Out-of-sync Recurring Trade Requests{Now.ToString("yyyyMMdd_HHmm")}.xlsx", ms.ToArray)
    End Using
  End Function

End Class

Class ContractLookup
  Public Property ContractNo As Integer
  Public Property InvestorID As Integer
  Public Property RecurringContributionCheckedDate As DateTime?
End Class
