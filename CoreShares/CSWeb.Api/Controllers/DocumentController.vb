Imports System.Net
Imports System.Web.Http

Public Class DocumentController
  Inherits ApiController


  Public Function Post(<FromBody()> ByVal Document As Api.Models.Document) As Integer

    Try

      'Dim Obj As New O

      'BuildObject(Obj, Model)


      Dim tDoc As New Singular.Documents.TemporaryDocument


      tDoc.SetDocument(Document.Document, "Test")
      Dim Doc = tDoc.Document.Save()
      Return Doc.DocumentID



    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Function



  'Public Function InsertDocument(DocumentBytes As Byte()) As Integer

  '  Dim tDoc As New Singular.Documents.TemporaryDocument
  '  tDoc.SetDocument(DocumentBytes, "Test")
  '  Dim Doc = tDoc.Document.Save()
  '  Return Doc.DocumentID

  'End Function


End Class
