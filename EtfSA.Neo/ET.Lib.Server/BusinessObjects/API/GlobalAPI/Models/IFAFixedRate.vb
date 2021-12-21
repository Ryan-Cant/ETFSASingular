Imports ET.Lib.API.GlobalAPI.Base

Public Class IFAFixedRateModel
  Inherits GlobalAPIModelBase

  Public Sub New(fee_event As String, fee_bases As String, fee_name As String)
    Me.fee_event = fee_event
    Me.fee_bases = fee_bases
    Me.fee_name = fee_name
  End Sub

  Public Overrides Property media_type As String
  Public Property fee_event As String
  Public Property fee_bases As String
  Public Property fee_name As String

  Public Overrides Function GetMethod() As String
    Return "rest/fees"
  End Function

End Class
