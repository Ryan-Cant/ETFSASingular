Imports System.IO
Imports ET.[Lib]
Imports ET.Lib.CommonData.Enums
Imports ET.Lib.Investors
Imports Singular
Imports Singular.Documents

Public Class InvestorDocumentImporter
  Inherits Singular.Service.ScheduleProgramBase

  Public ImportPath As String
  Public ArchivePath As String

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
    WriteProgress("Importing investor documents")

    ImportPath = Singular.SystemSettings.General.GetSystemSetting(Of ET.Lib.SystemSettings.GeneralSettings).InvestorDocumentsLocalLocation
    ArchivePath = ImportPath.Replace("Incoming", "Archive")

    Dim Files = Directory.GetFiles(ImportPath)
    Dim ImportCount = 0

    Try
      Dim InvestorContractList As New List(Of Object)

      If String.IsNullOrEmpty(ImportPath) Then
        Throw New Exception("Investor documents folder not found.")
      End If

      If Not Directory.Exists(ArchivePath) Then
        Directory.CreateDirectory(ArchivePath)
      End If

      If Files.Length > 0 Then

        Dim cProc As New CommandProc("GetProcs.getInvestorContractList", {}, {}, CommandProc.FetchTypes.DataSet) With {
          .ConnectionString = SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).TauDatabaseConnectionString
        }

        cProc.ExecuteReaderLocal(
          Sub(sdr)
            While sdr.Read
              InvestorContractList.Add(New With {.IDNo = sdr.GetString(0), .ContractNo = sdr.GetString(1), .PortfolioTypeID = sdr.GetInt32(2)})
            End While
          End Sub
        )

        If InvestorContractList IsNot Nothing Then
          Dim InvestorList = New InvestorIdNoLookup().GetInvestorList()

          For Each FilePath In Files
            Dim ContractNo = ExtractContractNumber(FilePath)
            Dim InvestorContract = InvestorContractList.FirstOrDefault(Function(c) c.ContractNo = ContractNo)
            Dim InvestorDocument As New InvestorDocument

            If InvestorContract IsNot Nothing Then
              If Path.GetExtension(FilePath) = ".pdf" Then
                Dim Investor = InvestorList.FirstOrDefault(Function(c) c.IDNo = InvestorContract.IDNo)

                If Investor IsNot Nothing Then
                  Try

                    Dim doc = New TemporaryDocument(Path.GetFileName(FilePath), File.ReadAllBytes(FilePath).ToArray())
                    doc.Document.OverridesModifiedBy = 1
                    doc.SaveToDatabase()

                    With InvestorDocument
                      .InvestorID = Investor.InvestorID
                      .DocumentID = doc.DocumentID
                      .DocumentName = doc.DocumentName
                      .DocumentTypeID = DocumentType.TaxCertificate
                      .PortfolioTypeID = InvestorContract.PortfolioTypeID
                      .IsFromImport = True
                    End With

                    InvestorDocument.TrySave()
                    File.Move(Path.Combine(ImportPath, doc.DocumentName), Path.Combine(ArchivePath, doc.DocumentName))
                    ImportCount += 1
                  Catch ex As Exception
                    Throw ex
                  End Try
                End If
              End If
            End If
          Next
        End If
      End If
    Catch ex As Exception
      WriteProgress($"Error downloading investor documents: {Singular.Debug.RecurseExceptionMessage(ex)}", ProgressType.Failure)
    Finally
      WriteProgress($"Import complete. {ImportCount} of {Files.Count} documents imported", ProgressType.Success)
    End Try

  End Sub

  Private Function ExtractContractNumber(FileName As String) As String

    Dim startIndex As Integer = FileName.IndexOf("_"c) + 1
    Dim endIndex As Integer = FileName.IndexOf("_"c, startIndex)

    If startIndex > 0 AndAlso endIndex > startIndex Then
      Return FileName.Substring(startIndex, endIndex - startIndex)
    End If

    Return String.Empty

  End Function

End Class
