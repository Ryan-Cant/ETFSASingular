Public Class TradeRequests

  ' TradeRequest maps to the Business object, the other Models are used purely to accept specefic instructions via the API.

  Public Class TradeRequest
    Inherits APIModelBase
    Public Property Guid As Guid
    Public Property PortfolioID As Integer
    Public Property InstrumentID As Integer
    Public Property TradeTypeID As Integer
    Public Property PaymentMothodID As Integer
    Public Property RequestDateTime As Date
    Public Property Amount As Decimal
    Public Property NoOfUnits As Decimal
  End Class

  Public Class Purchase
    Inherits APIModelBase
    'Public Property Guid As Guid
    Public Property PortfolioID As Integer
    Public Property InstrumentID As Integer
    Public Property PaymentMethodID As Integer
    Public Property Amount As Decimal
  End Class

  Public Class Sale
    Inherits APIModelBase
    'Public Property Guid As Guid
    Public Property PortfolioID As Integer
    Public Property InstrumentID As Integer
    Public Property NoOfUnits As Decimal
  End Class

  Public Class Withdrawal
    Inherits APIModelBase
    'Public Property Guid As Guid
    Public Property PortfolioID As Integer
    Public Property WithdrawAll As Boolean
    Public Property Amount As Decimal
  End Class

End Class



