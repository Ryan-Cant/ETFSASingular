Imports ET.Lib.API.GlobalAPI.Base
Imports ET.Lib.API.GlobalAPI.Contract

Public Class FeeModel
  Inherits GlobalAPIModelBase

  Public Sub New(contract As Post_Contract, description As String, effective_date As Date, ifa_fixed_fee As IFAFixedFeeModel, fixed_rate As Decimal)

    Me.contract = contract
    Me.description = description
    Me.effective_date = effective_date
    Me.ifa_fixed_fee = ifa_fixed_fee
    Me.fixed_rate = fixed_rate
  End Sub

  Public Overrides Property media_type As String
  Public Property contract As Post_Contract
  Public Property description As String
  Public Property effective_date As Date
  Public Property ifa_fixed_fee As IFAFixedFeeModel
  Public Property fixed_rate As Decimal

  Public Overrides Function GetMethod() As String
    Return "/rest/fees"
  End Function

  Class IFAFixedFeeModel

    Public Property fee_event As String
    Public Property fee_bases As String
    Public Property fee_name As String

  End Class
End Class
