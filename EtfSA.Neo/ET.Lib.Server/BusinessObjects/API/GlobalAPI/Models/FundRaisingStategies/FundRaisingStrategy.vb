Imports ET.Lib.API.GlobalAPI.Base
Imports FundRaisingStragetyName = ET.Lib.API.GlobalAPI.Models.GenericReference
Imports ContractReference = ET.Lib.API.GlobalAPI.Models.GenericReference
Imports InstrumentReference = ET.Lib.API.GlobalAPI.Models.GenericReference

Namespace API.GlobalAPI.Models.FundRaising

  Public Class FundRaisingStrategy
    Inherits GlobalAPIModelBase

    Public Sub New(contractNumber As String, fundRaisingStragetyName As String, strategy As CommonData.Enums.SellFeeFundRaisingStrategies, Optional instrument As String = Nothing)
      Me.contract = New ContractReference(String.Format("urn:tau:natural:contract:{0}", contractNumber))
      Me.name = New FundRaisingStragetyName(String.Format("urn:tau:natural:fund_raising_strategy_name:{0}", fundRaisingStragetyName))
      Me.strategy = ConvertEnumToString(strategy)
      Me.instrument = New InstrumentReference(String.Format("urn:tau:natural:instrument:{0}", instrument))
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.fundraisingstrategy.FundRaisingStrategySelection+json"
    Public Property contract As ContractReference
    Public Property name As FundRaisingStragetyName
    Public Property strategy As String
    Public Property instrument As InstrumentReference

    Public Overrides Function GetMethod() As String
      Return "/rest/fund_raising_strategies"
    End Function

    Private Function ConvertEnumToString(strategy) As String
      Dim enumAsString = [Enum].GetName(GetType(CommonData.Enums.SellFeeFundRaisingStrategies), strategy)

      Return String.Concat(enumAsString.Select(Function(c) If(Char.IsUpper(c), " " + c, c.ToString()))).TrimStart(" ")
    End Function

  End Class

End Namespace


