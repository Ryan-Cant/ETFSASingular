Public Class Instrument
  Inherits APIModelBase

  ''' <summary>
  '''Unique Identifier used to identify an Instrument
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InstrumentID As Integer

  ''' <summary>
  ''' Code used to uniquely identify and match an instrument to Global.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InstrumentCode As String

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

  ''' <summary>
  ''' Indicates whether this Instrument attracts trade costs
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property HasTradeCosts As Boolean

  ''' <summary>
  ''' ID of the associated small image
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property SmallImageID As Integer

  ''' <summary>
  ''' ID of the associated large image
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property LargeImageID As Integer

  ''' <summary>
  ''' Total Expense Ratio total costs associated with managing and operating an investment fund
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property TotalExpenseRatio As Decimal

  ''' <summary>
  ''' The International Securities Identification Number
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property ISIN As String

  ''' <summary>
  ''' Income Treatment
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property IncomeTreatment As Integer

  ''' <summary>
  ''' An identifier for InstrumentProviders
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InstrumentProviderID As Integer

  ''' <summary>
  ''' An identifier for an Asset Class
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property AssetClassID As Integer

  ''' <summary>
  ''' An identifier for a Strategy
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property StrategyID As Integer

  ''' <summary>
  ''' An identifier for a Region
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property RegionID As Integer

  ''' <summary>
  ''' Income Treatment description
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property IncomeTreatmentDescription As String

  ''' <summary>
  ''' Investable Type
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InvestableTypeID As Integer

  ''' <summary>
  ''' Investable Type string.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InvestableType As String

  ''' <summary>
  ''' Instrument provider Image ID.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property InstrumentProviderImageID As Integer

End Class
