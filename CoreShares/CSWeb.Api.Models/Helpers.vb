Imports System.Web.Script.Serialization
Imports System.IO
Imports Newtonsoft.Json

Public Class Helpers

  Public Shared Function SerializeJSON(Of T)(Obj As T) As String

    Return JsonConvert.SerializeObject(Obj, Formatting.Indented,
    New JsonSerializerSettings With {.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore})

  End Function


  Public Shared Function Serialize(Obj As Object) As String

    Dim serializer As New JavaScriptSerializer()
    serializer.MaxJsonLength = Int32.MaxValue
    Return serializer.Serialize(Obj)

  End Function

  Public Shared Function Deserialize(Of T)(stream As Stream) As T

    Using streamReader = New StreamReader(stream)
      Dim serializer As New JavaScriptSerializer()
      serializer.MaxJsonLength = Int32.MaxValue
      Return serializer.Deserialize(Of T)(streamReader.ReadToEnd())
    End Using

  End Function

End Class
