namespace ET.Api.Models.Instruments
{
  public class Instrument : APIModelBase
  {
    /// <summary>
    /// Unique Identifier used to identify an Instrument
    /// </summary>
    public int InstrumentID { get; set; }

    /// <summary>
    /// Code used to uniquely identify and match an instrument to Global.
    /// </summary>
    public string InstrumentCode { get; set; }

    /// <summary>
    /// Instrument Name
    /// </summary>
    public string InstrumentName { get; set; }

    /// <summary>
    /// Latest  buying price from global
    /// </summary>
    public decimal BuyPrice { get; set; }

    /// <summary>
    /// Latest  purchase price
    /// </summary>
    public decimal SellPrice { get; set; }

    /// <summary>
    /// Identifies an Instrument as the Money Market instrument that will be used to hold cash.
    /// </summary>
    public bool MoneyMarketInd { get; set; }

    /// <summary>
    /// Used to mark instruments that are no longer available.
    /// </summary>
    public bool OldInd { get; set; }

    /// <summary>
    /// Used to mark instruments that are not tradeable.
    /// </summary>
    public bool IsTradeable { get; set; }

    /// <summary>
    /// Description of the Instrument
    /// </summary>
    public string InstrumentDescription { get; set; }

    /// <summary>
    /// Unique Identifier used to identify an InstrumentRiskTaking
    /// </summary>
    public int InstrumentRiskRatingID { get; set; }

    /// <summary>
    /// Indicates that this Instrument is a cash holding instrument
    /// </summary>
    public bool CashInd { get; set; }

    /// <summary>
    /// Indicates whether this Instrument attracts trade costs
    /// </summary>
    public bool HasTradeCosts { get; set; }

    /// <summary>
    /// ID of the associated small image
    /// </summary>
    public int SmallImageID { get; set; }

    /// <summary>
    /// ID of the associated large image
    /// </summary>
    public int LargeImageID { get; set; }

    /// <summary>
    /// Total Expense Ratio total costs associated with managing and operating an investment fund
    /// </summary>
    public decimal TotalExpenseRatio { get; set; }

    /// <summary>
    /// The International Securities Identification Number
    /// </summary>
    public string ISIN { get; set; }

    /// <summary>
    /// Income Treatment
    /// </summary>
    public int IncomeTreatment { get; set; }

    /// <summary>
    /// An identifier for InstrumentProviders
    /// </summary>
    public int InstrumentProviderID { get; set; }

    /// <summary>
    /// An identifier for an Asset Class
    /// </summary>
    public int AssetClassID { get; set; }

    /// <summary>
    /// An identifier for a Strategy
    /// </summary>
    public int StrategyID { get; set; }

    /// <summary>
    /// An identifier for a Region
    /// </summary>
    public int RegionID { get; set; }

    /// <summary>
    /// Income Treatment description
    /// </summary>
    public string IncomeTreatmentDescription { get; set; }

    /// <summary>
    /// Investable Type
    /// </summary>
    public int InvestableTypeID { get; set; }

    /// <summary>
    /// Investable Type string.
    /// </summary>
    public string InvestableType { get; set; }

    /// <summary>
    /// Instrument provider Image ID.
    /// </summary>
    public int InstrumentProviderImageID { get; set; }

    /// <summary>
    /// This is the minimum investment amount required when investors want to purchase the instrument
    /// </summary>
    public decimal MinimumInvestmentAmount { get; set; }

    /// <summary>
    /// This is the number of instruments linked to a Model Portfolio
    /// </summary>
    public int UnderlyingInstrumentsCount { get; set; }
  }
}