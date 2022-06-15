Imports ET.Lib.API.GlobalAPI.Base

Namespace API.GlobalAPI.Models.Fees

  Public Class FeeOption
    Inherits GlobalAPIModelBase

    Public Sub New()

    End Sub

    Public Sub New(number As Decimal, feeBasisId As String, feeEventId As String, feeNameId As String)

      Me.fee_basis = New GlobalAPIModel(feeBasisId)
      Me.fee_event = New GlobalAPIModel(feeEventId)
      Me.fee_name = New GlobalAPIModel(feeNameId)
      Me.fixed_rate = New FixedRate(number)

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.fees.ifa.IFAFixedFeeRule+json"
    Public Property fee_basis As GlobalAPIModel
    Public Property fee_event As GlobalAPIModel
    Public Property fee_name As GlobalAPIModel
    Public Property fixed_rate As FixedRate

  End Class

End Namespace
