Imports System.Net
Imports System.Web.Http
Imports System.Net.Http

Public Class DocumentController
  Inherits ApiController

  <HttpPost>
  Public Function InsertDocument(Document As Singular.Documents.Document) As Integer

    ' TODO: Delete this, only for testing.
    Dim x As CSLib.Investors.InvestorList = CSLib.Integration.InvestorIntegration.SubmitFICAVerification(Guid.Parse("23846F81-095C-4E53-BF90-6AABE84667B9"))


    Return Document.Save.DocumentID


  End Function

  Public Function GetDocument(DocumentID As Integer) As Singular.Documents.Document

    Return Singular.Documents.Document.GetDocument(DocumentID)

  End Function


End Class
