Imports ETLib.API.GlobalAPI.Base
Imports ETLib.API.GlobalAPI.Contract

Namespace API.GlobalAPI.Models.AggregatePortfolio

  Public Class AggregatePortfolioValueAvailableModel
    Inherits GlobalAPIModelBase

    Public Shared Function GetAggregatePortfolioValueAvailableModel(IDNo As String, PortfolioTypeID As Integer, Optional ByRef c As Get_ContractSummary = Nothing) As AggregatePortfolioValueAvailableModel
      If c Is Nothing Then c = GetContractSummary(IDNo, PortfolioTypeID)
      If c Is Nothing Then Return Nothing

      Dim contract_oid As String = c.id
      Dim result As String = GlobalAPI.GetResponseStreamResult(String.Format(GetMethod, contract_oid, Now.ToString("yyyy-MM-dd")), HttpWebRequestType.GET)
      Return Newtonsoft.Json.JsonConvert.DeserializeObject(Of AggregatePortfolioValueAvailableModel)(result)
    End Function

    Public Function CalculateSaleSplits(Instrument As String, SaleAmount As Decimal) As List(Of Tuple(Of Maintenance.Instrument, Decimal))

      Dim dict As New List(Of Tuple(Of Maintenance.Instrument, Decimal))
      Dim total_portfolio_value As Decimal = Me.total.number
      For Each item In Me.portfolio_values.elements.Where(Function(f) f.portfolio_name = Instrument)
        For Each uv In item.unit_values.elements
          'Dim amt = Math.Round(uv.value.number * SaleAmount / total_portfolio_value, 2)
          Dim amt = Math.Round(uv.percentage_of_portfolio.number * SaleAmount / 100, 2)
          Dim i = Maintenance.Instrument.NewInstrument
          i.InvestableTypeID = CommonData.Enums.InvestableType.Instrument
          i.InstrumentCode = uv.instrument.code
          i.Instrument = uv.instrument.id.Split(":")(3)
          'i.InstrumentCode = i.Instrument
          dict.Add(New Tuple(Of Maintenance.Instrument, Decimal)(i, amt))
        Next
      Next
      Dim delta = SaleAmount - dict.Sum(Function(f) f.Item2)
      If delta <> 0 Then
        Dim item = dict.OrderByDescending(Function(f) f.Item2).FirstOrDefault
        dict.Remove(item)
        dict.Add(New Tuple(Of Maintenance.Instrument, Decimal)(item.Item1, item.Item2 + delta))
      End If
      Return dict

    End Function

    Public Overloads Shared Function GetMethod() As String
      Return "/rest/contracts/urn:tau:persistent:{0}:0/portfolio/available/?cash=Yes&date={1}"
    End Function

    Public Overrides Property media_type As String
    Public Property cash_value As Cash_Value
    Public Property portfolio_values As Portfolio_Values
    Public Property total As Total1
    Public Property valuation_date As Date?

  End Class

  Public Class Cash_Value
    Public Property media_type As String
    Public Property percentage_of_aggregate As Percentage_Of_Aggregate
    Public Property total As Total
  End Class

  Public Class Percentage_Of_Aggregate
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit
  End Class

  Public Class Unit
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Total
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit1
  End Class

  Public Class Unit1
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Portfolio_Values
    Public Property media_type As String
    Public Property elements As List(Of Element)
    Public Property links As Object
    Public Property total As Integer
  End Class

  Public Class Element
    Public Property media_type As String
    Public Property percentage_of_aggregate As Percentage_Of_Aggregate1
    Public Property portfolio_ideal As Portfolio_Ideal
    Public Property portfolio_name As String
    Public Property unit_values As Unit_Values
    Public Property value As Value1
    Public Property portfolio_named As String
  End Class

  Public Class Percentage_Of_Aggregate1
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit2
  End Class

  Public Class Unit2
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Portfolio_Ideal
    Public Property media_type As String
    Public Property all_ids As List(Of String)
    Public Property id As String
    Public Property links As List(Of Object)
    Public Property text As String
  End Class

  Public Class Unit_Values
    Public Property media_type As String
    Public Property elements As List(Of Element1)
    Public Property links As Object
    Public Property total As Integer
  End Class

  Public Class Element1
    Public Property media_type As String
    Public Property instrument As Instrument
    Public Property percentage_of_aggregate As Percentage_Of_Aggregate2
    Public Property percentage_of_portfolio As Percentage_Of_Portfolio
    Public Property price As Price
    Public Property price_date As Date?
    Public Property units As Units
    Public Property value As Value
  End Class

  Public Class Instrument
    Public Property media_type As String
    Public Property all_ids As List(Of String)
    Public Property id As String
    Public Property links As List(Of Link)
    Public Property active As Boolean
    Public Property name As String
    Public Property text As String
    Public Property type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property external_code As String
  End Class

  Public Class Link
    Public Property media_type As String
    Public Property href As String
    Public Property rel As String
  End Class

  Public Class Percentage_Of_Aggregate2
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit3
  End Class

  Public Class Unit3
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Percentage_Of_Portfolio
    Public Property media_type As String
    Public Property number As Decimal
    Public Property unit As Unit4
  End Class

  Public Class Unit4
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Price
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit5
  End Class

  Public Class Unit5
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Units
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit6
  End Class

  Public Class Unit6
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Value
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit7
  End Class

  Public Class Unit7
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Value1
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit8
  End Class

  Public Class Unit8
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Total1
    Public Property media_type As String
    Public Property number As String
    Public Property unit As Unit9
  End Class

  Public Class Unit9
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

End Namespace