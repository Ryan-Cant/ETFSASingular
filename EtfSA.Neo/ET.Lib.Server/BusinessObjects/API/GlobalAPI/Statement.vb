Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Class Statement
    Public Shared Function GetDetailedStatement(ContractId As String, StartDate As Date, EndDate As Date) As Byte()

      Dim address As String = String.Format("/rest/contracts/contract_detailed_statement_pdf/?contract_id=urn:tau:persistent:{0}:0&start_date={1}&end_date={2}&password_protect={3}",
                                            ContractId, StartDate.ToString("yyyy-MM-dd"), EndDate.ToString("yyyy-MM-dd"), Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.APISettings).PasswordProtectInvestorDocuments)

      Dim req = GlobalAPI.GetRequest(address, HttpWebRequestType.GET, "")
      Dim ms As New IO.MemoryStream
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        resp.CopyTo(ms)
      End Using
      Return ms.ToArray()

    End Function

    Public Shared Function GetSummaryStatement(IDNo As Integer, PortfolioTypeID As Integer, StartDate As Date, EndDate As Date) As Byte()

      Dim contract_oid As String = Contract.GetContractSummary(IDNo, PortfolioTypeID).id
      Dim address As String = String.Format("/rest/contracts/contract_summary_statement_pdf/?contract_id=urn:tau:persistent:{0}:0&start_date={1}&end_date={2}", contract_oid, StartDate.ToString("yyyy-MM-dd"), EndDate.ToString("yyyy-MM-dd"))

      Dim req = GlobalAPI.GetRequest(address, HttpWebRequestType.GET, "")
      Dim ms As New IO.MemoryStream
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        resp.CopyTo(ms)
      End Using
      Return ms.ToArray()

    End Function

  End Class

End Namespace