Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Class Instrument

    Public Shared Function GetInstruments() As List(Of Get_Instrument)

      Dim list As New List(Of Get_Instrument)
      Dim result As String = GlobalAPI.GetResponseStreamResult("/rest/instruments", HttpWebRequestType.GET)

      list = (From e In CType(System.Web.Helpers.Json.Decode(result).elements, System.Web.Helpers.DynamicJsonArray)
              Select New Get_Instrument With {.name = e.name,
                                              .text = e.text,
                                              .id = e.all_ids(0).split(":")(3),
                                              .instrument = e.all_ids(1).split(":")(4)}).ToList

      Return list

    End Function

    Public Class Get_Instrument

      Public Property name As String
      Public Property id As String
      Public Property instrument As String
      Public Property text As String

    End Class

  End Class

End Namespace