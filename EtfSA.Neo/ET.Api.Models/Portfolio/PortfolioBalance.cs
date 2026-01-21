namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;

  public class PortfolioBalance : APIModelBase
  {
    public int PortfolioID { get; set; }
    public int PortfolioTypeID { get; set; }
    public bool TaxFreeInd { get; set; }
    public decimal CashAvailable { get; set; } = 0m;
    public decimal CashReserved { get; set; } = 0m;
    public decimal TotalBalance { get; set; } = 0m;
    public decimal AvailableBalance { get; set; } = 0m;
    public DateTime ValuationDate { get; set; }
    public decimal PendingBalance { get; set; } = 0m;
    public decimal IRR { get; set; } = 0m;
    public decimal NetContributions { get; set; } = 0m;
    public decimal CurrentTaxYearContributions { get; set; } = 0m;
    public decimal Dividends { get; set; } = 0m;
    public List<PortfolioInstrumentBalance> Instruments { get; set; } = new List<PortfolioInstrumentBalance>();

    public class PortfolioInstrumentBalance : APIModelBase
    {
      public string Instrument { get; set; } = "";
      public int InstrumentID { get; set; }
      public string InstrumentCode { get; set; } = "";
      public decimal Price { get; set; } = 0m;
      public decimal UnitsAvailable { get; set; } = 0m;
      public decimal UnitsTotal { get; set; } = 0m;
      public decimal UnitsReserved { get; set; } = 0m;
      public decimal ValueTotal { get; set; } = 0m;
      public decimal ValueReserved { get; set; } = 0m;
      public decimal ValueAvailable { get; set; } = 0m;
      public decimal ValueAccrued { get; set; } = 0m;
      public DateTime PriceDate { get; set; }
      public decimal UnitsPending { get; set; } = 0m;
      public decimal ValuePending { get; set; } = 0m;
      public bool HasTradeCosts { get; set; }

      public int? AssetClassId { get; set; }

      public int? RegionId { get; set; }

      public int? InstrumentProviderId { get; set; }
      public bool IsCashInstrument { get; set; }

      public bool IsTradeable { get; set; }

      public bool IsModelPortfolio { get; set; }

      public bool HasGraphDataAvailable { get; set; }

      public int UnderlyingInstrumentsCount { get; set; }
    }
  }
}