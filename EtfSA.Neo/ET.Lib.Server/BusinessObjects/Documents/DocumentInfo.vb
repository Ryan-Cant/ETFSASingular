Namespace Documents

  Public Class DocumentInfo

    Public Property DocumentID As Integer

    Public Property InvestorID As Integer?

    Public Shared Function Fetch(DocumentID As Integer) As DocumentInfo

      Return CommandProc.GetObject(Of DocumentInfo)("GetProcs.GetDocumentInfo", New With {.DocumentID = DocumentID})

    End Function


  End Class

End Namespace