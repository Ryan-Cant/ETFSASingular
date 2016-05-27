Public Class PortfolioType
  Inherits APIModelBase


	''' <summary>
	''' Unique identifier used to identify a Portfolio Type
	''' </summary>
	''' <value></value>
	''' <returns></returns>
	Public Property PortfolioTypeID As Integer

	''' <summary>
	''' A type of Portfolio
	''' </summary>
	''' <value></value>
	''' <returns></returns>
  Public Property PortfolioType As String
  Public Property TaxFree As Boolean

End Class
