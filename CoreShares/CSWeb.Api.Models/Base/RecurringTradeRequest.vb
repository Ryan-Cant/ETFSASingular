Public Class RecurringTradeRequest
  Inherits APIModelBase

  Public Property RecurringTradeRequestID As Integer
  Public Property PortfolioID As Integer
  Public Property DebitOrderDay As Integer
  Public Property InstrumentID As Integer
  Public Property Amount As Decimal

End Class


Public Class RecurringTradeRequestPost
  Inherits APIModelBase

  Public Property PortfolioID As Integer
  Public Property DebitOrderDay As Integer
  Public Property InstrumentID As Integer
  Public Property Amount As Decimal

End Class


Public Class RecurringTradeRequestCancel
  Inherits APIModelBase

  Public Property PortfolioID As Integer
  Public Property InstrumentID As Integer

End Class


Public Class DebitOrderDays
  Inherits APIModelBase

  Public Property DayOfMonth As Integer
  Public Property Description As String

End Class