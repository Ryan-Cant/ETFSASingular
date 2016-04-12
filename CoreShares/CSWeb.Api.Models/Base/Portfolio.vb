Public Class Portfolio
  Inherits APIModelBase

  Public Property Guid As Guid
  Public Property PortfolioID As Integer
  Public Property InvestorID As Integer
  Public Property PortfolioTypeID As Integer
  'Public Property PrimaryInd As Boolean
  Public Property TermsAcceptedDate As Date?
  Public Property ClosedDate As Date?
  Public Property Password As String

End Class


Public Class PortfolioSign
  Inherits APIModelBase

  Public Property PortfolioID As Integer
  Public Property Password As String

End Class

Public Class PortfolioOpenAndSign
  Inherits APIModelBase

  Public Property PortfolioTypeID As Integer
  Public Property Password As String

End Class

Public Class PortfolioClose
  Inherits APIModelBase

  Public Property Guid As Guid
  Public Property PortfolioTypeID As Integer
  Public Property Password As String
  Public Property OTP As String

End Class