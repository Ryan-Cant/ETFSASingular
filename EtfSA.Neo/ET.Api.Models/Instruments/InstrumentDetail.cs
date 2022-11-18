namespace ET.Api.Models.Instruments
{
  public class InstrumentDetail
  {
    /// <summary>
    /// Unique Identifier used to identify an Instrument Detail
    /// </summary>
    public int InstrumentID { get; set; }

    /// <summary>
    /// The amount associated with the instrument detail
    /// </summary>
    public decimal Amount { get; set; }
  }
}
