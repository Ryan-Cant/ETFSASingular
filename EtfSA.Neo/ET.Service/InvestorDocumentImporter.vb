Imports System.Diagnostics.Contracts
Imports System.IO
Imports ET.[Lib].API.GlobalAPI
Imports Singular
Imports Singular.AuditTrails
Imports Singular.Documents

Public Class InvestorDocumentImporter
  Inherits Singular.Service.ScheduleProgramBase

  Private DocumentList As New DocumentList

  Public Sub New()
    MyBase.New(10, "Investor Document Importer")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("Investor Document Importer")

    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Investor Document Importer")

    Return True
  End Function

  Protected Overrides Sub TimeUp()
    Try
      DownloadFiles()
    Catch ex As Exception
      WriteProgress(String.Format("Error downloading investor documents: {0}", Singular.Debug.RecurseExceptionMessage(ex)), ProgressType.Failure)
    End Try
  End Sub

  Private Sub DownloadFiles()
    'check last run job

    Dim location = Singular.SystemSettings.General.GetSystemSetting(Of ET.Lib.SystemSettings.GeneralSettings).InvestorDocumentsLocalLocation
    Dim InvestorContractList As New List(Of Object)

    If String.IsNullOrEmpty(location) Then
      Throw New Exception("Investor documents folder not found.")
    End If

    Dim cProc As New Singular.CommandProc("GetProcs.getInvestorContractList", {}, {}, CommandProc.FetchTypes.DataSet)

    cProc.ConnectionString = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.GeneralSettings).TauDatabaseConnectionString
    cProc.ExecuteReaderLocal(
          Sub(sdr)
            While sdr.Read
              InvestorContractList.Add(New With {.IDNo = sdr.GetString(0), .ContractNo = sdr.GetString(1), .PortfolioType = sdr.GetString(2)})
            End While

          End Sub)

    For Each File In Directory.GetFiles(location)

      If IO.Path.GetExtension(File) = ".pdf" Then

        Using ms As New IO.FileStream(File, IO.FileMode.CreateNew)
          ms.Position = 0
          ProcessFile(ms, File)

        End Using

      End If
    Next

  End Sub

  Private Sub ProcessFile(fs As FileStream, filename As String)

  End Sub

End Class
