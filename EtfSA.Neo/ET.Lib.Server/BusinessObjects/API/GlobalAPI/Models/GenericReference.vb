Imports ET.Lib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models

  Public Class GenericReference
    Inherits GlobalAPIModelBase

    Public Sub New()

    End Sub

    Public Sub New(id As String)
      Me.id = id
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    Public Property id As String

  End Class

End Namespace