Imports Newtonsoft.Json

Namespace PortfolioHistory

  Public Class PortfolioHistory
    Inherits ElementList(Of ValueAtDate)

  End Class

  Public Class ValueAtDate

    <JsonProperty(PropertyName:="valuation_date")>
    Public Property ValuationDate As Date

    <JsonProperty(PropertyName:="portfolio_values")>
    Public Property PortfolioValues As New ElementList(Of Portfolio)

    Public Property Total As ValueHolder

    Public Overrides Function ToString() As String
      Return Me.ValuationDate.ToString("dd MMM yyyy")
    End Function

  End Class

  Public Class Portfolio

    <JsonProperty(PropertyName:="portfolio_name")>
    Public Property PortfolioName As String

    <JsonProperty(PropertyName:="unit_values")>
    Public Property Instruments As New ElementList(Of InstrumentBalance)

    Public Overrides Function ToString() As String
      Return Me.PortfolioName
    End Function

  End Class

  Public Class InstrumentBalance

    Public Property Instrument As Instrument

    Public Property Price As ValueHolder

    <JsonProperty(PropertyName:="value_available")>
    Public Property Value As ValueHolder

    Public Overrides Function ToString() As String
      Return Me.Instrument.Name & " " & If(Me.Value, -1).ToString()
    End Function

  End Class

  Public Class Instrument

    Public Property Code As String

    Public Property Name As String
  End Class

  Public Class ElementList(Of TElement)

    Public Property Elements As List(Of TElement)
  End Class

  Public Class ValueHolder

    Public Property Number As Decimal

    Public Property Unit As UnitInfo

    Public Overrides Function ToString() As String
      Return Me.Number.ToString("#,##0.00")
    End Function
  End Class

  Public Class UnitInfo

    ''' <summary>
    ''' Usually currency code.
    ''' </summary>
    Public Property Code As String
  End Class

End Namespace
