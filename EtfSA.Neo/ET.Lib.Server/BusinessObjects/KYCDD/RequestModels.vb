Namespace RequestModels
  Public Class InsertClientRequest
    Public Property custom_id As String
    Public Property given_name As String
    Public Property family_name As String
    Public Property email As String
    Public Property cell_number As String
  End Class

  Public Class ClientURLRequest
    Public Property client_id As String
  End Class

  Public Class ClientDocumentRequest
    Public Property client_id As String
  End Class

End Namespace