Imports ET.Lib.API.GlobalAPI.Base
Imports ET.Lib.CommonData.Enums

Namespace API.GlobalAPI.Models.FundRaising

  Public MustInherit Class FundRaisingStrategy
    Inherits GlobalAPIModelBase

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.fundraisingstrategy.FundRaisingStrategySelection+json"
    Public Property contract As GlobalAPIModel
    Public MustOverride ReadOnly Property name As GlobalAPIModel
    Public MustOverride ReadOnly Property strategy As String
    Public MustOverride ReadOnly Property instrument As GlobalAPIModel

    Public Overrides Function GetMethod() As String
      Return "/rest/fund_raising_strategies"
    End Function

    Protected Function GetFundingStrategyTypeString(Strategy As FundRaisingStrategyType) As String
      Select Case Strategy
        Case FundRaisingStrategyType.SellNominatedInstrument
          Return "Sell Nominated Instrument"
        Case FundRaisingStrategyType.SellEffectedInstrument
          Return "Sell Effected Instrument"
        Case FundRaisingStrategyType.SellInProportionToMarketValue
          Return "Sell In Proportion To Market Value"
        Case Else
          Return ""
      End Select
    End Function

  End Class

End Namespace


