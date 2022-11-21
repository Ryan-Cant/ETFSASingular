namespace ET.Api.Models.Instruments
{
  public class InstrumentDetail
  {
    /// <summary>
    /// The ID reference of an instrument
    /// </summary>
    public int InstrumentID { get; set; }

    /// <summary>
    /// The amount associated with the instrument detail
    /// </summary>
    public decimal Amount { get; set; }
  }
}
