Namespace API.GlobalAPI.Models.FundRaising

  Public Class SellFeeFundingRaisingStrategy
    Inherits FundRaisingStrategy

    Public Sub New(contractNumber As String)
      Me.contract = New GlobalAPIModel("contract", contractNumber)
    End Sub

    Overrides ReadOnly Property name As GlobalAPIModel = New GlobalAPIModel("fund_raising_strategy_name", "Ongoing Fee Payments")
    Public Overrides ReadOnly Property instrument As New GlobalAPIModel("instrument", Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).SellFeeNominatedInstrument)
    Public Overrides ReadOnly Property strategy As String = GetFundingStrategyTypeString(Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).SellFeeFundingStrategy)

  End Class

End Namespace