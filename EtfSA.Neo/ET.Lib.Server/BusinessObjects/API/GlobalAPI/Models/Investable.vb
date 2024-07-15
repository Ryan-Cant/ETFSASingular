Imports ET.Lib.API.GlobalAPI.Models.Common

Namespace API.GlobalAPI.Models
  Public Class Investable

    Public Property media_type As String
    Public Property links As New List(Of Link)
    Public Property id As String
    Public Property all_ids As String()
    Public Property text As String
  End Class
End Namespace