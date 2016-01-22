Imports System.Net
Imports System.Web.Http
Imports System.Net.Http

Public Class DocumentController
  Inherits ApiController

  <HttpPost>
  Public Function InsertDocument(Document As Singular.Documents.Document) As Integer

    Return Document.Save.DocumentID

  End Function

  Public Function GetDocument(DocumentID As Integer) As Singular.Documents.Document


    Return Singular.Documents.Document.GetDocument(DocumentID)

  End Function


End Class
