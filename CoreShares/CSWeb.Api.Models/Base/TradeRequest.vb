Public Class TradeRequests

  ' TradeRequest maps to the Business object, the other Models are used purely to accept specefic instructions via the API.

  Public Class TradeRequest
    Inherits APIModelBase
    Public Property Guid As Guid
    Public Property PortfolioID As Integer
    Public Property PortfolioTypeID As Integer
    Public Property InstrumentID As Integer
    Public Property TradeTypeID As Integer
    Public Property PaymentMothodID As Integer
    Public Property RequestDateTime As Date
    Public Property Amount As Decimal
    Public Property NoOfUnits As Decimal
  End Class

  Public Class Purchase
    Inherits APIModelBase
    Public Property PortfolioTypeID As Integer
    Public Property InstrumentID As Integer
    Public Property PaymentMethodID As Integer
    Public Property Amount As Decimal
    Public Property OTP As String
  End Class

  Public Class Sale
    Inherits APIModelBase
    Public Property PortfolioTypeID As Integer
    Public Property InstrumentID As Integer
    Public Property Amount As Decimal
    Public Property OTP As String
    'Public Property NoOfUnits As Decimal
  End Class

  Public Class Switch
    Inherits APIModelBase
    Public Property PortfolioTypeID As Integer
    Public Property InstrumentID_From As Integer
    Public Property InstrumentID_To As Integer
    Public Property Amount As Decimal
    Public Property OTP As String
  End Class

End Class



