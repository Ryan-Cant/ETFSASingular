Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Class Switch

    Public Shared Sub PostSwitch(IDNo As String, PortfolioTypeID As Integer, Buy_InstrumentAmounts As Dictionary(Of Integer, Decimal),
                                 Sell_InstrumentAmounts As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                                 Sell_InstrumentUnits As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                                 InstrumentUnitsSell_ModelPortfolio As Maintenance.Instrument,
                                 ByRef self_link As String)

      Dim result As String = ""

      Dim c = Contract.GetContractSummary(IDNo, PortfolioTypeID)
      Dim contract_number As String = c.number
      Dim contract_oid As String = c.id
      result = GlobalAPI.GetResponseStreamResult(String.Format("/rest/contracts/urn:tau:persistent:{0}:0/portfolio/total/?cash=Yes&date={1}", contract_oid, Now.ToString("yyyy-MM-dd")), HttpWebRequestType.GET)
      Dim obj = System.Web.Helpers.Json.Decode(result)
      Dim sell_portfolio_id As String = CType(obj.portfolio_values.elements, System.Web.Helpers.DynamicJsonArray).Where(Function(f) f.portfolio_name = "Instruments").First.portfolio_ideal.id.split(":")(3)

      Dim Switch As New Post_Switch(contract_number, Buy_InstrumentAmounts,
                                    Sell_InstrumentAmounts, Sell_InstrumentUnits, InstrumentUnitsSell_ModelPortfolio, sell_portfolio_id)
      Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(Switch, , False)
      result = GlobalAPI.GetResponseStreamResult(Switch.GetMethod, HttpWebRequestType.POST, InputJson)
      self_link = GlobalAPI.GetLink(System.Web.Helpers.Json.Decode(result).links, "self")
      result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")

    End Sub

  End Class

#Region " Post Data Model "

  Public Class Post_Switch
    Inherits Base.GlobalAPIModelBase

    Public Sub New(contract As String, Buy_InstrumentAmounts As Dictionary(Of Integer, Decimal),
                   Sell_InstrumentAmounts As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                   Sell_InstrumentUnits As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                   InstrumentUnitsSell_ModelPortfolio As Maintenance.Instrument,
                   portfolio_id As String)
      Me.instruction_owner = New CommonModels.c_instruction_owner(contract)
      Me.buys = New c_buys(Buy_InstrumentAmounts, "Percent")
      Me.sells = New c_sells(Sell_InstrumentAmounts, Sell_InstrumentUnits, InstrumentUnitsSell_ModelPortfolio, portfolio_id)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.switche.SwitchInstruction+json"
    Public Property instruction_owner As CommonModels.c_instruction_owner
    Public Property buys As c_buys
    Public Property sells As c_sells

    Public Overrides Function GetMethod() As String
      Return "/rest/instructions/switches"
    End Function

  End Class

  Public Class c_sells
    Inherits Base.GlobalAPIModelBase

    Public Sub New(InstrumentAmounts As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                   InstrumentUnits As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                   ModelPortfolioInstrument As Maintenance.Instrument, portfolio_id As String)
      Me.elements = New List(Of c_sells_element)
      For Each ia In InstrumentAmounts
        Me.elements.Add(New c_sells_element(Math.Abs(ia.Item2), ia.Item1, ModelPortfolioInstrument, portfolio_id, "ZAR"))
      Next
      If ModelPortfolioInstrument Is Nothing Then
        For Each ia In InstrumentUnits
          Me.elements.Add(New c_sells_element(Math.Abs(ia.Item2), ia.Item1, ModelPortfolioInstrument, portfolio_id))
        Next
      End If
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
    Public Property elements As List(Of c_sells_element)

  End Class

  Public Class c_sells_element
    Inherits Base.GlobalAPIModelBase

    Public Sub New(amount As Decimal, InstrumentID As Integer, portfolio_id As String, Optional unit_code As String = "")
      Dim Instrument = CommonData.Lists.InstrumentList.GetItem(InstrumentID)

      Me.amount = New CommonModels.c_percentage_allocation(amount, IIf(unit_code = "", Instrument.GetAPINodeValue(), unit_code))
      Me.instrument = New CommonModels.c_investable(Instrument.GetAPINodeValue(), Instrument.GetAPINode())
      Me.portfolio = New CommonModels.c_generic_with_id(portfolio_id)
    End Sub

    Public Sub New(amount As Decimal, Instrument As Maintenance.Instrument, ModelPortfolioInstrument As Maintenance.Instrument, portfolio_id As String, Optional unit_code As String = "")
      Me.amount = New CommonModels.c_percentage_allocation(amount, IIf(unit_code = "", Instrument.GetAPINodeValue(), unit_code))
      Me.instrument = New CommonModels.c_investable(Instrument.GetAPINodeValue(), Instrument.GetAPINode())
      If ModelPortfolioInstrument Is Nothing Then
        Me.portfolio = New CommonModels.c_generic_with_id(portfolio_id)
      Else
        Me.portfolio = New CommonModels.c_generic_with_id("model_portfolio", ModelPortfolioInstrument.Instrument)
      End If
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.FundRaisingAmount+json"
    Public Property amount As CommonModels.c_percentage_allocation
    Public Property instrument As CommonModels.c_investable
    Public Property portfolio As CommonModels.c_generic_with_id

  End Class

  Public Class c_buys
    Inherits Base.GlobalAPIModelBase

    Public Sub New(InstrumentAmounts As Dictionary(Of Integer, Decimal), unit_code As String)
      Me.investable_selections = New CommonModels.c_investable_selections(InstrumentAmounts, unit_code)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.investmentchoice.InvestableChoice+json"
    Public Property investable_selections As CommonModels.c_investable_selections

  End Class

#End Region

End Namespace