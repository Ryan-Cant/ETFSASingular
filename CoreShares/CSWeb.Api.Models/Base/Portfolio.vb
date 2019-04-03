
Public Class Portfolio
  Inherits APIModelBase

  ''' <summary>
  ''' GUID created in the Coreshares database when creating a new portfolio
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Guid As Guid

  ''' <summary>
  ''' Unique Portfolio identifier defined in the Coreshares database.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property PortfolioID As Integer

  ''' <summary>
  ''' Unique Portfolio Type Identifier from the Portfolio Types list.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property PortfolioTypeID As Integer

  ''' <summary>
  ''' This date will be populated once the user has accepted the Terms for the specific portfolio type.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property TermsAcceptedDate As Date?

  ''' <summary>
  ''' This shows whether or not the investor has chosen to reinvest their dividends.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property ReinvestDividends As Boolean

End Class


Public Class PostPortfolio

  ''' <summary>
  ''' Unique Portfolio Type Identifier from the Portfolio Types list.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property PortfolioTypeID As Integer

End Class


'Public Class PortfolioSign
'  Inherits APIModelBase

'  ''' <summary>
'  ''' GUID relating to the Portfolio that the user is accepting the terms for. 
'  ''' </summary>
'  ''' <value></value>
'  ''' <returns></returns>
'  ''' <remarks></remarks>
'  Public Property Guid As Guid

'  ''' <summary>
'  ''' User's password, required to verify the user when accepting terms.
'  ''' </summary>
'  ''' <value></value>
'  ''' <returns></returns>
'  ''' <remarks></remarks>
'  Public Property Password As String

'End Class


Public Class PortfolioSign
  Inherits APIModelBase

  ''' <summary>
  ''' Unique Portfolio Type Identifier from the Portfolio Types list.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property PortfolioTypeID As Integer

  ''' <summary>
  ''' User's password, required to verify the user when accepting terms.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Password As String

End Class

Public Class PortfolioReinvestDividends
  Inherits APIModelBase

  ''' <summary>
  ''' Unique PortfolioID to identify the portfolio
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property PortfolioTypeID As Integer

  ''' <summary>
  ''' User's password, required to verify the user when accepting terms.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property Password As String

  ''' <summary>
  ''' Users decision on whether or not to reinvest their dividends
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property ReinvestDividends As Boolean

End Class

'Public Class PortfolioClose
'  Inherits APIModelBase

'  Public Property Guid As Guid
'  Public Property PortfolioTypeID As Integer
'  Public Property Password As String
'  Public Property OTP As String

'End Class