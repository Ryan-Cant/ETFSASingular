Imports ET.Lib.API.GlobalAPI.Base
Imports FeeBasis = ET.Lib.API.GlobalAPI.Models.GenericReference
Imports FeeEvent = ET.Lib.API.GlobalAPI.Models.GenericReference
Imports FeeName = ET.Lib.API.GlobalAPI.Models.GenericReference

Namespace API.GlobalAPI.Models.Fees

  Public Class FeeOption
    Inherits GlobalAPIModelBase

    Public Sub New(number As Decimal, feeBasisId As String, feeEventId As String, feeNameId As String)

      Me.fee_basis = New FeeBasis(feeBasisId)
      Me.fee_event = New FeeEvent(feeEventId)
      Me.fee_name = New FeeName(feeNameId)
      Me.fixed_rate = New FixedRate(number)

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.fees.ifa.IFAFixedFeeRule+json"
    Public Property fee_basis As FeeBasis
    Public Property fee_event As FeeEvent
    Public Property fee_name As FeeName
    Public Property fixed_rate As FixedRate

  End Class

End Namespace
