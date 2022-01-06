Imports ET.Lib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models.Fees

  Public Class FixedRate
    Inherits GlobalAPIModelBase

    Public Sub New(number As Decimal)
      Me.number = number
    End Sub

    Public Property number As Decimal
    Public Property unit As New Unit

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
  End Class

End Namespace