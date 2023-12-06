
'Imports ET.[Lib].Integration

Imports Singular
Imports Singular.Reporting

Namespace InvestorReports

  Public Class DebitOrderMandate
    Inherits ETReportBase(Of DebitOrderMandateCriteria)
    Implements IStandAloneReport

    Public Sub New()

    End Sub

    Public Sub New(ContractNo As String, SelfLink As String, Optional IDNo As String = "")
      Me.ReportCriteria.ContractNo = ContractNo
      Me.ReportCriteria.SelfLink = SelfLink
      Me.ReportCriteria.IDNo = IDNo
    End Sub

    Public Overrides ReadOnly Property ReportName As String
      Get
        Return "Debit Order Mandate On Trades"
      End Get
    End Property

    Protected Overrides ReadOnly Property ExportFileName As String
      Get
        Return "DebitOrderMandate_" + ReportCriteria.ContractNo + "_" + Now
      End Get
    End Property

    Public Overrides Function GetDataSource() As DataSet

      Return [Lib].Integration.InvestorIntegration.DownloadDebitOrderTradeMandate(Me.ReportCriteria.SelfLink, Me.ReportCriteria.IDNo)

    End Function

    Public Function HasAccess() As Boolean Implements IStandAloneReport.HasAccess
      Return True
    End Function

    Protected Overrides Sub SetupCommandProc(cmd As CommandProc)

    End Sub

    Public Overrides ReadOnly Property EncryptPDF As Boolean
      Get
        Return True
      End Get
    End Property

    Public Overrides ReadOnly Property DocumentPassword As String
      Get
        Return ReportCriteria.IDNo
      End Get
    End Property

    Public Overrides ReadOnly Property CrystalReportType As Type
      Get
        Return GetType(rptDebitOrderMandateOnTrades)
      End Get
    End Property
  End Class

End Namespace
