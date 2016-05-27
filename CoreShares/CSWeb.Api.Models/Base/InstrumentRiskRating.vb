Public Class InstrumentRiskRating
  Inherits APIModelBase


	''' <summary>
	'''Unique Identifier used to identify an Instrument
	''' </summary>
	''' <remarks></remarks>
	Public Property InstrumentRiskRatingID As Integer

	''' <summary>
	'''Risk rating for the instrument.
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property RiskRating As Integer

	''' <summary>
	'''Details about the rating
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Property Description As String

End Class
