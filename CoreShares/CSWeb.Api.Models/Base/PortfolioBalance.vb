Public Class PortfolioBalance
  Inherits APIModelBase

  Public Property PortfolioID As Integer
  Public Property PortfolioTypeID As Integer
  Public Property TaxFreeInd As Boolean
  Public Property CashAvailable As Decimal = 0
  Public Property TotalBalance As Decimal = 0
  Public Property AvailableBalance As Decimal = 0
  Public Property ValuationDate As Date
  Public Property PendingBalance As Decimal = 0
  Public Property IRR As Decimal = 0
  Public Property NetContributions As Decimal = 0
  Public Property Dividends As Decimal = 0
  Public Property Instruments As New List(Of PortfolioInstrumentBalance)


  Public Class PortfolioInstrumentBalance
    Inherits APIModelBase
    Public Property Instrument As String = ""
    Public Property InstrumentCode As String = ""
    Public Property Price As Decimal = 0
    Public Property UnitsAvailable As Decimal = 0
    Public Property UnitsTotal As Decimal = 0
    Public Property UnitsReserved As Decimal = 0
    Public Property ValueTotal As Decimal = 0
    Public Property ValueReserved As Decimal = 0
    Public Property ValueAvailable As Decimal = 0
    Public Property ValueAccrued As Decimal = 0
    Public Property PriceDate As Date
    Public Property UnitsPending As Decimal = 0
    Public Property ValuePending As Decimal = 0
    Public Property HasTradeCosts As Boolean

  End Class

End Class
