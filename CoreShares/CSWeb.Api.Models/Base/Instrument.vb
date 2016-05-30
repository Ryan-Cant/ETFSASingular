Public Class Instrument
  Inherits APIModelBase

	''' <summary>
	'''Unique Identifier used to identify an Instrument
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Property InstrumentID As Integer

	''' <summary>
	'''Instrument Name
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property Instrument As String


	''' <summary>
	'''Latest  buying price from global
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property BuyPrice As Decimal

	''' <summary>
	'''Latest  purchase price
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property SellPrice As Decimal


	''' <summary>
	'''Identifies an Instrument as the Money Market instument that will be used to hold cash.
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property MoneyMarketInd As Boolean

	''' <summary>
	'''Used to mark instruments that are no longer available.
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property OldInd As Boolean

	''' <summary>
	'''Description of the Instrument
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property InstrumentDescription As String

	''' <summary>
	'''Unique Identifier used to identify an InstrumentRiskTaking
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property InstrumentRiskRatingID As Integer


	''' <summary>
	'''Indicates that this Instrument is a cash holding instrument
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Property CashInd As Boolean


End Class
