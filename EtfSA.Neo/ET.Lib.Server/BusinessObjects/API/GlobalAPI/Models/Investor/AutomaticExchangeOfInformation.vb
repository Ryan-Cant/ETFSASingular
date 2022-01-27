Imports ET.Lib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models

  Public Class AutomaticExchangeOfInformation
    Inherits GlobalAPIModelBase

    Public Sub New(is_self_certified As Boolean, self_certification_received_date As String)
      Me.is_self_certified = is_self_certified
      Me.self_certification_received_date = self_certification_received_date

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.contract.AEOIStatus+json"

    Public Property is_self_certified As Boolean

    Public Property self_certification_received_date As String


    Public Overloads Function PostMethod(id As String) As String
      Return $"/rest/role/investors/{id}/change_aeoi_status"
    End Function

  End Class

End Namespace