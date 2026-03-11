using System;
using System.Collections.Generic;

namespace EtfSA.Investors.Contracts.Dtos;

/// <summary>
/// Portfolio balance response matching the frontend PortfolioBalance model.
/// Property names use PascalCase with uppercase ID suffixes so the default
/// camelCase JSON serialiser produces the exact keys the frontend expects.
/// </summary>
public class PortfolioBalanceResponse
{
    /// <summary>Gets or sets the portfolio ID.</summary>
    public int PortfolioID { get; set; }

    /// <summary>Gets or sets the portfolio type ID.</summary>
    public int PortfolioTypeID { get; set; }

    /// <summary>Gets or sets the tax free indicator.</summary>
    public bool TaxFreeInd { get; set; }

    /// <summary>Gets or sets the available cash.</summary>
    public decimal CashAvailable { get; set; }

    /// <summary>Gets or sets the reserved cash.</summary>
    public decimal CashReserved { get; set; }

    /// <summary>Gets or sets the total balance.</summary>
    public decimal TotalBalance { get; set; }

    /// <summary>Gets or sets the available balance.</summary>
    public decimal AvailableBalance { get; set; }

    /// <summary>Gets or sets the valuation date.</summary>
    public DateTime ValuationDate { get; set; }

    /// <summary>Gets or sets the pending balance.</summary>
    public decimal PendingBalance { get; set; }

    /// <summary>Gets or sets the internal rate of return.</summary>
    public decimal IRR { get; set; }

    /// <summary>Gets or sets the net contributions.</summary>
    public decimal NetContributions { get; set; }

    /// <summary>Gets or sets the current tax year contributions.</summary>
    public decimal CurrentTaxYearContributions { get; set; }

    /// <summary>Gets or sets the dividends.</summary>
    public decimal Dividends { get; set; }

    /// <summary>Gets or sets the instrument balances.</summary>
    public List<PortfolioInstrumentBalance> Instruments { get; set; } = [];
}

/// <summary>
/// Instrument balance within a portfolio.
/// </summary>
public class PortfolioInstrumentBalance
{
    /// <summary>Gets or sets the instrument name.</summary>
    public string Instrument { get; set; } = "";

    /// <summary>Gets or sets the instrument ID.</summary>
    public int InstrumentID { get; set; }

    /// <summary>Gets or sets the instrument code.</summary>
    public string InstrumentCode { get; set; } = "";

    /// <summary>Gets or sets the price.</summary>
    public decimal Price { get; set; }

    /// <summary>Gets or sets the available units.</summary>
    public decimal UnitsAvailable { get; set; }

    /// <summary>Gets or sets the total units.</summary>
    public decimal UnitsTotal { get; set; }

    /// <summary>Gets or sets the reserved units.</summary>
    public decimal UnitsReserved { get; set; }

    /// <summary>Gets or sets the total value.</summary>
    public decimal ValueTotal { get; set; }

    /// <summary>Gets or sets the reserved value.</summary>
    public decimal ValueReserved { get; set; }

    /// <summary>Gets or sets the available value.</summary>
    public decimal ValueAvailable { get; set; }

    /// <summary>Gets or sets the accrued value.</summary>
    public decimal ValueAccrued { get; set; }

    /// <summary>Gets or sets the price date.</summary>
    public DateTime PriceDate { get; set; }

    /// <summary>Gets or sets the pending units.</summary>
    public decimal UnitsPending { get; set; }

    /// <summary>Gets or sets the pending value.</summary>
    public decimal ValuePending { get; set; }

    /// <summary>Gets or sets whether the instrument has trade costs.</summary>
    public bool HasTradeCosts { get; set; }

    /// <summary>Gets or sets the asset class ID.</summary>
    public int? AssetClassId { get; set; }

    /// <summary>Gets or sets the region ID.</summary>
    public int? RegionId { get; set; }

    /// <summary>Gets or sets the instrument provider ID.</summary>
    public int? InstrumentProviderId { get; set; }

    /// <summary>Gets or sets whether this is a cash instrument.</summary>
    public bool IsCashInstrument { get; set; }

    /// <summary>Gets or sets whether this is tradeable.</summary>
    public bool IsTradeable { get; set; }

    /// <summary>Gets or sets whether this is a model portfolio.</summary>
    public bool IsModelPortfolio { get; set; }

    /// <summary>Gets or sets whether graph data is available.</summary>
    public bool HasGraphDataAvailable { get; set; }

    /// <summary>Gets or sets the count of underlying instruments.</summary>
    public int UnderlyingInstrumentsCount { get; set; }
}
