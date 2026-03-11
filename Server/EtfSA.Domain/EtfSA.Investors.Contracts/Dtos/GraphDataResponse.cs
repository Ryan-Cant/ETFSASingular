using System;
using System.Collections.Generic;
using EtfSA.Core.Models.Enums;

namespace EtfSA.Investors.Contracts.Dtos;

/// <summary>
/// Graph data response matching the frontend GraphData model.
/// </summary>
public class GraphDataResponse
{
    /// <summary>Gets or sets the criteria used.</summary>
    public GraphDataCriteria? Criteria { get; set; }

    /// <summary>Gets or sets the total values.</summary>
    public List<TimeValue> Totals { get; set; } = [];

    /// <summary>Gets or sets the instrument series.</summary>
    public List<InstrumentSeries> Instruments { get; set; } = [];
}

/// <summary>
/// Graph data query criteria.
/// </summary>
public class GraphDataCriteria
{
    /// <summary>Gets or sets the investor ID.</summary>
    public int InvestorID { get; set; }

    /// <summary>Gets or sets the from date.</summary>
    public DateTime FromDate { get; set; }

    /// <summary>Gets or sets the to date.</summary>
    public DateTime ToDate { get; set; }

    /// <summary>Gets or sets the frequency.</summary>
    public DataFrequency Frequency { get; set; }
}

/// <summary>
/// A time-value data point.
/// </summary>
public class TimeValue
{
    /// <summary>Gets or sets the date.</summary>
    public DateTime ValueDate { get; set; }

    /// <summary>Gets or sets the price.</summary>
    public decimal Price { get; set; }

    /// <summary>Gets or sets the value.</summary>
    public decimal Value { get; set; }
}

/// <summary>
/// An instrument's historical series data.
/// </summary>
public class InstrumentSeries
{
    /// <summary>Gets or sets the instrument code.</summary>
    public string InstrumentCode { get; set; } = "";

    /// <summary>Gets or sets the instrument name.</summary>
    public string InstrumentName { get; set; } = "";

    /// <summary>Gets or sets the asset class ID.</summary>
    public int? AssetClassId { get; set; }

    /// <summary>Gets or sets the region ID.</summary>
    public int? RegionId { get; set; }

    /// <summary>Gets or sets the values.</summary>
    public List<TimeValue> Values { get; set; } = [];
}
