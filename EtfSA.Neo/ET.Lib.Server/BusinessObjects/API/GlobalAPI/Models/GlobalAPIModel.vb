Imports ET.Lib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models

  Public Class GlobalAPIModel
    Inherits GlobalAPIModelBase

    Public Sub New()

    End Sub

    Public Sub New(id As String)

      If id.Contains("urn:tau") Then
        Me.id = id
      Else
        Me.id = String.Format("urn:tau:persistent:{0}:0", id)
      End If

    End Sub

    Public Sub New(naturalURNKey As String, id As String)

      If id.Contains("urn:") Then
        Me.id = id
      Else
        Me.id = String.Format("urn:tau:natural:{0}:{1}", naturalURNKey, id)
      End If

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    Public Property id As String

  End Class

End Namespace