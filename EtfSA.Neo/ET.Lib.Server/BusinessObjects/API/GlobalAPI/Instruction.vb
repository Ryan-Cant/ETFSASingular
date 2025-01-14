Namespace API.GlobalAPI
  Public Class Request

    Public Shared Function GetRequestResponse(Id As String) As Request
      Dim result As String = GlobalAPI.GetResponseStreamResult(GetMethod(Id), HttpWebRequestType.GET)
      Return Newtonsoft.Json.JsonConvert.DeserializeObject(Of Request)(result)
    End Function

    Public Class Request
      Public Property elements As List(Of RequestElement)
    End Class

    Public Class RequestElement
      Public Property id As String
      Public Property description As String
      Public Property status As String
      Public Property subject As Subject
      Public Property status_message As String
      Public Property submission_timestamp As DateTime
    End Class

    Public Class Subject
      Public Property id As String
      Public Property text As String
    End Class

    Public Overloads Shared Function GetMethod(Id As String) As String
      Return $"/rest/requests/subject/?subject_id={Id}"
    End Function
  End Class
End Namespace