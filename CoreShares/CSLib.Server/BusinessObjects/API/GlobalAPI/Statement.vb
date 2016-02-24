Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Class Statement

    Shared Function GetDetailedStatement(IDNo As String, TaxFreeInd As Boolean, StartDate As Date, EndDate As Date)

      Dim contract_oid As String = Contract.GetContract(IDNo, TaxFreeInd).id
      Dim address As String = String.Format("/rest/contracts/contract_detailed_statement_pdf/?contract_id=urn:tau:persistent:{0}:0&start_date={1}&end_date={2}", contract_oid, StartDate.ToString("yyyy-MM-dd"), EndDate.ToString("yyyy-MM-dd"))

      Dim req = GlobalAPI.GetRequest(address, HttpWebRequestType.GET, "")
      Dim result As String = ""
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        Dim x As New IO.FileStream("contract_detailed_statement_pdf.pdf", IO.FileMode.Create)
        resp.CopyTo(x)
        x.Close()
      End Using

    End Function

    Shared Function GetSummaryStatement(IDNo As String, TaxFreeInd As Boolean, StartDate As Date, EndDate As Date)

      Dim contract_oid As String = Contract.GetContract(IDNo, TaxFreeInd).id
      Dim address As String = String.Format("/rest/contracts/contract_summary_statement_pdf/?contract_id=urn:tau:persistent:{0}:0&start_date={1}&end_date={2}", contract_oid, StartDate.ToString("yyyy-MM-dd"), EndDate.ToString("yyyy-MM-dd"))

      Dim req = GlobalAPI.GetRequest(address, HttpWebRequestType.GET, "")
      Dim result As String = ""
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        Dim x As New IO.FileStream("contract_summary_statement_pdf.pdf", IO.FileMode.Create)
        resp.CopyTo(x)
        x.Close()
      End Using

    End Function

  End Class

End Namespace