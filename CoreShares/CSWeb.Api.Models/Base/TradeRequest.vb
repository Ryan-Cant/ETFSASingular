Public Class TradeRequest
    Inherits APIModelBase

  Public Property Guid As Guid
  Public Property PortfolioID As Integer
  Public Property InstrumentID As Integer
  Public Property TradeTypeID As Integer
  Public Property RequestDateTime As Date?
  Public Property NoOfUnits As Decimal
  Public Property Amount As Decimal
  Public Property SubmittedDateTime As Date?

End Class
