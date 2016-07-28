Public Class RecurringTradeRequest
  Inherits APIModelBase

  Public Property RecurringTradeRequestID As Integer
  Public Property PortfolioID As Integer
  ''' <summary>
  ''' Unique Portfolio Type Identifier from the Portfolio Types list.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property PortfolioTypeID As Integer
  Public Property DebitOrderDay As Integer
  Public Property InstrumentID As Integer
  Public Property Amount As Decimal

End Class


Public Class RecurringTradeRequestPost
  Inherits APIModelBase

  ''' <summary>
  ''' Unique Portfolio Type Identifier from the Portfolio Types list.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property PortfolioTypeID As Integer
  Public Property DebitOrderDay As Integer
  Public Property InstrumentID As Integer
  Public Property Amount As Decimal
  Public Property OTP As String

End Class


Public Class RecurringTradeRequestCancel
  Inherits APIModelBase

  ''' <summary>
  ''' Unique Portfolio Type Identifier from the Portfolio Types list.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property PortfolioTypeID As Integer
  Public Property InstrumentID As Integer

End Class


Public Class DebitOrderDays
  Inherits APIModelBase

  Public Property DayOfMonth As Integer
  Public Property Description As String

End Class