Imports ETLib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models.Contract

  Public Class ContractModel
    Inherits GlobalAPIModelBase

    Public Overrides Property media_type As String
    Public Property id As String
    Public Property links As List(Of Link)

    Public Shared Function GetContractModel(id As String) As ContractModel
      Dim result As String = GlobalAPI.GetResponseStreamResult(GetMethod(id), HttpWebRequestType.GET)
      Return Newtonsoft.Json.JsonConvert.DeserializeObject(Of ContractModel)(result)
    End Function

    Public Overloads Shared Function GetMethod(id As String) As String
      Return $"/rest/contracts/urn:tau:persistent:{id}:0"
    End Function

    Class Link
      Public Property media_type As String
      Public Property href As String
      Public Property rel As String
    End Class
  End Class

End Namespace
