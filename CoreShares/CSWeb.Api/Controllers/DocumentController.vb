Imports System.Net
Imports System.Web.Http
Imports System.Net.Http

Public Class DocumentController
  Inherits ApiController

  <HttpPost>
  Public Function InsertDocument(Document As Singular.Documents.TemporaryDocument) As Integer

    Return Document.SaveToDatabase.DocumentID

  End Function


End Class
