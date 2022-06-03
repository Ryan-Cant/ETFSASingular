Imports ET.Lib.API.GlobalAPI.Base
Namespace API.GlobalAPI.Models.Fees

  Public Class Fee
    Inherits GlobalAPIModelBase

    Public Sub New()
      Me.contract = New GlobalAPIModel()
      Me.description = String.Empty
      Me.effective_date = Now
      Me.ifa_fixed_fee_rules = New IFAFixedFeeRule()
    End Sub

    Public Sub New(contractNumber As String, description As String, effective_date As Date, ifa_fixed_fee_rules As IFAFixedFeeRule)

      Me.contract = New GlobalAPIModel("contract", contractNumber)
      Me.description = description
      Me.effective_date = effective_date.ToString("yyyy-MM-dd")
      Me.ifa_fixed_fee_rules = ifa_fixed_fee_rules

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.fees.FeeChangeSet+json"
    Public Property contract As GlobalAPIModel
    Public Property description As String
    Public Property effective_date As String
    Public Property ifa_fixed_fee_rules As IFAFixedFeeRule

    Public Overrides Function GetMethod() As String
      Return "/rest/fees"
    End Function

    Public Shared Function GetFeeModel(id As String) As Fee
      Dim result As String = GlobalAPI.GetResponseStreamResult(GetFeeConfigurationMethod(id), HttpWebRequestType.GET)
      Return Newtonsoft.Json.JsonConvert.DeserializeObject(Of Fee)(result)
    End Function

    Public Shared Function GetFeeConfigurationMethod(id As String) As String
      Return $"/rest/contracts/urn:tau:natural:contract:{id}/fee_configuration"
    End Function

  End Class

End Namespace
