Imports System.IO
Imports ET.[Lib]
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
    WriteProgress($"Importing investor documents")

    Try
      ImportPath = Singular.SystemSettings.General.GetSystemSetting(Of ET.Lib.SystemSettings.GeneralSettings).InvestorDocumentsLocalLocation
      ArchivePath = ImportPath.Replace("Incoming", "Archive")

      If String.IsNullOrEmpty(ImportPath) Then
        Throw New Exception("Investor documents folder not found.")
      End If

      If Not Directory.Exists(ImportPath) Then
        Directory.CreateDirectory(ImportPath)
      End If

      If Not Directory.Exists(ArchivePath) Then
        Directory.CreateDirectory(ArchivePath)
      End If

      Dim InvestorContractList As New List(Of Object)
      Dim DocumentList As New DocumentList
      Dim InvestorList As InvestorList
      Dim InvestorDocumentList As New InvestorDocumentList

      Dim cProc As New CommandProc("GetProcs.getInvestorContractList", {}, {}, CommandProc.FetchTypes.DataSet) With {
        .ConnectionString = SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).TauDatabaseConnectionString
      }

      cProc.ExecuteReaderLocal(
        Sub(sdr)
          While sdr.Read
            InvestorContractList.Add(New With {.IDNo = sdr.GetString(0), .ContractNo = sdr.GetString(1), .PortfolioType = sdr.GetString(2)})
          End While
        End Sub
      )

      If InvestorContractList IsNot Nothing Then
        InvestorList = InvestorList.GetInvestorListAll(False)
        Dim Files = Directory.GetFiles(ImportPath)

        For Each FilePath In Files
          Dim ContractNumber = ExtractContractNumber(FilePath)
          Dim InvestorContract = InvestorContractList.FirstOrDefault(Function(c) c.ContractNo = ContractNumber)

          If InvestorContract IsNot Nothing Then
            If Path.GetExtension(FilePath) = ".pdf" Then
              Dim investor = InvestorList.FirstOrDefault(Function(c) c.IDNo = InvestorContract.IDNo)

              If investor IsNot Nothing Then
                Dim doc = New TemporaryDocument(Path.GetFileName(FilePath), File.ReadAllBytes(FilePath).ToArray()).SaveToDatabase()

                With InvestorDocumentList.AddNew()
                  .InvestorID = investor.InvestorID
                  .DocumentID = doc.DocumentID
                  .DocumentName = doc.DocumentName
                  .DocumentTypeID = CommonData.Enums.DocumentType.TaxCertificate
                  .PortfolioTypeID = If(InvestorContract.PortfolioType = "Discretionary Investment", CommonData.Enums.PortfolioTypeID.Normal, CommonData.Enums.PortfolioTypeID.Normal)
                End With
              End If
            End If
          End If
        Next

        With InvestorDocumentList.TrySave()
          AuthoriseImportedDocuments(.SavedObject)
          MoveProcessedFiles(.SavedObject, Files.Length)
        End With
      End If
    Catch ex As Exception
      WriteProgress($"Error downloading investor documents: {Singular.Debug.RecurseExceptionMessage(ex)}", ProgressType.Failure)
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

  Private Function AuthoriseImportedDocuments(InvestorDocumentList As InvestorDocumentList)

    Try
      If InvestorDocumentList IsNot Nothing Then

        Dim cProc As New CommandProc("[UpdProcs].[updInvestorDocument.AuthoriseImport]", {"@InvestorDocumentIDs"}, {GetXMLIDsFromList(InvestorDocumentList, True)}) With {
        .FetchType = CommandProc.FetchTypes.None
        }
        cProc.Execute()
      End If
    Catch ex As Exception
      Throw ex
    End Try

    Return Nothing

  End Function

  Private Shared Function GetXMLIDsFromList(ByVal List As Object, ObjectIsID As Boolean) As String

    Dim ds As New DataSet("DataSet")

    ds.Tables.Add("Table")
    ds.Tables("Table").Columns.Add("ID")
    ds.Tables("Table").Columns("ID").ColumnMapping = MappingType.Attribute

    For Each obj As Object In List
      If ObjectIsID Then
        ds.Tables("Table").Rows.Add(obj)
      Else
        ds.Tables("Table").Rows.Add(obj.GetID)
      End If

    Next

    Return ds.GetXml

  End Function

  Private Sub MoveProcessedFiles(InvestorDocumentList As InvestorDocumentList, TotalNumberOfFiles As Integer)

    If InvestorDocumentList IsNot Nothing Then
      For Each document In InvestorDocumentList
        File.Move(Path.Combine(ImportPath, document.DocumentName), Path.Combine(ArchivePath, document.DocumentName))
      Next
    End If

    WriteProgress($"Import Successful! { InvestorDocumentList.Count} of {TotalNumberOfFiles} documents imported", ProgressType.Success)

  End Sub

End Class
