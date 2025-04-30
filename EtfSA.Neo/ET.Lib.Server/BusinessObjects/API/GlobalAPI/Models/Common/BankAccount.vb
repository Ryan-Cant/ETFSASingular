Imports ET.Lib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models.Common

  Public Class BankAccount
    Inherits GlobalAPIModelBase

    Public Overrides Property media_type As String
    Public Property id As String
    Public Property ref_id As Object
    Public Property text As String
    Public Property links As List(Of Link)
  End Class

End Namespace