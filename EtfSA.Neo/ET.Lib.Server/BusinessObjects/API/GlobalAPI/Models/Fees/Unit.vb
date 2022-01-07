Imports ET.Lib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models.Fees

  Public Class Unit
    Inherits GlobalAPIModelBase

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Unit+json"
    Public ReadOnly Property code As String = "Percent"

  End Class

End Namespace