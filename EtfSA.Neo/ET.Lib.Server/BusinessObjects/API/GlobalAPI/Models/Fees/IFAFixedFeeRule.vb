Imports ET.Lib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models.Fees

  Public Class IFAFixedFeeRule
    Inherits GlobalAPIModelBase

    Public Sub New()

    End Sub

    Public Sub New(number As Decimal, feeBasisId As String, feeEventId As String, feeNameId As String)

      Me.elements.Add(New FeeOption(number, feeBasisId, feeEventId, feeNameId))

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
    Public Property elements As New List(Of FeeOption)

  End Class

End Namespace