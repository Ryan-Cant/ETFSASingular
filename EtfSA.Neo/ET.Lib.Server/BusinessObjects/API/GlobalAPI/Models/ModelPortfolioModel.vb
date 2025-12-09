Imports ET.Lib.API.GlobalAPI.Base
Imports ET.Lib.API.GlobalAPI.Models.ModelPortfolio.ModelPortfolioInstrumentSelection

Namespace API.GlobalAPI.Models.ModelPortfolio

  Public Class ModelPortfolioModel
    Inherits GlobalAPIModelBase

    Public Shared Function GetModelPortfolioModel(Instrument As String) As ModelPortfolioModel
      Dim result As String = GlobalAPI.GetResponseStreamResult(GetMethod(Instrument), HttpWebRequestType.GET)
      Return Newtonsoft.Json.JsonConvert.DeserializeObject(Of ModelPortfolioModel)(result)
    End Function

    Public Shared Function GetModelPortfolioModelAtDate(Instrument As String, EffectiveDate As Date) As InvestmentChoiceDateResponse
      Dim dateFormatted = EffectiveDate.ToString("yyyy-MM-dd")
      Dim result As String = GlobalAPI.GetResponseStreamResult(GetMethod(Instrument, dateFormatted), HttpWebRequestType.GET)
      Return Newtonsoft.Json.JsonConvert.DeserializeObject(Of InvestmentChoiceDateResponse)(result)
    End Function

    Public Overloads Shared Function GetMethod(Instrument As String) As String
      Return $"/rest/model_portfolios/urn:tau:natural:model_portfolio:{Instrument}"
    End Function

    Public Overloads Shared Function GetMethod(Instrument As String, EffectiveDate As String) As String
      Return $"/rest/model_portfolios/urn:tau:natural:model_portfolio:{Instrument}/investment_choice/?effective_date={EffectiveDate}"
    End Function

    Private Function GetInvestment_Choice_Effectivity(EffectiveDate As Date) As Element

      Return Me.investment_choice_effectivity.investment_choices.elements.Where(Function(f) f.effective_date <= EffectiveDate).OrderByDescending(Function(f) f.effective_date).FirstOrDefault()

    End Function

    Public Function CalculateSaleSplits(SaleDate As Date, SaleAmount As Decimal) As Dictionary(Of String, Decimal)

      Dim e = Me.GetInvestment_Choice_Effectivity(SaleDate)
      Dim dict As New Dictionary(Of String, Decimal)
      For Each item In e.instrument_selections.elements
        dict.Add(item.instrument.text, SaleAmount * item.percentage_allocation.number / 100)
      Next
      Dim delta = SaleAmount - dict.Sum(Function(f) f.Value)
      If delta <> 0 Then
        Dim item = dict.OrderByDescending(Function(f) f.Value).FirstOrDefault
        dict(item.Key) += delta
      End If
      Return dict

    End Function

    Public Overrides Property media_type As String
    Public Property all_ids As List(Of String)
    Public Property id As String
    Public Property links As List(Of Link3)
    Public Property active As Boolean
    Public Property name As String
    Public Property text As String
    Public Property type As String
    Public Property investment_choice_effectivity As Investment_Choice_Effectivity
    Public Property model_portfolio_owner As Model_Portfolio_Owner
    Public Property number As Integer
  End Class

  Public Class Investment_Choice_Effectivity
    Public Property media_type As String
    Public Property investment_choices As Investment_Choices
  End Class

  Public Class Investment_Choices
    Public Property media_type As String
    Public Property elements As List(Of Element)
    Public Property links As Object
    Public Property total As Integer
  End Class

  Public Class Element
    Public Property media_type As String
    Public Property all_ids As List(Of String)
    Public Property id As String
    Public Property links As List(Of Object)
    Public Property effective_date As String
    Public Property instrument_selections As Instrument_Selections
    Public Property locked As Boolean
    Public Property model_portfolio As Model_Portfolio
  End Class

  Public Class Instrument_Selections
    Public Property media_type As String
    Public Property elements As List(Of Element1)
    Public Property links As Object
    Public Property total As Integer
  End Class

  Public Class Element1
    Public Property media_type As String
    Public Property all_ids As List(Of String)
    Public Property id As String
    Public Property links As List(Of Object)
    Public Property instrument As Instrument
    Public Property percentage_allocation As Percentage_Allocation
  End Class

  Public Class Instrument
    Public Property media_type As String
    Public Property all_ids As List(Of String)
    Public Property id As String
    Public Property links As List(Of Link)
    Public Property text As String
  End Class

  Public Class Link
    Public Property media_type As String
    Public Property href As String
    Public Property rel As String
  End Class

  Public Class Percentage_Allocation
    Public Property media_type As String
    Public Property number As Decimal
    Public Property unit As Unit
  End Class

  Public Class Unit
    Public Property media_type As String
    Public Property code As String
    Public Property decimal_places As Integer
    Public Property display_format As String
  End Class

  Public Class Model_Portfolio
    Public Property media_type As String
    Public Property all_ids As List(Of String)
    Public Property id As String
    Public Property links As List(Of Link1)
    Public Property text As String
  End Class

  Public Class Link1
    Public Property media_type As String
    Public Property href As String
    Public Property rel As String
  End Class

  Public Class Model_Portfolio_Owner
    Public Property media_type As String
    Public Property all_ids As List(Of String)
    Public Property id As String
    Public Property links As List(Of Link2)
    Public Property text As String
  End Class

  Public Class Link2
    Public Property media_type As String
    Public Property href As String
    Public Property rel As String
  End Class

  Public Class Link3
    Public Property media_type As String
    Public Property href As String
    Public Property rel As String
  End Class

End Namespace