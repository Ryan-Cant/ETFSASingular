namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;

  public class GraphData
  {
    /// <summary>
    /// Gets or sets the criteria used to fetch this data.
    /// </summary>
    public GraphDataCriteria Criteria { get; set; }

    public List<TimeValue> Totals { get; set; } = new List<TimeValue>();

    public IEnumerable<InstrumentSeries> Instruments { get; set; }
  }

  public class TimeValue
  {
    public DateTime ValueDate { get; set; }

    public decimal Price { get; set; }

    public decimal Value { get; set; }
  }

  public class InstrumentSeries
  {
    private readonly Dictionary<DateTime, TimeValue> timeValueIndex = new Dictionary<DateTime, TimeValue>();

    public string InstrumentCode { get; set; }

    public string InstrumentName { get; set; }

    public int? AssetClassId { get; set; }

    public int? RegionId { get; set; }

    public List<TimeValue> Values { get; set; } = new List<TimeValue>();

    /// <summary>
    /// Adds or updates a time entry for the instrument.
    /// </summary>
    /// <param name="valueDate">The date of the value.</param>
    /// <param name="price">The instrument price on the specified date.</param>
    /// <param name="value">The amount to add to the aggregated value for that date.</param>
    public void AddValue(DateTime valueDate, decimal price, decimal value)
    {
      TimeValue timeValue;
      if (!this.timeValueIndex.TryGetValue(valueDate, out timeValue))
      {
        timeValue = new TimeValue() { ValueDate = valueDate, Price = price };
        this.timeValueIndex.Add(valueDate, timeValue);
        this.Values.Add(timeValue);
      }
      timeValue.Value += value;
    }
  }
}
