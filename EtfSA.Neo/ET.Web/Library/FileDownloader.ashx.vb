Imports ET.Lib.Documents
Imports Singular.Documents

Public Class FileDownloader
  Inherits Singular.Web.WebServices.FileDownloadHandler

  Protected Overrides Function GetDocument(Context As HttpContext, DocumentID As Integer) As IDocument
    Return DocumentHelper.GetDocumentUnchecked(DocumentID)
  End Function

End Class